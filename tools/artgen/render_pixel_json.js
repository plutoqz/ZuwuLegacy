#!/usr/bin/env node
const fs = require("fs");
const path = require("path");
const { encodePng } = require("./lib/png");
const { normalizePalette } = require("./lib/palette");
const { writeContactSheetHtml } = require("./lib/contact_sheet");

function parseArgs(argv) {
  const args = {};
  for (let i = 2; i < argv.length; i += 1) {
    const token = argv[i];
    if (!token.startsWith("--")) continue;
    const key = token.slice(2);
    const next = argv[i + 1];
    if (next === undefined || next.startsWith("--")) {
      args[key] = true;
    } else {
      args[key] = next;
      i += 1;
    }
  }
  return args;
}

function repoPath(...parts) {
  return path.resolve(__dirname, "..", "..", ...parts);
}

function readJson(file) {
  return JSON.parse(fs.readFileSync(file, "utf8"));
}

function safeName(value) {
  return String(value).replace(/[^a-zA-Z0-9._-]+/g, "_");
}

function ensureDir(dir) {
  fs.mkdirSync(dir, { recursive: true });
}

function paletteMap(paletteInput) {
  const palette = normalizePalette(paletteInput);
  const byName = new Map();
  palette.forEach((entry, index) => {
    byName.set(String(index), entry.rgba);
    if (entry.name) {
      byName.set(entry.name, entry.rgba);
    }
  });
  byName.set(".", [0, 0, 0, 0]);
  byName.set(" ", [0, 0, 0, 0]);
  byName.set("_", [0, 0, 0, 0]);
  return byName;
}

function validatePixelAsset(asset, paletteInput) {
  const errors = [];
  const width = Number(asset.width);
  const height = Number(asset.height);

  if (!asset.id || typeof asset.id !== "string") {
    errors.push("Missing string id");
  }
  if (!Number.isInteger(width) || width <= 0 || width > 64) {
    errors.push(`Invalid width: ${asset.width}`);
  }
  if (!Number.isInteger(height) || height <= 0 || height > 64) {
    errors.push(`Invalid height: ${asset.height}`);
  }
  if (!Array.isArray(asset.pixels)) {
    errors.push("pixels must be an array of strings");
    return errors;
  }
  if (asset.pixels.length !== height) {
    errors.push(`Expected ${height} pixel rows, got ${asset.pixels.length}`);
  }

  const colors = paletteMap(asset.palette || paletteInput);
  for (let y = 0; y < asset.pixels.length; y += 1) {
    const row = String(asset.pixels[y]);
    if (row.length !== width) {
      errors.push(`Row ${y} expected width ${width}, got ${row.length}`);
      continue;
    }
    for (const char of row) {
      if (!colors.has(char)) {
        errors.push(`Unknown palette key "${char}" in row ${y}`);
      }
    }
  }

  return errors;
}

function renderPixelAsset(asset, paletteInput) {
  const errors = validatePixelAsset(asset, paletteInput);
  if (errors.length > 0) {
    throw new Error(`${asset.id || "asset"} validation failed:\n- ${errors.join("\n- ")}`);
  }

  const width = Number(asset.width);
  const height = Number(asset.height);
  const colors = paletteMap(asset.palette || paletteInput);
  const data = new Uint8Array(width * height * 4);

  for (let y = 0; y < height; y += 1) {
    const row = String(asset.pixels[y]);
    for (let x = 0; x < width; x += 1) {
      const rgba = colors.get(row[x]);
      const index = (y * width + x) * 4;
      data[index] = rgba[0];
      data[index + 1] = rgba[1];
      data[index + 2] = rgba[2];
      data[index + 3] = rgba[3] ?? 255;
    }
  }

  return { width, height, buffer: encodePng(width, height, data) };
}

function normalizeAssets(input) {
  if (Array.isArray(input)) return input;
  if (Array.isArray(input.assets)) return input.assets;
  if (input.id && input.pixels) return [input];
  throw new Error("Input must be an asset, an asset array, or an object with assets[]");
}

function writeReport(reportFile, run, errors) {
  const lines = [
    `# ${run.name} 像素渲染报告`,
    "",
    `- generatedAt: ${run.generatedAt}`,
    `- output: ${run.outputDir}`,
    `- images: ${run.images.length}`,
    `- errors: ${errors.length}`,
    "",
    "## 输出清单",
    "",
    "| 资产 | 文件 | 尺寸 | 来源 |",
    "|------|------|------|------|",
  ];

  for (const image of run.images) {
    lines.push(`| ${image.assetId} | \`${path.relative(run.outputDir, image.file).split(path.sep).join("/")}\` | ${image.width}x${image.height} | ${image.source || ""} |`);
  }

  if (errors.length > 0) {
    lines.push("", "## 错误", "");
    for (const error of errors) {
      lines.push(`- ${error}`);
    }
  }

  fs.writeFileSync(reportFile, lines.join("\n"), "utf8");
}

function main() {
  const args = parseArgs(process.argv);
  if (!args.input) {
    throw new Error("Missing --input");
  }

  const inputFile = path.resolve(args.input);
  const input = readJson(inputFile);
  const manifestFile = path.resolve(args.manifest || repoPath("tools/artgen/manifests/tang_relic_llm_pixels.json"));
  const manifest = readJson(manifestFile);
  const outputRoot = path.resolve(args.out || repoPath(manifest.outputRoot || "Assets/Source/Concepts/llm-pixels"));
  const runId = safeName(args["run-id"] || `${new Date().toISOString().replace(/[:.]/g, "-")}_llm-pixels`);
  const outputDir = args["no-run-dir"] ? outputRoot : path.join(outputRoot, runId);
  const assets = normalizeAssets(input);
  const palette = input.palette || manifest.palette;
  const generatedAt = new Date().toISOString();
  const errors = [];
  const run = {
    name: input.name || manifest.name || "llm-pixels",
    generatedAt,
    outputDir,
    images: [],
  };

  ensureDir(outputDir);

  for (const asset of assets) {
    try {
      const result = renderPixelAsset(asset, palette);
      const assetDir = path.join(outputDir, safeName(asset.id));
      ensureDir(assetDir);
      const variant = safeName(asset.variant || asset.name || "candidate");
      const file = path.join(assetDir, `${safeName(asset.id)}_${variant}.png`);
      fs.writeFileSync(file, result.buffer);
      run.images.push({
        assetId: asset.id,
        displayName: asset.displayName || asset.id,
        file,
        width: result.width,
        height: result.height,
        source: asset.source || "llm-json",
        targetPath: asset.targetPath || "",
      });
    } catch (error) {
      errors.push(error.message);
    }
  }

  const metadataFile = path.join(outputDir, "run.json");
  const reportFile = path.join(outputDir, "report.md");
  const contactSheetFile = path.join(outputDir, "contact_sheet.html");
  fs.writeFileSync(metadataFile, JSON.stringify({ run, inputFile, manifestFile, errors }, null, 2), "utf8");
  writeReport(reportFile, run, errors);
  writeContactSheetHtml(contactSheetFile, {
    name: run.name,
    backend: "llm-pixel-json",
    generatedAt,
    images: run.images,
  });

  console.log("artgen backend=llm-pixel-json");
  console.log(`output=${outputDir}`);
  console.log(`images=${run.images.length}`);
  console.log(`errors=${errors.length}`);
  console.log(`report=${reportFile}`);
  console.log(`contact_sheet=${contactSheetFile}`);

  if (errors.length > 0) {
    process.exitCode = 1;
  }
}

main();


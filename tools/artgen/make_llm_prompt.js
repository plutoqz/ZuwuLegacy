#!/usr/bin/env node
const fs = require("fs");
const path = require("path");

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

function main() {
  const args = parseArgs(process.argv);
  const manifestFile = path.resolve(args.manifest || repoPath("tools/artgen/manifests/tang_relic_llm_pixels.json"));
  const manifest = readJson(manifestFile);
  const assetIds = args.assets ? String(args.assets).split(",").map((item) => item.trim()).filter(Boolean) : [];
  const variants = Number(args.variants || manifest.variants || 4);
  const assets = assetIds.length > 0
    ? manifest.assets.filter((asset) => assetIds.includes(asset.id))
    : manifest.assets;

  const payload = {
    task: "Generate pixel art candidates as strict JSON only.",
    rules: [
      "Return valid JSON only. Do not include markdown fences.",
      "Each asset must use width, height, and pixels.",
      "pixels must be an array of strings. Each string length must equal width.",
      "Use only palette index characters 0-7, plus . for transparency if background is transparent.",
      "Generate readable Terraria-style pixel art with clean silhouettes.",
      "Do not invent colors outside the palette.",
      "Do not include comments or trailing commas."
    ],
    outputSchema: {
      name: "string",
      assets: [
        {
          id: "string",
          variant: "v01",
          width: 16,
          height: 16,
          targetPath: "string",
          pixels: ["0000000000000000"]
        }
      ]
    },
    palette: manifest.palette.map((entry, index) => ({
      index: String(index),
      name: entry.name,
      rgb: entry.rgb,
      use: entry.use
    })),
    variantsPerAsset: variants,
    assets: assets.map((asset) => ({
      id: asset.id,
      displayName: asset.displayName,
      width: asset.width,
      height: asset.height,
      background: asset.background,
      targetPath: asset.targetPath,
      design: asset.design,
      paletteFocus: asset.paletteFocus
    }))
  };

  const output = JSON.stringify(payload, null, 2);
  if (args.out) {
    const outputFile = path.resolve(args.out);
    fs.mkdirSync(path.dirname(outputFile), { recursive: true });
    fs.writeFileSync(outputFile, output, "utf8");
    console.log(`prompt=${outputFile}`);
  } else {
    console.log(output);
  }
}

main();


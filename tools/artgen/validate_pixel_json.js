#!/usr/bin/env node
const fs = require("fs");
const path = require("path");
const { normalizePalette } = require("./lib/palette");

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

function normalizeAssets(input) {
  if (Array.isArray(input)) return input;
  if (Array.isArray(input.assets)) return input.assets;
  if (input.id && input.pixels) return [input];
  throw new Error("Input must be an asset, an asset array, or an object with assets[]");
}

function paletteKeys(paletteInput) {
  const palette = normalizePalette(paletteInput);
  const keys = new Set([".", " ", "_"]);
  palette.forEach((entry, index) => {
    keys.add(String(index));
    if (entry.name) keys.add(entry.name);
  });
  return keys;
}

function validateAsset(asset, paletteInput) {
  const errors = [];
  const width = Number(asset.width);
  const height = Number(asset.height);
  if (!asset.id || typeof asset.id !== "string") errors.push("Missing string id");
  if (!Number.isInteger(width) || width <= 0 || width > 64) errors.push(`Invalid width: ${asset.width}`);
  if (!Number.isInteger(height) || height <= 0 || height > 64) errors.push(`Invalid height: ${asset.height}`);
  if (!Array.isArray(asset.pixels)) {
    errors.push("pixels must be an array of strings");
    return errors;
  }
  if (asset.pixels.length !== height) errors.push(`Expected ${height} rows, got ${asset.pixels.length}`);

  const keys = paletteKeys(asset.palette || paletteInput);
  asset.pixels.forEach((rowValue, y) => {
    const row = String(rowValue);
    if (row.length !== width) errors.push(`Row ${y} expected width ${width}, got ${row.length}`);
    for (const char of row) {
      if (!keys.has(char)) errors.push(`Row ${y} contains unknown palette key "${char}"`);
    }
  });

  return errors;
}

function main() {
  const args = parseArgs(process.argv);
  if (!args.input) throw new Error("Missing --input");
  const inputFile = path.resolve(args.input);
  const manifestFile = path.resolve(args.manifest || repoPath("tools/artgen/manifests/tang_relic_llm_pixels.json"));
  const input = readJson(inputFile);
  const manifest = readJson(manifestFile);
  const assets = normalizeAssets(input);
  const palette = input.palette || manifest.palette;
  let errorCount = 0;

  for (const asset of assets) {
    const errors = validateAsset(asset, palette);
    if (errors.length > 0) {
      errorCount += errors.length;
      console.error(`${asset.id || "asset"}:`);
      for (const error of errors) console.error(`  - ${error}`);
    }
  }

  if (errorCount === 0) {
    console.log(`valid assets=${assets.length}`);
  } else {
    console.error(`invalid errors=${errorCount}`);
    process.exitCode = 1;
  }
}

main();


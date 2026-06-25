#!/usr/bin/env node
const fs = require("fs");
const path = require("path");
const { decodePng, encodePng } = require("./lib/png");
const { quantizeRgba } = require("./lib/palette");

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

function walkPngFiles(input) {
  const stat = fs.statSync(input);
  if (stat.isFile()) {
    return [input];
  }
  const output = [];
  for (const entry of fs.readdirSync(input, { withFileTypes: true })) {
    const full = path.join(input, entry.name);
    if (entry.isDirectory()) {
      output.push(...walkPngFiles(full));
    } else if (entry.isFile() && entry.name.toLowerCase().endsWith(".png")) {
      output.push(full);
    }
  }
  return output;
}

function readPalette(args) {
  if (args.colors) {
    return String(args.colors).split(",").map((item) => item.trim()).filter(Boolean);
  }
  const manifestFile = path.resolve(args.manifest || path.join(__dirname, "manifests", "tang_relic_llm_pixels.json"));
  const manifest = JSON.parse(fs.readFileSync(manifestFile, "utf8"));
  return manifest.palette;
}

function main() {
  const args = parseArgs(process.argv);
  if (!args.input) {
    throw new Error("Missing --input");
  }
  const input = path.resolve(args.input);
  const outputRoot = path.resolve(args.out || `${input}_quantized`);
  const palette = readPalette(args);
  const files = walkPngFiles(input);
  const transparentThreshold = args["transparent-threshold"] ? Number(args["transparent-threshold"]) : 8;

  for (const file of files) {
    const relative = fs.statSync(input).isFile() ? path.basename(file) : path.relative(input, file);
    const outputFile = path.join(outputRoot, relative);
    fs.mkdirSync(path.dirname(outputFile), { recursive: true });
    const png = decodePng(fs.readFileSync(file));
    const data = quantizeRgba(png.data, palette, { transparentThreshold });
    fs.writeFileSync(outputFile, encodePng(png.width, png.height, data));
  }

  const report = [
    "# 色板量化报告",
    "",
    `- input: ${input}`,
    `- output: ${outputRoot}`,
    `- files: ${files.length}`,
    `- transparentThreshold: ${transparentThreshold}`,
    "",
  ].join("\n");
  fs.writeFileSync(path.join(outputRoot, "quantize_report.md"), report, "utf8");
  console.log(`output=${outputRoot}`);
  console.log(`files=${files.length}`);
}

main();

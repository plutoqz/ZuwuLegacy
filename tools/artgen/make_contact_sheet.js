#!/usr/bin/env node
const fs = require("fs");
const path = require("path");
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

function walkPngFiles(dir) {
  const output = [];
  for (const entry of fs.readdirSync(dir, { withFileTypes: true })) {
    const full = path.join(dir, entry.name);
    if (entry.isDirectory()) {
      output.push(...walkPngFiles(full));
    } else if (entry.isFile() && entry.name.toLowerCase().endsWith(".png")) {
      output.push(full);
    }
  }
  return output;
}

function main() {
  const args = parseArgs(process.argv);
  const input = path.resolve(args.input || ".");
  const output = path.resolve(args.output || path.join(input, "contact_sheet.html"));
  const files = walkPngFiles(input);
  const run = {
    name: args.name || path.basename(input),
    backend: "existing-files",
    generatedAt: new Date().toISOString(),
    images: files.map((file) => ({
      assetId: path.basename(path.dirname(file)),
      file,
    })),
  };
  writeContactSheetHtml(output, run);
  console.log(`contact_sheet=${output}`);
  console.log(`images=${files.length}`);
}

main();


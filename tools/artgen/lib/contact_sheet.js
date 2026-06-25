const fs = require("fs");
const path = require("path");

function escapeHtml(value) {
  return String(value)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}

function toPosixRelative(from, target) {
  return path.relative(path.dirname(from), target).split(path.sep).join("/");
}

function writeContactSheetHtml(outputFile, run) {
  fs.mkdirSync(path.dirname(outputFile), { recursive: true });
  const images = run.images || [];
  const groups = new Map();
  for (const image of images) {
    const key = image.assetId || path.basename(path.dirname(image.file));
    if (!groups.has(key)) {
      groups.set(key, []);
    }
    groups.get(key).push(image);
  }

  const sections = [...groups.entries()].map(([assetId, entries]) => {
    const cards = entries.map((entry) => {
      const src = toPosixRelative(outputFile, entry.file);
      const seed = entry.seed === undefined ? "" : `seed ${entry.seed}`;
      const size = entry.width && entry.height ? `${entry.width}x${entry.height}` : "";
      return `
        <figure>
          <img src="${escapeHtml(src)}" alt="${escapeHtml(entry.file)}">
          <figcaption>${escapeHtml(path.basename(entry.file))}<br>${escapeHtml([size, seed].filter(Boolean).join(" / "))}</figcaption>
        </figure>`;
    }).join("\n");

    return `
      <section>
        <h2>${escapeHtml(assetId)}</h2>
        <div class="grid">${cards}</div>
      </section>`;
  }).join("\n");

  const html = `<!doctype html>
<html lang="zh-CN">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>${escapeHtml(run.name || "artgen contact sheet")}</title>
  <style>
    body { margin: 24px; font: 14px/1.4 system-ui, sans-serif; background: #171717; color: #e8e3d6; }
    h1 { margin: 0 0 8px; font-size: 24px; }
    h2 { margin: 28px 0 12px; font-size: 18px; color: #d8b764; }
    .meta { color: #aaa; margin-bottom: 20px; }
    .grid { display: grid; grid-template-columns: repeat(auto-fill, minmax(132px, 1fr)); gap: 12px; }
    figure { margin: 0; padding: 10px; background: #242424; border: 1px solid #3a3a3a; border-radius: 6px; }
    img { width: 96px; height: 96px; display: block; margin: 0 auto 8px; object-fit: contain; image-rendering: pixelated; background:
      linear-gradient(45deg, #333 25%, transparent 25%),
      linear-gradient(-45deg, #333 25%, transparent 25%),
      linear-gradient(45deg, transparent 75%, #333 75%),
      linear-gradient(-45deg, transparent 75%, #333 75%);
      background-size: 16px 16px;
      background-position: 0 0, 0 8px, 8px -8px, -8px 0;
      background-color: #262626; }
    figcaption { overflow-wrap: anywhere; color: #ccc; font-size: 12px; text-align: center; }
  </style>
</head>
<body>
  <h1>${escapeHtml(run.name || "artgen contact sheet")}</h1>
  <div class="meta">backend: ${escapeHtml(run.backend || "")} / generated: ${escapeHtml(run.generatedAt || "")} / images: ${images.length}</div>
  ${sections}
</body>
</html>`;

  fs.writeFileSync(outputFile, html, "utf8");
}

module.exports = {
  writeContactSheetHtml,
};


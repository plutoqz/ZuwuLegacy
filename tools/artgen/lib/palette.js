function parseColor(value) {
  if (Array.isArray(value)) {
    const [r, g, b, a = 255] = value;
    return [r, g, b, a];
  }

  if (typeof value !== "string") {
    throw new Error(`Unsupported color value: ${value}`);
  }

  const hex = value.replace("#", "").trim();
  if (hex.length !== 6 && hex.length !== 8) {
    throw new Error(`Unsupported hex color: ${value}`);
  }

  const r = parseInt(hex.slice(0, 2), 16);
  const g = parseInt(hex.slice(2, 4), 16);
  const b = parseInt(hex.slice(4, 6), 16);
  const a = hex.length === 8 ? parseInt(hex.slice(6, 8), 16) : 255;
  return [r, g, b, a];
}

function normalizePalette(palette) {
  if (!Array.isArray(palette) || palette.length === 0) {
    throw new Error("Palette must be a non-empty array");
  }

  return palette.map((entry) => {
    if (typeof entry === "string" || Array.isArray(entry)) {
      return { name: "", rgba: parseColor(entry) };
    }
    return {
      name: entry.name || "",
      rgba: parseColor(entry.rgb || entry.rgba || entry.hex),
    };
  });
}

function nearestColor(r, g, b, palette) {
  let best = palette[0].rgba;
  let bestDistance = Number.POSITIVE_INFINITY;
  for (const item of palette) {
    const [pr, pg, pb] = item.rgba;
    const dr = r - pr;
    const dg = g - pg;
    const db = b - pb;
    const distance = dr * dr + dg * dg + db * db;
    if (distance < bestDistance) {
      bestDistance = distance;
      best = item.rgba;
    }
  }
  return best;
}

function quantizeRgba(rgba, paletteInput, options = {}) {
  const palette = normalizePalette(paletteInput);
  const transparentThreshold = options.transparentThreshold ?? 8;
  const output = new Uint8Array(rgba.length);

  for (let i = 0; i < rgba.length; i += 4) {
    const alpha = rgba[i + 3];
    if (alpha <= transparentThreshold) {
      output[i] = 0;
      output[i + 1] = 0;
      output[i + 2] = 0;
      output[i + 3] = 0;
      continue;
    }

    const [r, g, b] = nearestColor(rgba[i], rgba[i + 1], rgba[i + 2], palette);
    output[i] = r;
    output[i + 1] = g;
    output[i + 2] = b;
    output[i + 3] = alpha;
  }

  return output;
}

module.exports = {
  normalizePalette,
  parseColor,
  quantizeRgba,
};


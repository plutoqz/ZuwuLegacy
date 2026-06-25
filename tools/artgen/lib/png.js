const zlib = require("zlib");

const PNG_SIGNATURE = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);

let crcTable = null;

function makeCrcTable() {
  const table = new Uint32Array(256);
  for (let n = 0; n < 256; n += 1) {
    let c = n;
    for (let k = 0; k < 8; k += 1) {
      c = (c & 1) ? (0xedb88320 ^ (c >>> 1)) : (c >>> 1);
    }
    table[n] = c >>> 0;
  }
  return table;
}

function crc32(buffers) {
  if (!crcTable) {
    crcTable = makeCrcTable();
  }

  let c = 0xffffffff;
  for (const buffer of buffers) {
    for (let i = 0; i < buffer.length; i += 1) {
      c = crcTable[(c ^ buffer[i]) & 0xff] ^ (c >>> 8);
    }
  }
  return (c ^ 0xffffffff) >>> 0;
}

function chunk(type, data) {
  const typeBuffer = Buffer.from(type, "ascii");
  const length = Buffer.alloc(4);
  length.writeUInt32BE(data.length, 0);
  const crc = Buffer.alloc(4);
  crc.writeUInt32BE(crc32([typeBuffer, data]), 0);
  return Buffer.concat([length, typeBuffer, data, crc]);
}

function encodePng(width, height, rgba) {
  if (!Number.isInteger(width) || !Number.isInteger(height) || width <= 0 || height <= 0) {
    throw new Error(`Invalid PNG size: ${width}x${height}`);
  }
  if (rgba.length !== width * height * 4) {
    throw new Error(`RGBA buffer length mismatch for ${width}x${height}`);
  }

  const ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(width, 0);
  ihdr.writeUInt32BE(height, 4);
  ihdr[8] = 8; // bit depth
  ihdr[9] = 6; // RGBA
  ihdr[10] = 0; // compression
  ihdr[11] = 0; // filter
  ihdr[12] = 0; // interlace

  const scanlineLength = width * 4;
  const raw = Buffer.alloc((scanlineLength + 1) * height);
  for (let y = 0; y < height; y += 1) {
    const rowOffset = y * (scanlineLength + 1);
    raw[rowOffset] = 0; // no filter
    Buffer.from(rgba.buffer, rgba.byteOffset + y * scanlineLength, scanlineLength).copy(raw, rowOffset + 1);
  }

  return Buffer.concat([
    PNG_SIGNATURE,
    chunk("IHDR", ihdr),
    chunk("IDAT", zlib.deflateSync(raw)),
    chunk("IEND", Buffer.alloc(0)),
  ]);
}

function readChunks(buffer) {
  if (!buffer.subarray(0, 8).equals(PNG_SIGNATURE)) {
    throw new Error("Not a PNG file");
  }

  const chunks = [];
  let offset = 8;
  while (offset < buffer.length) {
    const length = buffer.readUInt32BE(offset);
    const type = buffer.toString("ascii", offset + 4, offset + 8);
    const dataStart = offset + 8;
    const dataEnd = dataStart + length;
    const data = buffer.subarray(dataStart, dataEnd);
    chunks.push({ type, data });
    offset = dataEnd + 4;
    if (type === "IEND") {
      break;
    }
  }
  return chunks;
}

function paethPredictor(a, b, c) {
  const p = a + b - c;
  const pa = Math.abs(p - a);
  const pb = Math.abs(p - b);
  const pc = Math.abs(p - c);
  if (pa <= pb && pa <= pc) return a;
  if (pb <= pc) return b;
  return c;
}

function decodePng(buffer) {
  const chunks = readChunks(buffer);
  const ihdr = chunks.find((item) => item.type === "IHDR");
  if (!ihdr) {
    throw new Error("PNG missing IHDR");
  }

  const width = ihdr.data.readUInt32BE(0);
  const height = ihdr.data.readUInt32BE(4);
  const bitDepth = ihdr.data[8];
  const colorType = ihdr.data[9];
  const compression = ihdr.data[10];
  const filter = ihdr.data[11];
  const interlace = ihdr.data[12];

  if (bitDepth !== 8 || compression !== 0 || filter !== 0 || interlace !== 0) {
    throw new Error("Only non-interlaced 8-bit PNG files are supported");
  }

  const channelsByType = { 0: 1, 2: 3, 6: 4 };
  const channels = channelsByType[colorType];
  if (!channels) {
    throw new Error(`Unsupported PNG color type: ${colorType}`);
  }

  const idat = Buffer.concat(chunks.filter((item) => item.type === "IDAT").map((item) => item.data));
  const raw = zlib.inflateSync(idat);
  const rowBytes = width * channels;
  const rgba = new Uint8Array(width * height * 4);
  let sourceOffset = 0;
  let previous = new Uint8Array(rowBytes);

  for (let y = 0; y < height; y += 1) {
    const filterType = raw[sourceOffset];
    sourceOffset += 1;
    const current = new Uint8Array(rowBytes);

    for (let x = 0; x < rowBytes; x += 1) {
      const left = x >= channels ? current[x - channels] : 0;
      const up = previous[x] || 0;
      const upLeft = x >= channels ? previous[x - channels] : 0;
      const value = raw[sourceOffset + x];

      if (filterType === 0) {
        current[x] = value;
      } else if (filterType === 1) {
        current[x] = (value + left) & 0xff;
      } else if (filterType === 2) {
        current[x] = (value + up) & 0xff;
      } else if (filterType === 3) {
        current[x] = (value + Math.floor((left + up) / 2)) & 0xff;
      } else if (filterType === 4) {
        current[x] = (value + paethPredictor(left, up, upLeft)) & 0xff;
      } else {
        throw new Error(`Unsupported PNG filter type: ${filterType}`);
      }
    }

    sourceOffset += rowBytes;
    for (let x = 0; x < width; x += 1) {
      const src = x * channels;
      const dst = (y * width + x) * 4;
      if (colorType === 0) {
        const gray = current[src];
        rgba[dst] = gray;
        rgba[dst + 1] = gray;
        rgba[dst + 2] = gray;
        rgba[dst + 3] = 255;
      } else if (colorType === 2) {
        rgba[dst] = current[src];
        rgba[dst + 1] = current[src + 1];
        rgba[dst + 2] = current[src + 2];
        rgba[dst + 3] = 255;
      } else {
        rgba[dst] = current[src];
        rgba[dst + 1] = current[src + 1];
        rgba[dst + 2] = current[src + 2];
        rgba[dst + 3] = current[src + 3];
      }
    }

    previous = current;
  }

  return { width, height, data: rgba };
}

module.exports = {
  decodePng,
  encodePng,
};


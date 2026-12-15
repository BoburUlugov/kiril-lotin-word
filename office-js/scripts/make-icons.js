// node scripts/make-icons.js  -> assets/icon-16|32|64|80|128.png (Word ko'k fonida oq "ikki tomonlama strelka")
var fs = require('fs');
var path = require('path');
var zlib = require('zlib');

var crcTable = (function () {
  var t = [];
  for (var n = 0; n < 256; n++) {
    var c = n;
    for (var k = 0; k < 8; k++) { c = (c & 1) ? (0xEDB88320 ^ (c >>> 1)) : (c >>> 1); }
    t[n] = c >>> 0;
  }
  return t;
})();
function crc32(buf) {
  var c = 0xFFFFFFFF;
  for (var i = 0; i < buf.length; i++) { c = crcTable[(c ^ buf[i]) & 0xFF] ^ (c >>> 8); }
  return (c ^ 0xFFFFFFFF) >>> 0;
}
function chunk(type, data) {
  var len = Buffer.alloc(4); len.writeUInt32BE(data.length, 0);
  var td = Buffer.concat([Buffer.from(type, 'ascii'), data]);
  var crc = Buffer.alloc(4); crc.writeUInt32BE(crc32(td), 0);
  return Buffer.concat([len, td, crc]);
}

function inTri(px, py, ax, ay, bx, by, cx, cy) {
  var d1 = (px - bx) * (ay - by) - (ax - bx) * (py - by);
  var d2 = (px - cx) * (by - cy) - (bx - cx) * (py - cy);
  var d3 = (px - ax) * (cy - ay) - (cx - ax) * (py - ay);
  var neg = d1 < 0 || d2 < 0 || d3 < 0, pos = d1 > 0 || d2 > 0 || d3 > 0;
  return !(neg && pos);
}

function render(size) {
  var raw = Buffer.alloc((size * 4 + 1) * size);
  var s = size;
  var r = s * 0.18; // burchak yumaloqligi
  for (var y = 0; y < s; y++) {
    raw[y * (s * 4 + 1)] = 0;
    for (var x = 0; x < s; x++) {
      var px = x + 0.5, py = y + 0.5;
      // yumaloq kvadrat
      var cx = Math.min(Math.max(px, r), s - r), cy = Math.min(Math.max(py, r), s - r);
      var inside = Math.pow(px - cx, 2) + Math.pow(py - cy, 2) <= r * r;
      var o = y * (s * 4 + 1) + 1 + x * 4;
      if (!inside) { raw[o] = 0; raw[o + 1] = 0; raw[o + 2] = 0; raw[o + 3] = 0; continue; }
      var white = false;
      var t = s * 0.09; // chiziq qalinligi/2
      // yuqori strelka (->)
      var y1 = s * 0.38, y2 = s * 0.64;
      if (px > s * 0.2 && px < s * 0.66 && Math.abs(py - y1) < t) { white = true; }
      if (inTri(px, py, s * 0.62, y1 - s * 0.14, s * 0.62, y1 + s * 0.14, s * 0.82, y1)) { white = true; }
      // pastki strelka (<-)
      if (px > s * 0.34 && px < s * 0.8 && Math.abs(py - y2) < t) { white = true; }
      if (inTri(px, py, s * 0.38, y2 - s * 0.14, s * 0.38, y2 + s * 0.14, s * 0.18, y2)) { white = true; }
      if (white) { raw[o] = 255; raw[o + 1] = 255; raw[o + 2] = 255; raw[o + 3] = 255; }
      else { raw[o] = 0x2B; raw[o + 1] = 0x57; raw[o + 2] = 0x9A; raw[o + 3] = 255; }
    }
  }
  var ihdr = Buffer.alloc(13);
  ihdr.writeUInt32BE(s, 0); ihdr.writeUInt32BE(s, 4);
  ihdr[8] = 8; ihdr[9] = 6; ihdr[10] = 0; ihdr[11] = 0; ihdr[12] = 0;
  return Buffer.concat([
    Buffer.from([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
    chunk('IHDR', ihdr), chunk('IDAT', zlib.deflateSync(raw, { level: 9 })), chunk('IEND', Buffer.alloc(0))
  ]);
}

var dir = path.join(__dirname, '..', 'assets');
if (!fs.existsSync(dir)) { fs.mkdirSync(dir); }
[16, 32, 64, 80, 128].forEach(function (n) {
  fs.writeFileSync(path.join(dir, 'icon-' + n + '.png'), render(n));
  console.log('icon-' + n + '.png');
});

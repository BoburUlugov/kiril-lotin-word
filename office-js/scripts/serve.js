// Dasturchi serveri: https://localhost:3000 (faqat sinov uchun).
// Avval bir marta: npx office-addin-dev-certs install   (localhost sertifikatini ishonchli qiladi)
var https = require('https');
var fs = require('fs');
var path = require('path');
var os = require('os');

var root = path.join(__dirname, '..');
var certDir = path.join(os.homedir(), '.office-addin-dev-certs');
var opts;
try {
  opts = { key: fs.readFileSync(path.join(certDir, 'localhost.key')), cert: fs.readFileSync(path.join(certDir, 'localhost.crt')) };
} catch (e) {
  console.log('Sertifikat topilmadi (' + certDir + ').\nAvval ishga tushiring: npx office-addin-dev-certs install');
  process.exit(1);
}

var types = { '.html': 'text/html; charset=utf-8', '.js': 'application/javascript; charset=utf-8', '.css': 'text/css; charset=utf-8',
              '.png': 'image/png', '.xml': 'application/xml; charset=utf-8' };

https.createServer(opts, function (req, res) {
  var p = decodeURIComponent(req.url.split('?')[0]);
  if (p === '/') { p = '/taskpane.html'; }
  var file = path.normalize(path.join(root, p));
  if (file.indexOf(root) !== 0 || /[\\/](scripts|tests|node_modules)[\\/]/.test(file)) { res.writeHead(403); return res.end('Forbidden'); }
  fs.readFile(file, function (err, data) {
    if (err) { res.writeHead(404); return res.end('Not found'); }
    res.writeHead(200, { 'Content-Type': types[path.extname(file)] || 'application/octet-stream', 'Cache-Control': 'no-store' });
    res.end(data);
  });
}).listen(3000, function () { console.log('https://localhost:3000 da ishlayapti'); });

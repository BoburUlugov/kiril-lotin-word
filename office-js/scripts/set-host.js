// node scripts/set-host.js https://foydalanuvchi.github.io/kiril-lotin
// manifest.xml dagi barcha https://localhost:3000 ni berilgan manzilga almashtiradi (oxirida / bo'lmasin).
var fs = require('fs');
var path = require('path');
var host = (process.argv[2] || '').replace(/\/+$/, '');
if (!/^https:\/\/[^\s]+$/.test(host)) {
  console.log('Foydalanish: node scripts/set-host.js https://sizning-host[/yo\'l]');
  process.exit(1);
}
var file = path.join(__dirname, '..', 'manifest.xml');
var xml = fs.readFileSync(file, 'utf8');
var out = xml.split('https://localhost:3000').join(host);
fs.writeFileSync(file, out, 'utf8');
console.log('Almashtirildi: ' + (xml.split('https://localhost:3000').length - 1) + ' ta joy -> ' + host);

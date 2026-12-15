// node tests/translit.test.js   (C# testlari bilan bir xil qoidalar)
var assert = require('assert');
var T = require('../src/translit.js');
var fails = 0;
function eq(fn, src, exp) {
  var got = T[fn](src);
  if (got !== exp) { fails++; console.log('XATO ' + fn + ': ' + src + ' -> ' + got + '  (kutilgan: ' + exp + ')'); }
}
var o = 'ʻ', t = 'ʼ';

// kirill -> yangi lotin
eq('cyrToLatin', 'Ўзбекистон', 'Özbekiston');
eq('cyrToLatin', 'ЎЗБЕК', 'ÖZBEK');
eq('cyrToLatin', 'Қўқон', 'Qöqon');
eq('cyrToLatin', 'тоғ', 'toğ');
eq('cyrToLatin', 'Шаҳар', 'Şahar');
eq('cyrToLatin', 'ШАҲАР', 'ŞAHAR');
eq('cyrToLatin', 'Чой', 'Çoy');
eq('cyrToLatin', 'ЧОЙ', 'ÇOY');
eq('cyrToLatin', 'Ёзув', 'Yozuv');
eq('cyrToLatin', 'Европа', 'Yevropa');
eq('cyrToLatin', 'мева', 'meva');
eq('cyrToLatin', 'поезд', 'poyezd');
eq('cyrToLatin', 'эълон', 'e' + t + 'lon');
eq('cyrToLatin', 'маъно', 'ma' + t + 'no');
eq('cyrToLatin', 'июнь', 'iyun');
eq('cyrToLatin', 'цирк', 'tsirk');
eq('cyrToLatin', 'Я', 'Ya');
eq('cyrToLatin', 'Салом, дунё! 123 abc', 'Salom, dunyo! 123 abc');
eq('cyrToLatin', 'Ўқитувчи шоғирд ғишт', 'Öqituvçi şoğird ğişt');

// eski lotin -> yangi lotin
eq('oldLatinToNew', 'O' + o + 'zbekiston', 'Özbekiston');
eq('oldLatinToNew', "O'zbekiston, g'isht, to'g'ri", 'Özbekiston, ğişt, töğri');
eq('oldLatinToNew', 'TO‘G‘RI SHAHAR CHOY', 'TÖĞRI ŞAHAR ÇOY');
eq('oldLatinToNew', 'Shahar Chiroyli sho' + o + 'x', 'Şahar Çiroyli şöx');
eq('oldLatinToNew', "is'hoq mas'hud ma'no", "is'hoq mas'hud ma'no");
eq('oldLatinToNew', 'ng ts yoz Salom 123', 'ng ts yoz Salom 123');
eq('oldLatinToNew', "dunyo' 'tog'", "dunyo' 'toğ");

// aralash -> yangi lotin
eq('toNewLatin', "Ўзбекистон va O'zbekiston, шаҳар shahar, Özbek", 'Özbekiston va Özbekiston, şahar şahar, Özbek');
eq('toNewLatin', 'Hello 123 мир', 'Hello 123 mir');

// lotin -> kirill
eq('toCyrillic', 'Özbekiston', 'Ўзбекистон');
eq('toCyrillic', "O'zbekiston Respublikasi", 'Ўзбекистон Республикаси');
eq('toCyrillic', 'ÖZBEKISTON ŞAHAR ÇOY', 'ЎЗБЕКИСТОН ШАҲАР ЧОЙ');
eq('toCyrillic', 'Yozuvchi, yurak, yaxshi, Yevropa, poyezd', 'Ёзувчи, юрак, яхши, Европа, поезд');
eq('toCyrillic', "elchi e" + t + "lon ma'no", 'элчи эълон маъно');
eq('toCyrillic', 'Toshkent 2026-yil, ğisht, to\'g\'ri, sho' + o + 'x', 'Тошкент 2026-йил, ғишт, тўғри, шўх');
eq('toCyrillic', 'ts: Tsirk, Qo' + o + 'qon, ҳаво', 'ц: Цирк, Қўқон, ҳаво');
eq('toCyrillic', '"salom" \'dunyo\'', '"салом" \'дунё\'');
eq('toCyrillic', "tog' bog'", 'тоғ боғ');

// Word uchun ro'yxat
var ch = T.collectChanges("Shahar shahar Shahar tog' dunyo' 123 Ўзбек", 'new');
assert.deepStrictEqual(ch.map(function (x) { return x.from + '>' + x.to; }).sort(),
  ["Shahar>Şahar", "tog'>toğ", 'shahar>şahar', 'Ўзбек>Özbek'].sort());
var cy = T.collectChanges('Salom salom, w Hello', 'cyr');
assert.deepStrictEqual(cy.map(function (x) { return x.from; }).sort(), ['Hello', 'Salom', 'salom'].sort());
assert.ok(cy[0].from.length >= cy[cy.length - 1].from.length);

if (fails) { console.log(fails + ' ta xato'); process.exit(1); }
console.log('Hammasi OK');

/*
 * Kiril <-> yangi lotin (ö ğ ş ç) o'girish. C# versiyasi (src/Translit.cs) bilan bir xil qoidalar.
 * ES5 sintaksisida yozilgan (eski Word'dagi IE/EdgeHTML oynasi ham ishlashi uchun).
 * Brauzerda: window.KirilLotin ; Node'da: module.exports
 */
(function (root) {
  'use strict';

  var OKINA = 'ʻ';
  var TUTUQ = 'ʼ';
  var APOS = '\'ʻʼ‘’`´';
  var VOWELS = 'аеёиоуўэюяАЕЁИОУЎЭЮЯ';
  var ANY_LETTER = 'A-Za-zÀ-ӿ';
  var LATIN_LETTERS = 'A-Za-zÖöĞğŞşÇç';

  function isCyr(c) {
    if (!c) { return false; }
    var n = c.charCodeAt(0);
    return n >= 0x0400 && n <= 0x04FF;
  }
  function isUpper(c) { return c.toLowerCase() !== c; }
  function isApos(c) { return !!c && APOS.indexOf(c) >= 0; }

  // ---- kirill -> yangi lotin ----

  function mapCyr(c, prev) {
    switch (c) {
      case 'а': return 'a';   case 'б': return 'b';   case 'в': return 'v';   case 'г': return 'g';
      case 'д': return 'd';
      case 'е':
        if (!prev || !isCyr(prev) || VOWELS.indexOf(prev) >= 0 || prev === 'ъ' || prev === 'Ъ' || prev === 'ь' || prev === 'Ь') { return 'ye'; }
        return 'e';
      case 'ё': return 'yo';  case 'ж': return 'j';   case 'з': return 'z';   case 'и': return 'i';
      case 'й': return 'y';   case 'к': return 'k';   case 'л': return 'l';   case 'м': return 'm';
      case 'н': return 'n';   case 'о': return 'o';   case 'п': return 'p';   case 'р': return 'r';
      case 'с': return 's';   case 'т': return 't';   case 'у': return 'u';   case 'ф': return 'f';
      case 'х': return 'x';   case 'ц': return 'ts';  case 'ч': return 'ç'; case 'ш': return 'ş';
      case 'ъ': return TUTUQ; case 'ь': return '';    case 'э': return 'e';   case 'ю': return 'yu';
      case 'я': return 'ya';  case 'ў': return 'ö'; case 'қ': return 'q';  case 'ғ': return 'ğ';
      case 'ҳ': return 'h';
      default: return null;
    }
  }

  function neighbourUpper(s, i) {
    if (i + 1 < s.length && isCyr(s.charAt(i + 1)) && isUpper(s.charAt(i + 1))) { return true; }
    if (i > 0 && isCyr(s.charAt(i - 1)) && isUpper(s.charAt(i - 1))) { return true; }
    return false;
  }

  function cyrToLatin(s) {
    if (!s) { return s; }
    var out = '';
    for (var i = 0; i < s.length; i++) {
      var c = s.charAt(i);
      if (!isCyr(c)) { out += c; continue; }
      var upper = isUpper(c);
      var lat = mapCyr(c.toLowerCase(), i > 0 ? s.charAt(i - 1) : '');
      if (lat === null) { out += c; continue; }
      if (lat.length === 0) { continue; }
      if (!upper) { out += lat; }
      else if (lat.length === 1) { out += lat.toUpperCase(); }
      else if (neighbourUpper(s, i)) { out += lat.toUpperCase(); }
      else { out += lat.charAt(0).toUpperCase() + lat.substring(1); }
    }
    return out;
  }

  // ---- eski lotin -> yangi lotin ----

  // o' faqat keyingi harf bo'lsa (so'z oxiridagi ' - qo'shtirnoq); g' har doim
  var OLD_SRC = 'o[' + APOS + '](?=[' + ANY_LETTER + '])|g[' + APOS + ']|sh|ch';

  function oldToken(m) {
    var upper = isUpper(m.charAt(0));
    var lc = m.charAt(0).toLowerCase();
    var res;
    if (m.length === 2 && lc === 'o') { res = 'ö'; }
    else if (m.length === 2 && lc === 'g') { res = 'ğ'; }
    else if (lc === 's') { res = 'ş'; }
    else { res = 'ç'; }
    return upper ? res.toUpperCase() : res;
  }

  function oldLatinToNew(s) {
    if (!s) { return s; }
    return s.replace(new RegExp(OLD_SRC, 'gi'), oldToken);
  }

  // kirill ham, eski lotin ham -> yangi lotin
  function toNewLatin(s) {
    if (!s) { return s; }
    return s.replace(new RegExp('[\\u0400-\\u04FF]+|' + OLD_SRC, 'gi'), function (m) {
      return isCyr(m.charAt(0)) ? cyrToLatin(m) : oldToken(m);
    });
  }

  // ---- lotin (yangi yoki eski) -> kirill ----

  function wordToCyr(w) {
    var out = '';
    var i = 0;
    while (i < w.length) {
      var c = w.charAt(i);
      var up = isUpper(c);
      var lc = c.toLowerCase();
      var n = i + 1 < w.length ? w.charAt(i + 1).toLowerCase() : '';
      var res = null;
      var len = 1;

      if ((lc === 'o' || lc === 'g') && i + 1 < w.length && isApos(w.charAt(i + 1))) { res = lc === 'o' ? 'ў' : 'ғ'; len = 2; }
      else if (isApos(c)) { res = 'ъ'; }
      else if (lc === 's' && n === 'h') { res = 'ш'; len = 2; }
      else if (lc === 'c' && n === 'h') { res = 'ч'; len = 2; }
      else if (lc === 't' && n === 's') { res = 'ц'; len = 2; }
      else if (lc === 'y' && n === 'o') { res = 'ё'; len = 2; }
      else if (lc === 'y' && n === 'u') { res = 'ю'; len = 2; }
      else if (lc === 'y' && n === 'a') { res = 'я'; len = 2; }
      else if (lc === 'y' && n === 'e') { res = 'е'; len = 2; }
      else {
        switch (lc) {
          case 'a': res = 'а'; break;  case 'b': res = 'б'; break;  case 'd': res = 'д'; break;
          case 'e': res = i === 0 ? 'э' : 'е'; break;
          case 'f': res = 'ф'; break;  case 'g': res = 'г'; break;  case 'h': res = 'ҳ'; break;
          case 'i': res = 'и'; break;  case 'j': res = 'ж'; break;  case 'k': res = 'к'; break;
          case 'l': res = 'л'; break;  case 'm': res = 'м'; break;  case 'n': res = 'н'; break;
          case 'o': res = 'о'; break;  case 'p': res = 'п'; break;  case 'q': res = 'қ'; break;
          case 'r': res = 'р'; break;  case 's': res = 'с'; break;  case 't': res = 'т'; break;
          case 'u': res = 'у'; break;  case 'v': res = 'в'; break;  case 'x': res = 'х'; break;
          case 'y': res = 'й'; break;  case 'z': res = 'з'; break;
          case 'ö': res = 'ў'; break;
          case 'ğ': res = 'ғ'; break;
          case 'ş': res = 'ш'; break;
          case 'ç': res = 'ч'; break;
        }
      }
      if (res === null) { out += c; }
      else { out += up ? res.toUpperCase() : res; }
      i += len;
    }
    return out;
  }

  // Lotin so'zlarni topadi: harflar, harflar orasidagi apostrof va so'z oxiridagi g' (tog', bog')
  function latinWords(s, callback) {
    var re = new RegExp('[' + LATIN_LETTERS + ']+(?:[' + APOS + '][' + LATIN_LETTERS + ']+)*', 'g');
    var m;
    while ((m = re.exec(s)) !== null) {
      var word = m[0];
      var end = m.index + word.length;
      var last = word.charAt(word.length - 1);
      if ((last === 'g' || last === 'G') && end < s.length && isApos(s.charAt(end))) {
        word += s.charAt(end);
        end++;
        re.lastIndex = end;
      }
      callback(word, m.index, end);
    }
  }

  function toCyrillic(s) {
    if (!s) { return s; }
    var out = '';
    var pos = 0;
    latinWords(s, function (word, start, end) {
      out += s.substring(pos, start) + wordToCyr(word);
      pos = end;
    });
    return out + s.substring(pos);
  }

  // ---- Word uchun: o'zgaradigan so'zlar ro'yxati ----
  // mode: 'new' (yangi lotinga) yoki 'cyr' (kirillga). Qaytaradi: [{from, to}], uzunligi bo'yicha kamayish tartibida.
  function collectChanges(text, mode) {
    var seen = {};
    var list = [];
    function add(from) {
      if (seen.hasOwnProperty(from)) { return; }
      seen[from] = true;
      var to = mode === 'new' ? toNewLatin(from) : toCyrillic(from);
      if (to !== from) { list.push({ from: from, to: to }); }
    }
    if (mode === 'cyr') {
      latinWords(text || '', function (w) { add(w); });
    } else {
      var re = new RegExp('[' + ANY_LETTER + ']+(?:[' + APOS + '][' + ANY_LETTER + ']+)*', 'g');
      var s = text || '';
      var m;
      while ((m = re.exec(s)) !== null) {
        var word = m[0];
        var end = m.index + word.length;
        var last = word.charAt(word.length - 1);
        if ((last === 'g' || last === 'G') && end < s.length && isApos(s.charAt(end))) {
          word += s.charAt(end);
          re.lastIndex = end + 1;
        }
        add(word);
      }
    }
    list.sort(function (a, b) { return b.from.length - a.from.length; });
    return list;
  }

  var api = {
    cyrToLatin: cyrToLatin,
    oldLatinToNew: oldLatinToNew,
    toNewLatin: toNewLatin,
    toCyrillic: toCyrillic,
    collectChanges: collectChanges,
    OKINA: OKINA
  };

  if (typeof module !== 'undefined' && module.exports) { module.exports = api; }
  else { root.KirilLotin = api; }
})(typeof window !== 'undefined' ? window : this);

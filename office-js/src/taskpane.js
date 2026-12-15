/* Kiril ↔ Lotin: Word yon paneli. ES5 (eski Office oynalarida ham ishlashi uchun). */
(function () {
  'use strict';

  var statusEl, buttons = [];

  function setStatus(text, kind) {
    statusEl.textContent = text;
    statusEl.className = 'status' + (kind ? ' ' + kind : '');
  }

  function setBusy(busy) {
    for (var i = 0; i < buttons.length; i++) { buttons[i].disabled = busy; }
  }

  // Almashtirish bo'ladigan joylar: belgilangan matn yoki butun hujjat (asosiy matn, kolontitul, izohlar)
  function getScopes(context) {
    var sel = context.document.getSelection();
    sel.load('isEmpty');
    return context.sync().then(function () {
      if (!sel.isEmpty) { return { scopes: [sel], whole: false }; }

      var scopes = [context.document.body];
      var sections = context.document.sections;
      sections.load('items');
      return context.sync().then(function () {
        var kinds = ['Primary', 'FirstPage', 'EvenPages'];
        for (var i = 0; i < sections.items.length; i++) {
          for (var k = 0; k < kinds.length; k++) {
            try { scopes.push(sections.items[i].getHeader(kinds[k])); } catch (e) { /* API yo'q */ }
            try { scopes.push(sections.items[i].getFooter(kinds[k])); } catch (e2) { /* API yo'q */ }
          }
        }
        // Izohlar (WordApi 1.5) - bo'lmasa o'tkazib yuboramiz
        var notes = null;
        try {
          notes = context.document.body.footnotes;
          notes.load('items');
        } catch (e3) { notes = null; }
        return context.sync().then(function () {
          if (notes) {
            for (var n = 0; n < notes.items.length; n++) { scopes.push(notes.items[n].body); }
          }
          return { scopes: scopes, whole: true };
        }, function () { return { scopes: scopes, whole: true }; });
      });
    });
  }

  function loadTexts(context, scopes) {
    for (var i = 0; i < scopes.length; i++) { scopes[i].load('text'); }
    return context.sync().then(function () {
      var all = [];
      for (var j = 0; j < scopes.length; j++) { all.push(scopes[j].text || ''); }
      return all.join('\n');
    });
  }

  // Bitta so'zni barcha joylarda almashtiradi (har so'z uchun bitta sync)
  function replaceWord(context, scopes, change) {
    var results = [];
    for (var i = 0; i < scopes.length; i++) {
      var found = scopes[i].search(change.from, { matchCase: true, matchWildcards: false });
      found.load('items');
      results.push(found);
    }
    return context.sync().then(function () {
      var count = 0;
      for (var r = 0; r < results.length; r++) {
        var items = results[r].items;
        for (var k = 0; k < items.length; k++) {
          items[k].insertText(change.to, 'Replace');
          count++;
        }
      }
      return count;
    });
  }

  function convert(mode) {
    setBusy(true);
    setStatus('O\'girilmoqda…', 'busy');

    Word.run(function (context) {
      var info;
      return getScopes(context).then(function (res) {
        info = res;
        return loadTexts(context, info.scopes);
      }).then(function (text) {
        var changes = window.KirilLotin.collectChanges(text, mode);
        if (changes.length === 0) { return { words: 0, parts: 0, whole: info.whole }; }

        var parts = 0, i = 0;
        function step() {
          if (i >= changes.length) { return context.sync().then(function () { return { words: changes.length, parts: parts, whole: info.whole }; }); }
          var ch = changes[i++];
          if (i % 10 === 0) { setStatus('O\'girilmoqda… ' + i + ' / ' + changes.length, 'busy'); }
          return replaceWord(context, info.scopes, ch).then(function (c) { parts += c; return step(); });
        }
        return step();
      });
    }).then(function (res) {
      setBusy(false);
      var where = res.whole ? 'butun hujjat' : 'belgilangan matn';
      if (res.words === 0) { setStatus('O\'zgartiriladigan matn topilmadi (' + where + ').', ''); }
      else { setStatus('Tayyor (' + where + '): ' + res.words + ' xil so\'z, ' + res.parts + ' ta joy o\'zgartirildi.', 'ok'); }
    }).catch(function (err) {
      setBusy(false);
      setStatus('Xatolik: ' + (err && err.message ? err.message : err), 'err');
    });
  }

  Office.onReady(function (info) {
    statusEl = document.getElementById('status');
    var bNew = document.getElementById('btnNew');
    var bCyr = document.getElementById('btnCyr');
    buttons = [bNew, bCyr];

    if (info.host !== Office.HostType.Word) {
      setBusy(true);
      setStatus('Bu nadstroyka faqat Microsoft Word uchun.', 'err');
      return;
    }
    bNew.onclick = function () { convert('new'); };
    bCyr.onclick = function () { convert('cyr'); };
  });
})();

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace KirilLotin
{
    /// <summary>O'girish turi.</summary>
    public enum Mode
    {
        ToNewLatin = 0,   // kirill va eski lotin (oʻ gʻ sh ch) -> yangi lotin (ö ğ ş ç)
        ToCyrillic = 1    // lotin (yangi yoki eski) -> kirill
    }

    /// <summary>
    /// Word hujjatidagi matnni abzatsma-abzats topib, formatlashni saqlagan holda almashtiradi.
    /// Word obyektlari dynamic (kechiktirilgan bog'lash) orqali ishlatiladi.
    /// </summary>
    public static class WordOps
    {
        private static readonly Regex CyrWord = new Regex("[Ѐ-ӿ]+", RegexOptions.Compiled);
        private const int wdFindStop = 0;
        private const int wdReplaceAll = 2;

        private static Regex PatternFor(Mode mode)
        {
            return mode == Mode.ToNewLatin ? Translit.ToNewPattern : Translit.LatinWordPattern;
        }

        private static string Convert(Mode mode, string s)
        {
            // s - PatternFor(mode) topgan bitta bo'lak
            return mode == Mode.ToNewLatin ? Translit.ConvertToken(s) : Translit.ToCyrillic(s);
        }

        /// <summary>Belgilangan matnni o'giradi. Matn belgilanmagan bo'lsa -1 qaytaradi.</summary>
        public static int ConvertSelection(dynamic app, Mode mode)
        {
            dynamic sel = app.Selection;
            if (sel.Start == sel.End) return -1;
            Func<int> work = delegate { return ConvertRange(sel.Range, mode); };
            return WithUndo(app, UndoName(mode, false), work);
        }

        /// <summary>Butun hujjatni (asosiy matn, kolontitul, izoh, matn maydoni va h.k.) o'giradi.</summary>
        public static int ConvertDocument(dynamic app, dynamic doc, Mode mode)
        {
            Func<int> work = delegate
            {
                int total = 0;
                for (int type = 1; type <= 17; type++)
                {
                    dynamic story = null;
                    try { story = doc.StoryRanges[type]; } catch { continue; }
                    while (story != null)
                    {
                        total += (int)ConvertRange(story, mode);
                        try { story = story.NextStoryRange; } catch { story = null; }
                    }
                }
                return total;
            };
            return WithUndo(app, UndoName(mode, true), work);
        }

        private static string UndoName(Mode mode, bool whole)
        {
            string n = mode == Mode.ToNewLatin ? "Yangi lotinga" : "Kirillga";
            return whole ? n + " (butun hujjat)" : n;
        }

        private static int WithUndo(dynamic app, string name, Func<int> work)
        {
            bool undo = false;
            try { app.UndoRecord.StartCustomRecord(name); undo = true; } catch { }
            try { app.ScreenUpdating = false; } catch { }
            try
            {
                return work();
            }
            finally
            {
                try { app.ScreenUpdating = true; } catch { }
                if (undo) { try { app.UndoRecord.EndCustomRecord(); } catch { } }
            }
        }

        /// <summary>Berilgan diapazondagi mos matnlarni almashtiradi; almashtirishlar sonini qaytaradi.</summary>
        public static int ConvertRange(dynamic scope, Mode mode)
        {
            int count = 0;
            int scopeStart = scope.Start;
            int scopeEnd = scope.End;
            Regex rx = PatternFor(mode);

            dynamic para = scope.Paragraphs.First;
            int guard = 0;
            while (para != null && guard++ < 10000000)
            {
                dynamic prange = para.Range;
                int ps = prange.Start;
                int pe = prange.End;
                if (ps >= scopeEnd) break;

                int rs = Math.Max(ps, scopeStart);
                int re = Math.Min(pe, scopeEnd);
                if (re > rs)
                {
                    dynamic part = scope.Duplicate;
                    part.SetRange(rs, re);
                    string text = part.Text;
                    if (rx.IsMatch(text))
                    {
                        count += ConvertParagraph(scope, para, rs, text, mode);
                        int newEnd = para.Range.End;
                        scopeEnd += newEnd - pe;
                    }
                }
                para = para.Next();
            }
            return count;
        }

        private static int ConvertParagraph(dynamic scope, dynamic para, int rs, string text, Mode mode)
        {
            int count = 0;
            bool mismatch = false;
            MatchCollection ms = PatternFor(mode).Matches(text);

            // Oxiridan boshlab almashtiramiz: oldingi bo'laklarning o'rni o'zgarmaydi
            for (int i = ms.Count - 1; i >= 0; i--)
            {
                Match m = ms[i];
                dynamic r = scope.Duplicate;
                r.SetRange(rs + m.Index, rs + m.Index + m.Length);
                string cur = r.Text;
                if (cur != m.Value) { mismatch = true; continue; }   // maydon kodlari va h.k. o'rinni siljitgan

                string dst = Convert(mode, m.Value);
                if (dst != m.Value) { r.Text = dst; count++; }
            }

            if (mismatch) count += ReplaceByFind(para, mode);
            return count;
        }

        // Zaxira yo'li: abzatsdagi qolgan har bir mos bo'lakni Word'ning o'z "almashtirish" funksiyasi bilan almashtiradi.
        private static int ReplaceByFind(dynamic para, Mode mode)
        {
            string text = para.Range.Text;
            List<string> words = new List<string>();
            HashSet<string> seen = new HashSet<string>();
            foreach (Match m in PatternFor(mode).Matches(text))
            {
                if (seen.Add(m.Value)) words.Add(m.Value);
            }
            words.Sort(delegate (string a, string b) { return b.Length.CompareTo(a.Length); });

            int count = 0;
            foreach (string w in words)
            {
                string dst = Convert(mode, w);
                if (dst == w) continue;
                dynamic rr = para.Range;
                dynamic f = rr.Find;
                f.ClearFormatting();
                f.Replacement.ClearFormatting();
                f.Execute(FindText: w, MatchCase: true, MatchWildcards: false, Forward: true,
                          Wrap: wdFindStop, ReplaceWith: dst, Replace: wdReplaceAll);
                count++;
            }
            return count;
        }
    }
}

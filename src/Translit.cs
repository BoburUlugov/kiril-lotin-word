using System;
using System.Text;

namespace KirilLotin
{
    /// <summary>
    /// O'zbek kirill -> lotin (1995 yilgi alifbo asosida) o'girish.
    /// Faqat kirill harflari o'zgaradi, qolgan belgilar (raqam, tinish belgisi, lotin) o'z holicha qoladi.
    /// </summary>
    public static class Translit
    {
        // Rasmiy belgilar: oʻ, gʻ uchun U+02BB, tutuq belgisi uchun U+02BC.
        // Modern = true: yangi alifbo (ö ğ ş ç). false: 1995 yilgi (oʻ gʻ sh ch).
        public static bool Modern = true;

        public static char Okina = 'ʻ';
        public static char Tutuq = 'ʼ';

        private const string Vowels = "аеёиоуўэюяАЕЁИОУЎЭЮЯ";

        public static bool IsCyrillic(char c)
        {
            return c >= 'Ѐ' && c <= 'ӿ';
        }

        public static bool HasCyrillic(string s)
        {
            if (s == null) return false;
            for (int i = 0; i < s.Length; i++) if (IsCyrillic(s[i])) return true;
            return false;
        }

        // ---- Eski lotin (oʻ gʻ sh ch) -> yangi lotin (ö ğ ş ç) ----

        // o/g + har xil apostrof ko'rinishlari ( ' ʻ ʼ ‘ ’ ` ´ ), sh, ch (kichik/bosh harf farqsiz).
        // "s'h" kabi apostrof bilan ajratilgan juftliklar mos kelmaydi (is'hoq, mas'hud).
        public static readonly System.Text.RegularExpressions.Regex OldLatinPattern =
            // o' faqat keyingi harf bo'lsa (so'z oxiridagi ' - qo'shtirnoq, masalan "dunyo'"); g' har doim (tog', bog')
            new System.Text.RegularExpressions.Regex("(?i:o['ʻʼ‘’`´](?=[A-Za-zÀ-ӿ])|g['ʻʼ‘’`´]|sh|ch)",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        public static string OldLatinToNew(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return OldLatinPattern.Replace(s, delegate (System.Text.RegularExpressions.Match m)
            {
                return MapOldToken(m.Value);
            });
        }

        // Eski lotin bo'lagi (o', g', sh, ch) -> yangi harf
        private static string MapOldToken(string v)
        {
            bool upper = char.IsUpper(v[0]);
            char lc = char.ToLowerInvariant(v[0]);
            char res;
            if (v.Length == 2 && lc == 'o') res = 'ö';
            else if (v.Length == 2 && lc == 'g') res = 'ğ';
            else if (lc == 's') res = 'ş';
            else res = 'ç';
            return (upper ? char.ToUpperInvariant(res) : res).ToString();
        }

        // ---- Hammasini yangi lotinga: kirill ham, eski lotin ham ----

        public static readonly System.Text.RegularExpressions.Regex ToNewPattern =
            new System.Text.RegularExpressions.Regex("[Ѐ-ӿ]+|" + OldLatinPattern.ToString(),
                System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>ToNewPattern topgan BITTA bo'lakni (kirill so'z yoki o', g', sh, ch) o'giradi.</summary>
        public static string ConvertToken(string token)
        {
            return IsCyrillic(token[0]) ? Convert(token) : MapOldToken(token);
        }

        /// <summary>Kirill va eski lotin bo'laklarini yangi lotinga o'giradi, yangi lotin va boshqa belgilar o'zgarmaydi.</summary>
        public static string ToNewLatin(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return ToNewPattern.Replace(s, delegate (System.Text.RegularExpressions.Match m)
            {
                return IsCyrillic(m.Value[0]) ? Convert(m.Value) : MapOldToken(m.Value);
            });
        }

        // ---- Lotin (eski yoki yangi) -> kirill ----

        private const string LatinLetters = "A-Za-zÖöĞğŞşÇç";
        private const string Apos = "'ʻʼ‘’`´";

        // So'z: lotin harflari; oʻ/gʻ dagi apostrof va harflar orasidagi tutuq belgisi ham so'z ichida.
        public static readonly System.Text.RegularExpressions.Regex LatinWordPattern =
            new System.Text.RegularExpressions.Regex(
                // g' so'z oxirida ham harf (tog', bog'); o' faqat keyingi harf bo'lsa (so'z oxiridagi ' - qo'shtirnoq deb olinadi)
                "(?:[" + LatinLetters + "]|(?<=[Gg])[" + Apos + "]|(?<=[" + LatinLetters + "])[" + Apos + "](?=[" + LatinLetters + "]))+",
                System.Text.RegularExpressions.RegexOptions.Compiled);

        public static bool IsApos(char c)
        {
            return Apos.IndexOf(c) >= 0;
        }

        /// <summary>Lotin so'zlarni (yangi yoki eski alifbo) kirillga o'giradi. Kirill va boshqa belgilar o'zgarmaydi.</summary>
        public static string ToCyrillic(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return LatinWordPattern.Replace(s, delegate (System.Text.RegularExpressions.Match m)
            {
                return WordToCyrillic(m.Value);
            });
        }

        private static string WordToCyrillic(string w)
        {
            StringBuilder sb = new StringBuilder(w.Length);
            int i = 0;
            while (i < w.Length)
            {
                char c = w[i];
                bool up = char.IsUpper(c);
                char lc = char.ToLowerInvariant(c);
                char n = i + 1 < w.Length ? char.ToLowerInvariant(w[i + 1]) : '\0';
                string res = null;
                int len = 1;

                if ((lc == 'o' || lc == 'g') && i + 1 < w.Length && IsApos(w[i + 1])) { res = lc == 'o' ? "ў" : "ғ"; len = 2; }
                else if (IsApos(c)) { res = "ъ"; }
                else if (lc == 's' && n == 'h') { res = "ш"; len = 2; }
                else if (lc == 'c' && n == 'h') { res = "ч"; len = 2; }
                else if (lc == 't' && n == 's') { res = "ц"; len = 2; }
                else if (lc == 'y' && n == 'o') { res = "ё"; len = 2; }
                else if (lc == 'y' && n == 'u') { res = "ю"; len = 2; }
                else if (lc == 'y' && n == 'a') { res = "я"; len = 2; }
                else if (lc == 'y' && n == 'e') { res = "е"; len = 2; }
                else
                {
                    switch (lc)
                    {
                        case 'a': res = "а"; break;
                        case 'b': res = "б"; break;
                        case 'd': res = "д"; break;
                        case 'e': res = i == 0 ? "э" : "е"; break;
                        case 'f': res = "ф"; break;
                        case 'g': res = "г"; break;
                        case 'h': res = "ҳ"; break;
                        case 'i': res = "и"; break;
                        case 'j': res = "ж"; break;
                        case 'k': res = "к"; break;
                        case 'l': res = "л"; break;
                        case 'm': res = "м"; break;
                        case 'n': res = "н"; break;
                        case 'o': res = "о"; break;
                        case 'p': res = "п"; break;
                        case 'q': res = "қ"; break;
                        case 'r': res = "р"; break;
                        case 's': res = "с"; break;
                        case 't': res = "т"; break;
                        case 'u': res = "у"; break;
                        case 'v': res = "в"; break;
                        case 'x': res = "х"; break;
                        case 'y': res = "й"; break;
                        case 'z': res = "з"; break;
                        case 'ö': res = "ў"; break;   // ö
                        case 'ğ': res = "ғ"; break;   // ğ
                        case 'ş': res = "ш"; break;   // ş
                        case 'ç': res = "ч"; break;   // ç
                    }
                }

                if (res == null) { sb.Append(c); }   // c, w va boshqalar - o'zgarishsiz
                else sb.Append(up ? res.ToUpperInvariant() : res);
                i += len;
            }
            return sb.ToString();
        }

        public static string Convert(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            StringBuilder sb = new StringBuilder(s.Length + 8);
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (!IsCyrillic(c)) { sb.Append(c); continue; }

                bool upper = char.IsUpper(c);
                char lc = char.ToLowerInvariant(c);
                string lat = Map(lc, PrevChar(s, i));
                if (lat == null) { sb.Append(c); continue; } // noma'lum kirill harfi - tegmaymiz
                if (lat.Length == 0) continue;               // masalan, ь

                if (!upper) { sb.Append(lat); continue; }

                if (lat.Length == 1)
                {
                    sb.Append(char.ToUpperInvariant(lat[0]));
                }
                else if (NeighbourIsUpper(s, i))
                {
                    sb.Append(lat.ToUpperInvariant());       // SH, CH, YA ...
                }
                else
                {
                    sb.Append(char.ToUpperInvariant(lat[0])).Append(lat.Substring(1)); // Sh, Ch, Ya ...
                }
            }
            return sb.ToString();
        }

        private static char PrevChar(string s, int i)
        {
            return i > 0 ? s[i - 1] : '\0';
        }

        private static bool NeighbourIsUpper(string s, int i)
        {
            if (i + 1 < s.Length && IsCyrillic(s[i + 1]) && char.IsUpper(s[i + 1])) return true;
            if (i > 0 && IsCyrillic(s[i - 1]) && char.IsUpper(s[i - 1])) return true;
            return false;
        }

        // Kichik harf uchun lotin ekvivalenti. null = noma'lum, "" = tushirib qoldiriladi.
        private static string Map(char c, char prev)
        {
            switch (c)
            {
                case 'а': return "a";
                case 'б': return "b";
                case 'в': return "v";
                case 'г': return "g";
                case 'д': return "d";
                case 'е':
                    // so'z boshida, unlidan va ъ/ь dan keyin "ye", boshqa joyda "e"
                    if (prev == '\0' || !IsCyrillic(prev) || Vowels.IndexOf(prev) >= 0 || prev == 'ъ' || prev == 'Ъ' || prev == 'ь' || prev == 'Ь')
                        return "ye";
                    return "e";
                case 'ё': return "yo";
                case 'ж': return "j";
                case 'з': return "z";
                case 'и': return "i";
                case 'й': return "y";
                case 'к': return "k";
                case 'л': return "l";
                case 'м': return "m";
                case 'н': return "n";
                case 'о': return "o";
                case 'п': return "p";
                case 'р': return "r";
                case 'с': return "s";
                case 'т': return "t";
                case 'у': return "u";
                case 'ф': return "f";
                case 'х': return "x";
                case 'ц': return "ts";
                case 'ч': return Modern ? "ç" : "ch";
                case 'ш': return Modern ? "ş" : "sh";
                case 'ъ': return Tutuq.ToString();
                case 'ь': return "";
                case 'э': return "e";
                case 'ю': return "yu";
                case 'я': return "ya";
                case 'ў': return Modern ? "ö" : "o" + Okina;
                case 'қ': return "q";
                case 'ғ': return Modern ? "ğ" : "g" + Okina;
                case 'ҳ': return "h";
                default: return null;
            }
        }
    }
}

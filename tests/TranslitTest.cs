using System;
using KirilLotin;

class TranslitTest
{
    static int fails = 0;

    static void Eq(string src, string expected)
    {
        string got = Translit.Convert(src);
        if (got != expected)
        {
            fails++;
            Console.WriteLine("XATO: " + src + " -> " + got + "  (kutilgan: " + expected + ")");
        }
    }

    static void EqOld(string src, string expected)
    {
        string got = Translit.OldLatinToNew(src);
        if (got != expected)
        {
            fails++;
            Console.WriteLine("XATO(eski): " + src + " -> " + got + "  (kutilgan: " + expected + ")");
        }
    }

    static void EqNew(string src, string expected)
    {
        string got = Translit.ToNewLatin(src);
        if (got != expected) { fails++; Console.WriteLine("XATO(yangi): " + src + " -> " + got + "  (kutilgan: " + expected + ")"); }
    }

    static void EqCy(string src, string expected)
    {
        string got = Translit.ToCyrillic(src);
        if (got != expected) { fails++; Console.WriteLine("XATO(kirill): " + src + " -> " + got + "  (kutilgan: " + expected + ")"); }
    }

    static void Main()
    {
        string o = "ʻ"; // ʻ
        string t = "ʼ"; // ʼ

        // --- yangi alifbo (ö ğ ş ç) ---
        Translit.Modern = true;
        Eq("Ўзбекистон", "Özbekiston");
        Eq("ЎЗБЕК", "ÖZBEK");
        Eq("Қўқон", "Qöqon");
        Eq("тоғ", "toğ");
        Eq("Ғиждувон", "Ğijduvon");
        Eq("Шаҳар", "Şahar");
        Eq("ШАҲАР", "ŞAHAR");
        Eq("чой", "çoy");
        Eq("Чой", "Çoy");
        Eq("ЧОЙ", "ÇOY");
        Eq("Ёзув", "Yozuv");
        Eq("Европа", "Yevropa");
        Eq("маъно", "ma" + t + "no");
        Eq("Ўқитувчи шоғирд ғишт", "Öqituvçi şoğird ğişt");

        // --- 1995 yilgi alifbo ---
        Translit.Modern = false;

        Eq("Ўзбекистон", "O" + o + "zbekiston");
        Eq("ЎЗБЕК", "O" + o + "ZBEK");
        Eq("Қўқон", "Qo" + o + "qon");
        Eq("тоғ", "to" + "g" + o);
        Eq("ҳаво", "havo");
        Eq("Шаҳар", "Shahar");
        Eq("ШАҲАР", "SHAHAR");
        Eq("чой", "choy");
        Eq("Чой", "Choy");
        Eq("ЧОЙ", "CHOY");
        Eq("Ёзув", "Yozuv");
        Eq("юрак", "yurak");
        Eq("Яхши", "Yaxshi");
        Eq("Я", "Ya");
        Eq("Европа", "Yevropa");
        Eq("мева", "meva");
        Eq("давлат", "davlat");
        Eq("поезд", "poyezd");
        Eq("эълон", "e" + t + "lon");
        Eq("маъно", "ma" + t + "no");
        Eq("июнь", "iyun");
        Eq("цирк", "tsirk");
        Eq("Салом, дунё! 123 abc", "Salom, dunyo! 123 abc");
        Eq("Бугун ҳаво жуда яхши. Узум-узум.", "Bugun havo juda yaxshi. Uzum-uzum.");
        Eq("", "");

        // --- eski lotin -> yangi lotin ---
        EqOld("O" + o + "zbekiston", "Özbekiston");
        EqOld("O'zbekiston, g'isht, to'g'ri", "Özbekiston, ğişt, töğri");
        EqOld("TO‘G‘RI SHAHAR CHOY", "TÖĞRI ŞAHAR ÇOY");
        EqOld("Shahar Chiroyli sho" + o + "x", "Şahar Çiroyli şöx");
        EqOld("is'hoq mas'hud ma'no", "is'hoq mas'hud ma'no");
        EqOld("ng ts yoz Salom 123", "ng ts yoz Salom 123");
        EqOld("g’oya oʼtmoq", "ğoya ötmoq");

        EqOld("dunyo' 'tog'", "dunyo' 'toğ");

        // --- aralash -> yangi lotin ---
        Translit.Modern = true;
        EqNew("Ўзбекистон va O'zbekiston, шаҳар shahar, Özbek", "Özbekiston va Özbekiston, şahar şahar, Özbek");
        EqNew("Hello 123 мир", "Hello 123 mir");

        // --- lotin -> kirill ---
        EqCy("Özbekiston", "Ўзбекистон");
        EqCy("O'zbekiston Respublikasi", "Ўзбекистон Республикаси");
        EqCy("ÖZBEKISTON ŞAHAR ÇOY", "ЎЗБЕКИСТОН ШАҲАР ЧОЙ");
        EqCy("Yozuvchi, yurak, yaxshi, Yevropa, poyezd", "Ёзувчи, юрак, яхши, Европа, поезд");
        EqCy("elchi eʼlon ma'no", "элчи эълон маъно");
        EqCy("Toshkent 2026-yil, ğisht, to'g'ri, sho" + o + "x", "Тошкент 2026-йил, ғишт, тўғри, шўх");
        EqCy("ts: Tsirk, Qo" + o + "qon, ҳаво", "ц: Цирк, Қўқон, ҳаво");
        EqCy("\"salom\" 'dunyo'", "\"салом\" 'дунё'");

        if (fails == 0) Console.WriteLine("Hammasi OK");
        Environment.Exit(fails == 0 ? 0 : 1);
    }
}

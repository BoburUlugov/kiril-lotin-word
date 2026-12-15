# Kiril ↔ Lotin — Microsoft Word uchun nadstroyka

Word lentasida **"Kiril → Lotin"** yorlig'i paydo bo'ladi. Ikki tugma, bir bosishda ishlaydi:

| Tugma | Nima qiladi |
|---|---|
| **Yangi lotinga** | Kirill **va** eski lotin (`oʻ gʻ sh ch`) matnni yangi o'zbek lotin alifbosiga (`ö ğ ş ç`) o'giradi |
| **Kirillga** | Lotin matnni (yangi yoki eski alifbo) kirillga o'giradi |

Matn **belgilangan** bo'lsa — faqat belgilangan joy, **belgilanmagan** bo'lsa — butun hujjat o'giriladi (kolontitul, izoh va jadvallar bilan).

## Imkoniyatlari
- Formatlash saqlanadi: qalin, kursiv, rang, shrift, jadval, maydonlar (sahifa raqami va h.k.)
- Bir marta **Ctrl+Z** butun o'girishni qaytaradi
- Internet kerak emas, matn hech qayerga yuborilmaydi — hammasi kompyuteringizda ishlaydi
- Bosh harflar to'g'ri: `ШАҲАР` → `ŞAHAR`, `Шаҳар` → `Şahar`

## O'rnatish
1. [**Releases**](../../releases/latest) sahifasidan `KirilLotin-Setup.exe` ni yuklab oling
2. Word'ni yoping, o'rnatuvchini ishga tushiring (administrator ruxsatini so'raydi)
3. Word'ni oching → **Kiril → Lotin** yorlig'i

O'chirish: Windows sozlamalari → Ilovalar → *Kiril → Lotin (Word nadstroyka)*.
Dialogsiz o'rnatish: `KirilLotin-Setup.exe /silent`, o'chirish: `KirilLotin-Setup.exe /uninstall`.

> ⚠️ O'rnatuvchi raqamli imzolanmagan, shuning uchun Windows SmartScreen "noma'lum nashriyotchi" deb ogohlantirishi mumkin: **Qo'shimcha ma'lumot → Baribir ishga tushirish**.

## Talablar
- Windows 10 / 11
- Microsoft Word 2010 va yangisi (Microsoft 365 ham), 32 yoki 64 bit
- Mac va Word Online uchun bu versiya ishlamaydi (alohida versiya ustida ish ketmoqda)

Sinalgan: Word 16 (Microsoft 365), 64-bit.

## Harf o'girish qoidalari
| Kirill | Yangi lotin | | Kirill | Yangi lotin |
|---|---|---|---|---|
| ў | ö | | қ | q |
| ғ | ğ | | ҳ | h |
| ш | ş | | х | x |
| ч | ç | | й | y |
| ё, ю, я | yo, yu, ya | | ц | ts |
| е (so'z boshida/unlidan keyin) | ye | | ъ | ʼ |
| е (boshqa joyda), э | e | | ь | — |

Eski lotindan: `oʻ`→`ö`, `gʻ`→`ğ`, `sh`→`ş`, `ch`→`ç`. `s'h` kabi apostrof bilan ajratilgan juftlik (`is'hoq`) o'zgarmaydi.

## Cheklovlar
- "Kirillga" ingliz so'zlarini ham kirillga o'giradi (`Hello` → `Ҳелло`) — kerak bo'lsa matnni belgilab ishlating
- `ts` har doim `ц` bo'ladi (`otsiz` → `оциз`), shuning uchun kirill ↔ lotin aylanma o'girishda ba'zi so'zlar farq qilishi mumkin
- Rasm ichidagi yozuvlar (surat sifatida qo'yilgan matn) o'girilmaydi

Xato topsangiz, **Issues** bo'limida noto'g'ri o'girilgan so'zni yozing.

## Manba kodi va litsenziya
Loyiha ochiq, **MIT** litsenziyasi ostida ([LICENSE](LICENSE)): erkin ishlatish, o'zgartirish va tarqatish mumkin.

| Papka | Nima |
|---|---|
| `src/` | Word COM nadstroykasi (C#, .NET Framework 4.8): `Translit.cs` (harf o'girish), `WordOps.cs` (hujjat bilan ishlash), `Connect.cs`, `Ribbon.xml` |
| `installer/` | `.exe` o'rnatuvchi (WinForms) |
| `tests/` | harf o'girish testlari va Word avtomat testlari |
| `office-js/` | Office.js versiyasi (Mac, Word Online va AppSource uchun) — ishlab chiqilmoqda |

Yig'ish: `.\build.ps1` (Visual Studio kerak emas, Windows'dagi `csc.exe` ishlatiladi) → `dist\KirilLotin-Setup.exe`.
Harf o'girish testi: `.\bin\TranslitTest.exe`.

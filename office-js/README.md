# Kiril ↔ Lotin — Office.js versiyasi (Mac, Windows, Word Online, AppSource)

Word yon paneli: **Yangi lotinga** (kirill + eski lotin → ö ğ ş ç) va **Kirillga** (lotin → кирилл).
Matn belgilangan bo'lsa faqat shu joy, aks holda butun hujjat (asosiy matn, kolontitul, izohlar).
Server kerak emas — faqat statik fayllar (HTML/JS/PNG) turadigan hosting.

## Holati
- `src/translit.js` — o'girish qoidalari (C# versiyasi bilan bir xil). Node testi: `node tests/translit.test.js` ✔
- `src/taskpane.*` — yon panel. **Haqiqiy Word'da hali sinalmagan** (sideload uchun HTTPS sertifikat kerak).
- Matn maydonlari (text box) hozircha o'girilmaydi.

## Sinash (Windows)
1. Bir marta: `npx office-addin-dev-certs install` (localhost sertifikatini ishonchli qiladi).
2. `node scripts/serve.js` — `https://localhost:3000` da ishga tushadi.
3. Word → Insert → Add-ins → My Add-ins → Upload My Add-in → `manifest.xml`.
   (Yoki umumiy papka katalogi orqali: Fayl → Options → Trust Center → Trusted Add-in Catalogs.)
4. Bosh sahifa (Home) → **Kiril ↔ Lotin**.

## Mac
Manifestni `~/Library/Containers/com.microsoft.Word/Data/Documents/wef/` papkasiga nusxalang, Word'ni qayta oching:
Insert → Add-ins → My Add-ins → Developer Add-ins. (Sertifikat: `npx office-addin-dev-certs install` Mac'da ham ishlaydi.)

## Haqiqiy hosting
`assets/`, `src/`, `taskpane.html`, `privacy.html`, `support.html` ni istalgan HTTPS statik hostingga (GitHub Pages, Netlify...) joylang, so'ng:

    node scripts/set-host.js https://sizning-host/yo'l

Bu `manifest.xml` ichidagi manzillarni almashtiradi.

## Microsoft AppSource'ga topshirish (siz bajarasiz)
1. Partner Center'da dasturchi akkaunt (Microsoft 365 and Copilot dasturi).
2. Hostingni tayyorlang, `privacy.html` va `support.html` ochiladigan bo'lsin (support sahifasiga aloqa manzilini qo'shing).
3. Ekran suratlari (1366×768) va tavsifni tayyorlang.
4. `manifest.xml` ni yuklang; Microsoft tekshiruvi Windows, Mac va Word Online'da sinaydi.

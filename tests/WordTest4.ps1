# Ikki tugma: "Yangi lotinga" va "Kirillga" (belgilangan bo'lsa shu joy, aks holda butun hujjat).
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
if (Get-Process WINWORD -ErrorAction SilentlyContinue) { throw "Word ochiq - avval yoping." }
$word = $null
for ($i=0; $i -lt 6 -and -not $word; $i++) { try { $word = New-Object -ComObject Word.Application } catch { Start-Sleep 4 } }
$word.Visible = $false; $word.DisplayAlerts = 0
$fail = 0
function Check($name, $got, $exp) { if ($got -ceq $exp) { "OK   $name" } else { $script:fail++; "XATO $name`n     got: $got`n     exp: $exp" } }
try {
    $addin = $word.COMAddIns | Where-Object { $_.ProgId -eq 'KirilLotin.Connect' }
    if (-not $addin.Connect) { throw "Nadstroyka yuklanmadi" }
    $o = [string][char]0x02BB

    # 1) Aralash matn (kirill + eski lotin + yangi lotin) -> yangi lotin, butun hujjat
    $doc = $word.Documents.Add()
    $doc.Content.Text = "Ўзбекистон va O${o}zbekiston, шаҳар shahar, Özbek.`rChoy ичамиз, to'g'ri."
    $n = $addin.Object.ToNewLatin()
    Check "aralash 1" $doc.Paragraphs[1].Range.Text.TrimEnd("`r") "Özbekiston va Özbekiston, şahar şahar, Özbek."
    Check "aralash 2" $doc.Paragraphs[2].Range.Text.TrimEnd("`r") "Çoy içamiz, töğri."

    # 2) Kirillga: butun hujjat (belgilanmagan)
    $doc.Range(0,0).Select()
    $n = $addin.Object.ToCyrillic()
    Check "kirillga 1" $doc.Paragraphs[1].Range.Text.TrimEnd("`r") "Ўзбекистон ва Ўзбекистон, шаҳар шаҳар, Ўзбек."
    Check "kirillga 2" $doc.Paragraphs[2].Range.Text.TrimEnd("`r") "Чой ичамиз, тўғри."
    $doc.Close([ref]0)

    # 3) Faqat belgilangan joy
    $doc = $word.Documents.Add()
    $doc.Content.Text = "Salom dunyo. Salom dunyo. Салом дунё."
    $doc.Range(0, 11).Select()
    $null = $addin.Object.ToCyrillic()
    Check "kirillga tanlov" $doc.Content.Text.TrimEnd("`r") "Салом дунё. Salom dunyo. Салом дунё."
    $doc.Range(0, $doc.Content.End).Select()
    $null = $addin.Object.ToNewLatin()
    Check "yangi lotinga tanlov (hammasi)" $doc.Content.Text.TrimEnd("`r") "Salom dunyo. Salom dunyo. Salom dunyo."
    $doc.Close([ref]0)

    # 4) Formatlash, jadval, kolontitul, Undo
    $doc = $word.Documents.Add()
    $doc.Content.Text = "Shahar Chiroyli to'g'ri`rJadval:"
    $b = $doc.Range(7, 15); $b.Font.Bold = 1
    $end = $doc.Content; $end.Collapse(0)
    $tbl = $doc.Tables.Add($end, 1, 2)
    $tbl.Cell(1,1).Range.Text = "Toshkent"; $tbl.Cell(1,2).Range.Text = "Qo${o}qon"
    $doc.Sections[1].Headers[1].Range.Text = "Choyxona"
    $doc.Range(0,0).Select()
    $null = $addin.Object.ToCyrillic()
    Check "jadval 1" ($tbl.Cell(1,1).Range.Text -replace "[\r\a]","") "Тошкент"
    Check "jadval 2" ($tbl.Cell(1,2).Range.Text -replace "[\r\a]","") "Қўқон"
    Check "kolontitul" ($doc.Sections[1].Headers[1].Range.Text.TrimEnd("`r")) "Чойхона"
    "qalin saqlandimi: $($doc.Range(8, 9).Font.Bold) (kutilgan -1)"
    $null = $doc.Undo([ref]1)
    Check "undo" $doc.Paragraphs[1].Range.Text.TrimEnd("`r") "Shahar Chiroyli to'g'ri"
    $doc.Close([ref]0)
    "NATIJA: $fail ta xato"
}
finally { $word.Quit([ref]0) }

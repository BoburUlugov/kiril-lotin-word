# Word'da real sinov: nadstroyka yuklanadimi va hujjatni to'g'ri o'giradimi (formatlash saqlanadimi).
# Faqat o'zi ochgan Word nusxasini yopadi.
$ErrorActionPreference = 'Stop'
if (Get-Process WINWORD -ErrorAction SilentlyContinue) { throw "Word ochiq - sinov uchun uni yoping." }

$word = New-Object -ComObject Word.Application
$word.Visible = $false
$word.DisplayAlerts = 0
try {
    $addin = $null
    foreach ($a in $word.COMAddIns) { if ($a.ProgId -eq 'KirilLotin.Connect') { $addin = $a } }
    if (-not $addin) { throw "Nadstroyka ro'yxatda yo'q" }
    "Yuklangan (Connect): $($addin.Connect)"
    if (-not $addin.Connect) { throw "Nadstroyka yuklanmadi" }

    $doc = $word.Documents.Add()
    $doc.Content.Text = "Ўзбекистон — гўзал ўлка. Шаҳар ва қишлоқ. ЧОЙ ичамиз.`rИккинчи абзац: Hello 123 Европа."
    # 'Ўзбекистон' ni qalin qilamiz, 'гўзал' ni qizil
    $p = $doc.Paragraphs[1].Range
    $r1 = $doc.Range($p.Start, $p.Start + 10); $r1.Font.Bold = 1
    $r2 = $doc.Range($p.Start + 13, $p.Start + 18); $r2.Font.Color = 255
    # Kolontitul
    $doc.Sections[1].Headers[1].Range.Text = "Ҳисобот"

    $n = $addin.Object.ToNewLatin()
    "O'girilgan so'zlar: $n"

    $text = $doc.Content.Text
    "Matn: $text"
    "Kolontitul: $($doc.Sections[1].Headers[1].Range.Text)"
    $first = $doc.Range($doc.Paragraphs[1].Range.Start, $doc.Paragraphs[1].Range.Start + 11)
    "Birinchi so'z qalinmi (kutilgan -1/1): $($first.Font.Bold)"
    $qizil = $doc.Range($doc.Paragraphs[1].Range.Start + 14, $doc.Paragraphs[1].Range.Start + 19)
    "Rang (kutilgan 255): $($qizil.Font.Color)"

    # Undo bir yo'la qaytaradimi
    $null = $doc.Undo([ref]1)
    "Undo'dan keyin: $($doc.Paragraphs[1].Range.Text.Substring(0,20))"

    # Faqat tanlangan matn
    $doc.Content.Text = "Салом дунё. Салом дунё."
    $doc.Range(0, 5).Select()
    $m = $addin.Object.ToNewLatin()
    "Tanlov: $m ta so'z -> $($doc.Content.Text)"
    $doc.Close([ref]0)
}
finally {
    $word.Quit([ref]0)
}

# Kengaytirilgan sinov: jadval, izoh, maydon (field), gipperssilka, aralash shrift, katta matn tezligi.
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

    # 1) Turli matnlar
    $doc = $word.Documents.Add()
    $tk = [string][char]0x02BC
    $cases = @(
      @("Ўзбекистон Республикаси", "Özbekiston Respublikasi"),
      @("Бугун ҳаво жуда яхши, қуёш чарақлаб турибди.", "Bugun havo juda yaxşi, quyoş çaraqlab turibdi."),
      @("ЎЗБЕКИСТОН ШАҲАР ЧОРРАҲА", "ÖZBEKISTON ŞAHAR ÇORRAHA"),
      @("Ёзувчи, юрак, яхши, ёмон, Европа, поезд, эълон, маъно", "Yozuvçi, yurak, yaxşi, yomon, Yevropa, poyezd, e$($tk)lon, ma$($tk)no"),
      @("Тошкент 2026-йил 14-декабр, соат 12:30; нарх 1 500 000 сўм.", "Toşkent 2026-yil 14-dekabr, soat 12:30; narx 1 500 000 söm."),
      @("«Салом», – деди у. (Ҳа!) [қайд] {ғоя} №5 100%", "«Salom», – dedi u. (Ha!) [qayd] {ğoya} №5 100%"),
      @("Mixed: Hello Дунё world, Привет мир 2026 ёки ё", "Mixed: Hello Dunyo world, Privet mir 2026 yoki yo"),
      @("Ғ ғ Ҳ ҳ Қ қ Ў ў Ш ш Ч ч Ц ц Ъ ъ Ь ь", "Ğ ğ H h Q q Ö ö Ş ş Ç ç Ts ts $($tk) $($tk)  ")
    )
    $text = ($cases | ForEach-Object { $_[0] }) -join "`r"
    $doc.Content.Text = $text
    $n = $addin.Object.ToNewLatin()
    "O'girilgan so'zlar: $n"
    for ($i=0; $i -lt $cases.Count; $i++) {
        $got = $doc.Paragraphs[$i+1].Range.Text.TrimEnd("`r")
        Check "matn #$($i+1)" $got $cases[$i][1]
    }
    $doc.Close([ref]0)

    # 2) Jadval + izoh + shrift aralashmasi + matn maydoni + maydon
    $doc = $word.Documents.Add()
    $doc.Content.Text = "Мундарижа`rИккинчи абзац қалин ва курсив аралаш"
    $r = $doc.Paragraphs[2].Range; $r.Collapse(0); $r.MoveEnd(1,-1) | Out-Null
    $b = $doc.Range($doc.Paragraphs[2].Range.Start + 8, $doc.Paragraphs[2].Range.Start + 13); $b.Font.Bold = 1
    $it = $doc.Range($doc.Paragraphs[2].Range.Start + 20, $doc.Paragraphs[2].Range.Start + 25); $it.Font.Italic = 1
    $end = $doc.Content; $end.Collapse(0)
    $tbl = $doc.Tables.Add($end, 2, 2)
    $tbl.Cell(1,1).Range.Text = "Исм"; $tbl.Cell(1,2).Range.Text = "Шаҳар"
    $tbl.Cell(2,1).Range.Text = "Қодир"; $tbl.Cell(2,2).Range.Text = "Қўқон"
    $fr1 = $doc.Paragraphs[1].Range; $fr1.MoveEnd(1,-1) | Out-Null; $fr1.Collapse(0); $doc.Footnotes.Add($fr1, [Type]::Missing, "Изоҳ: ўзбек тили") | Out-Null
    $tb = $doc.Shapes.AddTextbox(1, 100, 100, 200, 50); $tb.TextFrame.TextRange.Text = "Матн майдони: ғишт"
    $doc.Content.InsertAfter("`rСаҳифа: ") | Out-Null
    $fr = $doc.Content; $fr.Collapse(0); $doc.Fields.Add($fr, 33) | Out-Null   # PAGE maydoni
    $doc.Content.InsertAfter(" та") | Out-Null
    $doc.Sections[1].Footers[1].Range.Text = "Қуйи колонтитул"

    $n = $addin.Object.ToNewLatin()
    "2-hujjat: $n so'z"
    Check "sarlavha" ($doc.Paragraphs[1].Range.Text -replace "[\r\x02]","") "Mundarija"
    Check "abzats" $doc.Paragraphs[2].Range.Text.TrimEnd("`r") "Ikkinçi abzats qalin va kursiv aralaş"
    Check "jadval 1,1" ($tbl.Cell(1,1).Range.Text -replace "[\r\a]","") "Ism"
    Check "jadval 1,2" ($tbl.Cell(1,2).Range.Text -replace "[\r\a]","") "Şahar"
    Check "jadval 2,1" ($tbl.Cell(2,1).Range.Text -replace "[\r\a]","") "Qodir"
    Check "jadval 2,2" ($tbl.Cell(2,2).Range.Text -replace "[\r\a]","") "Qöqon"
    Check "izoh" ($doc.Footnotes[1].Range.Text) "Izoh: özbek tili"
    Check "matn maydoni" ($doc.Shapes[1].TextFrame.TextRange.Text) "Matn maydoni: ğişt"
    Check "kolontitul" ($doc.Sections[1].Footers[1].Range.Text.TrimEnd("`r")) "Quyi kolontitul"
    $last = $doc.Paragraphs[$doc.Paragraphs.Count].Range.Text
    "oxirgi abzats (maydon bilan): $last"
    Check "maydon abzatsi" ($last -replace "[\r\x13\x14\x15]","" -replace "\s+"," ") "Sahifa: 1 ta"
    # qalin/kursiv saqlanishi
    $p2 = $doc.Paragraphs[2].Range.Text
    $pos = $p2.IndexOf("abzats"); $bold = $doc.Range($doc.Paragraphs[2].Range.Start + $pos, $doc.Paragraphs[2].Range.Start + $pos + 1).Font.Bold
    "abzats birinchi harfi Bold=$bold (kutilgan -1)"
    $doc.Close([ref]0)

    # 3) Tezlik: ~3000 so'z
    $doc = $word.Documents.Add()
    $para = "Ўзбекистон Республикаси ҳудудида яшовчи ҳар бир фуқаро қонун олдида тенгдир. "
    $doc.Content.Text = (1..250 | ForEach-Object { ($para * 3) }) -join "`r"
    $sw = [Diagnostics.Stopwatch]::StartNew()
    $n = $addin.Object.ToNewLatin()
    $sw.Stop()
    "3-hujjat: $n so'z, $([int]$sw.Elapsed.TotalSeconds) soniya"
    $doc.Close([ref]0)
    "NATIJA: $fail ta xato"
}
finally { $word.Quit([ref]0) }

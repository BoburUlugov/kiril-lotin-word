# Eski lotin -> yangi lotin rejimi sinovi (+ avvalgi rejim buzilmaganini tekshirish).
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

    $doc = $word.Documents.Add()
    $doc.Content.Text = "O${o}zbekiston Respublikasi, g'isht, to‘g‘ri.`rSHAHAR Chiroyli sho${o}x choy. Is'hoq, ma'no, ng, ts.`rJadval:"
    # qalin: 'Chiroyli'
    $p2 = $doc.Paragraphs[2].Range
    $b = $doc.Range($p2.Start + 7, $p2.Start + 15); $b.Font.Bold = 1
    $end = $doc.Content; $end.Collapse(0)
    $tbl = $doc.Tables.Add($end, 1, 2)
    $tbl.Cell(1,1).Range.Text = "Toshkent shahri"; $tbl.Cell(1,2).Range.Text = "G'ijduvon"
    $doc.Sections[1].Headers[1].Range.Text = "Choyxona"

    $n = $addin.Object.ToNewLatin()
    "O'zgartirishlar: $n"
    Check "abzats 1" $doc.Paragraphs[1].Range.Text.TrimEnd("`r") "Özbekiston Respublikasi, ğişt, töğri."
    Check "abzats 2" $doc.Paragraphs[2].Range.Text.TrimEnd("`r") "ŞAHAR Çiroyli şöx çoy. Is'hoq, ma'no, ng, ts."
    Check "jadval 1" ($tbl.Cell(1,1).Range.Text -replace "[\r\a]","") "Toşkent şahri"
    Check "jadval 2" ($tbl.Cell(1,2).Range.Text -replace "[\r\a]","") "Ğijduvon"
    Check "kolontitul" ($doc.Sections[1].Headers[1].Range.Text.TrimEnd("`r")) "Çoyxona"
    $pos = $doc.Paragraphs[2].Range.Text.IndexOf("Çiroyli")
    "Chiroyli qalin saqlandimi: $($doc.Range($doc.Paragraphs[2].Range.Start + $pos + 2, $doc.Paragraphs[2].Range.Start + $pos + 3).Font.Bold) (kutilgan -1)"

    # Undo
    $null = $doc.Undo([ref]1)
    Check "undo" $doc.Paragraphs[1].Range.Text.TrimEnd("`r") "O${o}zbekiston Respublikasi, g'isht, to‘g‘ri."

    # Tanlangan matn
    $doc.Content.Text = "shahar shahar"
    $doc.Range(0, 6).Select()
    $m = $addin.Object.ToNewLatin()
    Check "tanlov" $doc.Content.Text.TrimEnd("`r") "şahar shahar"
    $doc.Close([ref]0)

    # Eski rejim buzilmaganini tekshirish
    $doc = $word.Documents.Add()
    $doc.Content.Text = "Ўзбекистон шаҳар чой"
    $null = $addin.Object.ToNewLatin()
    Check "kirill" $doc.Content.Text.TrimEnd("`r") "Özbekiston şahar çoy"
    $doc.Close([ref]0)
    "NATIJA: $fail ta xato"
}
finally { $word.Quit([ref]0) }

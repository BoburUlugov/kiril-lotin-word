# Visual Studio talab qilmaydi: Windows bilan keladigan .NET Framework kompilyatori (csc.exe) ishlatiladi.
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$csc  = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$fw   = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319"
$out  = Join-Path $root 'bin'
New-Item -ItemType Directory -Force $out | Out-Null

# --- nadstroyka DLL ---
& $csc /nologo /target:library /platform:anycpu /optimize+ /codepage:65001 `
    /out:"$out\KirilLotin.dll" `
    /resource:"$root\src\Ribbon.xml,KirilLotin.Ribbon.xml" `
    /reference:"$fw\System.dll" /reference:"$fw\System.Core.dll" /reference:"$fw\System.Windows.Forms.dll" `
    /reference:"$fw\Microsoft.CSharp.dll" `
    "$root\src\Translit.cs" "$root\src\WordOps.cs" "$root\src\Connect.cs"
if ($LASTEXITCODE -ne 0) { throw "Build xatosi" }

# --- translit testi ---
& $csc /nologo /target:exe /codepage:65001 /out:"$out\TranslitTest.exe" "$root\tests\TranslitTest.cs" "$root\src\Translit.cs"
if ($LASTEXITCODE -ne 0) { throw "Test build xatosi" }

# --- .exe o'rnatuvchi (DLL ichiga joylanadi) ---
$dist = Join-Path $root 'dist'
New-Item -ItemType Directory -Force $dist | Out-Null
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /codepage:65001 `
    /out:"$dist\KirilLotin-Setup.exe" `
    /win32manifest:"$root\installer\Setup.manifest" `
    /resource:"$out\KirilLotin.dll,KirilLotin.dll" `
    /reference:"$fw\System.dll" /reference:"$fw\System.Windows.Forms.dll" `
    "$root\installer\Setup.cs"
if ($LASTEXITCODE -ne 0) { throw "Installer build xatosi" }

Write-Host "Tayyor: $out\KirilLotin.dll"
Write-Host "O'rnatuvchi: $dist\KirilLotin-Setup.exe"

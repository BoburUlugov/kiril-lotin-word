# Nadstroykani o'rnatadi.
#  - COM sinfi regasm bilan HKLM'ga yoziladi (managed COM uchun shart) -> bir martalik administrator ruxsati kerak.
#  - Word'ga yuklanish yozuvi HKCU'ga yoziladi (joriy foydalanuvchi uchun).
# Word yopiq bo'lishi kerak. Administrator bo'lmasa, o'zi ruxsat so'raydi.
$ErrorActionPreference = 'Stop'
$dll = Join-Path $PSScriptRoot 'bin\KirilLotin.dll'
if (-not (Test-Path $dll)) { throw "bin\KirilLotin.dll topilmadi. Avval .\build.ps1 ni ishga tushiring." }
if (Get-Process WINWORD -ErrorAction SilentlyContinue) { throw "Word ochiq. Uni yoping va qayta urinib ko'ring." }

$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Write-Host "Administrator ruxsati so'ralmoqda..."
    $p = Start-Process powershell -Verb RunAs -Wait -PassThru -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    exit $p.ExitCode
}

$regasm = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe"
$ErrorActionPreference = 'Continue'   # regasm ogohlantirishi stderr'ga chiqadi, xato deb hisoblanmasin
& $regasm /silent /codebase "$dll"
if ($LASTEXITCODE -ne 0) { throw "regasm xatosi (kod $LASTEXITCODE)" }
$ErrorActionPreference = 'Stop'

$progId = 'KirilLotin.Connect'
$addin = New-Item -Force "HKCU:\Software\Microsoft\Office\Word\Addins\$progId"
$addin | New-ItemProperty -Name FriendlyName -Value 'Kiril → Lotin' -Force | Out-Null
$addin | New-ItemProperty -Name Description  -Value "Kirill matnni yangi o'zbek lotin alifbosiga o'giradi" -Force | Out-Null
$addin | New-ItemProperty -Name LoadBehavior -Value 3 -PropertyType DWord -Force | Out-Null

Write-Host "O'rnatildi. Word'ni oching: lentada 'Kiril → Lotin' yorlig'i paydo bo'ladi."

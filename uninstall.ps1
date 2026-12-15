# Nadstroykani o'chiradi (loyiha fayllariga tegmaydi). Administrator ruxsati kerak.
$ErrorActionPreference = 'Stop'
$dll = Join-Path $PSScriptRoot 'bin\KirilLotin.dll'
if (Get-Process WINWORD -ErrorAction SilentlyContinue) { throw "Word ochiq. Uni yoping va qayta urinib ko'ring." }

$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    $p = Start-Process powershell -Verb RunAs -Wait -PassThru -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$PSCommandPath`""
    exit $p.ExitCode
}

$ErrorActionPreference = 'Continue'
if (Test-Path $dll) { & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\RegAsm.exe" /silent /unregister "$dll" }
$ErrorActionPreference = 'Stop'
Remove-Item -Recurse -Force -ErrorAction SilentlyContinue 'HKCU:\Software\Microsoft\Office\Word\Addins\KirilLotin.Connect'
Write-Host "O'chirildi."

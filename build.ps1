# Tests the app, then puts the portable exe and the installer in dist\. Needs the .NET SDK (8 or newer) and Inno Setup 6.
param([string]$Version = '1.0.0')
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
function Test-Exit { if ($LASTEXITCODE -ne 0) { throw "Failed with exit code $LASTEXITCODE" } }

dotnet run --project tests -c Release; Test-Exit
dotnet build src -c Release "-p:Version=$Version" -p:DebugType=none -o publish -v q; Test-Exit
New-Item -ItemType Directory -Force dist | Out-Null
Copy-Item publish\JinnAwake.exe dist\JinnAwake.exe

$iscc = "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe", "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe" | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6 was not found.' }
& $iscc /Qp "/DVersion=$Version" installer\setup.iss; Test-Exit
Get-ChildItem dist

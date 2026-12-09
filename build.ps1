# Compila SpotTheSpot.exe (usa el csc.exe que ya trae Windows; no hace falta instalar nada).
# Incrusta: el script de SpotX, Spicetify, la skin SpotTheSpot y el icono.
$ErrorActionPreference = 'Stop'
$root   = $PSScriptRoot
$assets = Join-Path $root 'assets'
$out    = Join-Path $root 'dist'
$csc    = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { throw "No encuentro csc.exe (.NET Framework 4.x): $csc" }
New-Item -ItemType Directory -Force $out | Out-Null

$res = @("-resource:$root\third_party\SpotX\run.ps1,run.ps1", "-resource:$assets\LoginAccent.css,LoginAccent.css")
foreach ($f in Get-ChildItem $assets -Recurse -File | Where-Object { $_.Name -ne 'LoginAccent.css' }) {
    $name = $f.FullName.Substring($assets.Length + 1).Replace('\', '/')
    $res += "-resource:$($f.FullName),$name"
}

& $csc -nologo -target:exe -optimize+ "-win32icon:$root\res\icon.ico" "-out:$out\SpotTheSpot.exe" @res "$root\src\Launcher.cs"
if ($LASTEXITCODE -ne 0) { throw "La compilacion fallo." }
Get-Item "$out\SpotTheSpot.exe" | Select-Object Name, Length


# Builds standalone NovaGPT.exe using Windows built-in C# compiler (csc.exe)
$ErrorActionPreference = "Stop"
$dir = Split-Path -Parent $MyInvocation.MyCommand.Path
$parent = Split-Path -Parent $dir
# Supports both local Documents layout (../novagpt-site) and cloned GitHub repo layout (../)
$siteDir = if (Test-Path (Join-Path $parent "novagpt-site\index.html")) { Join-Path $parent "novagpt-site" } else { $parent }
$outExe = Join-Path $parent "NovaGPT.exe"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = "C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) { throw "csc.exe not found on this Windows machine." }

$csFile = Join-Path $dir "NovaGPT.cs"
$icoFile = Join-Path $dir "novagpt.ico"
$htmlFile = Join-Path $siteDir "index.html"
$svgFile = Join-Path $siteDir "icon.svg"
$manFile = Join-Path $siteDir "manifest.json"

& $csc /nologo /target:winexe /optimize+ /platform:anycpu `
  "/out:$outExe" `
  "/win32icon:$icoFile" `
  "/r:System.dll" `
  "/r:System.Core.dll" `
  "/r:System.Drawing.dll" `
  "/r:System.Windows.Forms.dll" `
  "/r:System.Web.Extensions.dll" `
  "/resource:$htmlFile,NovaGPT.index.html" `
  "/resource:$svgFile,NovaGPT.icon.svg" `
  "/resource:$manFile,NovaGPT.manifest.json" `
  "/resource:$icoFile,NovaGPT.novagpt.ico" `
  $csFile

if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
if (Test-Path (Join-Path $parent "novagpt-site\index.html")) {
  Copy-Item -Path $htmlFile -Destination (Join-Path $parent "novagpt.html") -Force
}
$fi = Get-Item $outExe
Write-Output "BUILT: $($fi.FullName) ($($fi.Length) bytes)"

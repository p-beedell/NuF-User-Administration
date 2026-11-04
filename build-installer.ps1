$ErrorActionPreference = "Stop"

$project = Join-Path $PSScriptRoot "NuF User Administration.csproj"
$publishDirectory = Join-Path $PSScriptRoot "publish\win-x64"
$installerScript = Join-Path $PSScriptRoot "Installer\NuF User Administration.iss"

Write-Host "Publishing self-contained win-x64 application..."
dotnet publish $project `
	--configuration Release `
	--runtime win-x64 `
	--self-contained true `
	--output $publishDirectory

$isccCandidates = @(
	(Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe"),
	(Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe")
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $iscc) {
	throw "Inno Setup 6 was not found. Install it from https://jrsoftware.org/isinfo.php"
}

Write-Host "Building installer..."
& $iscc $installerScript

Write-Host "Installer created in: $PSScriptRoot\installer-output"

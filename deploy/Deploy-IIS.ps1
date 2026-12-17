<#
.SYNOPSIS
Publie Aide en Ligne et met a jour le site IIS en conservant la configuration.

.DESCRIPTION
Les images de marque du depot (wwwroot\images\logo.png, wwwroot\images\photoDefault.jpg,
wwwroot\favicon.ico, wwwroot\favicon.png) sont des images generiques. Les vraies images
(proprietaires) sont conservees hors depot dans $BrandingPath, avec la meme arborescence
que wwwroot, et sont superposees au resultat du publish avant la copie vers IIS.

appsettings*.json, web.config et logs\ du site de destination ne sont jamais ecrases.
#>
[CmdletBinding()]
param(
	[string]$Destination = 'C:\inetpub\webbist-ael',
	[string]$BrandingPath,
	[string]$HealthUrl = 'https://localhost:5001/sign-in'
)

$ErrorActionPreference = 'Stop'

$repoRoot = Split-Path -Parent $PSScriptRoot
if (-not $BrandingPath) { $BrandingPath = Join-Path $repoRoot '.branding' }
$project = Join-Path $repoRoot 'Webbist.AideEnLigne.UI.Blazor\Webbist.AideEnLigne.UI.Blazor.csproj'
$publishDir = Join-Path ([IO.Path]::GetTempPath()) 'ael-publish'
$offline = Join-Path $Destination 'app_offline.htm'

if (-not (Test-Path $Destination)) { throw "Destination introuvable: $Destination" }

if (Test-Path $publishDir) { Remove-Item $publishDir -Recurse -Force }
dotnet publish $project -c Release -o $publishDir
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish a echoue.' }

$brandingApplied = $false
if (Test-Path $BrandingPath) {
	Copy-Item (Join-Path $BrandingPath '*') (Join-Path $publishDir 'wwwroot') -Recurse -Force
	$brandingApplied = $true
	Write-Host "Images de marque appliquees depuis $BrandingPath"
}
else {
	Write-Warning "Dossier de marque introuvable ($BrandingPath): les images generiques du depot seront deployees."
}

try {
	Set-Content $offline 'Mise a jour en cours' -Encoding UTF8
	Start-Sleep -Seconds 3
	robocopy $publishDir $Destination /E /XF appsettings.json appsettings.Development.json web.config /XD logs /NFL /NDL /NJH /NJS /NP | Out-Null
	if ($LASTEXITCODE -ge 8) { throw "robocopy a echoue (code $LASTEXITCODE)." }
}
finally {
	Remove-Item $offline -Force -ErrorAction SilentlyContinue
	Remove-Item $publishDir -Recurse -Force -ErrorAction SilentlyContinue
}

Start-Sleep -Seconds 6
$status = curl.exe -sk -o NUL -w '%{http_code}' $HealthUrl
Write-Host "$HealthUrl -> $status"

if ($brandingApplied) {
	$files = Get-ChildItem $BrandingPath -Recurse -File
	foreach ($f in $files) {
		$relative = $f.FullName.Substring($BrandingPath.TrimEnd('\').Length + 1)
		$deployed = Join-Path $Destination "wwwroot\$relative"
		$same = (Test-Path $deployed) -and ((Get-FileHash $f.FullName).Hash -eq (Get-FileHash $deployed).Hash)
		Write-Host ("{0,-28} {1}" -f $relative, $(if ($same) { 'OK (image de marque)' } else { 'DIFFERENT' }))
	}
}

if ($status -ne '200') { throw "Le site ne repond pas correctement ($status)." }

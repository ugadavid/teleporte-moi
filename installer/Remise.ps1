#requires -Version 7.4
param(
    [Parameter(Mandatory)][string]$Build,
    [Parameter(Mandatory)][ValidatePattern('^[0-9A-Fa-f]{64}$')][string]$TestedSha256,
    [string]$Parent = (Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Livraisons')
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$buildDir = (Resolve-Path -LiteralPath $Build).Path
$project = ([xml](Get-Content "$PSScriptRoot/../src/TeleporteMoi/TeleporteMoi.csproj" -Raw)).Project.PropertyGroup
$setup = 'TeleporteMoi Setup.exe'
$readme = 'README_TRANSFERT.md'
$manifest = 'manifest.json'
$checksums = 'SHA256SUMS.txt'
$files = $setup,$manifest,$readme
function Test-Package([string]$Folder) {
    $data = Get-Content -Raw -LiteralPath (Join-Path $Folder $manifest) | ConvertFrom-Json
    $binary = Get-Item -LiteralPath (Join-Path $Folder $setup)
    if ($data.version -cne "$($project.VersionSuffix)-$($project.VersionPrefix)" -or
        $data.windowsVersion -ne $project.VersionPrefix -or $data.architecture -ne 'win-x64' -or
        $binary.VersionInfo.ProductVersionRaw.ToString() -ne $data.windowsVersion -or
        $data.product -ne 'Téléporte-moi !' -or $data.edition -ne 'Personnelle' -or
        $data.sourceRevision -notmatch '^[a-f0-9]{40}$' -or $data.setup.filename -ne $setup -or
        $binary.VersionInfo.ProductVersion.TrimEnd() -cne $data.version -or $data.setup.bytes -ne $binary.Length -or
        $data.setup.signature -ne (Get-AuthenticodeSignature -LiteralPath $binary.FullName).Status.ToString() -or
        $data.setup.sha256 -ne $TestedSha256 -or (Get-FileHash -LiteralPath $binary.FullName).Hash -ne $TestedSha256) {
        throw 'Ce paquet ne correspond pas au Setup qualifié'
    }
    $data
}
$data = Test-Package $buildDir
$dest = Join-Path $Parent "TeleporteMoi-$($data.version)-ZI"
if (Test-Path -LiteralPath $dest) { throw 'Dossier de remise déjà présent' }
New-Item -ItemType Directory -Path $dest | Out-Null
foreach ($file in $files) {
    $source = if ($file -eq $readme) { $PSScriptRoot } else { $buildDir }
    Copy-Item -LiteralPath (Join-Path $source $file) -Destination $dest
}
$lines = foreach ($file in $files) { (Get-FileHash -LiteralPath (Join-Path $dest $file)).Hash + '  ' + $file }
Set-Content -LiteralPath (Join-Path $dest $checksums) -Value $lines -Encoding ascii
if (Compare-Object ($files + $checksums) (Get-ChildItem -LiteralPath $dest -Force).Name) { throw 'Remise incomplète' }
$final = Test-Package $dest
if ($data.sourceRevision -ne $final.sourceRevision) { throw 'Révision incohérente' }
$record = Get-Content -LiteralPath (Join-Path $dest $checksums)
for ($i=0; $i -lt $files.Count; $i++) {
    $sum = (Get-FileHash -LiteralPath (Join-Path $dest $files[$i])).Hash
    if ($record[$i] -cne ($sum + '  ' + $files[$i])) { throw 'Somme incorrecte' }
}
$record

#requires -Version 7.4
# Contrôle en lecture seule après une installation avec les options par défaut.
param([Parameter(Mandatory)][string]$Build)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$buildDir = (Resolve-Path -LiteralPath $Build).Path
$publish = Join-Path $buildDir 'publication'
$manifest = Get-Content -LiteralPath (Join-Path $buildDir 'manifest.json') -Raw | ConvertFrom-Json
$setup = Join-Path $buildDir 'TeleporteMoi Setup.exe'
if ((Get-FileHash -LiteralPath $setup).Hash -ne $manifest.setup.sha256) { throw 'Setup différent' }

$app = Join-Path $env:LOCALAPPDATA 'Programs/TeleporteMoi'
$exe = Join-Path $app 'TeleporteMoi.exe'
$version = (Get-Item -LiteralPath $exe).VersionInfo.ProductVersion
if ($version -cne "$($manifest.version)+$($manifest.sourceRevision)") { throw 'Révision installée différente' }
if ($manifest.PSObject.Properties.Name -contains 'windowsVersion') {
    foreach ($path in $exe,$setup) {
        $info = (Get-Item -LiteralPath $path).VersionInfo
        if ($info.FileVersionRaw.ToString() -ne $manifest.windowsVersion -or
            $info.ProductVersionRaw.ToString() -ne $manifest.windowsVersion) { throw 'Version numérique différente' }
    }
    $pe = [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes($exe))
    if (!$pe.Contains(('name="TeleporteMoi" version="{0}"' -f $manifest.windowsVersion)) -or
        !$pe.Contains("<description>$($manifest.product) $($manifest.version)</description>")) {
        throw 'Identité du manifeste applicatif différente'
    }
}
$entries = @(Get-ChildItem 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall' |
    Where-Object { $_.GetValue('DisplayName') -eq $manifest.product })
if ($entries.Count -ne 1 -or $entries[0].PSChildName -ne 'ugadavid.TeleporteMoi_is1' -or
    $entries[0].GetValue('DisplayVersion') -cne $manifest.version) { throw 'Entrée Windows incorrecte' }

$menu = [Environment]::GetFolderPath('Programs')
$desktop = [Environment]::GetFolderPath('DesktopDirectory')
$links = @(Get-ChildItem -LiteralPath $menu -Filter 'Téléporte-moi*.lnk' -Recurse)
if ($links.Count -ne 1 -or (Test-Path -LiteralPath (Join-Path $desktop 'Téléporte-moi !.lnk'))) {
    throw 'Raccourcis inattendus pour une installation par défaut'
}
$link = (New-Object -ComObject WScript.Shell).CreateShortcut($links[0].FullName)
if ($link.TargetPath -ne $exe -or $link.WorkingDirectory -ne $app -or $link.Arguments) {
    throw 'Cible, répertoire ou arguments inattendus'
}

$files = Get-ChildItem -LiteralPath $publish -File -Recurse
foreach ($file in $files) {
    $relative = [IO.Path]::GetRelativePath($publish,$file.FullName)
    $installed = Join-Path $app $relative
    if ((Get-FileHash -LiteralPath $installed).Hash -ne (Get-FileHash -LiteralPath $file.FullName).Hash) {
        throw "Fichier divergent $relative"
    }
}
$extras = Get-ChildItem -LiteralPath $app -File -Recurse | Where-Object {
    $_.Name -notmatch '^unins\d+\.(dat|exe|msg)$' -and
    !(Test-Path -LiteralPath (Join-Path $publish ([IO.Path]::GetRelativePath($app,$_.FullName))))
}
if ($extras) { throw 'Fichiers étrangers à la publication' }
"OK · $version · $($files.Count) fichiers identiques, une entrée Windows et un raccourci Démarrer"

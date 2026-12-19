#requires -Version 7.4
param([string]$Iscc = "$env:LOCALAPPDATA\Programs\InnoSetup7\ISCC.exe")
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$root = Split-Path -Parent $PSScriptRoot

function Read-Revision {
    $revision = git rev-parse HEAD
    if ($LASTEXITCODE -or $revision -notmatch '^[0-9a-f]{40}$') { throw 'Révision Git absente' }
    $changes = git status --porcelain --untracked-files=normal
    if ($LASTEXITCODE -or $changes) { throw 'La fabrication demande une révision Git propre' }
    $revision
}
function Test-X64Binary([string]$Path) {
    $bytes = [IO.File]::ReadAllBytes($Path)
    $pe = [BitConverter]::ToInt32($bytes,60)
    if ([BitConverter]::ToInt32($bytes,$pe) -ne 0x4550 -or
        [BitConverter]::ToUInt16($bytes,$pe+4) -ne 0x8664) { throw "PE x64 attendu pour $Path" }
}
Push-Location $root
try {
    $revision = Read-Revision
    $project = 'src/TeleporteMoi'
    $meta = ([xml](Get-Content "$project/TeleporteMoi.csproj" -Raw)).Project.PropertyGroup
    $numeric = $meta.VersionPrefix
    $version = "$($meta.VersionSuffix)-$numeric"
    if ($numeric -notmatch '^\d+\.\d+\.\d+\.\d+$') { throw 'Quatre nombres attendus' }

    $work = Join-Path $root "artifacts/TM-007/$version-$($revision.Substring(0,7))"
    New-Item -ItemType Directory -Path $work | Out-Null
    $publish = Join-Path $work 'publication'
    dotnet publish $project -c Release -r win-x64 --self-contained true --artifacts-path "$work/sdk" -o $publish -p:PublishTrimmed=false -p:PublishSingleFile=false -p:DebugType=None -p:DebugSymbols=false -p:PublishDocumentationFiles=false -p:UseSharedCompilation=false --source https://api.nuget.org/v3/index.json
    if ($LASTEXITCODE) { throw 'Publication .NET impossible' }

    $manifest = ([xml](Get-Content "$work/sdk/obj/TeleporteMoi/TeleporteMoi.manifest" -Raw)).assembly
    if ($manifest.assemblyIdentity.version -ne $numeric -or
        $manifest.description -ne "$($meta.Product) $version") { throw 'Manifeste incohérent' }
    $exe = Get-Item "$publish/TeleporteMoi.exe"
    if ($exe.VersionInfo.ProductVersion -ne "$version+$revision" -or
        $exe.VersionInfo.FileVersion -ne $numeric -or
        $exe.VersionInfo.ProductVersionRaw.ToString() -ne $numeric) { throw 'Version exécutable incohérente' }
    Test-X64Binary $exe.FullName
    $assembly = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes("$publish/TeleporteMoi.dll"))
    $date = ($assembly.GetCustomAttributesData() | Where-Object {
        $_.AttributeType.Name -eq 'AssemblyMetadataAttribute' -and $_.ConstructorArguments[0].Value -eq 'Date'
    }).ConstructorArguments[1].Value
    if ($date -notmatch '^\d{4}-\d\d-\d\d$') { throw 'Date de construction absente' }
    foreach ($asset in 'Bureau.css','Bureau.js','Palette.html','Palette.css','Palette.js','Renard.png') {
        if ("TeleporteMoi.$asset" -notin $assembly.GetManifestResourceNames()) { throw "Ressource absente $asset" }
    }
    foreach ($dll in 'coreclr','hostfxr','hostpolicy','PresentationFramework','Microsoft.Web.WebView2.Core','Microsoft.Web.WebView2.Wpf','Microsoft.Windows.SDK.NET','WinRT.Runtime','WebView2Loader') {
        if (!(Test-Path "$publish/$dll.dll")) { throw "Composant absent $dll" }
    }
    Get-ChildItem $publish -Recurse -Filter WebView2Loader.dll | ForEach-Object { Test-X64Binary $_.FullName }
    $html = (Get-FileHash "$publish/teleporte-moi-v2-autonome.html").Hash
    if ($html -ne '5434A00D846AC82A71193B4DCB7942C91EF67AAFD952779EE0833347AEFEE9DA') {
        throw 'Empreinte du document autonome incorrecte'
    }
    $frameworks = (Get-Content "$publish/TeleporteMoi.runtimeconfig.json" -Raw | ConvertFrom-Json).runtimeOptions.includedFrameworks
    $core = ($frameworks | Where-Object name -eq 'Microsoft.NETCore.App').version
    $desktop = ($frameworks | Where-Object name -eq 'Microsoft.WindowsDesktop.App').version
    $packages = (Get-Content "$work/sdk/obj/TeleporteMoi/project.assets.json" -Raw | ConvertFrom-Json -AsHashtable).packageFolders.Keys | Select-Object -First 1
    $licenses = New-Item -ItemType Directory -Path "$publish/Licences"
    Copy-Item -LiteralPath "$packages/microsoft.netcore.app.runtime.win-x64/$core/LICENSE.TXT" -Destination "$licenses/NET.txt"
    Copy-Item -LiteralPath "$packages/microsoft.netcore.app.runtime.win-x64/$core/THIRD-PARTY-NOTICES.TXT" -Destination "$licenses/Tiers.txt"
    Copy-Item -LiteralPath "$packages/microsoft.windowsdesktop.app.runtime.win-x64/$desktop/LICENSE" -Destination "$licenses/WindowsDesktop.txt"
    foreach ($doc in 'LICENSE','NOTICE') {
        Copy-Item -LiteralPath "$packages/microsoft.web.webview2/$($meta.WebViewSdk)/$doc.txt" -Destination "$licenses/WebView2-$doc.txt"
    }
    Copy-Item -LiteralPath (Join-Path (Split-Path $Iscc) 'license.txt') -Destination "$licenses/InnoSetup.txt"
    $unexpected = Get-ChildItem $publish -Recurse -File -Force | Where-Object {
        $_.Extension -ne '.dll' -and $_.DirectoryName -ne $licenses.FullName -and
        $_.Name -notin 'TeleporteMoi.exe','createdump.exe','TeleporteMoi.runtimeconfig.json','TeleporteMoi.deps.json','teleporte-moi-v2-autonome.html'
    }
    if ($unexpected) { throw "Fichiers inattendus dans la publication $unexpected" }

    & $Iscc --quiet "--output-dir=$work" "--define=Publish=$publish" "--define=Version=$version" "--define=Numeric=$numeric" "$PSScriptRoot/TeleporteMoi.iss"
    if ($LASTEXITCODE) { throw 'Échec Inno Setup' }
    $setup = Get-Item "$work/TeleporteMoi Setup.exe"
    Test-X64Binary $setup.FullName
    # Inno Setup complète les chaînes de VERSIONINFO avec des espaces.
    if ((Read-Revision) -ne $revision -or $setup.VersionInfo.ProductVersion.TrimEnd() -cne $version -or
        $setup.VersionInfo.FileVersion.TrimEnd() -cne $version -or
        $setup.VersionInfo.FileVersionRaw.ToString() -ne $numeric -or
        $setup.VersionInfo.ProductVersionRaw.ToString() -ne $numeric) {
        throw 'Révision ou version du Setup incohérente'
    }
    $details = [ordered]@{
        product = $meta.Product
        edition = $meta.Edition
        version = $version
        windowsVersion = $numeric
        architecture = 'win-x64'
        sourceRevision = $revision
        buildDateUtc = $date
        prerequisites = @('Windows 11 x64','Microsoft Edge WebView2 Runtime Evergreen x64')
        included = @(".NET $core","Windows Desktop $desktop","WebView2 SDK $($meta.WebViewSdk)")
        htmlSha256 = $html
        setup = [ordered]@{
            filename = $setup.Name
            signature = (Get-AuthenticodeSignature -LiteralPath $setup.FullName).Status.ToString()
            bytes = $setup.Length
            sha256 = (Get-FileHash -LiteralPath $setup.FullName).Hash
        }
    }
    $details | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath "$work/manifest.json" -Encoding utf8NoBOM
    Get-Content "$work/manifest.json"
} finally { Pop-Location }

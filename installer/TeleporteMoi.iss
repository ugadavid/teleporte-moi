#define Product "Téléporte-moi !"
#define Binary "TeleporteMoi.exe"

[Setup]
AppId=ugadavid.TeleporteMoi
AppName={#Product}
AppPublisher=ugadavid
AppVersion={#Version}
AppVerName={#Product} {#Version}
VersionInfoVersion={#Numeric}.0
VersionInfoTextVersion={#Version}
VersionInfoProductVersion={#Numeric}.0
VersionInfoProductTextVersion={#Version}
VersionInfoDescription={#Product} · Installation personnelle
VersionInfoProductName={#Product}
PrivilegesRequired=lowest
SetupArchitecture=x64
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
MinVersion=10.0.22000
DefaultDirName={localappdata}\Programs\TeleporteMoi
DisableDirPage=yes
DisableProgramGroupPage=yes
UninstallDisplayName={#Product}
UninstallDisplayIcon={app}\{#Binary}
SetupIconFile={#Avion}
OutputBaseFilename=TeleporteMoi Setup
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=no
RestartApplications=no

[Languages]
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Publish}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{userprograms}\{#Product}"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"
Name: "{userdesktop}\{#Product}"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"; Tasks: desktopicon

[Code]
function Evergreen(Root: Integer): Boolean;
var
  Version: String;
  Parsed: Int64;
begin
  Result := RegQueryStringValue(Root,
    'Software\Microsoft\EdgeUpdate\Clients\{F3017226-FE2A-4295-8BDF-00C3A9A7E4C5}', 'pv', Version)
    and StrToVersion(Version, Parsed) and (Parsed > 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := Evergreen(HKLM32) or Evergreen(HKCU);
  if not Result then
    MsgBox('Téléporte-moi ! nécessite Microsoft Edge WebView2 Evergreen.' + #13#10 +
      'Téléchargez et installez le runtime Evergreen x64 depuis le site officiel de Microsoft, puis relancez cette installation.' + #13#10#13#10 +
      'https://developer.microsoft.com/microsoft-edge/webview2/#download', mbError, MB_OK);
end;

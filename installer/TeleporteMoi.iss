#define Product "Téléporte-moi !"
#define Binary "TeleporteMoi.exe"

[Setup]
AppId=ugadavid.TeleporteMoi
AppName={#Product}
AppPublisher=ugadavid
AppVersion={#Version}
AppVerName={#Product} {#Version}
VersionInfoVersion={#Numeric}
VersionInfoTextVersion={#Version}
VersionInfoProductVersion={#Numeric}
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
SetupIconFile=Renard\Windows\TeleporteMoi.ico
DisableWelcomePage=no
DisableFinishedPage=no
WizardImageFile=Renard\Assistant\Portail-*.png
WizardSmallImageFile=Renard\Assistant\Renard-*.png
AppMutex=Local\ugadavid.TeleporteMoi.InUse
OutputBaseFilename=TeleporteMoi Setup
WizardStyle=modern
Compression=lzma2
SolidCompression=yes
CloseApplications=no
RestartApplications=no

[Languages]
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"

[Messages]
SetupWindowTitle=Installation de %1
WelcomeLabel1=Bienvenue dans%nTéléporte-moi !
WelcomeLabel2=Pilotez vos fenêtres d’une seule main,%nsans quitter le clavier.%n%nCet assistant va installer Téléporte-moi !%npour votre compte Windows.
ClickNext=Cliquez sur « Suivant » pour continuer.
InstallingLabel=Veuillez patienter quelques instants.
FinishedLabel=Téléporte-moi ! est installé. Ouvrez-le depuis le menu Démarrer.%n%nAppuyez sur F3 pour régler le démarrage. Pour quitter complètement, utilisez Alt + F4 ou le menu du renard près de l’horloge.
SetupAppRunningError=Téléporte-moi ! est en cours d’exécution.%n%nPrès de l’horloge, ouvrez le menu du renard et choisissez « Quitter ». Si nécessaire, utilisez le chevron des icônes masquées. Vous pouvez aussi ouvrir le panneau et appuyer sur Alt + F4.%n%nCliquez sur OK pour réessayer ou sur Annuler pour abandonner la mise à jour.
UninstallAppRunningError=Téléporte-moi ! est en cours d’exécution.%n%nChoisissez « Quitter » dans le menu du renard près de l’horloge ou appuyez sur Alt + F4 dans le panneau. La croix masque le panneau.%n%nCliquez sur OK pour réessayer ou sur Annuler pour abandonner la désinstallation.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#Publish}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs

[Icons]
Name: "{userprograms}\{#Product}"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"
Name: "{userdesktop}\{#Product}"; Filename: "{app}\{#Binary}"; WorkingDir: "{app}"; Tasks: desktopicon

[Code]
procedure InitializeWizard();
begin
  WizardForm.WelcomeLabel1.Left := WizardForm.WelcomeLabel1.Left + ScaleX(20);
  WizardForm.WelcomeLabel1.Top := ScaleY(40);
  WizardForm.WelcomeLabel1.Font.Size := 19;
  WizardForm.WelcomeLabel1.Font.Color := $372210;
  WizardForm.WelcomeLabel1.Height := ScaleY(74);
  WizardForm.WelcomeLabel2.Left := WizardForm.WelcomeLabel1.Left;
  WizardForm.WelcomeLabel2.Width := WizardForm.WelcomePage.Width - WizardForm.WelcomeLabel2.Left - ScaleX(20);
  WizardForm.WelcomeLabel2.Top := WizardForm.WelcomeLabel1.Top + ScaleY(90);
  WizardForm.WelcomeLabel2.Height := WizardForm.WelcomePage.Height - WizardForm.WelcomeLabel2.Top;
  WizardForm.WelcomeLabel2.Font.Size := 11;
  WizardForm.WelcomeLabel2.Font.Color := $68452A;
  WizardForm.PageNameLabel.Font.Color := $372210;
  WizardForm.WizardSmallBitmapImage.Left := WizardForm.WizardSmallBitmapImage.Left - ScaleX(14);
  WizardForm.FilenameLabel.Visible := False;
  WizardForm.FinishedHeadingLabel.Font.Color := $372210;
end;

procedure CurUninstallStepChanged(Step: TUninstallStep);
var
  Command: String;
  Key: String;
begin
  if Step <> usPostUninstall then exit;
  Key := 'Software\Microsoft\Windows\CurrentVersion\Run';
  if RegQueryStringValue(HKCU, Key, 'TeleporteMoi', Command) and
    (CompareText(Command, '"' + ExpandConstant('{app}\{#Binary}') + '" --connexion') = 0) then
    RegDeleteValue(HKCU, Key, 'TeleporteMoi');
  Key := 'Software\ugadavid\TeleporteMoi';
  RegDeleteValue(HKCU, Key, 'Background');
  RegDeleteValue(HKCU, Key, 'Requested');
  RegDeleteKeyIfEmpty(HKCU, Key);
end;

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

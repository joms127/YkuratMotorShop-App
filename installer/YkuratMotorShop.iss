; Inno Setup script for YkuratMotorShop
; Put this file in an "installer" folder in the repo root.
; Publish the app first so the "publish" folder exists in the repo root
; (see steps). Then open this file in Inno Setup and press Compile (Ctrl+F9).

#define MyAppName "Ykurat Motor Shop"
#define MyAppVersion "1.0.0"
#define MyAppExeName "YkuratMotorShop.exe"

[Setup]
AppId={{B7D1E5C2-4A3F-4F0B-9C55-5A1D2E7F9A10}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\YkuratMotorShop
DefaultGroupName={#MyAppName}
OutputDir=output
OutputBaseFilename=YkuratMotorShop-Setup-{#MyAppVersion}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
; Installs for the current user only, so no admin prompt is needed and the
; database is created in that user's own LocalAppData folder.
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop shortcut"; GroupDescription: "Additional shortcuts:"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; 1) Create and configure the database automatically during installation.
Filename: "{app}\{#MyAppExeName}"; Parameters: "--init-db"; StatusMsg: "Setting up the database..."; Flags: runhidden waituntilterminated
; 2) Offer to launch the app when setup finishes.
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

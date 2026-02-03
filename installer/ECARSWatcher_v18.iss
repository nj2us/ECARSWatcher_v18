#define MyAppName "ECARSWatcher"
#define MyAppExeName "ECARSWatcher.exe"
#define MyAppVersion "18.0.0"
#define MyAppPublisher "NJ2US"
#define MyAppURL "https://nj2us.net/"

[Setup]
; CRITICAL: Keep AppId constant forever to support upgrades
AppId={{E4F51F3D-2B7A-4C69-9E5F-ECARS-WATCHER-V18-0001}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

DefaultDirName={autopf}\ECARSWatcher
DefaultGroupName=ECARSWatcher
DisableProgramGroupPage=yes

OutputDir=C:\ecarswatcher_v18\installer\Output
OutputBaseFilename=ECARSWatcher_v{#MyAppVersion}_Setup
Compression=lzma2
SolidCompression=yes
ArchitecturesInstallIn64BitMode=x64compatible
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
WizardStyle=modern

SetupIconFile=C:\ecarswatcher_v18\ecarslogo.ico
UninstallDisplayIcon={app}\ecarslogo.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Files]
; Package the publish folder exactly
Source: "C:\ecarswatcher_v18\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "Create a &desktop icon"; GroupDescription: "Additional icons:"; Flags: unchecked

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch {#MyAppName}"; Flags: nowait postinstall skipifsilent

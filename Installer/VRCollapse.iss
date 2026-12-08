; publish フォルダに VRCollapse.exe が無いままインストーラーを作ると、
; インストール後の起動で CreateProcess エラーになるため、ここで止める
#if !FileExists("..\publish\VRCollapse.exe")
  #error VRCollapse.exe not found in ..\publish. Run build.bat first (dotnet publish).
#endif

#define MyAppName "VRCollapse"
#define MyAppVersion "1.3.0"
#define MyAppPublisher "vor-ges"

[Setup]
AppId={{B6D5C9E1-7A43-4F2D-9E86-2D2D2D4F1A71}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
UsePreviousPrivileges=yes
OutputDir=output
OutputBaseFilename=VRCollapse-Setup-{#MyAppVersion}
Compression=lzma
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\VRCollapse.exe
ArchitecturesInstallIn64BitMode=x64compatible
CloseApplications=yes
RestartApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"

[CustomMessages]
english.AdditionalTasks=Additional tasks:
english.StartupTask=Start VRCollapse when Windows starts (recommended)
english.DesktopTask=Create a desktop shortcut
english.StartMenuTask=Create a Start Menu shortcut
japanese.AdditionalTasks=追加タスク:
japanese.StartupTask=Windowsの起動時にVRCollapseを起動する（推奨）
japanese.DesktopTask=デスクトップにショートカットを作成する
japanese.StartMenuTask=スタートメニューにショートカットを作成する

[Tasks]
Name: "startup"; Description: "{cm:StartupTask}"; GroupDescription: "{cm:AdditionalTasks}"
Name: "desktopicon"; Description: "{cm:DesktopTask}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: unchecked
Name: "startmenuicon"; Description: "{cm:StartMenuTask}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: unchecked

[InstallDelete]
; 旧名 VRChat Window Control 時代の実行ファイルとショートカットを残さない
Type: files; Name: "{app}\VRChatWindowControl.exe"
Type: files; Name: "{autoprograms}\VRChat Window Control.lnk"
Type: files; Name: "{autodesktop}\VRChat Window Control.lnk"
Type: files; Name: "{autostartup}\VRChat Window Control.lnk"

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\VRCollapse.exe"; Tasks: startmenuicon
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\VRCollapse.exe"; Tasks: desktopicon
Name: "{autostartup}\{#MyAppName}"; Filename: "{app}\VRCollapse.exe"; Tasks: startup

[Run]
Filename: "{app}\VRCollapse.exe"; WorkingDir: "{app}"; Flags: nowait runhidden skipifdoesntexist

[UninstallDelete]
; Keep per-user settings in %APPDATA%\VRCollapse so uninstalling does not erase preferences.

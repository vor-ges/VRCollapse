; publish フォルダに VRCollapse.exe が無いままインストーラーを作ると、
; インストール後の起動で CreateProcess エラーになるため、ここで止める
#if !FileExists("..\publish\VRCollapse.exe")
  #error VRCollapse.exe not found in ..\publish. Run build.bat first (dotnet publish).
#endif

#define MyAppName "VRCollapse"
; build.bat passes /DMyAppVersion from VRCollapse.csproj (single source of truth).
; This fallback is only for compiling the .iss manually.
#ifndef MyAppVersion
  #define MyAppVersion "1.5.0"
#endif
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
; UsePreviousAppDir は既定の yes のまま（カスタム配置先を選んだユーザーの
; 選択を尊重する）。旧名フォルダの場合だけ [Code] で初期値を寄せる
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
english.DeleteOldTask=Delete the old VRChatWindowControl folders (old install folder and old settings folder) after migrating settings
japanese.AdditionalTasks=追加タスク:
japanese.StartupTask=Windowsの起動時にVRCollapseを起動する（推奨）
japanese.DesktopTask=デスクトップにショートカットを作成する
japanese.StartMenuTask=スタートメニューにショートカットを作成する
japanese.DeleteOldTask=旧ソフトのVRChatWindowControl関連フォルダを消す（設定の引き継ぎ後に、旧インストールフォルダと旧設定フォルダを削除）

[Tasks]
Name: "startup"; Description: "{cm:StartupTask}"; GroupDescription: "{cm:AdditionalTasks}"
Name: "desktopicon"; Description: "{cm:DesktopTask}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: unchecked
Name: "startmenuicon"; Description: "{cm:StartMenuTask}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: unchecked
; 旧名インストールが検出された場合だけ表示する。既定は未チェック（消すかどうかは利用者が選ぶ）
Name: "deleteoldfolders"; Description: "{cm:DeleteOldTask}"; GroupDescription: "{cm:AdditionalTasks}"; Flags: unchecked; Check: OldInstallDetected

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

[Code]
// 旧名フォルダ（VRChat Window Control）から VRCollapse フォルダへ移る場合の処理。
// インストールフォルダ名は常に VRCollapse に寄せるが、UsePreviousAppDir=no で
// 一律に既定フォルダへ戻すと、カスタム配置先を選んだユーザーの選択まで
// 消えてしまうため、旧名フォルダのときだけウィザードの初期値を
// 「同じ親フォルダの VRCollapse」に寄せる。
//
// 旧フォルダの後始末は2段階:
// - 通常（チェックなし）: 旧 exe、旧アンインストーラー、新フォルダに
//   同名ファイルがあるもの、移行済み settings.json だけを消す選択削除。
//   未知のファイルは残し、その場合はフォルダも残る。
// - 「旧ソフトのVRChatWindowControl関連フォルダを消す」チェック時:
//   設定移行が済んでいることを条件に、旧インストールフォルダと
//   旧設定フォルダ（%APPDATA%\VRChatWindowControl）を丸ごと削除する。
//   対象は Inno 自身が前回フォルダとして提示した旧名フォルダに限る
//   （/DIR= 明示指定や別ハイブの旧インストールは対象にしない）。
//
// 設定移行は PrepareToInstall で行う。[Run] のアプリ起動は
// ssPostInstall より先に実行されるため、後でコピーするとアプリが
// 既定値で起動し、保存時に移行済み設定を上書きする競合がある。
// 優先順位はアプリ側（SettingsManager）と同じ:
// 新設定 > 旧AppData（VRChatWindowControl）> 実行ファイル横
var
  PreviousDir: String;
  InitialDir: String;
  SettingsHandled: Boolean;
  OldDetectedKnown: Boolean;
  OldDetected: Boolean;

function GetPreviousInstallDir(): String;
var
  S: String;
begin
  Result := '';
  // ユーザー単位インストール（PrivilegesRequired=lowest）は HKCU に書かれる。
  // 管理者インストールは HKLM に書かれるが、旧インストーラーが32bitモード
  // だった場合は32bitビュー側にあるため、両ビューを見る
  if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B6D5C9E1-7A43-4F2D-9E86-2D2D2D4F1A71}_is1', 'InstallLocation', S) then
    Result := S
  else if IsWin64 and RegQueryStringValue(HKLM64, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B6D5C9E1-7A43-4F2D-9E86-2D2D2D4F1A71}_is1', 'InstallLocation', S) then
    Result := S
  else if RegQueryStringValue(HKLM32, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{B6D5C9E1-7A43-4F2D-9E86-2D2D2D4F1A71}_is1', 'InstallLocation', S) then
    Result := S;
  Result := RemoveBackslashUnlessRoot(Result);
end;

function IsOldNameDir(const Dir: String): Boolean;
begin
  Result := (Dir <> '') and
    (CompareText(ExtractFileName(RemoveBackslashUnlessRoot(Dir)), 'VRChat Window Control') = 0);
end;

function OldInstallDetected(): Boolean;
begin
  // 旧インストールフォルダ、または旧設定フォルダが残っている場合に
  // 「旧フォルダを消す」チェック項目を表示する
  // Check はページ表示のたびに呼ばれるため、判定結果は一度だけ計算して保持する
  if not OldDetectedKnown then
  begin
    OldDetected := IsOldNameDir(GetPreviousInstallDir()) or
      DirExists(ExpandConstant('{userappdata}\VRChatWindowControl'));
    OldDetectedKnown := True;
  end;
  Result := OldDetected;
end;

function WillMoveFromOldDir(): Boolean;
begin
  // Inno が前回フォルダとして提示したもの（InitialDir）と一致する場合だけを
  // 移行対象にする。/DIR= 明示指定の場合は InitialDir が指定先になるため
  // ここは False になり、旧フォルダには触れない
  Result := IsOldNameDir(PreviousDir) and
    (CompareText(InitialDir, PreviousDir) = 0) and
    (CompareText(PreviousDir, RemoveBackslashUnlessRoot(ExpandConstant('{app}'))) <> 0) and
    FileExists(PreviousDir + '\VRChatWindowControl.exe');
end;

procedure InitializeWizard();
begin
  PreviousDir := GetPreviousInstallDir();
  InitialDir := RemoveBackslashUnlessRoot(WizardForm.DirEdit.Text);
  // 初期値が前回フォルダ（旧名）になっている場合だけ寄せる。
  // /DIR= で明示指定された配置先は上書きしない
  if IsOldNameDir(PreviousDir) and
     (CompareText(InitialDir, PreviousDir) = 0) then
    WizardForm.DirEdit.Text :=
      ExtractFileDir(PreviousDir) + '\VRCollapse';
end;

procedure MigrateSettings();
var
  NewSettings, LegacyAppDataSettings, ExeDirSettings, Source: String;
begin
  // 新設定が無い場合だけ、旧設定を新保存先へコピーする（移動ではなくコピー。
  // 旧側の削除はチェック項目が選ばれた場合に ssPostInstall で行う）。
  // 実行ファイル横の旧 settings.json は、フォルダが変わるとアプリ側の
  // 移行（実行ファイル横を見る経路）では拾えなくなるため、ここで引き継ぐ
  NewSettings := ExpandConstant('{userappdata}\VRCollapse\settings.json');
  LegacyAppDataSettings := ExpandConstant('{userappdata}\VRChatWindowControl\settings.json');
  ExeDirSettings := PreviousDir + '\settings.json';
  SettingsHandled := FileExists(NewSettings);
  if SettingsHandled then
    Exit;
  Source := '';
  if FileExists(LegacyAppDataSettings) then
    Source := LegacyAppDataSettings
  else if (PreviousDir <> '') and FileExists(ExeDirSettings) then
    Source := ExeDirSettings;
  if Source = '' then
  begin
    // 旧設定そのものが無い場合は、移行不要として扱う
    SettingsHandled := True;
    Exit;
  end;
  ForceDirectories(ExpandConstant('{userappdata}\VRCollapse'));
  SettingsHandled := FileCopy(Source, NewSettings, True);
  if not SettingsHandled then
    Log('VRCollapse: could not migrate settings.json; old folders will be kept');
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
var
  ResultCode: Integer;
begin
  Result := '';
  SettingsHandled := False;
  // サイレントインストールでは InitializeWizard が呼ばれない場合があるため補完する
  if PreviousDir = '' then
    PreviousDir := GetPreviousInstallDir();
  if InitialDir = '' then
    InitialDir := PreviousDir;
  if not OldInstallDetected() then
    Exit;
  if WillMoveFromOldDir() then
  begin
    // 旧フォルダの実行中プロセスがファイルを掴んでいると後始末で消せないため、
    // 旧名 exe だけを終了させる（新フォルダ側の実行中プロセスは
    // CloseApplications の通常処理に任せる）。
    // 注意: /IM は同名プロセスをすべて対象にするため、別フォルダで動いている
    // 旧名 exe も終了する
    Exec('taskkill.exe', '/IM VRChatWindowControl.exe /F', '', SW_HIDE,
      ewWaitUntilTerminated, ResultCode);
  end;
  MigrateSettings();
end;

function IsKnownOldFile(const Name, RelPath: String): Boolean;
begin
  // 旧フォルダから消してよいファイル:
  // - 旧名 exe
  // - 旧アンインストーラー（unins000.exe / .dat / .msg など）
  // - 新フォルダに同名（同じ相対パス）のファイルがあるもの
  //   （自己完結型の DLL 群など、新版で置き換わったファイル）
  // - 移行済み（または移行不要と確定した）settings.json
  Result :=
    (CompareText(Name, 'VRChatWindowControl.exe') = 0) or
    (CompareText(Copy(Name, 1, 5), 'unins') = 0) or
    FileExists(ExpandConstant('{app}') + '\' + RelPath) or
    ((CompareText(Name, 'settings.json') = 0) and SettingsHandled);
end;

procedure CleanupOldDir(const Dir, RelBase: String);
var
  FindRec: TFindRec;
  Names: TArrayOfString;
  IsDirs: TArrayOfInteger;
  Count, I: Integer;
  RelPath: String;
begin
  // 列挙中に削除すると項目を取りこぼす可能性があるため、先に一覧を集める
  Count := 0;
  if FindFirst(Dir + '\*', FindRec) then
  begin
    repeat
      if (FindRec.Name <> '.') and (FindRec.Name <> '..') then
      begin
        SetArrayLength(Names, Count + 1);
        SetArrayLength(IsDirs, Count + 1);
        Names[Count] := FindRec.Name;
        if (FindRec.Attributes and FILE_ATTRIBUTE_DIRECTORY) <> 0 then IsDirs[Count] := 1 else IsDirs[Count] := 0;
        Count := Count + 1;
      end;
    until not FindNext(FindRec);
    FindClose(FindRec);
  end;
  for I := 0 to Count - 1 do
  begin
    if RelBase = '' then
      RelPath := Names[I]
    else
      RelPath := RelBase + '\' + Names[I];
    if IsDirs[I] = 1 then
    begin
      CleanupOldDir(Dir + '\' + Names[I], RelPath);
      // 空になったフォルダだけ消える（残ファイルがあれば失敗して残る）
      RemoveDir(Dir + '\' + Names[I]);
    end
    else if IsKnownOldFile(Names[I], RelPath) then
    begin
      if not DeleteFile(Dir + '\' + Names[I]) then
        Log('VRCollapse: could not delete old file: ' + Dir + '\' + Names[I]);
    end;
  end;
end;

procedure DeleteOldFolders();
var
  LegacyAppDataDir: String;
begin
  // チェック項目が選ばれた場合の丸ごと削除。設定移行が済んでいない
  // （SettingsHandled=False）場合は、設定を失わないよう何も消さない
  if not SettingsHandled then
  begin
    Log('VRCollapse: settings migration incomplete; old folders kept');
    Exit;
  end;
  if WillMoveFromOldDir() then
  begin
    if not DelTree(PreviousDir, True, True, True) then
      Log('VRCollapse: could not fully delete old install folder: ' + PreviousDir);
  end;
  LegacyAppDataDir := ExpandConstant('{userappdata}\VRChatWindowControl');
  if DirExists(LegacyAppDataDir) then
  begin
    if not DelTree(LegacyAppDataDir, True, True, True) then
      Log('VRCollapse: could not fully delete old settings folder: ' + LegacyAppDataDir);
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep <> ssPostInstall then
    Exit;
  if WizardIsTaskSelected('deleteoldfolders') then
  begin
    DeleteOldFolders();
    Exit;
  end;
  if not WillMoveFromOldDir() then
    Exit;
  // 旧フォルダの選択削除。未知のファイル（ユーザーが置いたもの等）は残し、
  // その場合はフォルダも残る。settings.json は PrepareToInstall で
  // 移行済みの場合だけ消える
  CleanupOldDir(PreviousDir, '');
  RemoveDir(PreviousDir);
  if DirExists(PreviousDir) then
    Log('VRCollapse: old install folder kept (unknown or locked files remain): ' + PreviousDir);
end;

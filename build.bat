@echo off
setlocal
cd /d %~dp0

rem Old-name files must be removed first, otherwise the old project may be published.
set OLD=
if exist VRChatWindowControl.csproj set OLD=1
if exist VRChatWindowControl.csproj.user set OLD=1
if exist Installer\VRChatWindowControl.iss set OLD=1
if exist Form1.cs set OLD=1
if exist Form1.Designer.cs set OLD=1
if exist NativeMethod.cs set OLD=1
if defined OLD (
  echo [ERROR] Old-name files still exist. Delete these first:
  echo   VRChatWindowControl.csproj
  echo   VRChatWindowControl.csproj.user
  echo   Form1.cs
  echo   Form1.Designer.cs
  echo   NativeMethod.cs
  echo   Installer\VRChatWindowControl.iss
  exit /b 1
)

rem Start from a clean publish folder so stale files cannot slip into the installer.
if exist publish rmdir /s /q publish

rem Self-contained win-x64 publish (produces VRCollapse.exe).
dotnet publish VRCollapse.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=false -o publish
if errorlevel 1 exit /b 1

if not exist publish\VRCollapse.exe (
  echo [ERROR] publish\VRCollapse.exe was not produced. Publish output is incomplete.
  exit /b 1
)

set ISCC=
for %%P in (
  "%ProgramFiles(x86)%\Inno Setup 6\ISCC.exe"
  "%ProgramFiles%\Inno Setup 6\ISCC.exe"
  "%LOCALAPPDATA%\Programs\Inno Setup 6\ISCC.exe"
  "%ProgramFiles(x86)%\Inno Setup 7\ISCC.exe"
  "%ProgramFiles%\Inno Setup 7\ISCC.exe"
  "%LOCALAPPDATA%\Programs\Inno Setup 7\ISCC.exe"
) do if exist %%P set ISCC=%%P
if not defined ISCC for /f "delims=" %%P in ('where ISCC.exe 2^>nul') do set ISCC="%%P"
if not defined ISCC (
  echo Inno Setup was not found in the usual locations. Publish is complete.
  echo Compile Installer\VRCollapse.iss manually, or add ISCC.exe to PATH.
  exit /b 0
)

%ISCC% Installer\VRCollapse.iss
if errorlevel 1 exit /b 1

rem Read the version from the project file for the final message.
set APPVER=
for /f "tokens=3 delims=<>" %%V in ('findstr /c:"<Version>" VRCollapse.csproj') do set APPVER=%%V
if defined APPVER (
  echo Done: Installer\output\VRCollapse-Setup-%APPVER%.exe
) else (
  echo Done: Installer\output\VRCollapse-Setup-*.exe
)

# VRCollapse

A lightweight Windows application that automatically resizes and minimizes the VRChat desktop window when SteamVR is running.

[日本語](README.ja.md)

## Overview

VRCollapse monitors SteamVR and detects the VRChat desktop window.

When SteamVR starts, the application resizes the VRChat window to the configured dimensions and minimizes it automatically.

The application runs in the Windows system tray.

## Features

- **Automatic Detection** — Monitors SteamVR and detects the VRChat window.
- **Window Management** — Resizes and minimizes the VRChat window automatically.
- **Configurable Window Size** — Customize the window width and height.
- **System Tray Operation** — Runs in the background.
- **Pause / Resume** — Temporarily suspends or resumes monitoring.
- **Multilingual Interface** — Supports English, Japanese, German, Korean, Simplified Chinese, Traditional Chinese, and Turkish.
- **Update Check** — The settings window shows the app name and current version and can check GitHub Releases for a newer version.

## Requirements

- Windows 10 / 11
- x64 architecture

The .NET runtime is bundled with the installer, so no separate runtime installation is required.

## Installation

Download and run the latest installer from [GitHub Releases](https://github.com/vor-ges/VRCollapse/releases).

The installer allows you to configure startup behavior and optional shortcuts. The application is installed as **VRCollapse** (`VRCollapse.exe`), and the install folder is always named `VRCollapse`. If you are upgrading from the former VRChat Window Control, the old executable and shortcuts are removed and your settings are carried over automatically. An additional task, shown only when an old installation is detected, deletes the old folders (the old install folder and `%APPDATA%\VRChatWindowControl`) after your settings have been migrated.

## Usage

1. Launch VRCollapse.
2. The application runs in the system tray.
3. Start SteamVR and launch VRChat.
4. The VRChat window will be resized and minimized automatically.

Right-click the system tray icon to access the following options:

- **Settings** — Configure window dimensions and interface language. Changes are applied and saved immediately. The app name and current version are shown here, and **Check for updates** compares it with the latest GitHub Release and opens the download page when a newer version is available.
- **Pause** — Temporarily stops monitoring.
- **Resume** — Restarts monitoring.
- **Exit** — Closes the application.

## Notes

- VRCollapse only operates when SteamVR is running.
- The application checks for the VRChat window for up to 120 seconds after SteamVR starts. If VRChat is launched more than 120 seconds after SteamVR, its window is not processed until SteamVR is restarted.
- Only the first VRChat window found in that period is processed. If you restore the window manually, it is not minimized again until SteamVR restarts.
- Settings are saved in `%APPDATA%\VRCollapse\settings.json`. Settings from the former VRChat Window Control (`%APPDATA%\VRChatWindowControl\settings.json`) are migrated automatically on first launch.
- Settings remain in `%APPDATA%\VRCollapse` after uninstalling.
- Closing the settings window does not exit the application.
- Only one instance runs at a time; launching it again while it is already running does nothing.

## Development

Run `build.bat` to publish the self-contained win-x64 build to `publish\` and compile the installer. The script verifies that `publish\VRCollapse.exe` was produced before building the installer.

- Language: C#
- Framework: .NET 10
- UI: Windows Forms
- Target OS: Windows 10 / 11
- Installer: Inno Setup

## Version

`1.4.3`

## Author

- [vor-ges](https://github.com/vor-ges)
- [nur-ieren](https://github.com/nur-ieren)

## License

This project is distributed under the [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0) (SPDX: `PolyForm-Noncommercial-1.0.0`).

- Noncommercial use, modification, and redistribution are permitted for personal use, hobbies, research, educational institutions, nonprofit organizations, and public institutions.
- Commercial use, including use for business purposes by companies, is not permitted.
- When redistributing this software, you must include a copy of the license terms (or the URL above) and the following `Required Notice` line.
- This is a source-available license, not an open-source license as defined by the Open Source Initiative (OSI).

`Required Notice: Copyright (C) 2026 vor_ges and nur_ieren`

# VRCollapse

SteamVRの起動を検知し、VRChatのデスクトップウィンドウを自動的にリサイズ・最小化するWindows向けアプリケーションです。

[English](README.md)

## 概要

VRCollapseは、SteamVRの起動状態を監視し、VRChatのウィンドウを自動的に操作するツールです。

SteamVRの起動後にVRChatのウィンドウを検出すると、指定したサイズに変更して最小化します。

アプリケーションはシステムトレイに常駐します。

## 機能

- **自動検出** — SteamVRの起動とVRChatのウィンドウを検出します。
- **ウィンドウ操作** — VRChatのウィンドウを自動的にリサイズ・最小化します。
- **サイズ設定** — ウィンドウの幅と高さは自由に変更可能です。
- **トレイ常駐** — バックグラウンドで動作します。
- **一時停止 / 再開** — ウィンドウの監視を一時的に停止・再開することができます。
- **多言語対応** — 英語、日本語、ドイツ語、韓国語、中国語（簡体字・繁体字）、トルコ語に対応しています。
- **アップデート確認** — 設定画面にアプリ名と現在のバージョンを表示し、GitHub Releases の最新版と比較できます。

## 動作環境

- Windows 10 / 11
- x64 アーキテクチャ

.NET ランタイムはインストーラーに同梱されているため、別途ランタイムをインストールする必要はありません。

## インストール

[GitHub Releases](https://github.com/vor-ges/VRCollapse/releases)から最新のインストーラーをダウンロードして実行してください。

インストール時に、Windows起動時の自動起動やショートカットの作成を設定できます。アプリケーションは **VRCollapse**（`VRCollapse.exe`）としてインストールされ、インストールフォルダ名も常に `VRCollapse` です。旧名 VRChat Window Control からアップグレードする場合は、旧実行ファイルと旧ショートカットが削除され、設定は自動的に引き継がれます。旧名のインストールが検出された場合だけ表示される「旧ソフトのVRChatWindowControl関連フォルダを消す」チェック項目を選ぶと、設定の引き継ぎ後に旧フォルダ（旧インストールフォルダと `%APPDATA%\VRChatWindowControl`）が削除されます。

## 使い方

1. VRCollapseを起動します。
2. アプリケーションがシステムトレイに常駐します。
3. SteamVRを起動し、VRChatを起動します。
4. VRChatのウィンドウが自動的にリサイズ・最小化されます。

システムトレイのアイコンを右クリックすると、以下の操作ができます。

- **設定** — ウィンドウサイズと言語を変更します。変更はその場で反映され、設定ファイルに保存されます。アプリ名と現在のバージョンも表示され、「アップデートを確認」から GitHub Releases の最新版と比較できます。新しいバージョンがある場合はダウンロードページを開けます。
- **一時停止** — 監視を一時停止します。
- **再開** — 監視を再開します。
- **終了** — アプリケーションを終了します。

## 注意事項

- SteamVRが起動している場合のみ動作します。
- SteamVRの起動後、最大120秒間VRChatのウィンドウを検出します。SteamVR起動から120秒以上経ってからVRChatを起動した場合は、SteamVRを再起動するまでウィンドウは処理されません。
- 処理されるのは、その期間に最初に見つかったVRChatウィンドウのみです。手動でウィンドウを戻しても、SteamVRを再起動するまで再度最小化されません。
- 設定は `%APPDATA%\VRCollapse\settings.json` に保存されます。旧名 VRChat Window Control の設定（`%APPDATA%\VRChatWindowControl\settings.json`）は初回起動時に自動で移行されます。
- アンインストール後も `%APPDATA%\VRCollapse` の設定は残ります。
- 設定画面を閉じてもアプリケーションは終了しません。
- 同時に起動できるのは1つだけです。起動中に再度起動しても何も起きません。

## 開発環境

`build.bat` を実行すると、自己完結型の win-x64 ビルドを `publish\` に発行し、インストーラーを作成します。スクリプトはインストーラー作成前に `publish\VRCollapse.exe` が生成されていることを確認します。

- 言語: C#
- フレームワーク: .NET 10
- UI: Windows Forms
- 対象OS: Windows 10 / 11
- インストーラー: Inno Setup

## バージョン

`1.4.3`

## 作者

- [vor-ges](https://github.com/vor-ges)
- [nur-ieren](https://github.com/nur-ieren)

## ライセンス

このプロジェクトは [PolyForm Noncommercial License 1.0.0](https://polyformproject.org/licenses/noncommercial/1.0.0)（SPDX: `PolyForm-Noncommercial-1.0.0`）で提供します。

- 個人利用、趣味、研究、教育機関・非営利団体・公的機関などでの**非営利目的**の利用・改変・再配布が可能です
- 営利目的での利用（会社の業務での利用など）は許可されません
- 再配布する場合は、ライセンスの条件（または上記 URL）と、下記の `Required Notice` の行を付けてください
- OSI の定義する「オープンソース」ではなく、ソース公開型のライセンスです

`Required Notice: Copyright (C) 2026 vor_ges and nur_ieren`

using System;
using System.IO;
using System.Text.Json;

namespace VRCollapse;

internal static class SettingsManager
{
    private static readonly string ConfigDirectory =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData
            ),
            "VRCollapse"
        );

    private static readonly string ConfigPath =
        Path.Combine(ConfigDirectory, "settings.json");

    // 旧名 VRChat Window Control 時代の設定ファイル（改名時に引き継ぐ）
    private static readonly string LegacyAppDataPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.ApplicationData
            ),
            "VRChatWindowControl",
            "settings.json"
        );

    // さらに旧いバージョンの設定ファイル（実行ファイルと同じ場所）
    private static readonly string LegacyBasePath =
        Path.Combine(
            AppContext.BaseDirectory,
            "settings.json"
        );

    // 設定を読み込む
    public static AppSettings Load()
    {
        try
        {
            Directory.CreateDirectory(ConfigDirectory);

            // 新しい保存先に設定がなければ旧設定を移行する
            // 優先順位: 旧AppData（VRChatWindowControl）→ 実行ファイル横の旧設定
            if (!File.Exists(ConfigPath))
            {
                if (File.Exists(LegacyAppDataPath))
                {
                    File.Copy(LegacyAppDataPath, ConfigPath);
                }
                else if (File.Exists(LegacyBasePath))
                {
                    File.Copy(LegacyBasePath, ConfigPath);
                }
            }

            if (!File.Exists(ConfigPath))
            {
                return new AppSettings();
            }

            string json = File.ReadAllText(ConfigPath);

            AppSettings? settings =
                JsonSerializer.Deserialize<AppSettings>(json);

            if (settings == null)
            {
                return new AppSettings();
            }

            // 設定値の範囲を検証
            if (settings.Width < 100 || settings.Width > 7680)
            {
                settings.Width = 400;
            }

            if (settings.Height < 100 || settings.Height > 4320)
            {
                settings.Height = 300;
            }

            settings.Language = AppLanguage.NormalizeCode(settings.Language);

            return settings;
        }
        catch
        {
            return new AppSettings();
        }
    }

    // 設定を保存する（書き込み途中で壊れないよう一時ファイル経由で置き換える）
    public static void Save(AppSettings settings)
    {
        Directory.CreateDirectory(ConfigDirectory);

        string json = JsonSerializer.Serialize(
            settings,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        );

        string tempPath = ConfigPath + ".tmp";
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, ConfigPath, overwrite: true);
    }
}

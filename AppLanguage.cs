using System.Globalization;

namespace VRCollapse;

internal sealed record LanguageOption(string Code, string DisplayName);

internal sealed record AppLanguageText(
    string SettingsTitle,
    string WidthLabel,
    string HeightLabel,
    string LanguageLabel,
    string SaveButton,
    string CancelButton,
    string TraySettings,
    string TrayPause,
    string TrayResume,
    string TrayExit,
    string SaveSuccess,
    string SaveErrorPrefix
);

internal static class AppLanguage
{
    public const string DefaultCode = "en";

    public static IReadOnlyList<LanguageOption> Options { get; } =
    [
        new("en", "English"),
        new("ja", "日本語"),
        new("de", "Deutsch"),
        new("ko", "한국어"),
        new("zh-Hans", "简体中文"),
        new("zh-Hant", "繁體中文"),
        new("tr", "Türkçe")
    ];

    public static bool IsSupported(string? code) =>
        Options.Any(option => option.Code == code);

    public static string NormalizeCode(string? code) =>
        IsSupported(code) ? code! : DefaultCode;

    // 初回起動時の既定言語をOSの表示言語から決める
    public static string DetectDefaultCode()
    {
        string culture = CultureInfo.CurrentUICulture.Name;

        if (culture.StartsWith("ja", StringComparison.OrdinalIgnoreCase)) return "ja";
        if (culture.StartsWith("de", StringComparison.OrdinalIgnoreCase)) return "de";
        if (culture.StartsWith("ko", StringComparison.OrdinalIgnoreCase)) return "ko";
        if (culture.StartsWith("tr", StringComparison.OrdinalIgnoreCase)) return "tr";
        if (culture.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
        {
            return culture.Contains("Hant", StringComparison.OrdinalIgnoreCase) ||
                   culture.Contains("TW", StringComparison.OrdinalIgnoreCase) ||
                   culture.Contains("HK", StringComparison.OrdinalIgnoreCase) ||
                   culture.Contains("MO", StringComparison.OrdinalIgnoreCase)
                ? "zh-Hant"
                : "zh-Hans";
        }

        return DefaultCode;
    }

    public static AppLanguageText GetText(string? code) =>
        NormalizeCode(code) switch
        {
            "ja" => new(
                "VRCollapse - 設定",
                "幅 (px)",
                "高さ (px)",
                "言語",
                "保存",
                "キャンセル",
                "設定",
                "一時停止",
                "再開",
                "終了",
                "設定を保存しました。",
                "設定を保存できませんでした:\n"
            ),
            "de" => new(
                "VRCollapse - Einstellungen",
                "Breite (px)",
                "Höhe (px)",
                "Sprache",
                "Speichern",
                "Abbrechen",
                "Einstellungen",
                "Pausieren",
                "Fortsetzen",
                "Beenden",
                "Einstellungen gespeichert.",
                "Einstellungen konnten nicht gespeichert werden:\n"
            ),
            "ko" => new(
                "VRCollapse - 설정",
                "너비 (px)",
                "높이 (px)",
                "언어",
                "저장",
                "취소",
                "설정",
                "일시 정지",
                "다시 시작",
                "종료",
                "설정을 저장했습니다.",
                "설정을 저장할 수 없습니다:\n"
            ),
            "zh-Hans" => new(
                "VRCollapse - 设置",
                "宽度（像素）",
                "高度（像素）",
                "语言",
                "保存",
                "取消",
                "设置",
                "暂停",
                "继续",
                "退出",
                "设置已保存。",
                "无法保存设置：\n"
            ),
            "zh-Hant" => new(
                "VRCollapse - 設定",
                "寬度（像素）",
                "高度（像素）",
                "語言",
                "儲存",
                "取消",
                "設定",
                "暫停",
                "繼續",
                "結束",
                "設定已儲存。",
                "無法儲存設定：\n"
            ),
            "tr" => new(
                "VRCollapse - Ayarlar",
                "Genişlik (px)",
                "Yükseklik (px)",
                "Dil",
                "Kaydet",
                "İptal",
                "Ayarlar",
                "Duraklat",
                "Sürdür",
                "Çıkış",
                "Ayarlar kaydedildi.",
                "Ayarlar kaydedilemedi:\n"
            ),
            _ => new(
                "VRCollapse - Settings",
                "Width (px)",
                "Height (px)",
                "Language",
                "Save",
                "Cancel",
                "Settings",
                "Pause",
                "Resume",
                "Exit",
                "Settings saved successfully.",
                "Could not save settings:\n"
            )
        };
}

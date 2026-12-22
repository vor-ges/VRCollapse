using System.Globalization;

namespace VRCollapse;

internal sealed record LanguageOption(string Code, string DisplayName);

internal sealed record AppLanguageText(
    string SettingsTitle,
    string WidthLabel,
    string HeightLabel,
    string LanguageLabel,
    string CloseButton,
    string TrayEnabled,
    string TrayDisabled,
    string TraySettings,
    string TrayExit,
    string SaveErrorPrefix,
    string VersionLabel,
    string CheckUpdateButton,
    string CheckingButton,
    string UpToDateMessage,
    string UpdateAvailableMessage,
    string UpdateCheckFailedMessage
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
                "閉じる",
                "有効",
                "無効",
                "設定",
                "終了",
                "設定を保存できませんでした:\n",
                "バージョン",
                "アップデートを確認",
                "確認中...",
                "最新バージョン（{0}）を使用しています。",
                "新しいバージョン {0} が利用可能です（現在: {1}）。\nダウンロードページを開きますか？",
                "アップデートを確認できませんでした。接続を確認して再試行してください。"
            ),
            "de" => new(
                "VRCollapse - Einstellungen",
                "Breite (px)",
                "Höhe (px)",
                "Sprache",
                "Schließen",
                "Aktiviert",
                "Deaktiviert",
                "Einstellungen",
                "Beenden",
                "Einstellungen konnten nicht gespeichert werden:\n",
                "Version",
                "Nach Updates suchen",
                "Suche läuft...",
                "Sie verwenden die neueste Version ({0}).",
                "Version {0} ist verfügbar (aktuell: {1}).\nDownloadseite öffnen?",
                "Updateprüfung fehlgeschlagen. Prüfen Sie die Verbindung und versuchen Sie es erneut."
            ),
            "ko" => new(
                "VRCollapse - 설정",
                "너비 (px)",
                "높이 (px)",
                "언어",
                "닫기",
                "사용",
                "사용 안 함",
                "설정",
                "종료",
                "설정을 저장할 수 없습니다:\n",
                "버전",
                "업데이트 확인",
                "확인 중...",
                "최신 버전({0})을 사용 중입니다.",
                "새 버전 {0}을(를) 사용할 수 있습니다(현재: {1}).\n다운로드 페이지를 여시겠습니까?",
                "업데이트를 확인할 수 없습니다. 연결을 확인하고 다시 시도하세요."
            ),
            "zh-Hans" => new(
                "VRCollapse - 设置",
                "宽度（像素）",
                "高度（像素）",
                "语言",
                "关闭",
                "已启用",
                "已禁用",
                "设置",
                "退出",
                "无法保存设置：\n",
                "版本",
                "检查更新",
                "正在检查...",
                "您正在使用最新版本（{0}）。",
                "新版本 {0} 已可用（当前：{1}）。\n打开下载页面吗？",
                "无法检查更新。请检查连接后重试。"
            ),
            "zh-Hant" => new(
                "VRCollapse - 設定",
                "寬度（像素）",
                "高度（像素）",
                "語言",
                "關閉",
                "已啟用",
                "已停用",
                "設定",
                "結束",
                "無法儲存設定：\n",
                "版本",
                "檢查更新",
                "正在檢查...",
                "您正在使用最新版本（{0}）。",
                "新版本 {0} 已可用（目前：{1}）。\n開啟下載頁面嗎？",
                "無法檢查更新。請檢查連線後重試。"
            ),
            "tr" => new(
                "VRCollapse - Ayarlar",
                "Genişlik (px)",
                "Yükseklik (px)",
                "Dil",
                "Kapat",
                "Etkin",
                "Devre dışı",
                "Ayarlar",
                "Çıkış",
                "Ayarlar kaydedilemedi:\n",
                "Sürüm",
                "Güncellemeleri denetle",
                "Denetleniyor...",
                "En son sürümü ({0}) kullanıyorsunuz.",
                "{0} sürümü kullanılabilir (geçerli: {1}).\nİndirme sayfası açılsın mı?",
                "Güncellemeler denetlenemedi. Bağlantınızı kontrol edip yeniden deneyin."
            ),
            _ => new(
                "VRCollapse - Settings",
                "Width (px)",
                "Height (px)",
                "Language",
                "Close",
                "Enabled",
                "Disabled",
                "Settings",
                "Exit",
                "Could not save settings:\n",
                "Version",
                "Check for updates",
                "Checking...",
                "You are using the latest version ({0}).",
                "Version {0} is available (current: {1}).\nOpen the download page?",
                "Could not check for updates. Check your connection and try again."
            )
        };
}

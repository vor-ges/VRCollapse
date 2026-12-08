namespace VRCollapse;

internal sealed class AppSettings
{
    // ウィンドウの幅
    public int Width { get; set; } = 400;

    // ウィンドウの高さ
    public int Height { get; set; } = 300;

    // ツールの表示言語（初回はOSの表示言語から決める）
    public string Language { get; set; } = AppLanguage.DetectDefaultCode();
}

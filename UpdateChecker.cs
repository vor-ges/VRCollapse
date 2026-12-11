using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace VRCollapse;

internal enum UpdateCheckStatus
{
    UpToDate,
    UpdateAvailable,
    Failed
}

internal sealed record UpdateCheckResult(
    UpdateCheckStatus Status,
    string LatestVersion,
    string DownloadUrl
);

/// <summary>
/// GitHub Releases の最新版と比較するアップデート確認（Transfontor と同じ配布方式）。
/// 自動ダウンロードや自動インストールは行わず、新しい版がある場合は
/// ダウンロード先（検証済みのインストーラー直接リンク、無ければ Release ページ）を返す。
/// 資産の選別は Transfontor の統一版と同型に厳密化した: VRCollapse で始まる .exe で、
/// 自リポジトリの releases/download 配下の URL だけを受け付け、Setup を優先する。
/// Release ページ URL も自リポジトリ配下だけを受け付ける。
/// </summary>
internal static partial class UpdateChecker
{
    private const string Repository = "vor-ges/VRCollapse";
    private const string LatestReleaseApiUrl =
        "https://api.github.com/repos/" + Repository + "/releases/latest";
    private const string ReleasesPageUrl =
        "https://github.com/" + Repository + "/releases";

    // 静的初期化子は宣言順に実行されるため、CurrentVersion を先に宣言し、
    // HttpClient は遅延生成にする（生成時に CurrentVersionText を読むため）
    public static Version CurrentVersion { get; } = Normalize(
        Assembly.GetExecutingAssembly().GetName().Version ?? new Version(0, 0, 0));

    public static string CurrentVersionText => CurrentVersion.ToString(3);

    // VRCollapse で始まる .exe だけをインストーラー候補にする。
    [GeneratedRegex(@"^VRCollapse[A-Za-z0-9._\-]*\.exe$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex InstallerNamePattern();

    private static readonly Lazy<HttpClient> HttpLazy = new(CreateHttpClient);

    private static HttpClient Http => HttpLazy.Value;

    private static HttpClient CreateHttpClient()
    {
        var http = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd($"VRCollapse/{CurrentVersionText}");
        http.DefaultRequestHeaders.Accept.ParseAdd("application/vnd.github+json");
        return http;
    }

    public static async Task<UpdateCheckResult> CheckAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await Http.GetAsync(LatestReleaseApiUrl, cancellationToken)
                .ConfigureAwait(false);
            if (!response.IsSuccessStatusCode)
                return Failed();

            await using var stream = await response.Content
                .ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
            var root = document.RootElement;

            string tag = root.TryGetProperty("tag_name", out var tagElement)
                ? tagElement.GetString() ?? string.Empty
                : string.Empty;
            if (!TryParseVersion(tag, out var latest))
                return Failed();

            string downloadUrl = FindInstallerUrl(root) ?? GetReleasePageUrl(root);
            var status = latest > CurrentVersion
                ? UpdateCheckStatus.UpdateAvailable
                : UpdateCheckStatus.UpToDate;
            return new UpdateCheckResult(status, latest.ToString(3), downloadUrl);
        }
        // 自分でキャンセルしたときだけ投げ直す。HttpClient のタイムアウトも
        // TaskCanceledException (OperationCanceledException の派生) で来るため、
        // トークン未キャンセルのものは失敗として扱わないと、遅い回線では
        // 失敗表示が出ずにボタンだけ戻る。
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return Failed();
        }
    }

    private static UpdateCheckResult Failed() =>
        new(UpdateCheckStatus.Failed, CurrentVersionText, ReleasesPageUrl);

    private static string? FindInstallerUrl(JsonElement root)
    {
        if (!root.TryGetProperty("assets", out var assets) ||
            assets.ValueKind != JsonValueKind.Array)
            return null;

        // 自分のリポジトリのリリース資産だけを受け付ける。
        string downloadPrefix = $"https://github.com/{Repository}/releases/download/";
        var candidates = new List<(string Name, string Url)>();
        foreach (var asset in assets.EnumerateArray())
        {
            string? name = GetString(asset, "name");
            string? url = GetString(asset, "browser_download_url");
            if (name is null || url is null
                || !InstallerNamePattern().IsMatch(name)
                || !url.StartsWith(downloadPrefix, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            candidates.Add((name, url));
        }

        // "Setup" を含むものを優先 (単体 exe よりインストーラーを選ぶ)。
        return candidates
            .OrderByDescending(candidate => candidate.Name.Contains("Setup", StringComparison.OrdinalIgnoreCase))
            .Select(candidate => candidate.Url)
            .FirstOrDefault();
    }

    private static string GetReleasePageUrl(JsonElement root)
    {
        string? page = GetString(root, "html_url");
        // 自リポジトリ配下のページだけを受け付ける。
        if (page is null || !page.StartsWith($"https://github.com/{Repository}/", StringComparison.OrdinalIgnoreCase))
            return ReleasesPageUrl;
        return page;
    }

    private static string? GetString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out var value) &&
        value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    private static bool TryParseVersion(string tag, out Version version)
    {
        version = new Version(0, 0, 0);
        string text = tag.Trim();
        if (text.StartsWith('v') || text.StartsWith('V'))
            text = text[1..];
        // プレリリース表記（-beta 等）とビルドメタデータは比較対象から外す
        int suffix = text.IndexOfAny(['-', '+']);
        if (suffix >= 0)
            text = text[..suffix];
        if (!Version.TryParse(text, out var parsed))
            return false;
        version = Normalize(parsed);
        return true;
    }

    private static Version Normalize(Version version) =>
        new(version.Major, version.Minor, Math.Max(version.Build, 0));
}

using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace VRCollapse;

internal sealed class VRChatMonitor : IDisposable
{
    // 監視間隔
    private const int PollMilliseconds = 1000;

    // SteamVR起動後の検出期限
    private const int DetectionTimeoutSeconds = 120;

    // ウィンドウ操作用のフラグ (SWP_NOMOVE | SWP_NOZORDER | SWP_NOACTIVATE)
    private const uint WindowPositionFlags = 0x0016;

    // 最小化 (SW_MINIMIZE)
    private const int MinimizeWindow = 6;

    private readonly System.Windows.Forms.Timer timer;

    private bool vrServerWasRunning;
    private bool windowProcessed;
    private DateTime detectionDeadline;

    // スプラッシュウィンドウを処理済みにしないため、同じハンドルが
    // 次の監視タイミングでもメインウィンドウのままか確認してから操作する
    private IntPtr pendingHandle;
    private DateTime pendingSince;

    private bool paused;

    // 一時停止状態。再開時は、未処理なら検出期限を新しく取り直す
    public bool Paused
    {
        get => paused;
        set
        {
            if (paused && !value && !windowProcessed)
            {
                vrServerWasRunning = false;
                pendingHandle = IntPtr.Zero;
            }
            paused = value;
        }
    }

    // 変更するウィンドウサイズ
    public int WindowWidth { get; set; } = 400;
    public int WindowHeight { get; set; } = 300;

    public VRChatMonitor()
    {
        timer = new System.Windows.Forms.Timer
        {
            Interval = PollMilliseconds
        };

        timer.Tick += OnTimerTick;
    }

    // 監視開始
    public void Start()
    {
        timer.Start();
    }

    // 監視終了
    public void Stop()
    {
        timer.Stop();
    }

    // 1秒ごとの監視処理
    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (Paused)
        {
            return;
        }

        try
        {
            Tick();
        }
        catch
        {
            // プロセスが監視の途中で終了した場合などは次のタイミングで再試行する
        }
    }

    private void Tick()
    {
        // SteamVRの起動状態を確認
        bool vrServerRunning = IsProcessRunning("vrserver");

        // SteamVRが新しく起動した場合
        if (vrServerRunning && !vrServerWasRunning)
        {
            detectionDeadline = DateTime.Now.AddSeconds(
                DetectionTimeoutSeconds
            );

            windowProcessed = false;
            pendingHandle = IntPtr.Zero;
        }

        // SteamVRが終了した場合
        if (!vrServerRunning)
        {
            windowProcessed = false;
            pendingHandle = IntPtr.Zero;
        }

        vrServerWasRunning = vrServerRunning;

        // SteamVRが起動していない、または処理済みなら終了
        if (!vrServerRunning || windowProcessed)
        {
            return;
        }

        // 検出期限を過ぎていたら終了
        if (DateTime.Now > detectionDeadline)
        {
            return;
        }

        // VRChatのウィンドウを探す
        IntPtr hWnd = FindVRChatWindow();
        if (hWnd == IntPtr.Zero)
        {
            pendingHandle = IntPtr.Zero;
            return;
        }

        // 同じハンドルが安定してから操作する（スプラッシュ対策）
        if (pendingHandle != hWnd)
        {
            pendingHandle = hWnd;
            pendingSince = DateTime.Now;
            return;
        }

        if (DateTime.Now - pendingSince < TimeSpan.FromMilliseconds(900))
        {
            return;
        }

        // ウィンドウサイズを変更。失敗した場合は処理済みにせず次回再試行する
        bool resized = NativeMethods.SetWindowPos(
            hWnd,
            IntPtr.Zero,
            0,
            0,
            WindowWidth,
            WindowHeight,
            WindowPositionFlags
        );

        if (!resized)
        {
            return;
        }

        // ウィンドウを最小化。失敗した場合は次回再試行する
        bool minimized = NativeMethods.ShowWindowAsync(
            hWnd,
            MinimizeWindow
        );

        if (!minimized)
        {
            return;
        }

        // 処理済みにする
        windowProcessed = true;
        pendingHandle = IntPtr.Zero;
    }

    private static IntPtr FindVRChatWindow()
    {
        Process[] processes = Process.GetProcessesByName("VRChat");

        try
        {
            foreach (Process process in processes)
            {
                IntPtr hWnd;
                try
                {
                    hWnd = process.MainWindowHandle;
                }
                catch
                {
                    continue;
                }

                if (hWnd == IntPtr.Zero)
                {
                    continue;
                }

                if (!NativeMethods.IsWindowVisible(hWnd))
                {
                    continue;
                }

                return hWnd;
            }

            return IntPtr.Zero;
        }
        finally
        {
            foreach (Process process in processes)
            {
                process.Dispose();
            }
        }
    }

    // 指定した名前のプロセスが存在するか確認
    private static bool IsProcessRunning(string processName)
    {
        Process[] processes = Process.GetProcessesByName(processName);

        try
        {
            return processes.Length > 0;
        }
        finally
        {
            foreach (Process process in processes)
            {
                process.Dispose();
            }
        }
    }

    // リソース解放
    public void Dispose()
    {
        timer.Stop();
        timer.Dispose();
    }
}

namespace VRCollapse;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        // 多重起動防止: 既に起動している場合は何もせず終了する
        using var mutex = new Mutex(
            initiallyOwned: true,
            name: "VRCollapse.SingleInstance",
            createdNew: out bool createdNew);

        if (!createdNew)
        {
            return;
        }

        ApplicationConfiguration.Initialize();

        Application.Run(new MainForm());
    }
}

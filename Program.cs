namespace taiVideo;

/// <summary>
/// Entry point cho ứng dụng Video Downloader.
/// </summary>
static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Views.MainForm());
    }
}

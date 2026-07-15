using taiVideo.Models;
using taiVideo.Services;

namespace taiVideo.Controllers;

/// <summary>
/// Controller xử lý logic giữa giao diện (View) và các service (PlatformDetector, YtDlpService).
/// </summary>
public class DownloadController
{
    private readonly PlatformDetector _platformDetector;
    private readonly YtDlpService _ytDlpService;
    
    public DownloadTask CurrentTask { get; private set; }

    public event Action<PlatformInfo>? OnPlatformDetected;
    public event Action<VideoInfo?>? OnVideoInfoFetched;
    public event Action<List<PlaylistItem>?>? OnPlaylistInfoFetched;
    public event Action<string>? OnError;

    public DownloadController(YtDlpService ytDlpService, PlatformDetector platformDetector)
    {
        _ytDlpService = ytDlpService;
        _platformDetector = platformDetector;
        CurrentTask = new DownloadTask();
    }

    /// <summary>
    /// Xử lý khi user dán URL vào textbox.
    /// Nhận diện nền tảng và tự động fetch thông tin video.
    /// </summary>
    public async Task HandleUrlPastedAsync(string url, string rawCookie = "")
    {
        if (string.IsNullOrWhiteSpace(url)) return;

        CurrentTask.Url = url;

        // 1. Nhận diện nền tảng
        var platform = _platformDetector.Detect(url);
        CurrentTask.Platform = platform;
        OnPlatformDetected?.Invoke(platform);

        // Nếu chưa tải xong yt-dlp, không fetch info được
        if (!_ytDlpService.AreDependenciesReady()) return;

        // 2. Kiểm tra có phải playlist không
        if (platform.IsPlaylist)
        {
            try
            {
                var items = await _ytDlpService.GetPlaylistEntriesAsync(url, rawCookie);
                OnPlaylistInfoFetched?.Invoke(items);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Lỗi lấy playlist: {ex.Message}");
                OnPlaylistInfoFetched?.Invoke(null);
            }
        }
        else
        {
            // Lấy thông tin video đơn
            try
            {
                var info = await _ytDlpService.GetVideoInfoAsync(url, rawCookie);
                CurrentTask.VideoInfo = info;
                OnVideoInfoFetched?.Invoke(info);
            }
            catch (Exception ex)
            {
                OnError?.Invoke($"Không thể lấy thông tin video: {ex.Message}");
                OnVideoInfoFetched?.Invoke(null);
            }
        }
    }

    /// <summary>
    /// Bắt đầu tiến trình tải.
    /// </summary>
    public async Task StartDownloadAsync(DownloadFormat format, string quality, string outputDir, string rawCookie = "")
    {
        if (string.IsNullOrWhiteSpace(CurrentTask.Url))
        {
            OnError?.Invoke("Vui lòng nhập URL video.");
            return;
        }

        if (string.IsNullOrWhiteSpace(outputDir))
        {
            OnError?.Invoke("Vui lòng chọn thư mục lưu file.");
            return;
        }

        CurrentTask.Format = format;
        CurrentTask.Quality = quality;
        CurrentTask.OutputDirectory = outputDir;
        CurrentTask.Status = DownloadStatus.Downloading;

        try
        {
            await _ytDlpService.DownloadAsync(CurrentTask, rawCookie);
        }
        catch (Exception ex)
        {
            OnError?.Invoke($"Lỗi trong quá trình tải: {ex.Message}");
            CurrentTask.Status = DownloadStatus.Failed;
        }
    }

    /// <summary>
    /// Hủy tiến trình tải đang chạy.
    /// </summary>
    public void CancelDownload()
    {
        if (CurrentTask.Status == DownloadStatus.Downloading || CurrentTask.Status == DownloadStatus.Processing)
        {
            _ytDlpService.CancelDownload();
        }
    }
}

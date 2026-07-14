namespace taiVideo.Models;

/// <summary>
/// Thông tin về một tác vụ tải video.
/// </summary>
public class DownloadTask
{
    /// <summary>URL video cần tải</summary>
    public string Url { get; set; } = "";

    /// <summary>Định dạng output mong muốn</summary>
    public DownloadFormat Format { get; set; } = DownloadFormat.MP4;

    /// <summary>Chất lượng mong muốn (best, 1080, 720, 480, 360)</summary>
    public string Quality { get; set; } = "best";

    /// <summary>Thư mục lưu file output</summary>
    public string OutputDirectory { get; set; } = "";

    /// <summary>Thông tin nền tảng đã nhận diện</summary>
    public PlatformInfo? Platform { get; set; }

    /// <summary>Thông tin video đã lấy</summary>
    public VideoInfo? VideoInfo { get; set; }

    /// <summary>Trạng thái hiện tại</summary>
    public DownloadStatus Status { get; set; } = DownloadStatus.Pending;

    /// <summary>Tiến trình tải (0-100)</summary>
    public double Progress { get; set; }

    /// <summary>Tốc độ tải hiện tại</summary>
    public string Speed { get; set; } = "";

    /// <summary>Thời gian còn lại ước tính</summary>
    public string ETA { get; set; } = "";

    /// <summary>Đường dẫn file output sau khi tải xong</summary>
    public string OutputFilePath { get; set; } = "";
}

/// <summary>
/// Định dạng output.
/// </summary>
public enum DownloadFormat
{
    /// <summary>Video MP4</summary>
    MP4,
    /// <summary>Video WEBM</summary>
    WEBM,
    /// <summary>Audio MP3</summary>
    MP3,
    /// <summary>Audio M4A</summary>
    M4A
}

/// <summary>
/// Trạng thái của tác vụ tải.
/// </summary>
public enum DownloadStatus
{
    /// <summary>Đang chờ</summary>
    Pending,
    /// <summary>Đang lấy thông tin video</summary>
    FetchingInfo,
    /// <summary>Đang tải</summary>
    Downloading,
    /// <summary>Đang xử lý (merge, convert...)</summary>
    Processing,
    /// <summary>Hoàn tất</summary>
    Completed,
    /// <summary>Lỗi</summary>
    Failed,
    /// <summary>Đã hủy</summary>
    Cancelled
}

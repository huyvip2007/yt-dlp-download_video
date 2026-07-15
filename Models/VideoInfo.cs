namespace taiVideo.Models;

/// <summary>
/// Thông tin chi tiết về video lấy từ yt-dlp --dump-json.
/// </summary>
public class VideoInfo
{
    /// <summary>Tiêu đề video</summary>
    public string Title { get; set; } = "";

    /// <summary>Thời lượng video (đã format: "5:30")</summary>
    public string Duration { get; set; } = "";

    /// <summary>Thời lượng video tính bằng giây</summary>
    public double DurationSeconds { get; set; }

    /// <summary>Tên người đăng / kênh</summary>
    public string Uploader { get; set; } = "";

    /// <summary>URL thumbnail</summary>
    public string ThumbnailUrl { get; set; } = "";

    /// <summary>Mô tả video</summary>
    public string Description { get; set; } = "";

    /// <summary>Danh sách các định dạng có sẵn</summary>
    public List<FormatOption> AvailableFormats { get; set; } = new();

    /// <summary>Là playlist hay không (dùng cho yt-dlp)</summary>
    public bool IsPlaylist { get; set; } = false;
}

/// <summary>
/// Một tùy chọn định dạng có sẵn cho video.
/// </summary>
public class FormatOption
{
    /// <summary>ID định dạng (yt-dlp format code)</summary>
    public string FormatId { get; set; } = "";

    /// <summary>Phần mở rộng file (mp4, webm...)</summary>
    public string Extension { get; set; } = "";

    /// <summary>Chiều cao video (null nếu audio-only)</summary>
    public int? Height { get; set; }

    /// <summary>Mô tả hiển thị cho user (vd: "720p MP4")</summary>
    public string DisplayName { get; set; } = "";

    /// <summary>Kích thước file ước tính (bytes)</summary>
    public long? FileSize { get; set; }

    /// <summary>Là audio-only hay không</summary>
    public bool IsAudioOnly { get; set; }
}

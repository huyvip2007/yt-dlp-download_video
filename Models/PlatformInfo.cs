namespace taiVideo.Models;

/// <summary>
/// Thông tin về nền tảng video đã nhận diện từ URL.
/// </summary>
public class PlatformInfo
{
    /// <summary>Tên nền tảng (YouTube, TikTok, Facebook...)</summary>
    public string Name { get; set; } = "Website khác";

    /// <summary>Icon emoji đại diện</summary>
    public string Icon { get; set; } = "🌐";

    /// <summary>Màu badge đại diện cho nền tảng</summary>
    public Color BadgeColor { get; set; } = Color.FromArgb(102, 102, 102);

    /// <summary>Màu chữ trên badge</summary>
    public Color TextColor { get; set; } = Color.White;

    /// <summary>Danh sách domain thuộc nền tảng này</summary>
    public string[] Domains { get; set; } = Array.Empty<string>();

    /// <summary>Nền tảng có hỗ trợ chọn chất lượng không</summary>
    public bool SupportsQualitySelection { get; set; } = true;

    /// <summary>Nền tảng chủ yếu là audio (SoundCloud...)</summary>
    public bool IsAudioPlatform { get; set; } = false;

    /// <summary>URL có phải là Playlist/Kênh không</summary>
    public bool IsPlaylist { get; set; } = false;
}

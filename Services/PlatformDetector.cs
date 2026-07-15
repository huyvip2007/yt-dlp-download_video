using taiVideo.Models;

namespace taiVideo.Services;

/// <summary>
/// Service nhận diện nền tảng video từ URL.
/// Phân tích domain của URL và match với danh sách nền tảng đã biết.
/// </summary>
public class PlatformDetector
{
    /// <summary>
    /// Danh sách các nền tảng được hỗ trợ nhận diện.
    /// yt-dlp hỗ trợ hàng nghìn trang, đây chỉ là các nền tảng phổ biến nhất
    /// để hiển thị badge. Các trang khác vẫn tải được bình thường.
    /// </summary>
    private static readonly List<PlatformInfo> KnownPlatforms = new()
    {
        new PlatformInfo
        {
            Name = "YouTube",
            Icon = "▶",
            BadgeColor = Color.FromArgb(255, 0, 0),
            TextColor = Color.White,
            Domains = new[] { "youtube.com", "youtu.be", "m.youtube.com", "music.youtube.com", "www.youtube.com" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "TikTok",
            Icon = "♪",
            BadgeColor = Color.FromArgb(0, 0, 0),
            TextColor = Color.White,
            Domains = new[] { "tiktok.com", "www.tiktok.com", "vm.tiktok.com", "vt.tiktok.com" },
            SupportsQualitySelection = false
        },
        new PlatformInfo
        {
            Name = "Facebook",
            Icon = "f",
            BadgeColor = Color.FromArgb(24, 119, 242),
            TextColor = Color.White,
            Domains = new[] { "facebook.com", "www.facebook.com", "m.facebook.com", "fb.watch", "fb.com", "www.fb.com" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "Instagram",
            Icon = "📷",
            BadgeColor = Color.FromArgb(228, 64, 95),
            TextColor = Color.White,
            Domains = new[] { "instagram.com", "www.instagram.com" },
            SupportsQualitySelection = false
        },
        new PlatformInfo
        {
            Name = "Twitter / X",
            Icon = "𝕏",
            BadgeColor = Color.FromArgb(29, 161, 242),
            TextColor = Color.White,
            Domains = new[] { "twitter.com", "www.twitter.com", "x.com", "www.x.com", "mobile.twitter.com" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "Vimeo",
            Icon = "▷",
            BadgeColor = Color.FromArgb(26, 183, 234),
            TextColor = Color.White,
            Domains = new[] { "vimeo.com", "www.vimeo.com", "player.vimeo.com" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "Dailymotion",
            Icon = "▶",
            BadgeColor = Color.FromArgb(0, 102, 220),
            TextColor = Color.White,
            Domains = new[] { "dailymotion.com", "www.dailymotion.com", "dai.ly" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "Twitch",
            Icon = "🎮",
            BadgeColor = Color.FromArgb(145, 70, 255),
            TextColor = Color.White,
            Domains = new[] { "twitch.tv", "www.twitch.tv", "clips.twitch.tv", "m.twitch.tv" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "SoundCloud",
            Icon = "☁",
            BadgeColor = Color.FromArgb(255, 85, 0),
            TextColor = Color.White,
            Domains = new[] { "soundcloud.com", "www.soundcloud.com", "m.soundcloud.com" },
            SupportsQualitySelection = false,
            IsAudioPlatform = true
        },
        new PlatformInfo
        {
            Name = "Bilibili",
            Icon = "▶",
            BadgeColor = Color.FromArgb(0, 161, 214),
            TextColor = Color.White,
            Domains = new[] { "bilibili.com", "www.bilibili.com", "b23.tv" },
            SupportsQualitySelection = true
        },
        new PlatformInfo
        {
            Name = "Reddit",
            Icon = "🔴",
            BadgeColor = Color.FromArgb(255, 69, 0),
            TextColor = Color.White,
            Domains = new[] { "reddit.com", "www.reddit.com", "old.reddit.com", "v.redd.it" },
            SupportsQualitySelection = false
        },
        new PlatformInfo
        {
            Name = "Pinterest",
            Icon = "📌",
            BadgeColor = Color.FromArgb(230, 0, 35),
            TextColor = Color.White,
            Domains = new[] { "pinterest.com", "www.pinterest.com", "pin.it" },
            SupportsQualitySelection = false
        },
        new PlatformInfo
        {
            Name = "Threads",
            Icon = "@",
            BadgeColor = Color.FromArgb(0, 0, 0),
            TextColor = Color.White,
            Domains = new[] { "threads.net", "www.threads.net" },
            SupportsQualitySelection = false
        }
    };

    /// <summary>
    /// Nhận diện nền tảng từ URL.
    /// </summary>
    /// <param name="url">URL cần nhận diện</param>
    /// <returns>PlatformInfo nếu nhận diện được, hoặc platform mặc định "Website khác"</returns>
    public PlatformInfo Detect(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return GetDefaultPlatform();
        }

        string? host = ExtractHost(url);
        if (host == null)
        {
            return GetDefaultPlatform();
        }

        PlatformInfo? matchedPlatform = null;
        
        // Tìm nền tảng khớp với domain
        foreach (var platform in KnownPlatforms)
        {
            foreach (var domain in platform.Domains)
            {
                if (host.Equals(domain, StringComparison.OrdinalIgnoreCase) ||
                    host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase))
                {
                    matchedPlatform = platform;
                    break;
                }
            }
            if (matchedPlatform != null) break;
        }

        if (matchedPlatform == null)
        {
            matchedPlatform = GetDefaultPlatform();
        }

        // Tạo bản copy để không thay đổi KnownPlatforms
        var result = new PlatformInfo
        {
            Name = matchedPlatform.Name,
            Icon = matchedPlatform.Icon,
            BadgeColor = matchedPlatform.BadgeColor,
            TextColor = matchedPlatform.TextColor,
            Domains = matchedPlatform.Domains,
            SupportsQualitySelection = matchedPlatform.SupportsQualitySelection,
            IsAudioPlatform = matchedPlatform.IsAudioPlatform,
            IsPlaylist = false
        };

        // Nhận diện playlist / channel
        string lowerUrl = url.ToLowerInvariant();
        if (lowerUrl.Contains("list=") || lowerUrl.Contains("/playlist") || lowerUrl.Contains("/channel/") || lowerUrl.Contains("/c/") || lowerUrl.Contains("/user/") || lowerUrl.Contains("space.bilibili.com"))
        {
            result.IsPlaylist = true;
        }

        return result;
    }

    /// <summary>
    /// Trích xuất hostname từ URL.
    /// </summary>
    private string? ExtractHost(string url)
    {
        try
        {
            // Thêm scheme nếu thiếu để Uri parse được
            if (!url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            var uri = new Uri(url);
            return uri.Host.ToLowerInvariant();
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Trả về platform mặc định cho các trang không nhận diện được.
    /// </summary>
    public static PlatformInfo GetDefaultPlatform()
    {
        return new PlatformInfo
        {
            Name = "Website khác",
            Icon = "🌐",
            BadgeColor = Color.FromArgb(102, 102, 102),
            TextColor = Color.White,
            Domains = Array.Empty<string>(),
            SupportsQualitySelection = true
        };
    }

    /// <summary>
    /// Lấy danh sách tất cả các nền tảng đã biết (dùng cho test).
    /// </summary>
    public static IReadOnlyList<PlatformInfo> GetKnownPlatforms() => KnownPlatforms.AsReadOnly();
}

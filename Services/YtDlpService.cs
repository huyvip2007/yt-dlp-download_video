using System.Diagnostics;
using System.IO.Compression;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using taiVideo.Models;

namespace taiVideo.Services;

/// <summary>
/// Service quản lý yt-dlp.exe: tải dependencies, lấy thông tin video, tải video.
/// Đây là lớp trung gian giữa app và yt-dlp command-line tool.
/// </summary>
public class YtDlpService : IDisposable
{
    private readonly string _appDataDir;
    private readonly HttpClient _httpClient;
    private Process? _currentProcess;
    private CancellationTokenSource? _cts;

    /// <summary>Đường dẫn tới yt-dlp.exe</summary>
    public string YtDlpPath => Path.Combine(_appDataDir, "yt-dlp.exe");

    /// <summary>Đường dẫn tới ffmpeg.exe</summary>
    public string FfmpegPath => Path.Combine(_appDataDir, "ffmpeg.exe");

    /// <summary>Đường dẫn tới ffprobe.exe</summary>
    public string FfprobePath => Path.Combine(_appDataDir, "ffprobe.exe");

    // === Events ===

    /// <summary>Tiến trình tải thay đổi (percent, speed, eta)</summary>
    public event Action<double, string, string>? ProgressChanged;

    /// <summary>Có dòng log mới từ yt-dlp</summary>
    public event Action<string>? LogOutput;

    /// <summary>Trạng thái thay đổi (dùng cho status bar)</summary>
    public event Action<string>? StatusChanged;

    /// <summary>Tiến trình tải dependency (dùng cho lần đầu chạy)</summary>
    public event Action<string, int>? DependencyDownloadProgress;

    public YtDlpService()
    {
        // Lưu dependencies vào AppData để không cần quyền admin
        _appDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "taiVideo");

        Directory.CreateDirectory(_appDataDir);

        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("taiVideo/1.0");
    }

    public string DenoPath => Path.Combine(_appDataDir, "deno.exe");

    /// <summary>
    /// Kiểm tra và tải yt-dlp.exe, ffmpeg.exe và deno.exe nếu chưa có.
    /// Gọi khi app khởi động lần đầu.
    /// </summary>
    public async Task EnsureDependenciesAsync(CancellationToken ct = default)
    {
        if (!File.Exists(YtDlpPath))
        {
            StatusChanged?.Invoke("Đang tải yt-dlp.exe...");
            LogOutput?.Invoke("⬇ Đang tải yt-dlp.exe từ GitHub...");
            await DownloadYtDlpAsync(ct);
            LogOutput?.Invoke("✅ Đã tải yt-dlp.exe thành công!");
        }

        if (!File.Exists(FfmpegPath))
        {
            StatusChanged?.Invoke("Đang tải ffmpeg.exe...");
            LogOutput?.Invoke("⬇ Đang tải ffmpeg từ GitHub (có thể mất vài phút)...");
            await DownloadFfmpegAsync(ct);
            LogOutput?.Invoke("✅ Đã tải ffmpeg.exe thành công!");
        }

        if (!File.Exists(DenoPath))
        {
            StatusChanged?.Invoke("Đang tải Deno (JS Runtime)...");
            LogOutput?.Invoke("⬇ Đang tải Deno (JS Runtime cho Youtube)...");
            await DownloadDenoAsync(ct);
            LogOutput?.Invoke("✅ Đã tải Deno thành công!");
        }

        StatusChanged?.Invoke("Sẵn sàng");
    }

    /// <summary>
    /// Kiểm tra xem dependencies đã có chưa.
    /// </summary>
    public bool AreDependenciesReady()
    {
        return File.Exists(YtDlpPath) && File.Exists(FfmpegPath) && File.Exists(DenoPath);
    }

    /// <summary>
    /// Tải yt-dlp.exe từ GitHub releases.
    /// </summary>
    private async Task DownloadYtDlpAsync(CancellationToken ct)
    {
        const string url = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp.exe";
        await DownloadFileAsync(url, YtDlpPath, "yt-dlp.exe", ct);
    }

    /// <summary>
    /// Tải ffmpeg từ GitHub (BtbN builds), giải nén lấy ffmpeg.exe + ffprobe.exe.
    /// </summary>
    private async Task DownloadFfmpegAsync(CancellationToken ct)
    {
        const string url = "https://github.com/BtbN/FFmpeg-Builds/releases/download/latest/ffmpeg-master-latest-win64-gpl.zip";
        string zipPath = Path.Combine(_appDataDir, "ffmpeg.zip");

        try
        {
            // Tải file zip
            await DownloadFileAsync(url, zipPath, "ffmpeg.zip", ct);

            StatusChanged?.Invoke("Đang giải nén ffmpeg...");
            LogOutput?.Invoke("📦 Đang giải nén ffmpeg...");

            // Giải nén và lấy ffmpeg.exe + ffprobe.exe
            using (var archive = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in archive.Entries)
                {
                    string name = entry.Name.ToLowerInvariant();
                    if (name == "ffmpeg.exe" || name == "ffprobe.exe")
                    {
                        string destPath = Path.Combine(_appDataDir, entry.Name);
                        entry.ExtractToFile(destPath, overwrite: true);
                        LogOutput?.Invoke($"  ✅ Đã giải nén: {entry.Name}");
                    }
                }
            }
        }
        finally
        {
            // Xóa file zip tạm
            if (File.Exists(zipPath))
            {
                try { File.Delete(zipPath); } catch { }
            }
        }
    }

    /// <summary>
    /// Tải Deno từ GitHub, giải nén lấy deno.exe.
    /// </summary>
    private async Task DownloadDenoAsync(CancellationToken ct)
    {
        const string url = "https://github.com/denoland/deno/releases/latest/download/deno-x86_64-pc-windows-msvc.zip";
        string zipPath = Path.Combine(_appDataDir, "deno.zip");

        try
        {
            await DownloadFileAsync(url, zipPath, "deno.zip", ct);

            StatusChanged?.Invoke("Đang giải nén Deno...");
            LogOutput?.Invoke("📦 Đang giải nén Deno...");

            using (var archive = ZipFile.OpenRead(zipPath))
            {
                foreach (var entry in archive.Entries)
                {
                    string name = entry.Name.ToLowerInvariant();
                    if (name == "deno.exe")
                    {
                        string destPath = Path.Combine(_appDataDir, entry.Name);
                        entry.ExtractToFile(destPath, overwrite: true);
                        LogOutput?.Invoke($"  ✅ Đã giải nén: {entry.Name}");
                    }
                }
            }
        }
        finally
        {
            if (File.Exists(zipPath))
            {
                try { File.Delete(zipPath); } catch { }
            }
        }
    }

    /// <summary>
    /// Tải file từ URL với progress tracking.
    /// </summary>
    private async Task DownloadFileAsync(string url, string destPath, string displayName, CancellationToken ct)
    {
        using var response = await _httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();

        long? totalBytes = response.Content.Headers.ContentLength;
        long downloadedBytes = 0;

        using var contentStream = await response.Content.ReadAsStreamAsync(ct);
        using var fileStream = new FileStream(destPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);

        var buffer = new byte[8192];
        int bytesRead;

        while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, ct)) > 0)
        {
            await fileStream.WriteAsync(buffer, 0, bytesRead, ct);
            downloadedBytes += bytesRead;

            if (totalBytes.HasValue && totalBytes.Value > 0)
            {
                int percent = (int)(downloadedBytes * 100 / totalBytes.Value);
                string sizeMB = $"{downloadedBytes / 1024.0 / 1024.0:F1}MB / {totalBytes.Value / 1024.0 / 1024.0:F1}MB";
                DependencyDownloadProgress?.Invoke($"Đang tải {displayName}: {sizeMB}", percent);
            }
        }
    }

    private string PrepareCookieArgument(string url, string rawCookie)
    {
        if (string.IsNullOrWhiteSpace(rawCookie)) return "";
        try
        {
            var uri = new Uri(url);
            string domain = "." + uri.Host.Replace("www.", "");
            string cookieFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "temp_cookies.txt");
            
            var lines = new List<string> { "# Netscape HTTP Cookie File", "" };
            var parts = rawCookie.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var kv = part.Split(new[] { '=' }, 2);
                if (kv.Length == 2)
                {
                    string name = kv[0].Trim();
                    string value = kv[1].Trim();
                    lines.Add($"{domain}\tTRUE\t/\tFALSE\t0\t{name}\t{value}");
                }
            }
            File.WriteAllLines(cookieFile, lines);
            return $"--cookies \"{cookieFile}\"";
        }
        catch
        {
            return "";
        }
    }

    /// <summary>
    /// Quét các video trong 1 playlist/kênh bằng yt-dlp --flat-playlist.
    /// </summary>
    public async Task<List<PlaylistItem>> GetPlaylistEntriesAsync(string url, string rawCookie = "", CancellationToken ct = default)
    {
        string cookieArg = PrepareCookieArgument(url, rawCookie);
        string ua = "--user-agent \"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36\"";
        var items = new List<PlaylistItem>();
        var args = $"--js-runtimes \"deno:{DenoPath}\" {cookieArg} {ua} --yes-playlist --flat-playlist --dump-json \"{url}\"";
        
        var psi = new ProcessStartInfo
        {
            FileName = YtDlpPath,
            Arguments = args,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8
        };

        using var process = new Process { StartInfo = psi };
        process.Start();

        // Bắt error
        string lastError = "";
        process.ErrorDataReceived += (s, e) => 
        {
            if (!string.IsNullOrEmpty(e.Data)) lastError = e.Data;
        };
        process.BeginErrorReadLine();

        using var reader = process.StandardOutput;
        while (!reader.EndOfStream)
        {
            if (ct.IsCancellationRequested) break;
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            try
            {
                using var doc = JsonDocument.Parse(line);
                var root = doc.RootElement;
                string vId = root.GetProperty("id").GetString() ?? "";
                string vUrl = root.GetProperty("url").GetString() ?? "";
                string vTitle = root.GetProperty("title").GetString() ?? "Không rõ tiêu đề";
                
                if (!string.IsNullOrEmpty(vId))
                {
                    if (string.IsNullOrEmpty(vUrl)) vUrl = $"https://www.youtube.com/watch?v={vId}";
                    items.Add(new PlaylistItem { Id = vId, Title = vTitle, Url = vUrl });
                }
            }
            catch { }
        }

        await process.WaitForExitAsync(ct);
        if (process.ExitCode != 0 && items.Count == 0)
        {
            LogOutput?.Invoke($"⚠ Lỗi tải playlist: {lastError}");
        }
        return items;
    }

    /// <summary>
    /// Lấy thông tin video từ URL (tiêu đề, thời lượng, format...).
    /// Chạy: yt-dlp --dump-json --no-download URL
    /// </summary>
    public async Task<VideoInfo?> GetVideoInfoAsync(string url, string rawCookie = "", CancellationToken ct = default)
    {
        string cookieArg = PrepareCookieArgument(url, rawCookie);
        string ua = "--user-agent \"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36\"";
        var args = $"--js-runtimes \"deno:{DenoPath}\" {cookieArg} {ua} --dump-json --no-download \"{url}\"";
        string output = "";
        string errorOutput = "";

        var psi = new ProcessStartInfo
        {
            FileName = YtDlpPath,
            Arguments = args,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8
        };

        // Chỉ định ffmpeg location
        psi.Environment["FFMPEG_PATH"] = FfmpegPath;

        using var process = new Process { StartInfo = psi };
        process.Start();

        // Đọc toàn bộ output
        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        // Chờ process kết thúc hoặc bị cancel
        using var registration = ct.Register(() =>
        {
            try { process.Kill(entireProcessTree: true); } catch { }
        });

        output = await outputTask;
        errorOutput = await errorTask;
        await process.WaitForExitAsync(ct);

        if (process.ExitCode != 0 || string.IsNullOrWhiteSpace(output))
        {
            LogOutput?.Invoke($"⚠ Lỗi lấy thông tin: {errorOutput}");
            return null;
        }

        return ParseVideoInfo(output);
    }

    /// <summary>
    /// Parse JSON output từ yt-dlp --dump-json thành VideoInfo.
    /// </summary>
    private VideoInfo ParseVideoInfo(string json)
    {
        var info = new VideoInfo();

        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            info.Title = GetJsonString(root, "title") ?? "Không rõ tiêu đề";
            info.Uploader = GetJsonString(root, "uploader") ??
                            GetJsonString(root, "channel") ?? "Không rõ";
            info.ThumbnailUrl = GetJsonString(root, "thumbnail") ?? "";
            info.Description = GetJsonString(root, "description") ?? "";

            // Parse duration
            if (root.TryGetProperty("duration", out var durationEl) && durationEl.ValueKind == JsonValueKind.Number)
            {
                info.DurationSeconds = durationEl.GetDouble();
                var ts = TimeSpan.FromSeconds(info.DurationSeconds);
                info.Duration = ts.Hours > 0
                    ? $"{ts.Hours}:{ts.Minutes:D2}:{ts.Seconds:D2}"
                    : $"{ts.Minutes}:{ts.Seconds:D2}";
            }

            // Parse available formats
            if (root.TryGetProperty("formats", out var formatsEl) && formatsEl.ValueKind == JsonValueKind.Array)
            {
                var seenHeights = new HashSet<int>();

                foreach (var fmt in formatsEl.EnumerateArray())
                {
                    var ext = GetJsonString(fmt, "ext") ?? "";
                    var vcodec = GetJsonString(fmt, "vcodec") ?? "none";
                    var acodec = GetJsonString(fmt, "acodec") ?? "none";

                    int? height = null;
                    if (fmt.TryGetProperty("height", out var hEl) && hEl.ValueKind == JsonValueKind.Number)
                    {
                        height = hEl.GetInt32();
                    }

                    bool isAudioOnly = vcodec == "none" && acodec != "none";
                    bool isVideoOnly = vcodec != "none" && acodec == "none";

                    // Chỉ lấy các format video có chiều cao xác định, loại bỏ trùng
                    if (height.HasValue && height.Value > 0 && !isAudioOnly && !seenHeights.Contains(height.Value))
                    {
                        seenHeights.Add(height.Value);
                        info.AvailableFormats.Add(new FormatOption
                        {
                            FormatId = GetJsonString(fmt, "format_id") ?? "",
                            Extension = ext,
                            Height = height,
                            DisplayName = $"{height}p",
                            IsAudioOnly = false
                        });
                    }
                }

                // Sắp xếp theo chiều cao giảm dần
                info.AvailableFormats = info.AvailableFormats
                    .OrderByDescending(f => f.Height)
                    .ToList();
            }
        }
        catch (Exception ex)
        {
            LogOutput?.Invoke($"⚠ Lỗi parse video info: {ex.Message}");
        }

        return info;
    }

    /// <summary>
    /// Tải video với các tùy chọn đã chọn.
    /// </summary>
    public async Task DownloadAsync(DownloadTask task, string rawCookie = "", CancellationToken ct = default)
    {
        _cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        string cookieArg = PrepareCookieArgument(task.Url, rawCookie);
        string args = BuildDownloadArguments(task) + " " + cookieArg;

        LogOutput?.Invoke($"▶ Bắt đầu tải: {task.Url}");
        LogOutput?.Invoke($"  Định dạng: {task.Format} | Chất lượng: {task.Quality}");
        LogOutput?.Invoke($"  Lưu vào: {task.OutputDirectory}");
        LogOutput?.Invoke($"  Lệnh: yt-dlp {args}");
        LogOutput?.Invoke("─────────────────────────────────────");

        var psi = new ProcessStartInfo
        {
            FileName = YtDlpPath,
            Arguments = args,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8
        };

        _currentProcess = new Process { StartInfo = psi };
        _currentProcess.Start();

        // Đọc stdout (progress) và stderr (errors) async
        var stdoutTask = ReadOutputAsync(_currentProcess.StandardOutput, _cts.Token);
        var stderrTask = ReadErrorAsync(_currentProcess.StandardError, _cts.Token);

        using var registration = _cts.Token.Register(() =>
        {
            try { _currentProcess?.Kill(entireProcessTree: true); } catch { }
        });

        await Task.WhenAll(stdoutTask, stderrTask);
        await _currentProcess.WaitForExitAsync(_cts.Token);

        if (_cts.Token.IsCancellationRequested)
        {
            task.Status = DownloadStatus.Cancelled;
            LogOutput?.Invoke("⛔ Đã hủy tải.");
        }
        else if (_currentProcess.ExitCode == 0)
        {
            task.Status = DownloadStatus.Completed;
            task.Progress = 100;
            ProgressChanged?.Invoke(100, "", "");
            LogOutput?.Invoke("─────────────────────────────────────");
            LogOutput?.Invoke("✅ Tải thành công!");
        }
        else
        {
            task.Status = DownloadStatus.Failed;
            LogOutput?.Invoke("─────────────────────────────────────");
            LogOutput?.Invoke("❌ Tải thất bại! Kiểm tra log để biết chi tiết.");
        }

        _currentProcess = null;
    }

    /// <summary>
    /// Hủy tải hiện tại.
    /// </summary>
    public void CancelDownload()
    {
        _cts?.Cancel();
        try { _currentProcess?.Kill(entireProcessTree: true); } catch { }
    }

    /// <summary>
    /// Build arguments cho yt-dlp dựa trên DownloadTask.
    /// </summary>
    private string BuildDownloadArguments(DownloadTask task)
    {
        var args = new List<string>();

        // ffmpeg location
        args.Add($"--ffmpeg-location \"{Path.GetDirectoryName(FfmpegPath)}\"");

        // Output template
        args.Add($"-o \"{Path.Combine(task.OutputDirectory, "%(title)s.%(ext)s")}\"");

        // Progress: mỗi update trên một dòng mới
        args.Add("--newline");

        // Không ghi đè file đã có
        args.Add("--no-overwrites");

        // JS Runtime
        args.Add($"--js-runtimes \"deno:{DenoPath}\"");

        // User Agent chống Bilibili WAF
        args.Add("--user-agent \"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/126.0.0.0 Safari/537.36\"");

        // Tắt cảnh báo để log UI sạch hơn
        args.Add("--no-warnings");

        switch (task.Format)
        {
            case DownloadFormat.MP3:
                args.Add("-x --audio-format mp3 --audio-quality 0");
                break;

            case DownloadFormat.M4A:
                args.Add("-x --audio-format m4a --audio-quality 0");
                break;

            case DownloadFormat.WEBM:
                if (task.Quality != "best")
                {
                    args.Add($"-f \"bestvideo[height<={task.Quality}]+bestaudio/best[height<={task.Quality}]\"");
                }
                else
                {
                    args.Add("-f \"bestvideo+bestaudio/best\"");
                }
                args.Add("--merge-output-format webm");
                break;

            case DownloadFormat.MP4:
            default:
                if (task.Quality != "best")
                {
                    args.Add($"-f \"bestvideo[height<={task.Quality}][ext=mp4]+bestaudio[ext=m4a]/bestvideo[height<={task.Quality}]+bestaudio/best[height<={task.Quality}]\"");
                }
                else
                {
                    args.Add("-f \"bestvideo[ext=mp4]+bestaudio[ext=m4a]/bestvideo+bestaudio/best\"");
                }
                args.Add("--merge-output-format mp4");
                break;
        }

        // URL
        args.Add($"\"{task.Url}\"");

        return string.Join(" ", args);
    }

    /// <summary>
    /// Đọc stdout và parse progress.
    /// </summary>
    private async Task ReadOutputAsync(StreamReader reader, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync();
                if (line == null) break;

                LogOutput?.Invoke(line);
                ParseProgressLine(line);
            }
        }
        catch (OperationCanceledException) { }
        catch { }
    }

    /// <summary>
    /// Đọc stderr và log errors.
    /// </summary>
    private async Task ReadErrorAsync(StreamReader reader, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                string? line = await reader.ReadLineAsync();
                if (line == null) break;

                if (!string.IsNullOrWhiteSpace(line))
                {
                    LogOutput?.Invoke($"⚠ {line}");
                }
            }
        }
        catch (OperationCanceledException) { }
        catch { }
    }

    /// <summary>
    /// Parse dòng output từ yt-dlp để lấy tiến trình.
    /// Format: [download]  45.2% of ~150.00MiB at  5.00MiB/s ETA 00:15
    /// </summary>
    private void ParseProgressLine(string line)
    {
        if (!line.Contains("[download]")) return;

        // Parse percent
        var percentMatch = Regex.Match(line, @"([\d.]+)%");
        if (percentMatch.Success && double.TryParse(percentMatch.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double percent))
        {
            // Parse speed
            string speed = "";
            var speedMatch = Regex.Match(line, @"at\s+([\d.]+\w+/s)");
            if (speedMatch.Success)
            {
                speed = speedMatch.Groups[1].Value;
            }

            // Parse ETA
            string eta = "";
            var etaMatch = Regex.Match(line, @"ETA\s+([\d:]+)");
            if (etaMatch.Success)
            {
                eta = etaMatch.Groups[1].Value;
            }

            ProgressChanged?.Invoke(percent, speed, eta);
        }

        // Detect merge phase
        if (line.Contains("[Merger]") || line.Contains("[ExtractAudio]"))
        {
            StatusChanged?.Invoke("Đang xử lý...");
        }
    }

    /// <summary>
    /// Helper: lấy string property từ JsonElement.
    /// </summary>
    private static string? GetJsonString(JsonElement el, string prop)
    {
        if (el.TryGetProperty(prop, out var val) && val.ValueKind == JsonValueKind.String)
        {
            return val.GetString();
        }
        return null;
    }

    public void Dispose()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        try { _currentProcess?.Kill(entireProcessTree: true); } catch { }
        _currentProcess?.Dispose();
        _httpClient.Dispose();
    }
}

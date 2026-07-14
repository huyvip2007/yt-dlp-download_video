#pragma warning disable CS8618

using System.Diagnostics;
using taiVideo.Controllers;
using taiVideo.Models;
using taiVideo.Services;

namespace taiVideo.Views;

public partial class MainForm : Form
{
    private readonly YtDlpService _ytDlpService;
    private readonly PlatformDetector _platformDetector;
    private readonly DownloadController _controller;
    private bool _isDownloading = false;

    // UI Controls
    private Label lblUrl;
    private TextBox txtUrl;
    private Label lblPlatformBadge;
    private Panel pnlVideoInfo;
    private Label lblVideoTitle;
    private Label lblVideoDuration;
    private PictureBox picThumbnail;
    private Label lblFormat;
    private ComboBox cmbFormat;
    private Label lblQuality;
    private ComboBox cmbQuality;
    private Label lblOutputDir;
    private TextBox txtOutputDir;
    private Button btnBrowse;
    private Button btnDownload;
    private ProgressBar progressBar;
    private Label lblProgressText;
    private RichTextBox txtLog;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblStatus;

    public MainForm()
    {
        InitializeComponent();
        
        // Cấu hình form chính
        this.Text = "Video Downloader (yt-dlp)";
        this.Size = new Size(800, 650);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.BackColor = Color.FromArgb(30, 30, 30);
        this.ForeColor = Color.White;
        this.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
        this.Icon = SystemIcons.Application;

        // Khởi tạo Services & Controller
        _ytDlpService = new YtDlpService();
        _platformDetector = new PlatformDetector();
        _controller = new DownloadController(_ytDlpService, _platformDetector);

        // Đăng ký sự kiện
        _controller.OnPlatformDetected += Controller_OnPlatformDetected;
        _controller.OnVideoInfoFetched += Controller_OnVideoInfoFetched;
        _controller.OnError += Controller_OnError;
        
        _ytDlpService.ProgressChanged += YtDlpService_ProgressChanged;
        _ytDlpService.LogOutput += YtDlpService_LogOutput;
        _ytDlpService.StatusChanged += YtDlpService_StatusChanged;
        _ytDlpService.DependencyDownloadProgress += YtDlpService_DependencyDownloadProgress;

        // Xử lý sự kiện Load form để kiểm tra dependencies
        this.Load += MainForm_Load;
        this.FormClosing += MainForm_FormClosing;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        // Set thư mục mặc định
        txtOutputDir.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Downloads");
        if (!Directory.Exists(txtOutputDir.Text))
            Directory.CreateDirectory(txtOutputDir.Text);

        // Disable input cho đến khi tải xong dependencies
        EnableInputs(false);
        
        try
        {
            await _ytDlpService.EnsureDependenciesAsync();
            EnableInputs(true);
            LogMsg("Sẵn sàng! Hãy dán link video vào ô bên trên.");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi tải thành phần phụ thuộc: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            LogMsg($"Lỗi tải dependencies: {ex.Message}");
        }
    }

    private void EnableInputs(bool enable)
    {
        txtUrl.Enabled = enable;
        cmbFormat.Enabled = enable;
        cmbQuality.Enabled = enable;
        btnBrowse.Enabled = enable;
        btnDownload.Enabled = enable;
    }

    private void LogMsg(string msg)
    {
        if (txtLog.InvokeRequired)
        {
            txtLog.Invoke(new Action(() => LogMsg(msg)));
            return;
        }

        txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\n");
        txtLog.ScrollToCaret();
    }

    // ==========================================
    // Controller Event Handlers
    // ==========================================

    private void Controller_OnPlatformDetected(PlatformInfo platform)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => Controller_OnPlatformDetected(platform)));
            return;
        }

        lblPlatformBadge.Text = $"{platform.Icon} {platform.Name}";
        lblPlatformBadge.BackColor = platform.BadgeColor;
        lblPlatformBadge.ForeColor = platform.TextColor;
        lblPlatformBadge.Visible = true;

        if (platform.IsAudioPlatform)
        {
            cmbFormat.SelectedItem = "Audio (MP3)";
            cmbFormat.Enabled = false;
        }
        else
        {
            cmbFormat.Enabled = true;
        }

        // Hiện loading cho video info
        pnlVideoInfo.Visible = true;
        lblVideoTitle.Text = "Đang lấy thông tin video...";
        lblVideoDuration.Text = "";
        picThumbnail.Image = null;
        cmbQuality.Items.Clear();
        cmbQuality.Items.Add("Đang tải...");
        cmbQuality.SelectedIndex = 0;
        cmbQuality.Enabled = false;
    }

    private void Controller_OnVideoInfoFetched(VideoInfo? info)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => Controller_OnVideoInfoFetched(info)));
            return;
        }

        if (info == null)
        {
            lblVideoTitle.Text = "Không thể lấy thông tin video";
            return;
        }

        lblVideoTitle.Text = info.Title;
        lblVideoDuration.Text = $"⏱ {info.Duration} | 👤 {info.Uploader}";

        // Tải thumbnail (đơn giản, không block UI)
        if (!string.IsNullOrEmpty(info.ThumbnailUrl))
        {
            Task.Run(async () =>
            {
                try
                {
                    using var client = new HttpClient();
                    var bytes = await client.GetByteArrayAsync(info.ThumbnailUrl);
                    using var ms = new MemoryStream(bytes);
                    var img = Image.FromStream(ms);
                    if (picThumbnail.InvokeRequired)
                    {
                        picThumbnail.Invoke(new Action(() => picThumbnail.Image = img));
                    }
                }
                catch { } // Bỏ qua lỗi tải ảnh
            });
        }

        // Cập nhật danh sách chất lượng
        UpdateQualityList(info, cmbFormat.SelectedIndex == 1);
    }

    private void UpdateQualityList(VideoInfo info, bool isAudio)
    {
        cmbQuality.Items.Clear();

        if (isAudio || !_controller.CurrentTask.Platform!.SupportsQualitySelection)
        {
            cmbQuality.Items.Add("Best Quality");
            cmbQuality.SelectedIndex = 0;
            cmbQuality.Enabled = false;
            return;
        }

        cmbQuality.Enabled = true;
        cmbQuality.Items.Add("Best Quality");

        if (info.AvailableFormats.Count > 0)
        {
            foreach (var fmt in info.AvailableFormats)
            {
                cmbQuality.Items.Add(fmt.DisplayName);
            }
        }
        else
        {
            cmbQuality.Items.Add("1080p");
            cmbQuality.Items.Add("720p");
            cmbQuality.Items.Add("480p");
            cmbQuality.Items.Add("360p");
        }

        cmbQuality.SelectedIndex = 0;
    }

    private void Controller_OnError(string msg)
    {
        if (this.InvokeRequired)
        {
            this.Invoke(new Action(() => Controller_OnError(msg)));
            return;
        }
        MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    // ==========================================
    // Service Event Handlers
    // ==========================================

    private void YtDlpService_StatusChanged(string status)
    {
        if (statusStrip.InvokeRequired)
        {
            statusStrip.Invoke(new Action(() => YtDlpService_StatusChanged(status)));
            return;
        }
        lblStatus.Text = status;
    }

    private void YtDlpService_LogOutput(string msg)
    {
        LogMsg(msg);
    }

    private void YtDlpService_ProgressChanged(double percent, string speed, string eta)
    {
        if (progressBar.InvokeRequired)
        {
            progressBar.Invoke(new Action(() => YtDlpService_ProgressChanged(percent, speed, eta)));
            return;
        }

        int p = (int)percent;
        if (p < 0) p = 0;
        if (p > 100) p = 100;

        progressBar.Value = p;
        
        string text = $"{percent:F1}%";
        if (!string.IsNullOrEmpty(speed)) text += $" | Tốc độ: {speed}";
        if (!string.IsNullOrEmpty(eta)) text += $" | Còn lại: {eta}";
        
        lblProgressText.Text = text;
    }

    private void YtDlpService_DependencyDownloadProgress(string msg, int percent)
    {
        if (progressBar.InvokeRequired)
        {
            progressBar.Invoke(new Action(() => YtDlpService_DependencyDownloadProgress(msg, percent)));
            return;
        }

        lblStatus.Text = msg;
        progressBar.Value = percent;
    }

    // ==========================================
    // UI Event Handlers
    // ==========================================

    private async void TxtUrl_TextChanged(object? sender, EventArgs e)
    {
        string url = txtUrl.Text.Trim();
        if (string.IsNullOrEmpty(url)) return;

        // Debounce simple
        txtUrl.Enabled = false;
        await _controller.HandleUrlPastedAsync(url);
        txtUrl.Enabled = true;
    }

    private void CmbFormat_SelectedIndexChanged(object? sender, EventArgs e)
    {
        bool isAudio = cmbFormat.SelectedIndex == 1; // 1 = Audio (MP3)
        if (_controller.CurrentTask.VideoInfo != null)
        {
            UpdateQualityList(_controller.CurrentTask.VideoInfo, isAudio);
        }
    }

    private void BtnBrowse_Click(object? sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog();
        fbd.SelectedPath = txtOutputDir.Text;
        fbd.Description = "Chọn thư mục lưu file tải về";
        
        if (fbd.ShowDialog() == DialogResult.OK)
        {
            txtOutputDir.Text = fbd.SelectedPath;
        }
    }

    private async void BtnDownload_Click(object? sender, EventArgs e)
    {
        if (_isDownloading)
        {
            // Hủy tải
            _controller.CancelDownload();
            return;
        }

        // Bắt đầu tải
        DownloadFormat format = cmbFormat.SelectedIndex == 1 ? DownloadFormat.MP3 : DownloadFormat.MP4;
        
        string quality = "best";
        if (cmbQuality.SelectedIndex > 0 && cmbQuality.SelectedItem != null)
        {
            // Parse "720p" -> "720"
            string selectedStr = cmbQuality.SelectedItem.ToString() ?? "";
            quality = selectedStr.Replace("p", "");
        }

        _isDownloading = true;
        btnDownload.Text = "⏹ Hủy Tải";
        btnDownload.BackColor = Color.FromArgb(220, 53, 69); // Red
        EnableInputs(false);
        btnDownload.Enabled = true; // Cho phép bấm để hủy

        progressBar.Value = 0;
        lblProgressText.Text = "0%";

        await _controller.StartDownloadAsync(format, quality, txtOutputDir.Text);

        // Sau khi hoàn thành hoặc lỗi
        _isDownloading = false;
        btnDownload.Text = "⬇ Tải Video Ngay";
        btnDownload.BackColor = Color.FromArgb(88, 101, 242); // Trả về màu Discord Blurple
        EnableInputs(true);
        
        if (_controller.CurrentTask.Status == DownloadStatus.Completed)
        {
            progressBar.Value = 100;
            lblProgressText.Text = "100% | Hoàn tất!";
            MessageBox.Show("Tải hoàn tất!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else if (_controller.CurrentTask.Status == DownloadStatus.Cancelled)
        {
            progressBar.Value = 0;
            lblProgressText.Text = "Đã hủy tải.";
        }
        else
        {
            progressBar.Value = 0;
            lblProgressText.Text = "Tải thất bại.";
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_isDownloading)
        {
            var result = MessageBox.Show("Đang tải video. Bạn có chắc chắn muốn thoát?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }
            _controller.CancelDownload();
        }
        
        _ytDlpService.Dispose();
    }
}

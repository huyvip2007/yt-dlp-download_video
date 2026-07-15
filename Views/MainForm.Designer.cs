namespace taiVideo.Views;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.txtUrl = new System.Windows.Forms.TextBox();
        this.lblUrl = new System.Windows.Forms.Label();
        this.lblPlatformBadge = new System.Windows.Forms.Label();
        this.pnlVideoInfo = new System.Windows.Forms.Panel();
        this.lblVideoTitle = new System.Windows.Forms.Label();
        this.lblVideoDuration = new System.Windows.Forms.Label();
        this.picThumbnail = new System.Windows.Forms.PictureBox();
        this.lblFormat = new System.Windows.Forms.Label();
        this.cmbFormat = new System.Windows.Forms.ComboBox();
        this.lblQuality = new System.Windows.Forms.Label();
        this.cmbQuality = new System.Windows.Forms.ComboBox();
        this.lblOutputDir = new System.Windows.Forms.Label();
        this.txtOutputDir = new System.Windows.Forms.TextBox();
        this.btnBrowse = new System.Windows.Forms.Button();
        this.btnDownload = new System.Windows.Forms.Button();
        this.progressBar = new System.Windows.Forms.ProgressBar();
        this.lblProgressText = new System.Windows.Forms.Label();
        this.txtLog = new System.Windows.Forms.RichTextBox();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.pnlVideoInfo.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.picThumbnail)).BeginInit();
        this.statusStrip.SuspendLayout();
        this.SuspendLayout();
        // Colors (Midnight Cyan Theme)
        Color bgDark = Color.FromArgb(15, 23, 42); // Slate 900
        Color bgCard = Color.FromArgb(30, 41, 59); // Slate 800
        Color accentColor = Color.FromArgb(14, 165, 233); // Sky 500
        Color textMain = Color.FromArgb(248, 250, 252); // Slate 50
        Color textMuted = Color.FromArgb(148, 163, 184); // Slate 400

        // lblUrl
        this.lblUrl.AutoSize = true;
        this.lblUrl.Location = new System.Drawing.Point(30, 20);
        this.lblUrl.Name = "lblUrl";
        this.lblUrl.Size = new System.Drawing.Size(180, 21);
        this.lblUrl.Text = "🔗 Dán link video vào đây:";
        this.lblUrl.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        this.lblUrl.ForeColor = textMuted;
        
        // txtUrl
        this.txtUrl.Location = new System.Drawing.Point(30, 45);
        this.txtUrl.Name = "txtUrl";
        this.txtUrl.Size = new System.Drawing.Size(720, 34);
        this.txtUrl.Font = new Font("Segoe UI", 12F);
        this.txtUrl.BackColor = bgCard;
        this.txtUrl.ForeColor = textMain;
        this.txtUrl.BorderStyle = BorderStyle.FixedSingle;
        this.txtUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.txtUrl.TextChanged += new System.EventHandler(this.TxtUrl_TextChanged);
        
        // lblPlatformBadge
        this.lblPlatformBadge.AutoSize = true;
        this.lblPlatformBadge.Location = new System.Drawing.Point(30, 90);
        this.lblPlatformBadge.Name = "lblPlatformBadge";
        this.lblPlatformBadge.Size = new System.Drawing.Size(100, 25);
        this.lblPlatformBadge.Padding = new Padding(6, 4, 6, 4);
        this.lblPlatformBadge.Visible = false;
        this.lblPlatformBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        
        // pnlDynamicArea
        this.pnlDynamicArea = new System.Windows.Forms.Panel();
        this.pnlDynamicArea.Location = new System.Drawing.Point(30, 125);
        this.pnlDynamicArea.Name = "pnlDynamicArea";
        this.pnlDynamicArea.Size = new System.Drawing.Size(720, 250);
        this.pnlDynamicArea.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlDynamicArea.BackColor = bgDark;
        
        // pnlVideoInfo
        this.pnlVideoInfo.Location = new System.Drawing.Point(0, 85);
        this.pnlVideoInfo.Name = "pnlVideoInfo";
        this.pnlVideoInfo.Size = new System.Drawing.Size(720, 80);
        this.pnlVideoInfo.BackColor = bgCard;
        this.pnlVideoInfo.Visible = false;
        this.pnlVideoInfo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.pnlVideoInfo.Controls.Add(this.picThumbnail);
        this.pnlVideoInfo.Controls.Add(this.lblVideoTitle);
        this.pnlVideoInfo.Controls.Add(this.lblVideoDuration);
        
        // lvwPlaylist
        this.lvwPlaylist = new System.Windows.Forms.ListView();
        this.lvwPlaylist.Dock = DockStyle.Fill;
        this.lvwPlaylist.View = View.Details;
        this.lvwPlaylist.CheckBoxes = true;
        this.lvwPlaylist.FullRowSelect = true;
        this.lvwPlaylist.BackColor = bgCard;
        this.lvwPlaylist.ForeColor = textMain;
        this.lvwPlaylist.BorderStyle = BorderStyle.None;
        this.lvwPlaylist.Visible = false;
        this.lvwPlaylist.Columns.Add("Chọn", 50);
        this.lvwPlaylist.Columns.Add("Tên video", 500);
        this.lvwPlaylist.Columns.Add("ID", 150);
        
        this.pnlDynamicArea.Controls.Add(this.pnlVideoInfo);
        this.pnlDynamicArea.Controls.Add(this.lvwPlaylist);
        
        // picThumbnail
        this.picThumbnail.Location = new System.Drawing.Point(5, 5);
        this.picThumbnail.Name = "picThumbnail";
        this.picThumbnail.Size = new System.Drawing.Size(125, 70);
        this.picThumbnail.SizeMode = PictureBoxSizeMode.Zoom;
        this.picThumbnail.BackColor = Color.Black;
        
        // lblVideoTitle
        this.lblVideoTitle.Location = new System.Drawing.Point(140, 10);
        this.lblVideoTitle.Name = "lblVideoTitle";
        this.lblVideoTitle.Size = new System.Drawing.Size(570, 40);
        this.lblVideoTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        this.lblVideoTitle.ForeColor = textMain;
        this.lblVideoTitle.Text = "Đang tải thông tin...";
        this.lblVideoTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        
        // lblVideoDuration
        this.lblVideoDuration.AutoSize = true;
        this.lblVideoDuration.Location = new System.Drawing.Point(140, 50);
        this.lblVideoDuration.Name = "lblVideoDuration";
        this.lblVideoDuration.ForeColor = textMuted;
        this.lblVideoDuration.Text = "--:--";
        
        // lblFormat
        this.lblFormat.AutoSize = true;
        this.lblFormat.Location = new System.Drawing.Point(30, 400);
        this.lblFormat.Name = "lblFormat";
        this.lblFormat.Text = "🎬 Định dạng:";
        this.lblFormat.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        this.lblFormat.ForeColor = textMuted;
        
        // cmbFormat
        this.cmbFormat.Location = new System.Drawing.Point(150, 397);
        this.cmbFormat.Name = "cmbFormat";
        this.cmbFormat.Size = new System.Drawing.Size(160, 27);
        this.cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbFormat.BackColor = bgCard;
        this.cmbFormat.ForeColor = textMain;
        this.cmbFormat.FlatStyle = FlatStyle.Flat;
        this.cmbFormat.Items.AddRange(new object[] { "Video (MP4)", "Audio (MP3)" });
        this.cmbFormat.SelectedIndex = 0;
        this.cmbFormat.SelectedIndexChanged += new System.EventHandler(this.CmbFormat_SelectedIndexChanged);
        
        // lblQuality
        this.lblQuality.AutoSize = true;
        this.lblQuality.Location = new System.Drawing.Point(325, 400);
        this.lblQuality.Name = "lblQuality";
        this.lblQuality.Text = "⭐ Chất lượng:";
        this.lblQuality.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        this.lblQuality.ForeColor = textMuted;
        
        // cmbQuality
        this.cmbQuality.Location = new System.Drawing.Point(440, 397);
        this.cmbQuality.Name = "cmbQuality";
        this.cmbQuality.Size = new System.Drawing.Size(140, 27);
        this.cmbQuality.DropDownStyle = ComboBoxStyle.DropDownList;
        this.cmbQuality.BackColor = bgCard;
        this.cmbQuality.ForeColor = textMain;
        this.cmbQuality.FlatStyle = FlatStyle.Flat;
        this.cmbQuality.Items.AddRange(new object[] { "Best Quality" });
        this.cmbQuality.SelectedIndex = 0;


        
        // lblOutputDir
        this.lblOutputDir.AutoSize = true;
        this.lblOutputDir.Location = new System.Drawing.Point(30, 450);
        this.lblOutputDir.Name = "lblOutputDir";
        this.lblOutputDir.Text = "📁 Lưu vào:";
        this.lblOutputDir.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
        this.lblOutputDir.ForeColor = textMuted;
        
        // txtOutputDir
        this.txtOutputDir.Location = new System.Drawing.Point(150, 447);
        this.txtOutputDir.Name = "txtOutputDir";
        this.txtOutputDir.Size = new System.Drawing.Size(480, 29);
        this.txtOutputDir.BackColor = bgCard;
        this.txtOutputDir.ForeColor = textMain;
        this.txtOutputDir.BorderStyle = BorderStyle.FixedSingle;
        this.txtOutputDir.Font = new Font("Segoe UI", 10F);
        this.txtOutputDir.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        
        // btnBrowse
        this.btnBrowse.Location = new System.Drawing.Point(640, 446);
        this.btnBrowse.Name = "btnBrowse";
        this.btnBrowse.Size = new System.Drawing.Size(110, 31);
        this.btnBrowse.BackColor = Color.FromArgb(51, 65, 85); // Slate 700
        this.btnBrowse.ForeColor = textMain;
        this.btnBrowse.FlatStyle = FlatStyle.Flat;
        this.btnBrowse.FlatAppearance.BorderSize = 0;
        this.btnBrowse.Text = "Chọn...";
        this.btnBrowse.Cursor = Cursors.Hand;
        this.btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);
        
        // btnDownload
        this.btnDownload.Location = new System.Drawing.Point(30, 500);
        this.btnDownload.Name = "btnDownload";
        this.btnDownload.Size = new System.Drawing.Size(720, 50);
        this.btnDownload.BackColor = accentColor;
        this.btnDownload.ForeColor = Color.White;
        this.btnDownload.FlatStyle = FlatStyle.Flat;
        this.btnDownload.FlatAppearance.BorderSize = 0; // Xóa viền thừa
        this.btnDownload.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        this.btnDownload.Text = "⬇ Tải Video Ngay";
        this.btnDownload.Cursor = Cursors.Hand;
        this.btnDownload.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        this.btnDownload.Click += new System.EventHandler(this.BtnDownload_Click);
        
        // progressBar
        this.progressBar.Location = new System.Drawing.Point(30, 570);
        this.progressBar.Name = "progressBar";
        this.progressBar.Size = new System.Drawing.Size(720, 8); // Làm mỏng đi cho sang trọng
        this.progressBar.Style = ProgressBarStyle.Continuous;
        this.progressBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        
        // lblProgressText
        this.lblProgressText.AutoSize = true;
        this.lblProgressText.Location = new System.Drawing.Point(30, 585);
        this.lblProgressText.Name = "lblProgressText";
        this.lblProgressText.Text = "Sẵn sàng...";
        this.lblProgressText.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
        this.lblProgressText.ForeColor = textMuted;
        
        // txtLog
        this.txtLog.Location = new System.Drawing.Point(30, 610);
        this.txtLog.Name = "txtLog";
        this.txtLog.Size = new System.Drawing.Size(720, 150);
        this.txtLog.BackColor = bgCard;
        this.txtLog.ForeColor = Color.FromArgb(125, 211, 252); // Sky 300
        this.txtLog.Font = new Font("Consolas", 9.5F);
        this.txtLog.ReadOnly = true;
        this.txtLog.BorderStyle = BorderStyle.None;
        this.txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        
        // statusStrip
        this.statusStrip.BackColor = bgCard;
        this.statusStrip.ForeColor = textMuted;
        this.statusStrip.Items.AddRange(new ToolStripItem[] { this.lblStatus });
        this.statusStrip.Location = new System.Drawing.Point(0, 781);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.Size = new System.Drawing.Size(784, 22);
        this.statusStrip.SizingGrip = false;
        
        // lblStatus
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Text = "Đang chờ thao tác...";
        
        // MainForm
        this.BackColor = bgDark;
        this.MinimumSize = new Size(800, 820);
        this.Controls.Add(this.lblUrl);
        this.Controls.Add(this.txtUrl);
        this.Controls.Add(this.lblPlatformBadge);
        this.Controls.Add(this.pnlDynamicArea);
        this.Controls.Add(this.lblFormat);
        this.Controls.Add(this.cmbFormat);
        this.Controls.Add(this.lblQuality);
        this.Controls.Add(this.cmbQuality);
        this.Controls.Add(this.lblOutputDir);
        this.Controls.Add(this.txtOutputDir);
        this.Controls.Add(this.btnBrowse);
        this.Controls.Add(this.btnDownload);
        this.Controls.Add(this.progressBar);
        this.Controls.Add(this.lblProgressText);
        this.Controls.Add(this.txtLog);
        this.Controls.Add(this.statusStrip);
        
        this.pnlVideoInfo.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.picThumbnail)).EndInit();
        this.statusStrip.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

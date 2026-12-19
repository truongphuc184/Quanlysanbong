namespace QuanLySanBong.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeaderTitle;
        private Label lblHeaderSubtitle;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel lblStatusDb;
        private ToolStripStatusLabel lblSpring;
        private ToolStripStatusLabel lblClock;
        private System.Windows.Forms.Timer timerClock;

        private Panel pnlContent;
        private GroupBox grpModule1;
        private Label lblDescModule1;
        private Button btnOpenModule1;
        private GroupBox grpModule2;
        private Label lblDescModule2;
        private Button btnOpenModule2;
        private GroupBox grpConfig;
        private Label lblDescConfig;
        private Button btnOpenConfig;
        private GroupBox grpAbout;
        private Label lblDescAbout;
        private Button btnAbout;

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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblHeaderSubtitle = new Label();
            lblHeaderTitle = new Label();
            statusStripMain = new StatusStrip();
            lblStatusDb = new ToolStripStatusLabel();
            lblSpring = new ToolStripStatusLabel();
            lblClock = new ToolStripStatusLabel();
            timerClock = new System.Windows.Forms.Timer(components);
            pnlContent = new Panel();
            grpAbout = new GroupBox();
            btnAbout = new Button();
            lblDescAbout = new Label();
            grpConfig = new GroupBox();
            btnOpenConfig = new Button();
            lblDescConfig = new Label();
            grpModule2 = new GroupBox();
            btnOpenModule2 = new Button();
            lblDescModule2 = new Label();
            grpModule1 = new GroupBox();
            btnOpenModule1 = new Button();
            lblDescModule1 = new Label();
            pnlHeader.SuspendLayout();
            statusStripMain.SuspendLayout();
            pnlContent.SuspendLayout();
            grpAbout.SuspendLayout();
            grpConfig.SuspendLayout();
            grpModule2.SuspendLayout();
            grpModule1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(44, 62, 80);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(984, 85);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.Dock = DockStyle.Bottom;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(189, 195, 199);
            lblHeaderSubtitle.Location = new Point(0, 50);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(984, 35);
            lblHeaderSubtitle.TabIndex = 1;
            lblHeaderSubtitle.Text = "ĐỒ ÁN MÔN ĐẶC TẢ PHẦN MỀM | C# WINFORMS (.NET 8/9, VISUAL STUDIO 2026) | MYSQL SERVER";
            lblHeaderSubtitle.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.Dock = DockStyle.Top;
            lblHeaderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = Color.White;
            lblHeaderTitle.Location = new Point(0, 0);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(984, 48);
            lblHeaderTitle.TabIndex = 0;
            lblHeaderTitle.Text = "HỆ THỐNG QUẢN LÝ SÂN BÓNG";
            lblHeaderTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // statusStripMain
            // 
            statusStripMain.Font = new Font("Segoe UI", 9.75F);
            statusStripMain.Items.AddRange(new ToolStripItem[] { lblStatusDb, lblSpring, lblClock });
            statusStripMain.Location = new Point(0, 579);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Size = new Size(984, 22);
            statusStripMain.TabIndex = 1;
            // 
            // lblStatusDb
            // 
            lblStatusDb.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatusDb.ForeColor = Color.Green;
            lblStatusDb.Name = "lblStatusDb";
            lblStatusDb.Size = new Size(168, 17);
            lblStatusDb.Text = "● MySQL: Đang kiểm tra...";
            // 
            // lblSpring
            // 
            lblSpring.Name = "lblSpring";
            lblSpring.Size = new Size(686, 17);
            lblSpring.Spring = true;
            // 
            // lblClock
            // 
            lblClock.Font = new Font("Segoe UI", 9F);
            lblClock.Name = "lblClock";
            lblClock.Size = new Size(115, 17);
            lblClock.Text = "00:00:00 01/01/2026";
            // 
            // timerClock
            // 
            timerClock.Enabled = true;
            timerClock.Interval = 1000;
            timerClock.Tick += timerClock_Tick;
            // 
            // pnlContent
            // 
            pnlContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlContent.Controls.Add(grpAbout);
            pnlContent.Controls.Add(grpConfig);
            pnlContent.Controls.Add(grpModule2);
            pnlContent.Controls.Add(grpModule1);
            pnlContent.Location = new Point(20, 100);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(944, 465);
            pnlContent.TabIndex = 2;
            // 
            // grpAbout
            // 
            grpAbout.BackColor = Color.White;
            grpAbout.Controls.Add(btnAbout);
            grpAbout.Controls.Add(lblDescAbout);
            grpAbout.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            grpAbout.ForeColor = Color.FromArgb(44, 62, 80);
            grpAbout.Location = new Point(490, 240);
            grpAbout.Name = "grpAbout";
            grpAbout.Size = new Size(440, 205);
            grpAbout.TabIndex = 3;
            grpAbout.TabStop = false;
            grpAbout.Text = "THÔNG TIN ĐỒ ÁN & KIẾN TRÚC";
            // 
            // btnAbout
            // 
            btnAbout.BackColor = Color.FromArgb(52, 73, 94);
            btnAbout.FlatStyle = FlatStyle.Flat;
            btnAbout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAbout.ForeColor = Color.White;
            btnAbout.Location = new Point(20, 150);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(400, 40);
            btnAbout.TabIndex = 1;
            btnAbout.Text = "Xem Sơ Đồ Lớp & Cấu Trúc 11 Bảng";
            btnAbout.UseVisualStyleBackColor = false;
            btnAbout.Click += btnAbout_Click;
            // 
            // lblDescAbout
            // 
            lblDescAbout.Font = new Font("Segoe UI", 9.75F);
            lblDescAbout.ForeColor = Color.DimGray;
            lblDescAbout.Location = new Point(20, 30);
            lblDescAbout.Name = "lblDescAbout";
            lblDescAbout.Size = new Size(400, 110);
            lblDescAbout.TabIndex = 0;
            lblDescAbout.Text = "• Kiến trúc 3 tầng: Models, DAL, BLL/Services, GUI\r\n• Mô hình OOP: TaiKhoan kế thừa KhachHang & NhanVien\r\n• 11 bảng MySQL với khóa tự tăng, UID kép, ràng buộc Check & FK\r\n• Đầy đủ mã nguồn biên dịch mượt mà trên Visual Studio 2026.";
            // 
            // grpConfig
            // 
            grpConfig.BackColor = Color.White;
            grpConfig.Controls.Add(btnOpenConfig);
            grpConfig.Controls.Add(lblDescConfig);
            grpConfig.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            grpConfig.ForeColor = Color.FromArgb(243, 156, 18);
            grpConfig.Location = new Point(20, 240);
            grpConfig.Name = "grpConfig";
            grpConfig.Size = new Size(440, 205);
            grpConfig.TabIndex = 2;
            grpConfig.TabStop = false;
            grpConfig.Text = "CẤU HÌNH KẾT NỐI MYSQL";
            // 
            // btnOpenConfig
            // 
            btnOpenConfig.BackColor = Color.FromArgb(243, 156, 18);
            btnOpenConfig.FlatStyle = FlatStyle.Flat;
            btnOpenConfig.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenConfig.ForeColor = Color.White;
            btnOpenConfig.Location = new Point(20, 150);
            btnOpenConfig.Name = "btnOpenConfig";
            btnOpenConfig.Size = new Size(400, 40);
            btnOpenConfig.TabIndex = 1;
            btnOpenConfig.Text = "⚙ Thiết Lập Kết Nối MySQL Server";
            btnOpenConfig.UseVisualStyleBackColor = false;
            btnOpenConfig.Click += btnOpenConfig_Click;
            // 
            // lblDescConfig
            // 
            lblDescConfig.Font = new Font("Segoe UI", 9.75F);
            lblDescConfig.ForeColor = Color.DimGray;
            lblDescConfig.Location = new Point(20, 30);
            lblDescConfig.Name = "lblDescConfig";
            lblDescConfig.Size = new Size(400, 110);
            lblDescConfig.TabIndex = 0;
            lblDescConfig.Text = "• Tùy chỉnh máy chủ (Server/Host), Port (3306), CSDL (QuanLySanBong)\r\n• Thiết lập User ID (root) và Password\r\n• Nút kiểm tra kết nối trực tiếp (Test Connection)\r\n• Thư viện kết nối thuần MySqlConnector hiệu năng cao.";
            // 
            // grpModule2
            // 
            grpModule2.BackColor = Color.White;
            grpModule2.Controls.Add(btnOpenModule2);
            grpModule2.Controls.Add(lblDescModule2);
            grpModule2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            grpModule2.ForeColor = Color.FromArgb(39, 174, 96);
            grpModule2.Location = new Point(490, 15);
            grpModule2.Name = "grpModule2";
            grpModule2.Size = new Size(440, 205);
            grpModule2.TabIndex = 1;
            grpModule2.TabStop = false;
            grpModule2.Text = "MODULE 2: LẬP PHIẾU ĐĂNG KÝ SÂN";
            // 
            // btnOpenModule2
            // 
            btnOpenModule2.BackColor = Color.FromArgb(39, 174, 96);
            btnOpenModule2.FlatStyle = FlatStyle.Flat;
            btnOpenModule2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenModule2.ForeColor = Color.White;
            btnOpenModule2.Location = new Point(20, 150);
            btnOpenModule2.Name = "btnOpenModule2";
            btnOpenModule2.Size = new Size(400, 40);
            btnOpenModule2.TabIndex = 1;
            btnOpenModule2.Text = "⚽ Mở Module 2: Master - Detail (DangKy - ChiTiet)";
            btnOpenModule2.UseVisualStyleBackColor = false;
            btnOpenModule2.Click += btnOpenModule2_Click;
            // 
            // lblDescModule2
            // 
            lblDescModule2.Font = new Font("Segoe UI", 9.75F);
            lblDescModule2.ForeColor = Color.DimGray;
            lblDescModule2.Location = new Point(20, 30);
            lblDescModule2.Name = "lblDescModule2";
            lblDescModule2.Size = new Size(400, 110);
            lblDescModule2.TabIndex = 0;
            lblDescModule2.Text = "• Cập nhật dữ liệu vào NHIỀU BẢNG theo mô hình Master - Detail\r\n• Vùng 1: Phiếu đăng ký (DangKy), tự sinh STT, chọn Sân Ca trống\r\n• Vùng 2: Chi tiết dịch vụ (ChiTietDangKy), cộng dồn số lượng\r\n• Giao dịch an toàn MySqlTransaction, chống trùng lịch SELECT FOR UPDATE.";
            // 
            // grpModule1
            // 
            grpModule1.BackColor = Color.White;
            grpModule1.Controls.Add(btnOpenModule1);
            grpModule1.Controls.Add(lblDescModule1);
            grpModule1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            grpModule1.ForeColor = Color.FromArgb(41, 128, 185);
            grpModule1.Location = new Point(20, 15);
            grpModule1.Name = "grpModule1";
            grpModule1.Size = new Size(440, 205);
            grpModule1.TabIndex = 0;
            grpModule1.TabStop = false;
            grpModule1.Text = "MODULE 1: QUẢN LÝ SÂN BÓNG";
            // 
            // btnOpenModule1
            // 
            btnOpenModule1.BackColor = Color.FromArgb(41, 128, 185);
            btnOpenModule1.FlatStyle = FlatStyle.Flat;
            btnOpenModule1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpenModule1.ForeColor = Color.White;
            btnOpenModule1.Location = new Point(20, 150);
            btnOpenModule1.Name = "btnOpenModule1";
            btnOpenModule1.Size = new Size(400, 40);
            btnOpenModule1.TabIndex = 1;
            btnOpenModule1.Text = "📋 Mở Module 1: Quản Lý Sân Bóng (Một Bảng)";
            btnOpenModule1.UseVisualStyleBackColor = false;
            btnOpenModule1.Click += btnOpenModule1_Click;
            // 
            // lblDescModule1
            // 
            lblDescModule1.Font = new Font("Segoe UI", 9.75F);
            lblDescModule1.ForeColor = Color.DimGray;
            lblDescModule1.Location = new Point(20, 30);
            lblDescModule1.Name = "lblDescModule1";
            lblDescModule1.Size = new Size(400, 110);
            lblDescModule1.TabIndex = 0;
            lblDescModule1.Text = "• Cập nhật dữ liệu vào MỘT BẢNG (San)\r\n• Khóa tự tăng ID & kiểm tra trùng UNIQUE MaSan, TenSan\r\n• Hỗ trợ tải & hiển thị ảnh sân bóng BLOB (byte[])\r\n• Ràng buộc toàn vẹn tham chiếu không cho xóa sân khi đã có lịch.";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 243, 244);
            ClientSize = new Size(984, 601);
            Controls.Add(pnlContent);
            Controls.Add(statusStripMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý Sân Bóng - Đồ Án Đặc Tả Phần Mềm";
            Load += frmMain_Load;
            pnlHeader.ResumeLayout(false);
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            pnlContent.ResumeLayout(false);
            grpAbout.ResumeLayout(false);
            grpConfig.ResumeLayout(false);
            grpModule2.ResumeLayout(false);
            grpModule1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}

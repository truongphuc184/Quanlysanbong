namespace QuanLySanBong.GUI
{
    partial class frmQuanLySan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeader;
        private GroupBox grpThongTin;
        private Label lblID;
        private TextBox txtID;
        private Label lblMaSan;
        private TextBox txtMaSan;
        private Label lblTenSan;
        private TextBox txtTenSan;
        private Label lblLoaiSan;
        private ComboBox cboLoaiSan;
        private Label lblNgayHoatDong;
        private DateTimePicker dtpNgayHoatDong;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblHinhAnh;
        private PictureBox picHinhAnh;
        private Button btnChonAnh;
        private Button btnXoaAnh;

        private Panel pnlButtons;
        private Button btnThemMoi;
        private Button btnLuu;
        private Button btnCapNhat;
        private Button btnXoa;
        private Button btnLamMoi;

        private GroupBox grpDanhSach;
        private Panel pnlSearch;
        private Label lblSearch;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Button btnHienTatCa;
        private DataGridView dgvSanBong;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeader = new Label();
            grpThongTin = new GroupBox();
            btnXoaAnh = new Button();
            btnChonAnh = new Button();
            picHinhAnh = new PictureBox();
            lblHinhAnh = new Label();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            cboTinhTrang = new ComboBox();
            lblTinhTrang = new Label();
            dtpNgayHoatDong = new DateTimePicker();
            lblNgayHoatDong = new Label();
            cboLoaiSan = new ComboBox();
            lblLoaiSan = new Label();
            txtTenSan = new TextBox();
            lblTenSan = new Label();
            txtMaSan = new TextBox();
            lblMaSan = new Label();
            txtID = new TextBox();
            lblID = new Label();
            pnlButtons = new Panel();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnLuu = new Button();
            btnThemMoi = new Button();
            grpDanhSach = new GroupBox();
            dgvSanBong = new DataGridView();
            pnlSearch = new Panel();
            btnHienTatCa = new Button();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            lblSearch = new Label();
            pnlHeader.SuspendLayout();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            pnlButtons.SuspendLayout();
            grpDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSanBong).BeginInit();
            pnlSearch.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(41, 128, 185);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1100, 55);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(1100, 55);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "MODULE 1: QUẢN LÝ THÔNG TIN SÂN BÓNG (MỘT BẢNG)";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(btnXoaAnh);
            grpThongTin.Controls.Add(btnChonAnh);
            grpThongTin.Controls.Add(picHinhAnh);
            grpThongTin.Controls.Add(lblHinhAnh);
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(cboTinhTrang);
            grpThongTin.Controls.Add(lblTinhTrang);
            grpThongTin.Controls.Add(dtpNgayHoatDong);
            grpThongTin.Controls.Add(lblNgayHoatDong);
            grpThongTin.Controls.Add(cboLoaiSan);
            grpThongTin.Controls.Add(lblLoaiSan);
            grpThongTin.Controls.Add(txtTenSan);
            grpThongTin.Controls.Add(lblTenSan);
            grpThongTin.Controls.Add(txtMaSan);
            grpThongTin.Controls.Add(lblMaSan);
            grpThongTin.Controls.Add(txtID);
            grpThongTin.Controls.Add(lblID);
            grpThongTin.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpThongTin.ForeColor = Color.FromArgb(44, 62, 80);
            grpThongTin.Location = new Point(12, 61);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1076, 230);
            grpThongTin.TabIndex = 1;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "THÔNG TIN CHI TIẾT SÂN BÓNG";
            // 
            // btnXoaAnh
            // 
            btnXoaAnh.BackColor = Color.FromArgb(231, 76, 60);
            btnXoaAnh.FlatStyle = FlatStyle.Flat;
            btnXoaAnh.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnXoaAnh.ForeColor = Color.White;
            btnXoaAnh.Location = new Point(965, 185);
            btnXoaAnh.Name = "btnXoaAnh";
            btnXoaAnh.Size = new Size(85, 30);
            btnXoaAnh.TabIndex = 17;
            btnXoaAnh.Text = "Xóa ảnh";
            btnXoaAnh.UseVisualStyleBackColor = false;
            btnXoaAnh.Click += btnXoaAnh_Click;
            // 
            // btnChonAnh
            // 
            btnChonAnh.BackColor = Color.FromArgb(52, 152, 219);
            btnChonAnh.FlatStyle = FlatStyle.Flat;
            btnChonAnh.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            btnChonAnh.ForeColor = Color.White;
            btnChonAnh.Location = new Point(870, 185);
            btnChonAnh.Name = "btnChonAnh";
            btnChonAnh.Size = new Size(89, 30);
            btnChonAnh.TabIndex = 16;
            btnChonAnh.Text = "Chọn ảnh...";
            btnChonAnh.UseVisualStyleBackColor = false;
            btnChonAnh.Click += btnChonAnh_Click;
            // 
            // picHinhAnh
            // 
            picHinhAnh.BackColor = Color.White;
            picHinhAnh.BorderStyle = BorderStyle.FixedSingle;
            picHinhAnh.Location = new Point(870, 40);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(180, 140);
            picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhAnh.TabIndex = 15;
            picHinhAnh.TabStop = false;
            // 
            // lblHinhAnh
            // 
            lblHinhAnh.AutoSize = true;
            lblHinhAnh.Font = new Font("Segoe UI", 9.75F);
            lblHinhAnh.Location = new Point(870, 20);
            lblHinhAnh.Name = "lblHinhAnh";
            lblHinhAnh.Size = new Size(117, 17);
            lblHinhAnh.TabIndex = 14;
            lblHinhAnh.Text = "Hình ảnh (BLOB):";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Font = new Font("Segoe UI", 9.75F);
            txtGhiChu.Location = new Point(480, 115);
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.ScrollBars = ScrollBars.Vertical;
            txtGhiChu.Size = new Size(360, 95);
            txtGhiChu.TabIndex = 13;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9.75F);
            lblGhiChu.Location = new Point(477, 95);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(100, 17);
            lblGhiChu.TabIndex = 12;
            lblGhiChu.Text = "Ghi chú (Text):";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Font = new Font("Segoe UI", 9.75F);
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Items.AddRange(new object[] { "Đang hoạt động", "Bảo trì", "Tạm ngừng" });
            cboTinhTrang.Location = new Point(590, 60);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(250, 25);
            cboTinhTrang.TabIndex = 11;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Font = new Font("Segoe UI", 9.75F);
            lblTinhTrang.Location = new Point(477, 63);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(71, 17);
            lblTinhTrang.TabIndex = 10;
            lblTinhTrang.Text = "Tình trạng:";
            // 
            // dtpNgayHoatDong
            // 
            dtpNgayHoatDong.CustomFormat = "dd/MM/yyyy";
            dtpNgayHoatDong.Font = new Font("Segoe UI", 9.75F);
            dtpNgayHoatDong.Format = DateTimePickerFormat.Custom;
            dtpNgayHoatDong.Location = new Point(590, 23);
            dtpNgayHoatDong.Name = "dtpNgayHoatDong";
            dtpNgayHoatDong.Size = new Size(250, 25);
            dtpNgayHoatDong.TabIndex = 9;
            // 
            // lblNgayHoatDong
            // 
            lblNgayHoatDong.AutoSize = true;
            lblNgayHoatDong.Font = new Font("Segoe UI", 9.75F);
            lblNgayHoatDong.Location = new Point(477, 26);
            lblNgayHoatDong.Name = "lblNgayHoatDong";
            lblNgayHoatDong.Size = new Size(106, 17);
            lblNgayHoatDong.TabIndex = 8;
            lblNgayHoatDong.Text = "Ngày hoạt động:";
            // 
            // cboLoaiSan
            // 
            cboLoaiSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSan.Font = new Font("Segoe UI", 9.75F);
            cboLoaiSan.FormattingEnabled = true;
            cboLoaiSan.Location = new Point(125, 140);
            cboLoaiSan.Name = "cboLoaiSan";
            cboLoaiSan.Size = new Size(325, 25);
            cboLoaiSan.TabIndex = 7;
            // 
            // lblLoaiSan
            // 
            lblLoaiSan.AutoSize = true;
            lblLoaiSan.Font = new Font("Segoe UI", 9.75F);
            lblLoaiSan.Location = new Point(20, 143);
            lblLoaiSan.Name = "lblLoaiSan";
            lblLoaiSan.Size = new Size(79, 17);
            lblLoaiSan.TabIndex = 6;
            lblLoaiSan.Text = "Loại sân (*):";
            // 
            // txtTenSan
            // 
            txtTenSan.Font = new Font("Segoe UI", 9.75F);
            txtTenSan.Location = new Point(125, 100);
            txtTenSan.Name = "txtTenSan";
            txtTenSan.Size = new Size(325, 25);
            txtTenSan.TabIndex = 5;
            // 
            // lblTenSan
            // 
            lblTenSan.AutoSize = true;
            lblTenSan.Font = new Font("Segoe UI", 9.75F);
            lblTenSan.Location = new Point(20, 103);
            lblTenSan.Name = "lblTenSan";
            lblTenSan.Size = new Size(77, 17);
            lblTenSan.TabIndex = 4;
            lblTenSan.Text = "Tên sân (*):";
            // 
            // txtMaSan
            // 
            txtMaSan.Font = new Font("Segoe UI", 9.75F);
            txtMaSan.Location = new Point(125, 60);
            txtMaSan.Name = "txtMaSan";
            txtMaSan.Size = new Size(325, 25);
            txtMaSan.TabIndex = 3;
            // 
            // lblMaSan
            // 
            lblMaSan.AutoSize = true;
            lblMaSan.Font = new Font("Segoe UI", 9.75F);
            lblMaSan.Location = new Point(20, 63);
            lblMaSan.Name = "lblMaSan";
            lblMaSan.Size = new Size(99, 17);
            lblMaSan.TabIndex = 2;
            lblMaSan.Text = "Mã sân (UID *):";
            // 
            // txtID
            // 
            txtID.BackColor = Color.FromArgb(236, 240, 241);
            txtID.Font = new Font("Segoe UI", 9.75F);
            txtID.Location = new Point(125, 23);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(120, 25);
            txtID.TabIndex = 1;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 9.75F);
            lblID.Location = new Point(20, 26);
            lblID.Name = "lblID";
            lblID.Size = new Size(88, 17);
            lblID.TabIndex = 0;
            lblID.Text = "ID (Tự tăng):";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnLamMoi);
            pnlButtons.Controls.Add(btnXoa);
            pnlButtons.Controls.Add(btnCapNhat);
            pnlButtons.Controls.Add(btnLuu);
            pnlButtons.Controls.Add(btnThemMoi);
            pnlButtons.Location = new Point(12, 297);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(1076, 50);
            pnlButtons.TabIndex = 2;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.FromArgb(149, 165, 166);
            btnLamMoi.FlatAppearance.BorderSize = 0;
            btnLamMoi.FlatStyle = FlatStyle.Flat;
            btnLamMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLamMoi.ForeColor = Color.White;
            btnLamMoi.Location = new Point(600, 7);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(130, 36);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới Form";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(192, 57, 43);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(450, 7);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(130, 36);
            btnXoa.TabIndex = 3;
            btnXoa.Text = "Xóa (Delete)";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.FromArgb(230, 126, 34);
            btnCapNhat.FlatAppearance.BorderSize = 0;
            btnCapNhat.FlatStyle = FlatStyle.Flat;
            btnCapNhat.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnCapNhat.ForeColor = Color.White;
            btnCapNhat.Location = new Point(300, 7);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(130, 36);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật (Update)";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(46, 204, 113);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(155, 7);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(130, 36);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu (Insert)";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnThemMoi
            // 
            btnThemMoi.BackColor = Color.FromArgb(41, 128, 185);
            btnThemMoi.FlatAppearance.BorderSize = 0;
            btnThemMoi.FlatStyle = FlatStyle.Flat;
            btnThemMoi.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            btnThemMoi.ForeColor = Color.White;
            btnThemMoi.Location = new Point(10, 7);
            btnThemMoi.Name = "btnThemMoi";
            btnThemMoi.Size = new Size(130, 36);
            btnThemMoi.TabIndex = 0;
            btnThemMoi.Text = "Thêm mới";
            btnThemMoi.UseVisualStyleBackColor = false;
            btnThemMoi.Click += btnThemMoi_Click;
            // 
            // grpDanhSach
            // 
            grpDanhSach.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDanhSach.Controls.Add(dgvSanBong);
            grpDanhSach.Controls.Add(pnlSearch);
            grpDanhSach.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpDanhSach.ForeColor = Color.FromArgb(44, 62, 80);
            grpDanhSach.Location = new Point(12, 353);
            grpDanhSach.Name = "grpDanhSach";
            grpDanhSach.Size = new Size(1076, 290);
            grpDanhSach.TabIndex = 3;
            grpDanhSach.TabStop = false;
            grpDanhSach.Text = "DANH SÁCH SÂN BÓNG HIỆN CÓ";
            // 
            // dgvSanBong
            // 
            dgvSanBong.AllowUserToAddRows = false;
            dgvSanBong.AllowUserToDeleteRows = false;
            dgvSanBong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSanBong.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvSanBong.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvSanBong.ColumnHeadersHeight = 32;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvSanBong.DefaultCellStyle = dataGridViewCellStyle2;
            dgvSanBong.Dock = DockStyle.Fill;
            dgvSanBong.EnableHeadersVisualStyles = false;
            dgvSanBong.Location = new Point(3, 66);
            dgvSanBong.MultiSelect = false;
            dgvSanBong.Name = "dgvSanBong";
            dgvSanBong.ReadOnly = true;
            dgvSanBong.RowHeadersWidth = 30;
            dgvSanBong.RowTemplate.Height = 28;
            dgvSanBong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSanBong.Size = new Size(1070, 221);
            dgvSanBong.TabIndex = 1;
            dgvSanBong.CellClick += dgvSanBong_CellClick;
            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(btnHienTatCa);
            pnlSearch.Controls.Add(btnTimKiem);
            pnlSearch.Controls.Add(txtTimKiem);
            pnlSearch.Controls.Add(lblSearch);
            pnlSearch.Dock = DockStyle.Top;
            pnlSearch.Location = new Point(3, 21);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new Size(1070, 45);
            pnlSearch.TabIndex = 0;
            // 
            // btnHienTatCa
            // 
            btnHienTatCa.BackColor = Color.FromArgb(52, 73, 94);
            btnHienTatCa.FlatStyle = FlatStyle.Flat;
            btnHienTatCa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHienTatCa.ForeColor = Color.White;
            btnHienTatCa.Location = new Point(540, 7);
            btnHienTatCa.Name = "btnHienTatCa";
            btnHienTatCa.Size = new Size(110, 30);
            btnHienTatCa.TabIndex = 3;
            btnHienTatCa.Text = "Tải lại tất cả";
            btnHienTatCa.UseVisualStyleBackColor = false;
            btnHienTatCa.Click += btnHienTatCa_Click;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(41, 128, 185);
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(435, 7);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(95, 30);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 9.75F);
            txtTimKiem.Location = new Point(140, 10);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Nhập mã sân hoặc tên sân...";
            txtTimKiem.Size = new Size(280, 25);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.75F);
            lblSearch.Location = new Point(10, 13);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(122, 17);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Tìm kiếm sân bóng:";
            // 
            // frmQuanLySan
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1100, 655);
            Controls.Add(grpDanhSach);
            Controls.Add(pnlButtons);
            Controls.Add(grpThongTin);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1000, 650);
            Name = "frmQuanLySan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Sân bóng - Cập nhật dữ liệu vào MỘT bảng";
            Load += frmQuanLySan_Load;
            pnlHeader.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            pnlButtons.ResumeLayout(false);
            grpDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSanBong).EndInit();
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ResumeLayout(false);
        }
    }
}

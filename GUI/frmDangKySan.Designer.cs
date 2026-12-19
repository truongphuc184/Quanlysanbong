namespace QuanLySanBong.GUI
{
    partial class frmDangKySan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblHeader;
        private TabControl tabControlMain;
        private TabPage tabMasterDetail;
        private TabPage tabDanhSachPhieu;

        // VÙNG 1: MASTER
        private GroupBox grpMaster;
        private Label lblKhachHang;
        private ComboBox cboKhachHang;
        private Label lblSTT;
        private TextBox txtSTT;
        private Label lblLoaiSan;
        private ComboBox cboLoaiSan;
        private Label lblNgayDa;
        private DateTimePicker dtpNgayDa;
        private Label lblSanCa;
        private ComboBox cboSanCa;
        private Label lblNgayDangKy;
        private DateTimePicker dtpNgayDangKy;
        private Label lblTienCoc;
        private TextBox txtTienCoc;
        private Label lblNhanVien;
        private ComboBox cboNhanVien;
        private Label lblGhiChu;
        private TextBox txtGhiChu;

        // BẢNG TỔNG HỢP TIỀN
        private GroupBox grpTongHopTien;
        private Label lblTienSanTitle;
        private Label lblTienSanValue;
        private Label lblTienDichVuTitle;
        private Label lblTienDichVuValue;
        private Label lblTongChiPhiTitle;
        private Label lblTongChiPhiValue;
        private Label lblConLaiTitle;
        private Label lblConLaiValue;

        // VÙNG 2: DETAIL
        private GroupBox grpDetail;
        private Label lblDichVu;
        private ComboBox cboDichVu;
        private Label lblDonGiaDV;
        private TextBox txtDonGiaDV;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private Button btnThemDV;
        private Button btnCapNhatDV;
        private Button btnXoaDV;
        private DataGridView dgvChiTietDV;

        // ACTION BUTTONS
        private Panel pnlMasterActions;
        private Button btnPhieuMoi;
        private Button btnLuuPhieu;
        private Button btnCapNhatPhieu;
        private Button btnHuyPhieu;

        // TAB 2: DANH SÁCH PHIẾU
        private Panel pnlTab2Top;
        private Label lblTab2Title;
        private Button btnChonPhieuSua;
        private Button btnTaiLaiDanhSach;
        private DataGridView dgvDanhSachPhieu;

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
            DataGridViewCellStyle dgvHeaderStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dgvHeaderStyle2 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblHeader = new Label();
            tabControlMain = new TabControl();
            tabMasterDetail = new TabPage();
            pnlMasterActions = new Panel();
            btnHuyPhieu = new Button();
            btnCapNhatPhieu = new Button();
            btnLuuPhieu = new Button();
            btnPhieuMoi = new Button();
            grpDetail = new GroupBox();
            dgvChiTietDV = new DataGridView();
            btnXoaDV = new Button();
            btnCapNhatDV = new Button();
            btnThemDV = new Button();
            numSoLuong = new NumericUpDown();
            lblSoLuong = new Label();
            txtDonGiaDV = new TextBox();
            lblDonGiaDV = new Label();
            cboDichVu = new ComboBox();
            lblDichVu = new Label();
            grpTongHopTien = new GroupBox();
            lblConLaiValue = new Label();
            lblConLaiTitle = new Label();
            lblTongChiPhiValue = new Label();
            lblTongChiPhiTitle = new Label();
            lblTienDichVuValue = new Label();
            lblTienDichVuTitle = new Label();
            lblTienSanValue = new Label();
            lblTienSanTitle = new Label();
            grpMaster = new GroupBox();
            txtGhiChu = new TextBox();
            lblGhiChu = new Label();
            cboNhanVien = new ComboBox();
            lblNhanVien = new Label();
            txtTienCoc = new TextBox();
            lblTienCoc = new Label();
            dtpNgayDangKy = new DateTimePicker();
            lblNgayDangKy = new Label();
            cboSanCa = new ComboBox();
            lblSanCa = new Label();
            dtpNgayDa = new DateTimePicker();
            lblNgayDa = new Label();
            cboLoaiSan = new ComboBox();
            lblLoaiSan = new Label();
            txtSTT = new TextBox();
            lblSTT = new Label();
            cboKhachHang = new ComboBox();
            lblKhachHang = new Label();
            tabDanhSachPhieu = new TabPage();
            dgvDanhSachPhieu = new DataGridView();
            pnlTab2Top = new Panel();
            btnTaiLaiDanhSach = new Button();
            btnChonPhieuSua = new Button();
            lblTab2Title = new Label();
            pnlHeader.SuspendLayout();
            tabControlMain.SuspendLayout();
            tabMasterDetail.SuspendLayout();
            pnlMasterActions.SuspendLayout();
            grpDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietDV).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            grpTongHopTien.SuspendLayout();
            grpMaster.SuspendLayout();
            tabDanhSachPhieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhieu).BeginInit();
            pnlTab2Top.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(39, 174, 96);
            pnlHeader.Controls.Add(lblHeader);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1184, 55);
            pnlHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Fill;
            lblHeader.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold);
            lblHeader.ForeColor = Color.White;
            lblHeader.Location = new Point(0, 0);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(1184, 55);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "MODULE 2: LẬP & CẬP NHẬT PHIẾU ĐĂNG KÝ SÂN (MASTER - DETAIL)";
            lblHeader.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tabControlMain
            // 
            tabControlMain.Controls.Add(tabMasterDetail);
            tabControlMain.Controls.Add(tabDanhSachPhieu);
            tabControlMain.Dock = DockStyle.Fill;
            tabControlMain.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            tabControlMain.Location = new Point(0, 55);
            tabControlMain.Name = "tabControlMain";
            tabControlMain.SelectedIndex = 0;
            tabControlMain.Size = new Size(1184, 666);
            tabControlMain.TabIndex = 1;
            // 
            // tabMasterDetail
            // 
            tabMasterDetail.BackColor = Color.WhiteSmoke;
            tabMasterDetail.Controls.Add(pnlMasterActions);
            tabMasterDetail.Controls.Add(grpDetail);
            tabMasterDetail.Controls.Add(grpTongHopTien);
            tabMasterDetail.Controls.Add(grpMaster);
            tabMasterDetail.Location = new Point(4, 26);
            tabMasterDetail.Name = "tabMasterDetail";
            tabMasterDetail.Padding = new Padding(10);
            tabMasterDetail.Size = new Size(1176, 636);
            tabMasterDetail.TabIndex = 0;
            tabMasterDetail.Text = "  LẬP VÀ CẬP NHẬT PHIẾU ĐĂNG KÝ (MASTER - DETAIL)  ";
            // 
            // pnlMasterActions
            // 
            pnlMasterActions.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMasterActions.BackColor = Color.FromArgb(236, 240, 241);
            pnlMasterActions.BorderStyle = BorderStyle.FixedSingle;
            pnlMasterActions.Controls.Add(btnHuyPhieu);
            pnlMasterActions.Controls.Add(btnCapNhatPhieu);
            pnlMasterActions.Controls.Add(btnLuuPhieu);
            pnlMasterActions.Controls.Add(btnPhieuMoi);
            pnlMasterActions.Location = new Point(10, 575);
            pnlMasterActions.Name = "pnlMasterActions";
            pnlMasterActions.Size = new Size(1156, 50);
            pnlMasterActions.TabIndex = 3;
            // 
            // btnHuyPhieu
            // 
            btnHuyPhieu.BackColor = Color.FromArgb(192, 57, 43);
            btnHuyPhieu.FlatAppearance.BorderSize = 0;
            btnHuyPhieu.FlatStyle = FlatStyle.Flat;
            btnHuyPhieu.ForeColor = Color.White;
            btnHuyPhieu.Location = new Point(695, 7);
            btnHuyPhieu.Name = "btnHuyPhieu";
            btnHuyPhieu.Size = new Size(210, 35);
            btnHuyPhieu.TabIndex = 3;
            btnHuyPhieu.Text = "✕ Hủy Phiếu Đăng Ký";
            btnHuyPhieu.UseVisualStyleBackColor = false;
            btnHuyPhieu.Click += btnHuyPhieu_Click;
            // 
            // btnCapNhatPhieu
            // 
            btnCapNhatPhieu.BackColor = Color.FromArgb(230, 126, 34);
            btnCapNhatPhieu.FlatAppearance.BorderSize = 0;
            btnCapNhatPhieu.FlatStyle = FlatStyle.Flat;
            btnCapNhatPhieu.ForeColor = Color.White;
            btnCapNhatPhieu.Location = new Point(460, 7);
            btnCapNhatPhieu.Name = "btnCapNhatPhieu";
            btnCapNhatPhieu.Size = new Size(215, 35);
            btnCapNhatPhieu.TabIndex = 2;
            btnCapNhatPhieu.Text = "✎ Cập Nhật Phiếu Đăng Ký";
            btnCapNhatPhieu.UseVisualStyleBackColor = false;
            btnCapNhatPhieu.Click += btnCapNhatPhieu_Click;
            // 
            // btnLuuPhieu
            // 
            btnLuuPhieu.BackColor = Color.FromArgb(39, 174, 96);
            btnLuuPhieu.FlatAppearance.BorderSize = 0;
            btnLuuPhieu.FlatStyle = FlatStyle.Flat;
            btnLuuPhieu.ForeColor = Color.White;
            btnLuuPhieu.Location = new Point(200, 7);
            btnLuuPhieu.Name = "btnLuuPhieu";
            btnLuuPhieu.Size = new Size(240, 35);
            btnLuuPhieu.TabIndex = 1;
            btnLuuPhieu.Text = "💾 Lưu Phiếu Đăng Ký (Transaction)";
            btnLuuPhieu.UseVisualStyleBackColor = false;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            // 
            // btnPhieuMoi
            // 
            btnPhieuMoi.BackColor = Color.FromArgb(41, 128, 185);
            btnPhieuMoi.FlatAppearance.BorderSize = 0;
            btnPhieuMoi.FlatStyle = FlatStyle.Flat;
            btnPhieuMoi.ForeColor = Color.White;
            btnPhieuMoi.Location = new Point(15, 7);
            btnPhieuMoi.Name = "btnPhieuMoi";
            btnPhieuMoi.Size = new Size(165, 35);
            btnPhieuMoi.TabIndex = 0;
            btnPhieuMoi.Text = "+ Lập Phiếu Mới";
            btnPhieuMoi.UseVisualStyleBackColor = false;
            btnPhieuMoi.Click += btnPhieuMoi_Click;
            // 
            // grpDetail
            // 
            grpDetail.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            grpDetail.Controls.Add(dgvChiTietDV);
            grpDetail.Controls.Add(btnXoaDV);
            grpDetail.Controls.Add(btnCapNhatDV);
            grpDetail.Controls.Add(btnThemDV);
            grpDetail.Controls.Add(numSoLuong);
            grpDetail.Controls.Add(lblSoLuong);
            grpDetail.Controls.Add(txtDonGiaDV);
            grpDetail.Controls.Add(lblDonGiaDV);
            grpDetail.Controls.Add(cboDichVu);
            grpDetail.Controls.Add(lblDichVu);
            grpDetail.ForeColor = Color.FromArgb(44, 62, 80);
            grpDetail.Location = new Point(10, 275);
            grpDetail.Name = "grpDetail";
            grpDetail.Size = new Size(1156, 290);
            grpDetail.TabIndex = 2;
            grpDetail.TabStop = false;
            grpDetail.Text = "VÙNG 2: CỬA SỔ CHI TIẾT DỊCH VỤ ĐI KÈM (BẢNG CHITIETDANGKY - DETAIL)";
            // 
            // dgvChiTietDV
            // 
            dgvChiTietDV.AllowUserToAddRows = false;
            dgvChiTietDV.AllowUserToDeleteRows = false;
            dgvChiTietDV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTietDV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTietDV.BackgroundColor = Color.White;
            dgvHeaderStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle1.BackColor = Color.FromArgb(44, 62, 80);
            dgvHeaderStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvHeaderStyle1.ForeColor = Color.White;
            dgvHeaderStyle1.SelectionBackColor = SystemColors.Highlight;
            dgvHeaderStyle1.SelectionForeColor = SystemColors.HighlightText;
            dgvHeaderStyle1.WrapMode = DataGridViewTriState.True;
            dgvChiTietDV.ColumnHeadersDefaultCellStyle = dgvHeaderStyle1;
            dgvChiTietDV.ColumnHeadersHeight = 30;
            dgvChiTietDV.EnableHeadersVisualStyles = false;
            dgvChiTietDV.Location = new Point(15, 65);
            dgvChiTietDV.MultiSelect = false;
            dgvChiTietDV.Name = "dgvChiTietDV";
            dgvChiTietDV.ReadOnly = true;
            dgvChiTietDV.RowHeadersWidth = 30;
            dgvChiTietDV.RowTemplate.Height = 26;
            dgvChiTietDV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTietDV.Size = new Size(1125, 215);
            dgvChiTietDV.TabIndex = 9;
            dgvChiTietDV.CellClick += dgvChiTietDV_CellClick;
            // 
            // btnXoaDV
            // 
            btnXoaDV.BackColor = Color.FromArgb(192, 57, 43);
            btnXoaDV.FlatStyle = FlatStyle.Flat;
            btnXoaDV.ForeColor = Color.White;
            btnXoaDV.Location = new Point(1025, 23);
            btnXoaDV.Name = "btnXoaDV";
            btnXoaDV.Size = new Size(115, 30);
            btnXoaDV.TabIndex = 8;
            btnXoaDV.Text = "Xóa dòng";
            btnXoaDV.UseVisualStyleBackColor = false;
            btnXoaDV.Click += btnXoaDV_Click;
            // 
            // btnCapNhatDV
            // 
            btnCapNhatDV.BackColor = Color.FromArgb(230, 126, 34);
            btnCapNhatDV.FlatStyle = FlatStyle.Flat;
            btnCapNhatDV.ForeColor = Color.White;
            btnCapNhatDV.Location = new Point(895, 23);
            btnCapNhatDV.Name = "btnCapNhatDV";
            btnCapNhatDV.Size = new Size(120, 30);
            btnCapNhatDV.TabIndex = 7;
            btnCapNhatDV.Text = "Cập nhật SL";
            btnCapNhatDV.UseVisualStyleBackColor = false;
            btnCapNhatDV.Click += btnCapNhatDV_Click;
            // 
            // btnThemDV
            // 
            btnThemDV.BackColor = Color.FromArgb(39, 174, 96);
            btnThemDV.FlatStyle = FlatStyle.Flat;
            btnThemDV.ForeColor = Color.White;
            btnThemDV.Location = new Point(745, 23);
            btnThemDV.Name = "btnThemDV";
            btnThemDV.Size = new Size(140, 30);
            btnThemDV.TabIndex = 6;
            btnThemDV.Text = "+ Thêm dịch vụ";
            btnThemDV.UseVisualStyleBackColor = false;
            btnThemDV.Click += btnThemDV_Click;
            // 
            // numSoLuong
            // 
            numSoLuong.Font = new Font("Segoe UI", 9.75F);
            numSoLuong.Location = new Point(640, 26);
            numSoLuong.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(80, 25);
            numSoLuong.TabIndex = 5;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Font = new Font("Segoe UI", 9.75F);
            lblSoLuong.Location = new Point(545, 29);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(89, 17);
            lblSoLuong.TabIndex = 4;
            lblSoLuong.Text = "Số lượng (>0):";
            // 
            // txtDonGiaDV
            // 
            txtDonGiaDV.BackColor = Color.FromArgb(236, 240, 241);
            txtDonGiaDV.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtDonGiaDV.Location = new Point(410, 26);
            txtDonGiaDV.Name = "txtDonGiaDV";
            txtDonGiaDV.ReadOnly = true;
            txtDonGiaDV.Size = new Size(115, 25);
            txtDonGiaDV.TabIndex = 3;
            // 
            // lblDonGiaDV
            // 
            lblDonGiaDV.AutoSize = true;
            lblDonGiaDV.Font = new Font("Segoe UI", 9.75F);
            lblDonGiaDV.Location = new Point(350, 29);
            lblDonGiaDV.Name = "lblDonGiaDV";
            lblDonGiaDV.Size = new Size(57, 17);
            lblDonGiaDV.TabIndex = 2;
            lblDonGiaDV.Text = "Đơn giá:";
            // 
            // cboDichVu
            // 
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.Font = new Font("Segoe UI", 9.75F);
            cboDichVu.FormattingEnabled = true;
            cboDichVu.Location = new Point(105, 26);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(230, 25);
            cboDichVu.TabIndex = 1;
            cboDichVu.SelectedIndexChanged += cboDichVu_SelectedIndexChanged;
            // 
            // lblDichVu
            // 
            lblDichVu.AutoSize = true;
            lblDichVu.Font = new Font("Segoe UI", 9.75F);
            lblDichVu.Location = new Point(15, 29);
            lblDichVu.Name = "lblDichVu";
            lblDichVu.Size = new Size(86, 17);
            lblDichVu.TabIndex = 0;
            lblDichVu.Text = "Chọn dịch vụ:";
            // 
            // grpTongHopTien
            // 
            grpTongHopTien.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            grpTongHopTien.BackColor = Color.FromArgb(245, 251, 248);
            grpTongHopTien.Controls.Add(lblConLaiValue);
            grpTongHopTien.Controls.Add(lblConLaiTitle);
            grpTongHopTien.Controls.Add(lblTongChiPhiValue);
            grpTongHopTien.Controls.Add(lblTongChiPhiTitle);
            grpTongHopTien.Controls.Add(lblTienDichVuValue);
            grpTongHopTien.Controls.Add(lblTienDichVuTitle);
            grpTongHopTien.Controls.Add(lblTienSanValue);
            grpTongHopTien.Controls.Add(lblTienSanTitle);
            grpTongHopTien.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            grpTongHopTien.ForeColor = Color.FromArgb(39, 174, 96);
            grpTongHopTien.Location = new Point(810, 10);
            grpTongHopTien.Name = "grpTongHopTien";
            grpTongHopTien.Size = new Size(356, 255);
            grpTongHopTien.TabIndex = 1;
            grpTongHopTien.TabStop = false;
            grpTongHopTien.Text = "TỔNG HỢP CHI PHÍ (REAL-TIME VNĐ)";
            // 
            // lblConLaiValue
            // 
            lblConLaiValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblConLaiValue.ForeColor = Color.FromArgb(192, 57, 43);
            lblConLaiValue.Location = new Point(160, 195);
            lblConLaiValue.Name = "lblConLaiValue";
            lblConLaiValue.Size = new Size(185, 25);
            lblConLaiValue.TabIndex = 7;
            lblConLaiValue.Text = "0 đ";
            lblConLaiValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblConLaiTitle
            // 
            lblConLaiTitle.AutoSize = true;
            lblConLaiTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblConLaiTitle.ForeColor = Color.FromArgb(192, 57, 43);
            lblConLaiTitle.Location = new Point(15, 198);
            lblConLaiTitle.Name = "lblConLaiTitle";
            lblConLaiTitle.Size = new Size(137, 19);
            lblConLaiTitle.TabIndex = 6;
            lblConLaiTitle.Text = "Số tiền còn lại trả:";
            // 
            // lblTongChiPhiValue
            // 
            lblTongChiPhiValue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongChiPhiValue.ForeColor = Color.FromArgb(41, 128, 185);
            lblTongChiPhiValue.Location = new Point(160, 140);
            lblTongChiPhiValue.Name = "lblTongChiPhiValue";
            lblTongChiPhiValue.Size = new Size(185, 25);
            lblTongChiPhiValue.TabIndex = 5;
            lblTongChiPhiValue.Text = "0 đ";
            lblTongChiPhiValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTongChiPhiTitle
            // 
            lblTongChiPhiTitle.AutoSize = true;
            lblTongChiPhiTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongChiPhiTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblTongChiPhiTitle.Location = new Point(15, 143);
            lblTongChiPhiTitle.Name = "lblTongChiPhiTitle";
            lblTongChiPhiTitle.Size = new Size(140, 19);
            lblTongChiPhiTitle.TabIndex = 4;
            lblTongChiPhiTitle.Text = "TỔNG CHI PHÍ PHIẾU:";
            // 
            // lblTienDichVuValue
            // 
            lblTienDichVuValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTienDichVuValue.ForeColor = Color.FromArgb(44, 62, 80);
            lblTienDichVuValue.Location = new Point(160, 85);
            lblTienDichVuValue.Name = "lblTienDichVuValue";
            lblTienDichVuValue.Size = new Size(185, 20);
            lblTienDichVuValue.TabIndex = 3;
            lblTienDichVuValue.Text = "0 đ";
            lblTienDichVuValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTienDichVuTitle
            // 
            lblTienDichVuTitle.AutoSize = true;
            lblTienDichVuTitle.Font = new Font("Segoe UI", 9.75F);
            lblTienDichVuTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTienDichVuTitle.Location = new Point(15, 87);
            lblTienDichVuTitle.Name = "lblTienDichVuTitle";
            lblTienDichVuTitle.Size = new Size(122, 17);
            lblTienDichVuTitle.TabIndex = 2;
            lblTienDichVuTitle.Text = "Tổng tiền dịch vụ (+):";
            // 
            // lblTienSanValue
            // 
            lblTienSanValue.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTienSanValue.ForeColor = Color.FromArgb(44, 62, 80);
            lblTienSanValue.Location = new Point(160, 40);
            lblTienSanValue.Name = "lblTienSanValue";
            lblTienSanValue.Size = new Size(185, 20);
            lblTienSanValue.TabIndex = 1;
            lblTienSanValue.Text = "0 đ";
            lblTienSanValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTienSanTitle
            // 
            lblTienSanTitle.AutoSize = true;
            lblTienSanTitle.Font = new Font("Segoe UI", 9.75F);
            lblTienSanTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTienSanTitle.Location = new Point(15, 42);
            lblTienSanTitle.Name = "lblTienSanTitle";
            lblTienSanTitle.Size = new Size(107, 17);
            lblTienSanTitle.TabIndex = 0;
            lblTienSanTitle.Text = "Tiền thuê sân (*):";
            // 
            // grpMaster
            // 
            grpMaster.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpMaster.Controls.Add(txtGhiChu);
            grpMaster.Controls.Add(lblGhiChu);
            grpMaster.Controls.Add(cboNhanVien);
            grpMaster.Controls.Add(lblNhanVien);
            grpMaster.Controls.Add(txtTienCoc);
            grpMaster.Controls.Add(lblTienCoc);
            grpMaster.Controls.Add(dtpNgayDangKy);
            grpMaster.Controls.Add(lblNgayDangKy);
            grpMaster.Controls.Add(cboSanCa);
            grpMaster.Controls.Add(lblSanCa);
            grpMaster.Controls.Add(dtpNgayDa);
            grpMaster.Controls.Add(lblNgayDa);
            grpMaster.Controls.Add(cboLoaiSan);
            grpMaster.Controls.Add(lblLoaiSan);
            grpMaster.Controls.Add(txtSTT);
            grpMaster.Controls.Add(lblSTT);
            grpMaster.Controls.Add(cboKhachHang);
            grpMaster.Controls.Add(lblKhachHang);
            grpMaster.ForeColor = Color.FromArgb(44, 62, 80);
            grpMaster.Location = new Point(10, 10);
            grpMaster.Name = "grpMaster";
            grpMaster.Size = new Size(785, 255);
            grpMaster.TabIndex = 0;
            grpMaster.TabStop = false;
            grpMaster.Text = "VÙNG 1: CỬA SỔ PHIẾU ĐĂNG KÝ (BẢNG DANGKY - MASTER)";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGhiChu.Font = new Font("Segoe UI", 9.75F);
            txtGhiChu.Location = new Point(135, 215);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(630, 25);
            txtGhiChu.TabIndex = 17;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Font = new Font("Segoe UI", 9.75F);
            lblGhiChu.Location = new Point(15, 218);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(54, 17);
            lblGhiChu.TabIndex = 16;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // cboNhanVien
            // 
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.Font = new Font("Segoe UI", 9.75F);
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(515, 175);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(250, 25);
            cboNhanVien.TabIndex = 15;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Font = new Font("Segoe UI", 9.75F);
            lblNhanVien.Location = new Point(415, 178);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(88, 17);
            lblNhanVien.TabIndex = 14;
            lblNhanVien.Text = "NV xác nhận:";
            // 
            // txtTienCoc
            // 
            txtTienCoc.Font = new Font("Segoe UI", 9.75F);
            txtTienCoc.Location = new Point(135, 175);
            txtTienCoc.Name = "txtTienCoc";
            txtTienCoc.Size = new Size(245, 25);
            txtTienCoc.TabIndex = 13;
            txtTienCoc.Text = "0";
            txtTienCoc.TextChanged += txtTienCoc_TextChanged;
            // 
            // lblTienCoc
            // 
            lblTienCoc.AutoSize = true;
            lblTienCoc.Font = new Font("Segoe UI", 9.75F);
            lblTienCoc.Location = new Point(15, 178);
            lblTienCoc.Name = "lblTienCoc";
            lblTienCoc.Size = new Size(81, 17);
            lblTienCoc.TabIndex = 12;
            lblTienCoc.Text = "Tiền cọc (đ):";
            // 
            // dtpNgayDangKy
            // 
            dtpNgayDangKy.CustomFormat = "dd/MM/yyyy";
            dtpNgayDangKy.Font = new Font("Segoe UI", 9.75F);
            dtpNgayDangKy.Format = DateTimePickerFormat.Custom;
            dtpNgayDangKy.Location = new Point(515, 135);
            dtpNgayDangKy.Name = "dtpNgayDangKy";
            dtpNgayDangKy.Size = new Size(250, 25);
            dtpNgayDangKy.TabIndex = 11;
            // 
            // lblNgayDangKy
            // 
            lblNgayDangKy.AutoSize = true;
            lblNgayDangKy.Font = new Font("Segoe UI", 9.75F);
            lblNgayDangKy.Location = new Point(415, 138);
            lblNgayDangKy.Name = "lblNgayDangKy";
            lblNgayDangKy.Size = new Size(92, 17);
            lblNgayDangKy.TabIndex = 10;
            lblNgayDangKy.Text = "Ngày đăng ký:";
            // 
            // cboSanCa
            // 
            cboSanCa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboSanCa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanCa.Font = new Font("Segoe UI", 9.75F);
            cboSanCa.FormattingEnabled = true;
            cboSanCa.Location = new Point(135, 135);
            cboSanCa.Name = "cboSanCa";
            cboSanCa.Size = new Size(245, 25);
            cboSanCa.TabIndex = 9;
            cboSanCa.SelectedIndexChanged += cboSanCa_SelectedIndexChanged;
            // 
            // lblSanCa
            // 
            lblSanCa.AutoSize = true;
            lblSanCa.Font = new Font("Segoe UI", 9.75F);
            lblSanCa.Location = new Point(15, 138);
            lblSanCa.Name = "lblSanCa";
            lblSanCa.Size = new Size(116, 17);
            lblSanCa.TabIndex = 8;
            lblSanCa.Text = "Sân Ca trống (*):";
            // 
            // dtpNgayDa
            // 
            dtpNgayDa.CustomFormat = "dd/MM/yyyy";
            dtpNgayDa.Font = new Font("Segoe UI", 9.75F);
            dtpNgayDa.Format = DateTimePickerFormat.Custom;
            dtpNgayDa.Location = new Point(515, 95);
            dtpNgayDa.Name = "dtpNgayDa";
            dtpNgayDa.Size = new Size(250, 25);
            dtpNgayDa.TabIndex = 7;
            dtpNgayDa.ValueChanged += dtpNgayDa_ValueChanged;
            // 
            // lblNgayDa
            // 
            lblNgayDa.AutoSize = true;
            lblNgayDa.Font = new Font("Segoe UI", 9.75F);
            lblNgayDa.Location = new Point(415, 98);
            lblNgayDa.Name = "lblNgayDa";
            lblNgayDa.Size = new Size(79, 17);
            lblNgayDa.TabIndex = 6;
            lblNgayDa.Text = "Ngày đá (*):";
            // 
            // cboLoaiSan
            // 
            cboLoaiSan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiSan.Font = new Font("Segoe UI", 9.75F);
            cboLoaiSan.FormattingEnabled = true;
            cboLoaiSan.Location = new Point(135, 95);
            cboLoaiSan.Name = "cboLoaiSan";
            cboLoaiSan.Size = new Size(245, 25);
            cboLoaiSan.TabIndex = 5;
            cboLoaiSan.SelectedIndexChanged += cboLoaiSan_SelectedIndexChanged;
            // 
            // lblLoaiSan
            // 
            lblLoaiSan.AutoSize = true;
            lblLoaiSan.Font = new Font("Segoe UI", 9.75F);
            lblLoaiSan.Location = new Point(15, 98);
            lblLoaiSan.Name = "lblLoaiSan";
            lblLoaiSan.Size = new Size(79, 17);
            lblLoaiSan.TabIndex = 4;
            lblLoaiSan.Text = "Loại sân (*):";
            // 
            // txtSTT
            // 
            txtSTT.BackColor = Color.FromArgb(236, 240, 241);
            txtSTT.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            txtSTT.Location = new Point(515, 55);
            txtSTT.Name = "txtSTT";
            txtSTT.ReadOnly = true;
            txtSTT.Size = new Size(110, 25);
            txtSTT.TabIndex = 3;
            // 
            // lblSTT
            // 
            lblSTT.AutoSize = true;
            lblSTT.Font = new Font("Segoe UI", 9.75F);
            lblSTT.Location = new Point(415, 58);
            lblSTT.Name = "lblSTT";
            lblSTT.Size = new Size(93, 17);
            lblSTT.TabIndex = 2;
            lblSTT.Text = "STT phiếu (*):";
            // 
            // cboKhachHang
            // 
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.Font = new Font("Segoe UI", 9.75F);
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(135, 55);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(245, 25);
            cboKhachHang.TabIndex = 1;
            cboKhachHang.SelectedIndexChanged += cboKhachHang_SelectedIndexChanged;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Font = new Font("Segoe UI", 9.75F);
            lblKhachHang.Location = new Point(15, 58);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(100, 17);
            lblKhachHang.TabIndex = 0;
            lblKhachHang.Text = "Khách hàng (*):";
            // 
            // tabDanhSachPhieu
            // 
            tabDanhSachPhieu.BackColor = Color.WhiteSmoke;
            tabDanhSachPhieu.Controls.Add(dgvDanhSachPhieu);
            tabDanhSachPhieu.Controls.Add(pnlTab2Top);
            tabDanhSachPhieu.Location = new Point(4, 26);
            tabDanhSachPhieu.Name = "tabDanhSachPhieu";
            tabDanhSachPhieu.Padding = new Padding(10);
            tabDanhSachPhieu.Size = new Size(1176, 636);
            tabDanhSachPhieu.TabIndex = 1;
            tabDanhSachPhieu.Text = "  DANH SÁCH CÁC PHIẾU ĐÃ ĐĂNG KÝ HIỆN CÓ  ";
            // 
            // dgvDanhSachPhieu
            // 
            dgvDanhSachPhieu.AllowUserToAddRows = false;
            dgvDanhSachPhieu.AllowUserToDeleteRows = false;
            dgvDanhSachPhieu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDanhSachPhieu.BackgroundColor = Color.White;
            dgvHeaderStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHeaderStyle2.BackColor = Color.FromArgb(41, 128, 185);
            dgvHeaderStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            dgvHeaderStyle2.ForeColor = Color.White;
            dgvHeaderStyle2.SelectionBackColor = SystemColors.Highlight;
            dgvHeaderStyle2.SelectionForeColor = SystemColors.HighlightText;
            dgvHeaderStyle2.WrapMode = DataGridViewTriState.True;
            dgvDanhSachPhieu.ColumnHeadersDefaultCellStyle = dgvHeaderStyle2;
            dgvDanhSachPhieu.ColumnHeadersHeight = 32;
            dgvDanhSachPhieu.Dock = DockStyle.Fill;
            dgvDanhSachPhieu.EnableHeadersVisualStyles = false;
            dgvDanhSachPhieu.Location = new Point(10, 60);
            dgvDanhSachPhieu.MultiSelect = false;
            dgvDanhSachPhieu.Name = "dgvDanhSachPhieu";
            dgvDanhSachPhieu.ReadOnly = true;
            dgvDanhSachPhieu.RowHeadersWidth = 30;
            dgvDanhSachPhieu.RowTemplate.Height = 28;
            dgvDanhSachPhieu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDanhSachPhieu.Size = new Size(1156, 566);
            dgvDanhSachPhieu.TabIndex = 1;
            dgvDanhSachPhieu.CellDoubleClick += dgvDanhSachPhieu_CellDoubleClick;
            // 
            // pnlTab2Top
            // 
            pnlTab2Top.Controls.Add(btnTaiLaiDanhSach);
            pnlTab2Top.Controls.Add(btnChonPhieuSua);
            pnlTab2Top.Controls.Add(lblTab2Title);
            pnlTab2Top.Dock = DockStyle.Top;
            pnlTab2Top.Location = new Point(10, 10);
            pnlTab2Top.Name = "pnlTab2Top";
            pnlTab2Top.Size = new Size(1156, 50);
            pnlTab2Top.TabIndex = 0;
            // 
            // btnTaiLaiDanhSach
            // 
            btnTaiLaiDanhSach.BackColor = Color.FromArgb(52, 73, 94);
            btnTaiLaiDanhSach.FlatStyle = FlatStyle.Flat;
            btnTaiLaiDanhSach.ForeColor = Color.White;
            btnTaiLaiDanhSach.Location = new Point(335, 10);
            btnTaiLaiDanhSach.Name = "btnTaiLaiDanhSach";
            btnTaiLaiDanhSach.Size = new Size(125, 30);
            btnTaiLaiDanhSach.TabIndex = 2;
            btnTaiLaiDanhSach.Text = "Tải lại danh sách";
            btnTaiLaiDanhSach.UseVisualStyleBackColor = false;
            btnTaiLaiDanhSach.Click += btnTaiLaiDanhSach_Click;
            // 
            // btnChonPhieuSua
            // 
            btnChonPhieuSua.BackColor = Color.FromArgb(39, 174, 96);
            btnChonPhieuSua.FlatStyle = FlatStyle.Flat;
            btnChonPhieuSua.ForeColor = Color.White;
            btnChonPhieuSua.Location = new Point(10, 10);
            btnChonPhieuSua.Name = "btnChonPhieuSua";
            btnChonPhieuSua.Size = new Size(310, 30);
            btnChonPhieuSua.TabIndex = 1;
            btnChonPhieuSua.Text = "➔ Chọn phiếu này để Cập nhật / Hủy";
            btnChonPhieuSua.UseVisualStyleBackColor = false;
            btnChonPhieuSua.Click += btnChonPhieuSua_Click;
            // 
            // lblTab2Title
            // 
            lblTab2Title.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTab2Title.Font = new Font("Segoe UI", 9.75F, FontStyle.Italic);
            lblTab2Title.ForeColor = Color.DimGray;
            lblTab2Title.Location = new Point(560, 15);
            lblTab2Title.Name = "lblTab2Title";
            lblTab2Title.Size = new Size(590, 20);
            lblTab2Title.TabIndex = 0;
            lblTab2Title.Text = "(Nhấp đúp chuột vào một dòng hoặc bấm nút để chuyển sang màn hình sửa/hủy phiếu)";
            lblTab2Title.TextAlign = ContentAlignment.MiddleRight;
            // 
            // frmDangKySan
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1184, 721);
            Controls.Add(tabControlMain);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F);
            MinimumSize = new Size(1100, 700);
            Name = "frmDangKySan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lập và Cập nhật Phiếu Đăng Ký Sân Bóng - Master - Detail";
            Load += frmDangKySan_Load;
            pnlHeader.ResumeLayout(false);
            tabControlMain.ResumeLayout(false);
            tabMasterDetail.ResumeLayout(false);
            pnlMasterActions.ResumeLayout(false);
            grpDetail.ResumeLayout(false);
            grpDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietDV).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            grpTongHopTien.ResumeLayout(false);
            grpTongHopTien.PerformLayout();
            grpMaster.ResumeLayout(false);
            grpMaster.PerformLayout();
            tabDanhSachPhieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDanhSachPhieu).EndInit();
            pnlTab2Top.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}

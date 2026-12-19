using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QuanLySanBong.BLL;
using QuanLySanBong.Models;

namespace QuanLySanBong.GUI
{
    public partial class frmQuanLySan : Form
    {
        private readonly QuanLySanBLL _bll = new QuanLySanBLL();
        private byte[]? _currentImageBytes = null;

        public frmQuanLySan()
        {
            InitializeComponent();
        }

        private void frmQuanLySan_Load(object sender, EventArgs e)
        {
            LoadLoaiSanComboBox();
            LoadDanhSachSan();
            ResetForm();
        }

        private void LoadLoaiSanComboBox()
        {
            try
            {
                var dsLoai = _bll.LayDanhSachLoaiSan();
                cboLoaiSan.DataSource = dsLoai;
                cboLoaiSan.DisplayMember = "TenLoai";
                cboLoaiSan.ValueMember = "MaLoai";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục Loại sân:\n{ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachSan(List<San>? list = null)
        {
            try
            {
                var data = list ?? _bll.LayDanhSachSan();
                dgvSanBong.DataSource = null;
                dgvSanBong.DataSource = data;

                // Cấu hình tiêu đề cột hiển thị
                if (dgvSanBong.Columns["ID"] is { } colId) colId.HeaderText = "ID";
                if (dgvSanBong.Columns["MaSan"] is { } colMa) colMa.HeaderText = "Mã Sân (UID)";
                if (dgvSanBong.Columns["TenSan"] is { } colTen) colTen.HeaderText = "Tên Sân";
                if (dgvSanBong.Columns["TenLoai"] is { } colLoai) colLoai.HeaderText = "Loại Sân";
                if (dgvSanBong.Columns["NgayHoatDong"] is { } colNgay)
                {
                    colNgay.HeaderText = "Ngày Hoạt Động";
                    colNgay.DefaultCellStyle.Format = "dd/MM/yyyy";
                }
                if (dgvSanBong.Columns["TinhTrang"] is { } colTT) colTT.HeaderText = "Tình Trạng";
                if (dgvSanBong.Columns["GhiChu"] is { } colGC) colGC.HeaderText = "Ghi Chú";

                // Ẩn cột dữ liệu nhị phân BLOB và MaLoai trên lưới để tối ưu bộ nhớ
                if (dgvSanBong.Columns["HinhAnh"] is { } colAnh) colAnh.Visible = false;
                if (dgvSanBong.Columns["MaLoai"] is { } colMaLoai) colMaLoai.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách sân:\n{ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetForm()
        {
            txtID.Text = "(Tự tăng)";
            txtMaSan.Text = string.Empty;
            txtMaSan.ReadOnly = false;
            txtTenSan.Text = string.Empty;
            if (cboLoaiSan.Items.Count > 0) cboLoaiSan.SelectedIndex = 0;
            dtpNgayHoatDong.Value = DateTime.Today;
            cboTinhTrang.SelectedItem = "Đang hoạt động";
            txtGhiChu.Text = string.Empty;

            // Xóa ảnh
            _currentImageBytes = null;
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }

            btnLuu.Enabled = true;
            btnCapNhat.Enabled = false;
            btnXoa.Enabled = false;
            txtMaSan.Focus();
        }

        private void dgvSanBong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvSanBong.Rows.Count) return;

            var san = dgvSanBong.Rows[e.RowIndex].DataBoundItem as San;
            if (san == null) return;

            txtID.Text = san.ID.ToString();
            txtMaSan.Text = san.MaSan;
            txtMaSan.ReadOnly = true; // Không cho sửa khóa duy nhất khi đang xem/cập nhật
            txtTenSan.Text = san.TenSan;
            cboLoaiSan.SelectedValue = san.MaLoai;
            dtpNgayHoatDong.Value = san.NgayHoatDong;
            cboTinhTrang.SelectedItem = san.TinhTrang;
            txtGhiChu.Text = san.GhiChu ?? string.Empty;

            // Hiển thị hình ảnh từ byte[] BLOB
            _currentImageBytes = san.HinhAnh;
            HienThiAnhTuBytes(_currentImageBytes);

            btnLuu.Enabled = false;
            btnCapNhat.Enabled = true;
            btnXoa.Enabled = true;
        }

        private void HienThiAnhTuBytes(byte[]? bytes)
        {
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }

            if (bytes != null && bytes.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream(bytes);
                    picHinhAnh.Image = Image.FromStream(ms);
                }
                catch
                {
                    picHinhAnh.Image = null;
                }
            }
        }

        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                var san = new San
                {
                    MaSan = txtMaSan.Text.Trim(),
                    TenSan = txtTenSan.Text.Trim(),
                    MaLoai = cboLoaiSan.SelectedValue?.ToString() ?? "",
                    NgayHoatDong = dtpNgayHoatDong.Value.Date,
                    TinhTrang = cboTinhTrang.SelectedItem?.ToString() ?? "Đang hoạt động",
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    HinhAnh = _currentImageBytes
                };

                _bll.ThemSan(san);
                MessageBox.Show($"Thêm sân bóng [{san.TenSan}] thành công với ID = {san.ID}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachSan();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi thêm mới sân bóng:\n{ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtID.Text, out int id) || id <= 0)
                {
                    MessageBox.Show("Vui lòng chọn một sân bóng trong danh sách để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var san = new San
                {
                    ID = id,
                    MaSan = txtMaSan.Text.Trim(),
                    TenSan = txtTenSan.Text.Trim(),
                    MaLoai = cboLoaiSan.SelectedValue?.ToString() ?? "",
                    NgayHoatDong = dtpNgayHoatDong.Value.Date,
                    TinhTrang = cboTinhTrang.SelectedItem?.ToString() ?? "Đang hoạt động",
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    HinhAnh = _currentImageBytes
                };

                _bll.CapNhatSan(san);
                MessageBox.Show($"Cập nhật thông tin sân [{san.TenSan}] thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDanhSachSan();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật sân bóng:\n{ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string maSan = txtMaSan.Text.Trim();
            string tenSan = txtTenSan.Text.Trim();

            if (string.IsNullOrWhiteSpace(maSan))
            {
                MessageBox.Show("Vui lòng chọn một sân bóng trong bảng để thực hiện xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sân [{tenSan}] (Mã: {maSan}) khỏi hệ thống không?\n\nLưu ý: Hệ thống sẽ tự động kiểm tra toàn vẹn tham chiếu khóa ngoại trong SanCa và DangKy.",
                "Xác nhận xóa sân",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _bll.XoaSan(maSan);
                    MessageBox.Show($"Đã xóa thành công sân [{tenSan}]!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDanhSachSan();
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"KHÔNG THỂ XÓA:\n\n{ex.Message}", "Ràng buộc toàn vẹn dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Chọn hình ảnh sân bóng",
                Filter = "File ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tất cả tệp (*.*)|*.*",
                Multiselect = false
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _currentImageBytes = File.ReadAllBytes(ofd.FileName);
                    HienThiAnhTuBytes(_currentImageBytes);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Không thể đọc tệp hình ảnh:\n{ex.Message}", "Lỗi đọc file", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXoaAnh_Click(object sender, EventArgs e)
        {
            _currentImageBytes = null;
            if (picHinhAnh.Image != null)
            {
                picHinhAnh.Image.Dispose();
                picHinhAnh.Image = null;
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            ThucHienTimKiem();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ThucHienTimKiem();
            }
        }

        private void ThucHienTimKiem()
        {
            string keyword = txtTimKiem.Text.Trim();
            var results = _bll.TimKiemSan(keyword);
            LoadDanhSachSan(results);
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            txtTimKiem.Text = string.Empty;
            LoadDanhSachSan();
        }
    }
}

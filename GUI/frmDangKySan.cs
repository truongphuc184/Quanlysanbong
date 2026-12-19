using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QuanLySanBong.BLL;
using QuanLySanBong.Models;

namespace QuanLySanBong.GUI
{
    public partial class frmDangKySan : Form
    {
        private readonly DangKyBLL _bll = new DangKyBLL();

        // Danh sách chi tiết dịch vụ tạm thời của phiếu hiện tại
        private readonly List<ChiTietDangKy> _listChiTiet = new List<ChiTietDangKy>();
        private bool _isEditing = false;
        private double _giaSanHienTai = 0;

        public frmDangKySan()
        {
            InitializeComponent();
        }

        private void frmDangKySan_Load(object sender, EventArgs e)
        {
            LoadComboboxes();
            TaoMoiPhieu();
            LoadDanhSachPhieuDaLap();
        }

        private void LoadComboboxes()
        {
            try
            {
                // 1. Nạp Khách hàng (Loai = 'KH')
                var dsKH = _bll.LayDanhSachKhachHang();
                cboKhachHang.DataSource = dsKH;
                cboKhachHang.DisplayMember = "HoTen";
                cboKhachHang.ValueMember = "MaTK";

                // 2. Nạp Nhân viên (Loai = 'NV')
                var dsNV = _bll.LayDanhSachNhanVien();
                cboNhanVien.DataSource = dsNV;
                cboNhanVien.DisplayMember = "HoTen";
                cboNhanVien.ValueMember = "MaTK";

                // 3. Nạp Loại sân
                var dsLoai = _bll.LayDanhSachLoaiSan();
                cboLoaiSan.DataSource = dsLoai;
                cboLoaiSan.DisplayMember = "TenLoai";
                cboLoaiSan.ValueMember = "MaLoai";

                // 4. Nạp Dịch vụ
                var dsDV = _bll.LayDanhSachDichVu();
                cboDichVu.DataSource = dsDV;
                cboDichVu.DisplayMember = "TenDV";
                cboDichVu.ValueMember = "MaDV";

                if (cboDichVu.SelectedItem is DichVu dv)
                {
                    txtDonGiaDV.Text = dv.DonGia.ToString("N0");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi tạo danh mục:\n{ex.Message}", "Lỗi CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaoMoiPhieu()
        {
            _isEditing = false;
            cboKhachHang.Enabled = true;
            cboLoaiSan.Enabled = true;
            dtpNgayDa.Enabled = true;
            cboSanCa.Enabled = true;
            dtpNgayDangKy.Value = DateTime.Today;
            dtpNgayDa.Value = DateTime.Today;
            txtTienCoc.Text = "0";
            txtGhiChu.Text = string.Empty;

            _listChiTiet.Clear();
            HienThiChiTietDichVu();

            btnLuuPhieu.Enabled = true;
            btnCapNhatPhieu.Enabled = false;
            btnHuyPhieu.Enabled = false;

            CapNhatSTTKhachHang();
            NapDanhSachSanCaTrong();
            CapNhatTongHopTien();
        }

        private void CapNhatSTTKhachHang()
        {
            if (_isEditing) return;

            if (cboKhachHang.SelectedValue is string maTK_KH && !string.IsNullOrWhiteSpace(maTK_KH))
            {
                try
                {
                    int nextSTT = _bll.LaySTTTiepTheo(maTK_KH);
                    txtSTT.Text = nextSTT.ToString();
                }
                catch
                {
                    txtSTT.Text = "1";
                }
            }
        }

        private void NapDanhSachSanCaTrong()
        {
            if (_isEditing) return;

            if (cboLoaiSan.SelectedValue is string maLoai && !string.IsNullOrWhiteSpace(maLoai))
            {
                DateTime ngay = dtpNgayDa.Value.Date;
                try
                {
                    var dsSanCa = _bll.LayDanhSachSanCaTrong(maLoai, ngay);
                    cboSanCa.DataSource = null;
                    cboSanCa.DataSource = dsSanCa;
                    cboSanCa.DisplayMember = "ToString";
                    cboSanCa.ValueMember = "STT";

                    if (dsSanCa.Count > 0)
                    {
                        var sc = dsSanCa[0];
                        _giaSanHienTai = sc.Gia;
                    }
                    else
                    {
                        _giaSanHienTai = 0;
                    }
                }
                catch (Exception ex)
                {
                    cboSanCa.DataSource = null;
                    _giaSanHienTai = 0;
                    MessageBox.Show($"Lỗi nạp danh sách sân ca:\n{ex.Message}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            CapNhatTongHopTien();
        }

        private void CapNhatTongHopTien()
        {
            double tienDichVu = _listChiTiet.Sum(c => c.thanhTien());
            double tongChiPhi = _giaSanHienTai + tienDichVu;

            double.TryParse(txtTienCoc.Text.Trim().Replace(",", "").Replace(".", ""), out double tienCoc);
            if (tienCoc < 0) tienCoc = 0;

            double conLai = Math.Max(0, tongChiPhi - tienCoc);

            lblTienSanValue.Text = $"{_giaSanHienTai:N0} đ";
            lblTienDichVuValue.Text = $"{tienDichVu:N0} đ";
            lblTongChiPhiValue.Text = $"{tongChiPhi:N0} đ";
            lblConLaiValue.Text = $"{conLai:N0} đ";
        }

        private void HienThiChiTietDichVu()
        {
            dgvChiTietDV.DataSource = null;
            var displayList = _listChiTiet.Select(ct => new
            {
                ct.MaDV,
                ct.TenDV,
                ct.SoLuong,
                DonGia = ct.DonGia.ToString("N0") + " đ",
                ThanhTien = ct.thanhTien().ToString("N0") + " đ"
            }).ToList();

            dgvChiTietDV.DataSource = displayList;

            if (dgvChiTietDV.Columns["MaDV"] is { } colMaDV) colMaDV.HeaderText = "Mã DV";
            if (dgvChiTietDV.Columns["TenDV"] is { } colTenDV) colTenDV.HeaderText = "Tên Dịch Vụ";
            if (dgvChiTietDV.Columns["SoLuong"] is { } colSL) colSL.HeaderText = "Số Lượng";
            if (dgvChiTietDV.Columns["DonGia"] is { } colDG) colDG.HeaderText = "Đơn Giá";
            if (dgvChiTietDV.Columns["ThanhTien"] is { } colTT) colTT.HeaderText = "Thành Tiền";

            CapNhatTongHopTien();
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatSTTKhachHang();
        }

        private void cboLoaiSan_SelectedIndexChanged(object sender, EventArgs e)
        {
            NapDanhSachSanCaTrong();
        }

        private void dtpNgayDa_ValueChanged(object sender, EventArgs e)
        {
            NapDanhSachSanCaTrong();
        }

        private void cboSanCa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboSanCa.SelectedItem is SanCa sc)
            {
                _giaSanHienTai = sc.Gia;
            }
            else
            {
                _giaSanHienTai = 0;
            }
            CapNhatTongHopTien();
        }

        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem is DichVu dv)
            {
                txtDonGiaDV.Text = dv.DonGia.ToString("N0");
            }
        }

        private void txtTienCoc_TextChanged(object sender, EventArgs e)
        {
            CapNhatTongHopTien();
        }

        // ==========================================
        // THAO TÁC TRÊN LƯỚI CHI TIẾT DỊCH VỤ (DETAIL)
        // ==========================================
        private void btnThemDV_Click(object sender, EventArgs e)
        {
            if (cboDichVu.SelectedItem is not DichVu dv)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soLuong = (int)numSoLuong.Value;
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng dịch vụ phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Nếu đã có trong danh sách thì cộng dồn số lượng theo yêu cầu đặc tả
            var tonTai = _listChiTiet.FirstOrDefault(c => c.MaDV == dv.MaDV);
            if (tonTai != null)
            {
                tonTai.SoLuong += soLuong;
            }
            else
            {
                _listChiTiet.Add(new ChiTietDangKy
                {
                    MaDV = dv.MaDV,
                    TenDV = dv.TenDV,
                    SoLuong = soLuong,
                    DonGia = dv.DonGia
                });
            }

            HienThiChiTietDichVu();
            numSoLuong.Value = 1;
        }

        private void btnCapNhatDV_Click(object sender, EventArgs e)
        {
            if (dgvChiTietDV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng dịch vụ trên lưới để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDV = dgvChiTietDV.CurrentRow.Cells["MaDV"].Value?.ToString() ?? "";
            var item = _listChiTiet.FirstOrDefault(c => c.MaDV == maDV);
            if (item != null)
            {
                item.SoLuong = (int)numSoLuong.Value;
                HienThiChiTietDichVu();
                MessageBox.Show($"Đã cập nhật số lượng dịch vụ [{item.TenDV}] thành {item.SoLuong}!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoaDV_Click(object sender, EventArgs e)
        {
            if (dgvChiTietDV.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một dòng dịch vụ cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDV = dgvChiTietDV.CurrentRow.Cells["MaDV"].Value?.ToString() ?? "";
            var item = _listChiTiet.FirstOrDefault(c => c.MaDV == maDV);
            if (item != null)
            {
                _listChiTiet.Remove(item);
                HienThiChiTietDichVu();
            }
        }

        private void dgvChiTietDV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvChiTietDV.Rows.Count) return;

            string maDV = dgvChiTietDV.Rows[e.RowIndex].Cells["MaDV"].Value?.ToString() ?? "";
            var item = _listChiTiet.FirstOrDefault(c => c.MaDV == maDV);
            if (item != null)
            {
                cboDichVu.SelectedValue = item.MaDV;
                numSoLuong.Value = item.SoLuong;
            }
        }

        // ==========================================
        // THAO TÁC LƯU / CẬP NHẬT / HỦY (TRANSACTION)
        // ==========================================
        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboSanCa.SelectedItem is not SanCa sc)
                {
                    MessageBox.Show("Vui lòng chọn Sân Ca còn trống để đặt!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtTienCoc.Text.Trim().Replace(",", "").Replace(".", ""), out double tienCoc) || tienCoc < 0)
                {
                    MessageBox.Show("Tiền cọc không hợp lệ (phải >= 0)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTK_KH = cboKhachHang.SelectedValue?.ToString() ?? "";
                string? maTK_NV = cboNhanVien.SelectedValue?.ToString();

                var dk = new DangKy
                {
                    MaTK_KH = maTK_KH,
                    NgayDangKy = dtpNgayDangKy.Value.Date,
                    TienCoc = tienCoc,
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    MaSan = sc.MaSan,
                    Ngay = sc.Ngay.Date,
                    STT_Ca = sc.STT,
                    MaTK_NV_XacNhan = string.IsNullOrWhiteSpace(maTK_NV) ? null : maTK_NV,
                    GiaSan = sc.Gia
                };

                // Copy danh sách dịch vụ
                foreach (var ct in _listChiTiet)
                {
                    dk.ChiTiets.Add(new ChiTietDangKy
                    {
                        MaDV = ct.MaDV,
                        TenDV = ct.TenDV,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia
                    });
                }

                // Thực thi Transaction an toàn với SELECT ... FOR UPDATE chống trùng lịch
                _bll.LuuPhieuDangKy(dk);

                MessageBox.Show(
                    $"✓ LẬP PHIẾU ĐĂNG KÝ THÀNH CÔNG!\n\n" +
                    $"• Khách hàng: {cboKhachHang.Text}\n" +
                    $"• Số phiếu: #{dk.STT}\n" +
                    $"• Sân: {sc.TenSan} (Ca {sc.Ca})\n" +
                    $"• Ngày đá: {sc.Ngay:dd/MM/yyyy}\n" +
                    $"• Tổng chi phí: {dk.tinhTien():N0} đ\n" +
                    $"• Đã cọc: {dk.TienCoc:N0} đ\n" +
                    $"• Trạng thái Sân Ca đã chuyển thành: 'Đã đặt'.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                TaoMoiPhieu();
                LoadDanhSachPhieuDaLap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"LỖI GIAO DỊCH (TRANSACTION ROLLBACK):\n\n{ex.Message}", "Lỗi đặt sân", MessageBoxButtons.OK, MessageBoxIcon.Error);
                NapDanhSachSanCaTrong(); // Tải lại danh sách ca để cập nhật trạng thái mới nhất
            }
        }

        private void btnCapNhatPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtSTT.Text, out int stt) || stt <= 0)
                {
                    MessageBox.Show("Số thứ tự phiếu không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!double.TryParse(txtTienCoc.Text.Trim().Replace(",", "").Replace(".", ""), out double tienCoc) || tienCoc < 0)
                {
                    MessageBox.Show("Tiền cọc không hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maTK_KH = cboKhachHang.SelectedValue?.ToString() ?? "";
                string? maTK_NV = cboNhanVien.SelectedValue?.ToString();

                var dk = new DangKy
                {
                    MaTK_KH = maTK_KH,
                    STT = stt,
                    TienCoc = tienCoc,
                    GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                    MaTK_NV_XacNhan = string.IsNullOrWhiteSpace(maTK_NV) ? null : maTK_NV
                };

                foreach (var ct in _listChiTiet)
                {
                    dk.ChiTiets.Add(new ChiTietDangKy
                    {
                        MaDV = ct.MaDV,
                        TenDV = ct.TenDV,
                        SoLuong = ct.SoLuong,
                        DonGia = ct.DonGia
                    });
                }

                _bll.CapNhatPhieuDangKy(dk);

                MessageBox.Show($"Cập nhật phiếu đăng ký #{stt} thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachPhieuDaLap();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật phiếu đăng ký:\n{ex.Message}", "Cảnh báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSTT.Text, out int stt) || stt <= 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu đăng ký hợp lệ để hủy!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maTK_KH = cboKhachHang.SelectedValue?.ToString() ?? "";
            string tenKH = cboKhachHang.Text;

            var confirm = MessageBox.Show(
                $"Bạn có chắc chắn muốn HỦY phiếu đăng ký #{stt} của khách hàng [{tenKH}] không?\n\n" +
                $"Hệ thống sẽ:\n" +
                $"1. Kiểm tra phiếu chưa xuất hóa đơn\n" +
                $"2. Xóa thông tin đăng ký & chi tiết dịch vụ\n" +
                $"3. Mở lại trạng thái Sân Ca về 'Trống' để khách khác có thể đặt.",
                "Xác nhận hủy phiếu đăng ký",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _bll.HuyPhieuDangKy(maTK_KH, stt);
                    MessageBox.Show($"Đã hủy thành công phiếu đăng ký #{stt}! Sân ca đã được chuyển về trạng thái 'Trống'.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    TaoMoiPhieu();
                    LoadDanhSachPhieuDaLap();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"KHÔNG THỂ HỦY PHIẾU:\n\n{ex.Message}", "Ràng buộc nghiệp vụ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnPhieuMoi_Click(object sender, EventArgs e)
        {
            TaoMoiPhieu();
        }

        // ==========================================
        // TAB 2: QUẢN LÝ DANH SÁCH CÁC PHIẾU HIỆN CÓ
        // ==========================================
        private void LoadDanhSachPhieuDaLap()
        {
            try
            {
                var list = _bll.LayDanhSachPhieuDangKy();
                dgvDanhSachPhieu.DataSource = null;

                var data = list.Select(dk => new PhieuDangKyGridItem
                {
                    MaTK_KH = dk.MaTK_KH,
                    KhachHang = dk.HoTenKH,
                    SoDT = dk.SoDienThoaiKH,
                    SoPhieu = dk.STT,
                    NgayDangKy = dk.NgayDangKy.ToString("dd/MM/yyyy"),
                    SanBong = dk.TenSan,
                    NgayDa = dk.Ngay.ToString("dd/MM/yyyy"),
                    KhungGio = dk.KhungGio,
                    TienSan = dk.GiaSan.ToString("N0") + " đ",
                    TienDV = dk.tinhTongTienDichVu().ToString("N0") + " đ",
                    TongTien = dk.tinhTien().ToString("N0") + " đ",
                    TienCoc = dk.TienCoc.ToString("N0") + " đ",
                    ConLai = dk.tinhConLai().ToString("N0") + " đ",
                    NhanVienXN = dk.HoTenNV ?? "(Chưa có)",
                    GhiChu = dk.GhiChu ?? "",
                    RawDangKy = dk
                }).ToList();

                dgvDanhSachPhieu.DataSource = data;

                if (dgvDanhSachPhieu.Columns["MaTK_KH"] is { } colMaKH) colMaKH.Visible = false;
                if (dgvDanhSachPhieu.Columns["RawDangKy"] is { } colRaw) colRaw.Visible = false;

                if (dgvDanhSachPhieu.Columns["KhachHang"] is { } colKH) colKH.HeaderText = "Khách Hàng";
                if (dgvDanhSachPhieu.Columns["SoDT"] is { } colSDT) colSDT.HeaderText = "Số ĐT";
                if (dgvDanhSachPhieu.Columns["SoPhieu"] is { } colSP) colSP.HeaderText = "STT Phiếu";
                if (dgvDanhSachPhieu.Columns["NgayDangKy"] is { } colNDK) colNDK.HeaderText = "Ngày ĐK";
                if (dgvDanhSachPhieu.Columns["SanBong"] is { } colSB) colSB.HeaderText = "Sân Bóng";
                if (dgvDanhSachPhieu.Columns["NgayDa"] is { } colNDa) colNDa.HeaderText = "Ngày Đá";
                if (dgvDanhSachPhieu.Columns["KhungGio"] is { } colKG) colKG.HeaderText = "Khung Giờ";
                if (dgvDanhSachPhieu.Columns["TienSan"] is { } colTS) colTS.HeaderText = "Tiền Sân";
                if (dgvDanhSachPhieu.Columns["TienDV"] is { } colTDV) colTDV.HeaderText = "Tiền DV";
                if (dgvDanhSachPhieu.Columns["TongTien"] is { } colTTien) colTTien.HeaderText = "Tổng Chi Phí";
                if (dgvDanhSachPhieu.Columns["TienCoc"] is { } colTC) colTC.HeaderText = "Tiền Cọc";
                if (dgvDanhSachPhieu.Columns["ConLai"] is { } colCL) colCL.HeaderText = "Còn Lại";
                if (dgvDanhSachPhieu.Columns["NhanVienXN"] is { } colNVXN) colNVXN.HeaderText = "NV Xác Nhận";
                if (dgvDanhSachPhieu.Columns["GhiChu"] is { } colGC) colGC.HeaderText = "Ghi Chú";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách phiếu đã đăng ký:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonPhieuSua_Click(object sender, EventArgs e)
        {
            ChuyenPhieuDaChonSangSua();
        }

        private void dgvDanhSachPhieu_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ChuyenPhieuDaChonSangSua();
            }
        }

        private void ChuyenPhieuDaChonSangSua()
        {
            if (dgvDanhSachPhieu.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu đăng ký trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvDanhSachPhieu.CurrentRow.DataBoundItem is not PhieuDangKyGridItem gridItem || gridItem.RawDangKy == null)
            {
                return;
            }

            DangKy dk = gridItem.RawDangKy;

            _isEditing = true;

            // Chuyển tab sang Tab Master - Detail
            tabControlMain.SelectedIndex = 0;

            // Khóa đổi Sân Ca để đảm bảo toàn vẹn dữ liệu
            cboKhachHang.SelectedValue = dk.MaTK_KH;
            cboKhachHang.Enabled = false;
            txtSTT.Text = dk.STT.ToString();

            dtpNgayDangKy.Value = dk.NgayDangKy;
            dtpNgayDa.Value = dk.Ngay;
            dtpNgayDa.Enabled = false;
            cboLoaiSan.Enabled = false;

            // Tạo item giả lập để hiển thị trên cboSanCa
            cboSanCa.DataSource = null;
            cboSanCa.Items.Clear();
            cboSanCa.Items.Add($"{dk.TenSan} - Ca {dk.STT_Ca} ({dk.KhungGio}) - Giá: {dk.GiaSan:N0} đ [Đã đặt]");
            cboSanCa.SelectedIndex = 0;
            cboSanCa.Enabled = false;

            _giaSanHienTai = dk.GiaSan;
            txtTienCoc.Text = dk.TienCoc.ToString("0");
            txtGhiChu.Text = dk.GhiChu ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(dk.MaTK_NV_XacNhan))
            {
                cboNhanVien.SelectedValue = dk.MaTK_NV_XacNhan;
            }

            // Nạp chi tiết dịch vụ
            _listChiTiet.Clear();
            foreach (var ct in dk.ChiTiets)
            {
                _listChiTiet.Add(new ChiTietDangKy
                {
                    MaTK_KH = ct.MaTK_KH,
                    STT_DK = ct.STT_DK,
                    MaDV = ct.MaDV,
                    TenDV = ct.TenDV,
                    SoLuong = ct.SoLuong,
                    DonGia = ct.DonGia
                });
            }
            HienThiChiTietDichVu();

            btnLuuPhieu.Enabled = false;
            btnCapNhatPhieu.Enabled = true;
            btnHuyPhieu.Enabled = true;
        }

        private void btnTaiLaiDanhSach_Click(object sender, EventArgs e)
        {
            LoadDanhSachPhieuDaLap();
        }
    }

    /// <summary>
    /// Lớp DTO hiển thị danh sách phiếu đăng ký trên DataGridView
    /// </summary>
    public class PhieuDangKyGridItem
    {
        public string MaTK_KH { get; set; } = string.Empty;
        public string KhachHang { get; set; } = string.Empty;
        public string SoDT { get; set; } = string.Empty;
        public int SoPhieu { get; set; }
        public string NgayDangKy { get; set; } = string.Empty;
        public string SanBong { get; set; } = string.Empty;
        public string NgayDa { get; set; } = string.Empty;
        public string KhungGio { get; set; } = string.Empty;
        public string TienSan { get; set; } = string.Empty;
        public string TienDV { get; set; } = string.Empty;
        public string TongTien { get; set; } = string.Empty;
        public string TienCoc { get; set; } = string.Empty;
        public string ConLai { get; set; } = string.Empty;
        public string NhanVienXN { get; set; } = string.Empty;
        public string GhiChu { get; set; } = string.Empty;
        public DangKy RawDangKy { get; set; } = new DangKy();
    }
}

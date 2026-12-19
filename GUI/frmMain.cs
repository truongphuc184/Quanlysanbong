using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLySanBong.DAL;

namespace QuanLySanBong.GUI
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            CapNhatDongHo();
            KiemTraKetNoiDatabase();
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            CapNhatDongHo();
        }

        private void CapNhatDongHo()
        {
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");
        }

        private void KiemTraKetNoiDatabase()
        {
            if (DatabaseHelper.TestConnection(out string errMsg))
            {
                lblStatusDb.ForeColor = Color.Green;
                lblStatusDb.Text = $"● MySQL: Đã kết nối thành công ({DatabaseHelper.Server}:{DatabaseHelper.Port} / {DatabaseHelper.Database})";
            }
            else
            {
                lblStatusDb.ForeColor = Color.Red;
                lblStatusDb.Text = $"● MySQL: Chưa kết nối ({DatabaseHelper.Server}:{DatabaseHelper.Port}) - Bấm Cấu hình";
            }
        }

        private void btnOpenModule1_Click(object sender, EventArgs e)
        {
            using var frm = new frmQuanLySan();
            this.Hide();
            frm.ShowDialog();
            this.Show();
            KiemTraKetNoiDatabase();
        }

        private void btnOpenModule2_Click(object sender, EventArgs e)
        {
            using var frm = new frmDangKySan();
            this.Hide();
            frm.ShowDialog();
            this.Show();
            KiemTraKetNoiDatabase();
        }

        private void btnOpenConfig_Click(object sender, EventArgs e)
        {
            using var frm = new frmConfigDb();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                KiemTraKetNoiDatabase();
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            string thongTin = 
                "===========================================================\n" +
                "ĐỒ ÁN ĐẶC TẢ PHẦN MỀM: HỆ THỐNG QUẢN LÝ SÂN BÓNG\n" +
                "===========================================================\n\n" +
                "1. CÔNG NGHỆ ÁP DỤNG:\n" +
                "   - C# Windows Forms (.NET 8/9, Visual Studio 2026)\n" +
                "   - Cơ sở dữ liệu: MySQL Server 8.x / MariaDB (utf8mb4)\n" +
                "   - Thư viện kết nối: MySqlConnector v3.0.0\n" +
                "   - Kiến trúc 3 tầng chuẩn: Models, DAL, BLL/Services, GUI\n\n" +
                "2. CẤU TRÚC 11 BẢNG CƠ SỞ DỮ LIỆU:\n" +
                "   [1] LoaiSan (MaLoai PK)\n" +
                "   [2] San (ID AutoIncrement PK, MaSan UNIQUE, TenSan UNIQUE, HinhAnh BLOB)\n" +
                "   [3] BangGia (MaLoai, Thu, Buoi, Ca PK)\n" +
                "   [4] SanCa (MaSan, Ngay, STT PK, TrangThai IN ('Trống', 'Đã đặt', 'Đã xác nhận', 'Đã sử dụng'))\n" +
                "   [5] TaiKhoan (MaTK PK, Loai IN ('NV', 'KH'))\n" +
                "   [6] DangKy (MaTK_KH, STT PK, UNIQUE(MaSan, Ngay, STT_Ca))\n" +
                "   [7] DichVu (MaDV PK)\n" +
                "   [8] ChiTietDangKy (MaTK_KH, STT_DK, MaDV PK)\n" +
                "   [9] HoaDon (MaTK_NV, STT PK)\n" +
                "   [10] Ca (Ngay, Ca PK)\n" +
                "   [11] CaTruc (MaTK_NV, Ngay, Ca PK)\n\n" +
                "3. HAI MODULE FORM CHÍNH THEO ĐẶC TẢ:\n" +
                "   • Module 1: Cập nhật dữ liệu vào MỘT BẢNG (San) với ID tự tăng, UID MaSan/TenSan, ảnh BLOB, toàn vẹn tham chiếu không cho xóa sân có lịch.\n" +
                "   • Module 2: Cập nhật dữ liệu vào NHIỀU BẢNG (Master - Detail: DangKy & ChiTietDangKy), xử lý MySqlTransaction, kiểm tra chống trùng lịch với SELECT FOR UPDATE, tự động tính tổng tiền real-time.";

            MessageBox.Show(thongTin, "Thông Tin Đồ Án Đặc Tả Phần Mềm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

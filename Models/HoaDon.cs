using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Hóa Đơn Thanh Toán (UID kép: MaTK_NV, STT)
    /// </summary>
    public class HoaDon
    {
        public string MaTK_NV { get; set; } = string.Empty;
        public int STT { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public string HinhThucTT { get; set; } = "Tiền mặt"; // 'Tiền mặt', 'Chuyển khoản'
        public string MaTK_KH { get; set; } = string.Empty;
        public int STT_DK { get; set; }

        // Navigation
        public DangKy? ThongTinDangKy { get; set; }
        public string? HoTenNV { get; set; }
        public string? HoTenKH { get; set; }

        public HoaDon() { }

        // Phương thức đặc tả
        public double tinhTongTien()
        {
            if (ThongTinDangKy != null)
            {
                return Math.Max(0, ThongTinDangKy.tinhTien() - ThongTinDangKy.TienCoc);
            }
            return 0;
        }

        public string inHoaDon()
        {
            var str = $"====== HÓA ĐƠN THANH TOÁN SÂN BÓNG ======\n" +
                      $"Số HĐ: {STT} | Ngày: {NgayLap:dd/MM/yyyy HH:mm}\n" +
                      $"Thu ngân: {HoTenNV ?? MaTK_NV}\n" +
                      $"Khách hàng: {HoTenKH ?? MaTK_KH}\n" +
                      $"-----------------------------------------\n";
            if (ThongTinDangKy != null)
            {
                str += $"Sân: {ThongTinDangKy.TenSan} | Khung giờ: {ThongTinDangKy.KhungGio}\n" +
                       $"Tiền thuê sân: {ThongTinDangKy.GiaSan:N0} đ\n" +
                       $"Dịch vụ đi kèm:\n";
                foreach (var ct in ThongTinDangKy.ChiTiets)
                {
                    str += $"  - {ct.TenDV} x {ct.SoLuong} = {ct.thanhTien():N0} đ\n";
                }
                str += $"-----------------------------------------\n" +
                       $"Tổng chi phí: {ThongTinDangKy.tinhTien():N0} đ\n" +
                       $"Đã cọc: {ThongTinDangKy.TienCoc:N0} đ\n" +
                       $"THANH TOÁN CÒN LẠI: {tinhTongTien():N0} đ\n" +
                       $"Hình thức: {HinhThucTT}\n" +
                       $"=========================================";
            }
            return str;
        }
    }
}

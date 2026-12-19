using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Chi Tiết Đăng Ký (UID kép: MaTK_KH, STT_DK, MaDV)
    /// </summary>
    public class ChiTietDangKy
    {
        public string MaTK_KH { get; set; } = string.Empty;
        public int STT_DK { get; set; }
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public int SoLuong { get; set; } = 1;
        public double DonGia { get; set; }

        public ChiTietDangKy() { }

        public ChiTietDangKy(string maTK_KH, int stt_DK, string maDV, string tenDV, int soLuong, double donGia)
        {
            MaTK_KH = maTK_KH;
            STT_DK = stt_DK;
            MaDV = maDV;
            TenDV = tenDV;
            SoLuong = soLuong;
            DonGia = donGia;
        }

        // Phương thức đặc tả
        public double thanhTien()
        {
            return SoLuong * DonGia;
        }

        public override string ToString() => $"{TenDV} x {SoLuong} = {thanhTien():N0} đ";
    }
}

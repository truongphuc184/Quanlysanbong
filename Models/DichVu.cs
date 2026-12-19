using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Dịch Vụ đi kèm (nước uống, áo pitch, bóng...)
    /// </summary>
    public class DichVu
    {
        public string MaDV { get; set; } = string.Empty;
        public string TenDV { get; set; } = string.Empty;
        public double DonGia { get; set; }
        public string? DonViTinh { get; set; }

        public DichVu() { }

        public DichVu(string maDV, string tenDV, double donGia, string? donViTinh)
        {
            MaDV = maDV;
            TenDV = tenDV;
            DonGia = donGia;
            DonViTinh = donViTinh;
        }

        // Phương thức đặc tả
        public bool capNhat(string tenDV, double donGia, string? donViTinh)
        {
            if (string.IsNullOrWhiteSpace(tenDV) || donGia < 0) return false;
            TenDV = tenDV;
            DonGia = donGia;
            DonViTinh = donViTinh;
            return true;
        }

        public override string ToString() => $"{TenDV} ({DonGia:N0} đ / {DonViTinh})";
    }
}

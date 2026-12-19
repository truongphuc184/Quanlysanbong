using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Ca (UID kép: Ngay, Ca)
    /// </summary>
    public class Ca
    {
        public DateTime Ngay { get; set; }
        public int CaThu { get; set; }

        public Ca() { }

        public Ca(DateTime ngay, int caThu)
        {
            Ngay = ngay;
            CaThu = caThu;
        }

        // Phương thức đặc tả
        public bool taoCa(DateTime ngay, int caThu)
        {
            if (caThu < 1) return false;
            Ngay = ngay;
            CaThu = caThu;
            return true;
        }

        public override string ToString() => $"Ngày {Ngay:dd/MM/yyyy} - Ca {CaThu}";
    }

    /// <summary>
    /// Thực thể Ca Trực (UID kép: MaTK_NV, Ngay, Ca)
    /// </summary>
    public class CaTruc
    {
        public string MaTK_NV { get; set; } = string.Empty;
        public DateTime Ngay { get; set; }
        public int CaThu { get; set; }
        public string? GhiChu { get; set; }

        public string HoTenNV { get; set; } = string.Empty;

        public CaTruc() { }

        public CaTruc(string maTK_NV, DateTime ngay, int caThu, string? ghiChu)
        {
            MaTK_NV = maTK_NV;
            Ngay = ngay;
            CaThu = caThu;
            GhiChu = ghiChu;
        }

        // Phương thức đặc tả
        public bool phanCong(string maNV, DateTime ngay, int caThu, string? ghiChu)
        {
            if (string.IsNullOrWhiteSpace(maNV) || caThu < 1) return false;
            MaTK_NV = maNV;
            Ngay = ngay;
            CaThu = caThu;
            GhiChu = ghiChu;
            return true;
        }

        public override string ToString() => $"{HoTenNV} - Ca {CaThu} ({Ngay:dd/MM/yyyy})";
    }
}

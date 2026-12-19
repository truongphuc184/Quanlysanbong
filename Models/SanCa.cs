using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Sân Ca (UID kép: MaSan, Ngay, STT)
    /// </summary>
    public class SanCa
    {
        public string MaSan { get; set; } = string.Empty;
        public DateTime Ngay { get; set; }
        public int STT { get; set; }
        public string MaLoai { get; set; } = string.Empty;
        public int Thu { get; set; }
        public string Buoi { get; set; } = string.Empty;
        public int Ca { get; set; }
        public string TrangThai { get; set; } = "Trống"; // 'Trống', 'Đã đặt', 'Đã xác nhận', 'Đã sử dụng'

        // Thuộc tính navigation hỗ trợ hiển thị
        public string TenSan { get; set; } = string.Empty;
        public string TenLoai { get; set; } = string.Empty;
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan? GioKetThuc { get; set; }
        public double Gia { get; set; }

        public SanCa() { }

        // Phương thức đặc tả
        public bool kiemTraTrong()
        {
            return string.Equals(TrangThai, "Trống", StringComparison.OrdinalIgnoreCase);
        }

        public bool capNhatTrangThai(string trangThaiMoi)
        {
            var hopLe = new[] { "Trống", "Đã đặt", "Đã xác nhận", "Đã sử dụng" };
            if (Array.Exists(hopLe, s => s.Equals(trangThaiMoi, StringComparison.OrdinalIgnoreCase)))
            {
                TrangThai = trangThaiMoi;
                return true;
            }
            return false;
        }

        public string LayKhungGio()
        {
            return $"{GioBatDau:hh\\:mm} - {(GioKetThuc.HasValue ? GioKetThuc.Value.ToString(@"hh\:mm") : "Hết ca")}";
        }

        public override string ToString()
        {
            return $"{TenSan} - Ca {Ca} ({LayKhungGio()}) - Giá: {Gia:N0} đ [{TrangThai}]";
        }
    }
}

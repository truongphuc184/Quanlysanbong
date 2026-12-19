using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Bảng Giá (UID kép: MaLoai, Thu, Buoi, Ca)
    /// </summary>
    public class BangGia
    {
        public string MaLoai { get; set; } = string.Empty;
        public int Thu { get; set; } // 2 -> 8 (Chủ Nhật)
        public string Buoi { get; set; } = string.Empty; // Sáng, Chiều, Tối
        public int Ca { get; set; }
        public TimeSpan GioBatDau { get; set; }
        public TimeSpan? GioKetThuc { get; set; }
        public double Gia { get; set; }

        public BangGia() { }

        public BangGia(string maLoai, int thu, string buoi, int ca, TimeSpan gioBatDau, TimeSpan? gioKetThuc, double gia)
        {
            MaLoai = maLoai;
            Thu = thu;
            Buoi = buoi;
            Ca = ca;
            GioBatDau = gioBatDau;
            GioKetThuc = gioKetThuc;
            Gia = gia;
        }

        // Phương thức đặc tả
        public bool capNhatGia(double giaMoi)
        {
            if (giaMoi < 0) return false;
            Gia = giaMoi;
            return true;
        }

        public double layGia()
        {
            return Gia;
        }

        public string LayThuChu()
        {
            return Thu == 8 ? "Chủ Nhật" : $"Thứ {Thu}";
        }

        public string LayKhungGio()
        {
            return $"{GioBatDau:hh\\:mm} - {(GioKetThuc.HasValue ? GioKetThuc.Value.ToString(@"hh\:mm") : "Hết ca")}";
        }

        public override string ToString() => $"{LayThuChu()} - {Buoi} (Ca {Ca}: {LayKhungGio()}) : {Gia:N0} VNĐ";
    }
}

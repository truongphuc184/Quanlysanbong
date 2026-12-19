using System;
using System.Collections.Generic;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Sân Bóng (Khóa tự tăng ID và UID nghiệp vụ MaSan)
    /// </summary>
    public class San
    {
        public int ID { get; set; }
        public string MaSan { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public DateTime NgayHoatDong { get; set; } = DateTime.Now;
        public byte[]? HinhAnh { get; set; }
        public string? GhiChu { get; set; }
        public string TinhTrang { get; set; } = "Đang hoạt động";
        public string MaLoai { get; set; } = string.Empty;

        // Thuộc tính hiển thị (Navigation)
        public string TenLoai { get; set; } = string.Empty;

        public San() { }

        public San(int id, string maSan, string tenSan, DateTime ngayHoatDong, byte[]? hinhAnh, string? ghiChu, string tinhTrang, string maLoai)
        {
            ID = id;
            MaSan = maSan;
            TenSan = tenSan;
            NgayHoatDong = ngayHoatDong;
            HinhAnh = hinhAnh;
            GhiChu = ghiChu;
            TinhTrang = tinhTrang;
            MaLoai = maLoai;
        }

        // Phương thức đặc tả
        public bool capNhat(string tenSan, string? ghiChu, string tinhTrang, byte[]? hinhAnh)
        {
            if (string.IsNullOrWhiteSpace(tenSan)) return false;
            TenSan = tenSan;
            GhiChu = ghiChu;
            TinhTrang = tinhTrang;
            if (hinhAnh != null) HinhAnh = hinhAnh;
            return true;
        }

        public List<SanCa> timSanTrong(DateTime ngay, List<SanCa> danhSachSanCa)
        {
            var result = new List<SanCa>();
            foreach (var sc in danhSachSanCa)
            {
                if (sc.MaSan == this.MaSan && sc.Ngay.Date == ngay.Date && sc.kiemTraTrong())
                {
                    result.Add(sc);
                }
            }
            return result;
        }

        public override string ToString() => $"{TenSan} ({MaSan})";
    }
}

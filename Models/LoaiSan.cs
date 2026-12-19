using System;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Loại Sân (Ví dụ: Sân 5 người, Sân 7 người)
    /// </summary>
    public class LoaiSan
    {
        public string MaLoai { get; set; } = string.Empty;
        public string TenLoai { get; set; } = string.Empty;
        public string? MoTa { get; set; }

        public LoaiSan() { }

        public LoaiSan(string maLoai, string tenLoai, string? moTa)
        {
            MaLoai = maLoai;
            TenLoai = tenLoai;
            MoTa = moTa;
        }

        // Phương thức đặc tả
        public bool themLoai()
        {
            return !string.IsNullOrWhiteSpace(MaLoai) && !string.IsNullOrWhiteSpace(TenLoai);
        }

        public bool suaLoai(string tenLoaiMoi, string? moTaMoi)
        {
            if (string.IsNullOrWhiteSpace(tenLoaiMoi)) return false;
            TenLoai = tenLoaiMoi;
            MoTa = moTaMoi;
            return true;
        }

        public bool xoaLoai()
        {
            return !string.IsNullOrWhiteSpace(MaLoai);
        }

        public override string ToString() => TenLoai;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Thực thể Phiếu Đăng Ký Sân (UID kép: MaTK_KH, STT)
    /// </summary>
    public class DangKy
    {
        public string MaTK_KH { get; set; } = string.Empty;
        public int STT { get; set; }
        public DateTime NgayDangKy { get; set; } = DateTime.Now;
        public double TienCoc { get; set; } = 0;
        public string? GhiChu { get; set; }

        public string MaSan { get; set; } = string.Empty;
        public DateTime Ngay { get; set; } = DateTime.Today;
        public int STT_Ca { get; set; }
        public string? MaTK_NV_XacNhan { get; set; }

        // Navigation properties
        public string HoTenKH { get; set; } = string.Empty;
        public string SoDienThoaiKH { get; set; } = string.Empty;
        public string TenSan { get; set; } = string.Empty;
        public string TenLoai { get; set; } = string.Empty;
        public string KhungGio { get; set; } = string.Empty;
        public double GiaSan { get; set; } = 0;
        public string? HoTenNV { get; set; }

        // Danh sách chi tiết dịch vụ đi kèm
        public List<ChiTietDangKy> ChiTiets { get; set; } = new List<ChiTietDangKy>();

        public DangKy() { }

        // Phương thức đặc tả
        public void themDichVu(ChiTietDangKy chiTiet)
        {
            var tonTai = ChiTiets.FirstOrDefault(c => c.MaDV == chiTiet.MaDV);
            if (tonTai != null)
            {
                tonTai.SoLuong += chiTiet.SoLuong;
                tonTai.DonGia = chiTiet.DonGia;
            }
            else
            {
                chiTiet.MaTK_KH = this.MaTK_KH;
                chiTiet.STT_DK = this.STT;
                ChiTiets.Add(chiTiet);
            }
        }

        public bool xoaDichVu(string maDV)
        {
            var item = ChiTiets.FirstOrDefault(c => c.MaDV == maDV);
            if (item != null)
            {
                return ChiTiets.Remove(item);
            }
            return false;
        }

        public double tinhTongTienDichVu()
        {
            return ChiTiets.Sum(ct => ct.thanhTien());
        }

        /// <summary>
        /// Tổng chi phí = Giá sân ca + Tổng thành tiền dịch vụ
        /// </summary>
        public double tinhTien()
        {
            return GiaSan + tinhTongTienDichVu();
        }

        /// <summary>
        /// Số tiền còn lại sau khi trừ tiền cọc
        /// </summary>
        public double tinhConLai()
        {
            return Math.Max(0, tinhTien() - TienCoc);
        }

        public bool huy()
        {
            ChiTiets.Clear();
            return true;
        }

        public override string ToString()
        {
            return $"Phiếu #{STT} - {HoTenKH} - Sân: {TenSan} (Ngày {Ngay:dd/MM/yyyy})";
        }
    }
}

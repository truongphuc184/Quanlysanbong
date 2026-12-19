using System;
using System.Collections.Generic;

namespace QuanLySanBong.Models
{
    /// <summary>
    /// Lớp trừu tượng Tài Khoản trong hệ thống
    /// </summary>
    public abstract class TaiKhoan
    {
        public string MaTK { get; set; } = string.Empty;
        public string TenDangNhap { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string Loai { get; set; } = string.Empty; // "NV" hoặc "KH"

        public TaiKhoan() { }

        public TaiKhoan(string maTK, string tenDangNhap, string matKhau, string hoTen, string soDienThoai, string? email, string loai)
        {
            MaTK = maTK;
            TenDangNhap = tenDangNhap;
            MatKhau = matKhau;
            HoTen = hoTen;
            SoDienThoai = soDienThoai;
            Email = email;
            Loai = loai;
        }

        // Phương thức trừu tượng theo đặc tả
        public abstract bool dangNhap(string tenDangNhap, string matKhau);
        public abstract void dangXuat();
        public abstract bool doiMatKhau(string matKhauCu, string matKhauMoi);

        public override string ToString() => $"{HoTen} ({TenDangNhap} - {SoDienThoai})";
    }

    /// <summary>
    /// Thực thể Khách Hàng kế thừa từ TaiKhoan
    /// </summary>
    public class KhachHang : TaiKhoan
    {
        public KhachHang()
        {
            Loai = "KH";
        }

        public KhachHang(string maTK, string tenDangNhap, string matKhau, string hoTen, string soDienThoai, string? email)
            : base(maTK, tenDangNhap, matKhau, hoTen, soDienThoai, email, "KH")
        {
        }

        public override bool dangNhap(string tenDangNhap, string matKhau)
        {
            return this.TenDangNhap == tenDangNhap && this.MatKhau == matKhau;
        }

        public override void dangXuat()
        {
            // Reset phiên đăng nhập
        }

        public override bool doiMatKhau(string matKhauCu, string matKhauMoi)
        {
            if (this.MatKhau == matKhauCu && !string.IsNullOrWhiteSpace(matKhauMoi))
            {
                this.MatKhau = matKhauMoi;
                return true;
            }
            return false;
        }

        // Phương thức đặc tả của Khách Hàng
        public DangKy datSan(string maSan, DateTime ngay, int sttCa, double tienCoc, string? ghiChu)
        {
            return new DangKy
            {
                MaTK_KH = this.MaTK,
                NgayDangKy = DateTime.Now,
                TienCoc = tienCoc,
                GhiChu = ghiChu,
                MaSan = maSan,
                Ngay = ngay,
                STT_Ca = sttCa
            };
        }

        public bool huyDangKy(DangKy dk)
        {
            if (dk != null && dk.MaTK_KH == this.MaTK)
            {
                return dk.huy();
            }
            return false;
        }

        public List<DangKy> xemLichSu(List<DangKy> toanBoDangKy)
        {
            return toanBoDangKy.FindAll(d => d.MaTK_KH == this.MaTK);
        }
    }

    /// <summary>
    /// Thực thể Nhân Viên kế thừa từ TaiKhoan
    /// </summary>
    public class NhanVien : TaiKhoan
    {
        public NhanVien()
        {
            Loai = "NV";
        }

        public NhanVien(string maTK, string tenDangNhap, string matKhau, string hoTen, string soDienThoai, string? email)
            : base(maTK, tenDangNhap, matKhau, hoTen, soDienThoai, email, "NV")
        {
        }

        public override bool dangNhap(string tenDangNhap, string matKhau)
        {
            return this.TenDangNhap == tenDangNhap && this.MatKhau == matKhau;
        }

        public override void dangXuat()
        {
            // Reset phiên đăng nhập
        }

        public override bool doiMatKhau(string matKhauCu, string matKhauMoi)
        {
            if (this.MatKhau == matKhauCu && !string.IsNullOrWhiteSpace(matKhauMoi))
            {
                this.MatKhau = matKhauMoi;
                return true;
            }
            return false;
        }

        // Phương thức đặc tả của Nhân Viên
        public bool xacNhanDangKy(DangKy dk)
        {
            if (dk != null)
            {
                dk.MaTK_NV_XacNhan = this.MaTK;
                return true;
            }
            return false;
        }

        public HoaDon lapHoaDon(DangKy dk, int sttHoaDon, string hinhThucTT)
        {
            return new HoaDon
            {
                MaTK_NV = this.MaTK,
                STT = sttHoaDon,
                NgayLap = DateTime.Now,
                HinhThucTT = hinhThucTT,
                MaTK_KH = dk.MaTK_KH,
                STT_DK = dk.STT,
                ThongTinDangKy = dk
            };
        }
    }
}

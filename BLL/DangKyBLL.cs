using System;
using System.Collections.Generic;
using QuanLySanBong.DAL;
using QuanLySanBong.Models;

namespace QuanLySanBong.BLL
{
    public class DangKyBLL
    {
        private readonly DangKyDAL _dangKyDAL = new DangKyDAL();
        private readonly SanCaDAL _sanCaDAL = new SanCaDAL();
        private readonly DichVuDAL _dichVuDAL = new DichVuDAL();
        private readonly TaiKhoanDAL _taiKhoanDAL = new TaiKhoanDAL();
        private readonly LoaiSanDAL _loaiSanDAL = new LoaiSanDAL();

        public List<KhachHang> LayDanhSachKhachHang() => _taiKhoanDAL.GetKhachHangList();
        public List<NhanVien> LayDanhSachNhanVien() => _taiKhoanDAL.GetNhanVienList();
        public List<LoaiSan> LayDanhSachLoaiSan() => _loaiSanDAL.GetAll();
        public List<DichVu> LayDanhSachDichVu() => _dichVuDAL.GetAll();
        public List<DangKy> LayDanhSachPhieuDangKy() => _dangKyDAL.GetAll();
        public int LaySTTTiepTheo(string maTK_KH) => _dangKyDAL.GetNextSTT(maTK_KH);
        public List<SanCa> LayDanhSachSanCaTrong(string maLoai, DateTime ngay) => _sanCaDAL.GetSanCaTrong(maLoai, ngay);

        public void LuuPhieuDangKy(DangKy dk)
        {
            KiemTraPhieuDangKy(dk);
            _dangKyDAL.LuuPhieuDangKyTransaction(dk);
        }

        public void CapNhatPhieuDangKy(DangKy dk)
        {
            if (string.IsNullOrWhiteSpace(dk.MaTK_KH) || dk.STT <= 0)
            {
                throw new ArgumentException("Mã khách hàng và STT phiếu không hợp lệ để cập nhật!");
            }
            if (dk.TienCoc < 0)
            {
                throw new ArgumentException("Tiền đặt cọc không được nhỏ hơn 0!");
            }
            _dangKyDAL.CapNhatPhieuDangKyTransaction(dk);
        }

        public void HuyPhieuDangKy(string maTK_KH, int sttDK)
        {
            if (string.IsNullOrWhiteSpace(maTK_KH) || sttDK <= 0)
            {
                throw new ArgumentException("Vui lòng chọn phiếu đăng ký hợp lệ để hủy!");
            }
            _dangKyDAL.HuyPhieuDangKyTransaction(maTK_KH, sttDK);
        }

        private void KiemTraPhieuDangKy(DangKy dk)
        {
            if (dk == null)
                throw new ArgumentNullException(nameof(dk), "Dữ liệu phiếu đăng ký không được rỗng!");

            if (string.IsNullOrWhiteSpace(dk.MaTK_KH))
                throw new ArgumentException("Vui lòng chọn Khách hàng đăng ký!");

            if (string.IsNullOrWhiteSpace(dk.MaSan) || dk.STT_Ca <= 0)
                throw new ArgumentException("Vui lòng chọn Sân Ca hợp lệ!");

            // Kiểm tra ràng buộc thời gian: Ngày đăng ký phải <= Ngày đá
            if (dk.NgayDangKy.Date > dk.Ngay.Date)
            {
                throw new InvalidOperationException($"Lỗi ngày: Ngày đăng ký ({dk.NgayDangKy:dd/MM/yyyy}) không thể diễn ra sau Ngày đá sân ({dk.Ngay:dd/MM/yyyy})!");
            }

            if (dk.TienCoc < 0)
            {
                throw new ArgumentException("Tiền cọc phải lớn hơn hoặc bằng 0!");
            }

            if (dk.TienCoc > dk.tinhTien() && dk.tinhTien() > 0)
            {
                throw new ArgumentException($"Tiền cọc ({dk.TienCoc:N0} đ) không được vượt quá Tổng chi phí ({dk.tinhTien():N0} đ)!");
            }
        }
    }
}

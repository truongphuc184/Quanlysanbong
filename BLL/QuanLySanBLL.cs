using System;
using System.Collections.Generic;
using QuanLySanBong.DAL;
using QuanLySanBong.Models;

namespace QuanLySanBong.BLL
{
    public class QuanLySanBLL
    {
        private readonly SanDAL _sanDAL = new SanDAL();
        private readonly LoaiSanDAL _loaiSanDAL = new LoaiSanDAL();

        public List<San> LayDanhSachSan()
        {
            return _sanDAL.GetAll();
        }

        public List<San> TimKiemSan(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return _sanDAL.GetAll();
            return _sanDAL.Search(keyword.Trim());
        }

        public List<LoaiSan> LayDanhSachLoaiSan()
        {
            return _loaiSanDAL.GetAll();
        }

        public void ThemSan(San san)
        {
            KiemTraThongTinSan(san, isUpdate: false);
            if (!_sanDAL.Insert(san))
            {
                throw new Exception("Thêm sân bóng vào cơ sở dữ liệu thất bại!");
            }
        }

        public void CapNhatSan(San san)
        {
            if (san.ID <= 0)
            {
                throw new ArgumentException("Mã ID sân không hợp lệ để cập nhật!");
            }
            KiemTraThongTinSan(san, isUpdate: true);
            if (!_sanDAL.Update(san))
            {
                throw new Exception("Cập nhật thông tin sân bóng thất bại!");
            }
        }

        public void XoaSan(string maSan)
        {
            if (string.IsNullOrWhiteSpace(maSan))
            {
                throw new ArgumentException("Vui lòng chọn sân cần xóa!");
            }
            _sanDAL.Delete(maSan);
        }

        private void KiemTraThongTinSan(San san, bool isUpdate)
        {
            if (san == null)
                throw new ArgumentNullException(nameof(san), "Dữ liệu sân bóng không được rỗng!");

            if (string.IsNullOrWhiteSpace(san.MaSan))
                throw new ArgumentException("Mã sân bóng (MaSan) là bắt buộc!");

            if (string.IsNullOrWhiteSpace(san.TenSan))
                throw new ArgumentException("Tên sân bóng (TenSan) là bắt buộc!");

            if (string.IsNullOrWhiteSpace(san.MaLoai))
                throw new ArgumentException("Vui lòng chọn Loại sân bóng!");

            // Kiểm tra trùng lặp khóa duy nhất (UID)
            if (_sanDAL.CheckMaSanExists(san.MaSan.Trim(), isUpdate ? san.ID : 0))
            {
                throw new InvalidOperationException($"Mã sân [{san.MaSan}] đã tồn tại trong hệ thống! Vui lòng nhập mã khác.");
            }

            if (_sanDAL.CheckTenSanExists(san.TenSan.Trim(), isUpdate ? san.ID : 0))
            {
                throw new InvalidOperationException($"Tên sân [{san.TenSan}] đã tồn tại trong hệ thống! Vui lòng nhập tên khác.");
            }
        }
    }
}

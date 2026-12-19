using System;
using System.Collections.Generic;
using System.Data;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class TaiKhoanDAL
    {
        public List<KhachHang> GetKhachHangList()
        {
            var list = new List<KhachHang>();
            string sql = "SELECT MaTK, TenDangNhap, MatKhau, HoTen, SoDienThoai, Email FROM TaiKhoan WHERE Loai = 'KH' ORDER BY HoTen";
            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new KhachHang
                {
                    MaTK = row["MaTK"].ToString() ?? "",
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    MatKhau = row["MatKhau"].ToString() ?? "",
                    HoTen = row["HoTen"].ToString() ?? "",
                    SoDienThoai = row["SoDienThoai"].ToString() ?? "",
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null
                });
            }
            return list;
        }

        public List<NhanVien> GetNhanVienList()
        {
            var list = new List<NhanVien>();
            string sql = "SELECT MaTK, TenDangNhap, MatKhau, HoTen, SoDienThoai, Email FROM TaiKhoan WHERE Loai = 'NV' ORDER BY HoTen";
            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new NhanVien
                {
                    MaTK = row["MaTK"].ToString() ?? "",
                    TenDangNhap = row["TenDangNhap"].ToString() ?? "",
                    MatKhau = row["MatKhau"].ToString() ?? "",
                    HoTen = row["HoTen"].ToString() ?? "",
                    SoDienThoai = row["SoDienThoai"].ToString() ?? "",
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : null
                });
            }
            return list;
        }
    }
}

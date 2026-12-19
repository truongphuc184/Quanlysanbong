using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class SanDAL
    {
        public List<San> GetAll()
        {
            var list = new List<San>();
            string sql = @"
                SELECT s.ID, s.MaSan, s.TenSan, s.NgayHoatDong, s.HinhAnh, s.GhiChu, s.TinhTrang, s.MaLoai, l.TenLoai
                FROM San s
                JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                ORDER BY s.ID DESC";
            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToSan(row));
            }
            return list;
        }

        public List<San> Search(string keyword)
        {
            var list = new List<San>();
            string sql = @"
                SELECT s.ID, s.MaSan, s.TenSan, s.NgayHoatDong, s.HinhAnh, s.GhiChu, s.TinhTrang, s.MaLoai, l.TenLoai
                FROM San s
                JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                WHERE s.MaSan LIKE @kw OR s.TenSan LIKE @kw OR l.TenLoai LIKE @kw
                ORDER BY s.ID DESC";
            var p = new[] { new MySqlParameter("@kw", $"%{keyword}%") };
            var dt = DatabaseHelper.ExecuteDataTable(sql, p);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(MapDataRowToSan(row));
            }
            return list;
        }

        public bool CheckMaSanExists(string maSan, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM San WHERE MaSan = @MaSan AND ID <> @ExcludeId";
            var p = new[]
            {
                new MySqlParameter("@MaSan", maSan),
                new MySqlParameter("@ExcludeId", excludeId)
            };
            var result = DatabaseHelper.ExecuteScalar(sql, p);
            return Convert.ToInt32(result) > 0;
        }

        public bool CheckTenSanExists(string tenSan, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM San WHERE TenSan = @TenSan AND ID <> @ExcludeId";
            var p = new[]
            {
                new MySqlParameter("@TenSan", tenSan),
                new MySqlParameter("@ExcludeId", excludeId)
            };
            var result = DatabaseHelper.ExecuteScalar(sql, p);
            return Convert.ToInt32(result) > 0;
        }

        public bool Insert(San san)
        {
            string sql = @"
                INSERT INTO San (MaSan, TenSan, NgayHoatDong, HinhAnh, GhiChu, TinhTrang, MaLoai)
                VALUES (@MaSan, @TenSan, @NgayHoatDong, @HinhAnh, @GhiChu, @TinhTrang, @MaLoai);
                SELECT LAST_INSERT_ID();";

            var p = new[]
            {
                new MySqlParameter("@MaSan", san.MaSan),
                new MySqlParameter("@TenSan", san.TenSan),
                new MySqlParameter("@NgayHoatDong", san.NgayHoatDong.Date),
                new MySqlParameter("@HinhAnh", (object?)san.HinhAnh ?? DBNull.Value),
                new MySqlParameter("@GhiChu", (object?)san.GhiChu ?? DBNull.Value),
                new MySqlParameter("@TinhTrang", san.TinhTrang),
                new MySqlParameter("@MaLoai", san.MaLoai)
            };

            var idObj = DatabaseHelper.ExecuteScalar(sql, p);
            if (idObj != null)
            {
                san.ID = Convert.ToInt32(idObj);
                return true;
            }
            return false;
        }

        public bool Update(San san)
        {
            string sql = @"
                UPDATE San
                SET TenSan = @TenSan,
                    NgayHoatDong = @NgayHoatDong,
                    HinhAnh = @HinhAnh,
                    GhiChu = @GhiChu,
                    TinhTrang = @TinhTrang,
                    MaLoai = @MaLoai
                WHERE ID = @ID";

            var p = new[]
            {
                new MySqlParameter("@TenSan", san.TenSan),
                new MySqlParameter("@NgayHoatDong", san.NgayHoatDong.Date),
                new MySqlParameter("@HinhAnh", (object?)san.HinhAnh ?? DBNull.Value),
                new MySqlParameter("@GhiChu", (object?)san.GhiChu ?? DBNull.Value),
                new MySqlParameter("@TinhTrang", san.TinhTrang),
                new MySqlParameter("@MaLoai", san.MaLoai),
                new MySqlParameter("@ID", san.ID)
            };

            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        public bool Delete(string maSan)
        {
            // Kiểm tra toàn vẹn tham chiếu trong SanCa và DangKy
            string checkSanCaSql = "SELECT COUNT(*) FROM SanCa WHERE MaSan = @MaSan";
            string checkDangKySql = "SELECT COUNT(*) FROM DangKy WHERE MaSan = @MaSan";
            var pCheck = new[] { new MySqlParameter("@MaSan", maSan) };

            int countSanCa = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkSanCaSql, pCheck));
            int countDangKy = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkDangKySql, pCheck));

            if (countDangKy > 0)
            {
                throw new InvalidOperationException($"Không thể xóa sân [{maSan}] vì đã có {countDangKy} phiếu đăng ký sử dụng sân này!");
            }

            if (countSanCa > 0)
            {
                throw new InvalidOperationException($"Không thể xóa sân [{maSan}] vì đang tồn tại {countSanCa} lịch phân ca (SanCa) liên kết!");
            }

            string sql = "DELETE FROM San WHERE MaSan = @MaSan";
            var p = new[] { new MySqlParameter("@MaSan", maSan) };
            return DatabaseHelper.ExecuteNonQuery(sql, p) > 0;
        }

        private San MapDataRowToSan(DataRow row)
        {
            return new San
            {
                ID = Convert.ToInt32(row["ID"]),
                MaSan = row["MaSan"].ToString() ?? "",
                TenSan = row["TenSan"].ToString() ?? "",
                NgayHoatDong = Convert.ToDateTime(row["NgayHoatDong"]),
                HinhAnh = row["HinhAnh"] != DBNull.Value ? (byte[])row["HinhAnh"] : null,
                GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null,
                TinhTrang = row["TinhTrang"].ToString() ?? "Đang hoạt động",
                MaLoai = row["MaLoai"].ToString() ?? "",
                TenLoai = row["TenLoai"].ToString() ?? ""
            };
        }
    }
}

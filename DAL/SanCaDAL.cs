using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class SanCaDAL
    {
        /// <summary>
        /// Chuyển đổi DateTime.DayOfWeek sang quy ước Thu trong CSDL (2: Thứ 2 ... 8: Chủ Nhật)
        /// </summary>
        public static int GetThuFromDate(DateTime date)
        {
            return date.DayOfWeek == DayOfWeek.Sunday ? 8 : ((int)date.DayOfWeek + 1);
        }

        /// <summary>
        /// Đảm bảo các khung giờ SanCa cho ngày được chọn đã được khởi tạo để sẵn sàng đặt sân
        /// </summary>
        public void EnsureSanCaForDate(DateTime ngay, string maLoai)
        {
            int thu = GetThuFromDate(ngay);
            string sqlCheck = "SELECT COUNT(*) FROM SanCa WHERE Ngay = @Ngay AND MaLoai = @MaLoai";
            var pCheck = new[]
            {
                new MySqlParameter("@Ngay", ngay.Date),
                new MySqlParameter("@MaLoai", maLoai)
            };

            int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(sqlCheck, pCheck));
            if (count == 0)
            {
                // Tự động sinh SanCa từ danh sách Sân hoạt động và Bảng giá theo Thứ
                string sqlInsert = @"
                    INSERT INTO SanCa (MaSan, Ngay, STT, MaLoai, Thu, Buoi, Ca, TrangThai)
                    SELECT s.MaSan, @Ngay, bg.Ca, s.MaLoai, bg.Thu, bg.Buoi, bg.Ca, 'Trống'
                    FROM San s
                    JOIN BangGia bg ON s.MaLoai = bg.MaLoai
                    WHERE s.MaLoai = @MaLoai 
                      AND bg.Thu = @Thu 
                      AND s.TinhTrang = 'Đang hoạt động'
                    ORDER BY s.MaSan, bg.Ca;";

                var pInsert = new[]
                {
                    new MySqlParameter("@Ngay", ngay.Date),
                    new MySqlParameter("@MaLoai", maLoai),
                    new MySqlParameter("@Thu", thu)
                };
                try
                {
                    DatabaseHelper.ExecuteNonQuery(sqlInsert, pInsert);
                }
                catch
                {
                    // Nếu đã có một số ca thì bỏ qua
                }
            }
        }

        /// <summary>
        /// Lấy danh sách Sân Ca còn trạng thái 'Trống' để hiển thị lên ComboBox đặt sân
        /// </summary>
        public List<SanCa> GetSanCaTrong(string maLoai, DateTime ngay)
        {
            // Tự động đảm bảo đã có slot cho ngày này
            EnsureSanCaForDate(ngay, maLoai);

            var list = new List<SanCa>();
            string sql = @"
                SELECT sc.MaSan, sc.Ngay, sc.STT, sc.MaLoai, sc.Thu, sc.Buoi, sc.Ca, sc.TrangThai,
                       s.TenSan, l.TenLoai, bg.GioBatDau, bg.GioKetThuc, bg.Gia
                FROM SanCa sc
                JOIN San s ON sc.MaSan = s.MaSan
                JOIN LoaiSan l ON sc.MaLoai = l.MaLoai
                JOIN BangGia bg ON sc.MaLoai = bg.MaLoai AND sc.Thu = bg.Thu AND sc.Buoi = bg.Buoi AND sc.Ca = bg.Ca
                WHERE sc.MaLoai = @MaLoai 
                  AND sc.Ngay = @Ngay 
                  AND sc.TrangThai = 'Trống'
                  AND s.TinhTrang = 'Đang hoạt động'
                ORDER BY s.TenSan, bg.Ca";

            var p = new[]
            {
                new MySqlParameter("@MaLoai", maLoai),
                new MySqlParameter("@Ngay", ngay.Date)
            };

            var dt = DatabaseHelper.ExecuteDataTable(sql, p);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new SanCa
                {
                    MaSan = row["MaSan"].ToString() ?? "",
                    Ngay = Convert.ToDateTime(row["Ngay"]),
                    STT = Convert.ToInt32(row["STT"]),
                    MaLoai = row["MaLoai"].ToString() ?? "",
                    Thu = Convert.ToInt32(row["Thu"]),
                    Buoi = row["Buoi"].ToString() ?? "",
                    Ca = Convert.ToInt32(row["Ca"]),
                    TrangThai = row["TrangThai"].ToString() ?? "Trống",
                    TenSan = row["TenSan"].ToString() ?? "",
                    TenLoai = row["TenLoai"].ToString() ?? "",
                    GioBatDau = (TimeSpan)row["GioBatDau"],
                    GioKetThuc = row["GioKetThuc"] != DBNull.Value ? (TimeSpan?)row["GioKetThuc"] : null,
                    Gia = Convert.ToDouble(row["Gia"])
                });
            }
            return list;
        }

        public bool UpdateTrangThai(string maSan, DateTime ngay, int stt, string trangThai, MySqlTransaction? trans = null)
        {
            string sql = "UPDATE SanCa SET TrangThai = @TrangThai WHERE MaSan = @MaSan AND Ngay = @Ngay AND STT = @STT";
            var p = new[]
            {
                new MySqlParameter("@TrangThai", trangThai),
                new MySqlParameter("@MaSan", maSan),
                new MySqlParameter("@Ngay", ngay.Date),
                new MySqlParameter("@STT", stt)
            };
            return DatabaseHelper.ExecuteNonQuery(sql, p, trans) > 0;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class DangKyDAL
    {
        /// <summary>
        /// Lấy STT tiếp theo cho phiếu đăng ký theo khách hàng (MAX(STT) + 1)
        /// </summary>
        public int GetNextSTT(string maTK_KH)
        {
            string sql = "SELECT COALESCE(MAX(STT), 0) + 1 FROM DangKy WHERE MaTK_KH = @MaTK_KH";
            var p = new[] { new MySqlParameter("@MaTK_KH", maTK_KH) };
            var result = DatabaseHelper.ExecuteScalar(sql, p);
            return Convert.ToInt32(result);
        }

        /// <summary>
        /// Lấy danh sách toàn bộ phiếu đăng ký đã lập
        /// </summary>
        public List<DangKy> GetAll()
        {
            var list = new List<DangKy>();
            string sql = @"
                SELECT dk.MaTK_KH, dk.STT, dk.NgayDangKy, dk.TienCoc, dk.GhiChu,
                       dk.MaSan, dk.Ngay, dk.STT_Ca, dk.MaTK_NV_XacNhan,
                       kh.HoTen AS HoTenKH, kh.SoDienThoai AS SoDienThoaiKH,
                       s.TenSan, l.TenLoai, nv.HoTen AS HoTenNV,
                       bg.GioBatDau, bg.GioKetThuc, bg.Gia AS GiaSan
                FROM DangKy dk
                JOIN TaiKhoan kh ON dk.MaTK_KH = kh.MaTK
                LEFT JOIN TaiKhoan nv ON dk.MaTK_NV_XacNhan = nv.MaTK
                JOIN San s ON dk.MaSan = s.MaSan
                JOIN LoaiSan l ON s.MaLoai = l.MaLoai
                JOIN SanCa sc ON dk.MaSan = sc.MaSan AND dk.Ngay = sc.Ngay AND dk.STT_Ca = sc.STT
                JOIN BangGia bg ON sc.MaLoai = bg.MaLoai AND sc.Thu = bg.Thu AND sc.Buoi = bg.Buoi AND sc.Ca = bg.Ca
                ORDER BY dk.NgayDangKy DESC, dk.STT DESC";

            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                var dk = new DangKy
                {
                    MaTK_KH = row["MaTK_KH"].ToString() ?? "",
                    STT = Convert.ToInt32(row["STT"]),
                    NgayDangKy = Convert.ToDateTime(row["NgayDangKy"]),
                    TienCoc = Convert.ToDouble(row["TienCoc"]),
                    GhiChu = row["GhiChu"] != DBNull.Value ? row["GhiChu"].ToString() : null,
                    MaSan = row["MaSan"].ToString() ?? "",
                    Ngay = Convert.ToDateTime(row["Ngay"]),
                    STT_Ca = Convert.ToInt32(row["STT_Ca"]),
                    MaTK_NV_XacNhan = row["MaTK_NV_XacNhan"] != DBNull.Value ? row["MaTK_NV_XacNhan"].ToString() : null,
                    HoTenKH = row["HoTenKH"].ToString() ?? "",
                    SoDienThoaiKH = row["SoDienThoaiKH"].ToString() ?? "",
                    TenSan = row["TenSan"].ToString() ?? "",
                    TenLoai = row["TenLoai"].ToString() ?? "",
                    HoTenNV = row["HoTenNV"] != DBNull.Value ? row["HoTenNV"].ToString() : null,
                    GiaSan = Convert.ToDouble(row["GiaSan"])
                };

                var gioBD = (TimeSpan)row["GioBatDau"];
                var gioKT = row["GioKetThuc"] != DBNull.Value ? (TimeSpan?)row["GioKetThuc"] : null;
                dk.KhungGio = $"{gioBD:hh\\:mm} - {(gioKT.HasValue ? gioKT.Value.ToString(@"hh\:mm") : "")}";

                // Nạp chi tiết dịch vụ
                dk.ChiTiets = GetChiTiet(dk.MaTK_KH, dk.STT);
                list.Add(dk);
            }
            return list;
        }

        /// <summary>
        /// Lấy chi tiết dịch vụ của một phiếu đăng ký
        /// </summary>
        public List<ChiTietDangKy> GetChiTiet(string maTK_KH, int sttDK)
        {
            var list = new List<ChiTietDangKy>();
            string sql = @"
                SELECT ct.MaTK_KH, ct.STT_DK, ct.MaDV, dv.TenDV, ct.SoLuong, ct.DonGia
                FROM ChiTietDangKy ct
                JOIN DichVu dv ON ct.MaDV = dv.MaDV
                WHERE ct.MaTK_KH = @MaTK_KH AND ct.STT_DK = @STT_DK";

            var p = new[]
            {
                new MySqlParameter("@MaTK_KH", maTK_KH),
                new MySqlParameter("@STT_DK", sttDK)
            };

            var dt = DatabaseHelper.ExecuteDataTable(sql, p);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ChiTietDangKy
                {
                    MaTK_KH = row["MaTK_KH"].ToString() ?? "",
                    STT_DK = Convert.ToInt32(row["STT_DK"]),
                    MaDV = row["MaDV"].ToString() ?? "",
                    TenDV = row["TenDV"].ToString() ?? "",
                    SoLuong = Convert.ToInt32(row["SoLuong"]),
                    DonGia = Convert.ToDouble(row["DonGia"])
                });
            }
            return list;
        }

        /// <summary>
        /// LƯU PHIẾU ĐĂNG KÝ VÀO NHIỀU BẢNG BẰNG TRANSACTION:
        /// 1. Khóa bi quan (FOR UPDATE) kiểm tra SanCa còn 'Trống'
        /// 2. INSERT DangKy
        /// 3. INSERT ChiTietDangKy (toàn bộ dòng)
        /// 4. UPDATE SanCa SET TrangThai = 'Đã đặt'
        /// </summary>
        public bool LuuPhieuDangKyTransaction(DangKy dk)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                // Bước 1: Kiểm tra chống trùng lịch với FOR UPDATE
                string sqlCheckLock = @"
                    SELECT TrangThai 
                    FROM SanCa 
                    WHERE MaSan = @MaSan AND Ngay = @Ngay AND STT = @STT_Ca 
                    FOR UPDATE";

                using (var cmdCheck = new MySqlCommand(sqlCheckLock, conn, trans))
                {
                    cmdCheck.Parameters.AddWithValue("@MaSan", dk.MaSan);
                    cmdCheck.Parameters.AddWithValue("@Ngay", dk.Ngay.Date);
                    cmdCheck.Parameters.AddWithValue("@STT_Ca", dk.STT_Ca);

                    var statusObj = cmdCheck.ExecuteScalar();
                    if (statusObj == null)
                    {
                        throw new InvalidOperationException($"Lỗi: Không tìm thấy ca số {dk.STT_Ca} của sân [{dk.MaSan}] ngày {dk.Ngay:dd/MM/yyyy}!");
                    }

                    string trangThaiHienTai = statusObj.ToString() ?? "";
                    if (!string.Equals(trangThaiHienTai, "Trống", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException($"Lỗi xung đột lịch: Sân ca này vừa được người khác đặt trước (Trạng thái hiện tại: '{trangThaiHienTai}')! Vui lòng chọn ca khác.");
                    }
                }

                // Lấy STT mới nhất trong transaction để chống xung đột STT của cùng khách hàng
                string sqlGetSTT = "SELECT COALESCE(MAX(STT), 0) + 1 FROM DangKy WHERE MaTK_KH = @MaTK_KH FOR UPDATE";
                using (var cmdSTT = new MySqlCommand(sqlGetSTT, conn, trans))
                {
                    cmdSTT.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                    dk.STT = Convert.ToInt32(cmdSTT.ExecuteScalar());
                }

                // Bước 2: INSERT DangKy (Master)
                string sqlInsertDangKy = @"
                    INSERT INTO DangKy (MaTK_KH, STT, NgayDangKy, TienCoc, GhiChu, MaSan, Ngay, STT_Ca, MaTK_NV_XacNhan)
                    VALUES (@MaTK_KH, @STT, @NgayDangKy, @TienCoc, @GhiChu, @MaSan, @Ngay, @STT_Ca, @MaTK_NV_XacNhan)";

                using (var cmdDK = new MySqlCommand(sqlInsertDangKy, conn, trans))
                {
                    cmdDK.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                    cmdDK.Parameters.AddWithValue("@STT", dk.STT);
                    cmdDK.Parameters.AddWithValue("@NgayDangKy", dk.NgayDangKy.Date);
                    cmdDK.Parameters.AddWithValue("@TienCoc", dk.TienCoc);
                    cmdDK.Parameters.AddWithValue("@GhiChu", (object?)dk.GhiChu ?? DBNull.Value);
                    cmdDK.Parameters.AddWithValue("@MaSan", dk.MaSan);
                    cmdDK.Parameters.AddWithValue("@Ngay", dk.Ngay.Date);
                    cmdDK.Parameters.AddWithValue("@STT_Ca", dk.STT_Ca);
                    cmdDK.Parameters.AddWithValue("@MaTK_NV_XacNhan", (object?)dk.MaTK_NV_XacNhan ?? DBNull.Value);
                    cmdDK.ExecuteNonQuery();
                }

                // Bước 3: INSERT các dòng ChiTietDangKy (Detail)
                if (dk.ChiTiets != null && dk.ChiTiets.Count > 0)
                {
                    string sqlInsertCT = @"
                        INSERT INTO ChiTietDangKy (MaTK_KH, STT_DK, MaDV, SoLuong, DonGia)
                        VALUES (@MaTK_KH, @STT_DK, @MaDV, @SoLuong, @DonGia)";

                    foreach (var ct in dk.ChiTiets)
                    {
                        using var cmdCT = new MySqlCommand(sqlInsertCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                        cmdCT.Parameters.AddWithValue("@STT_DK", dk.STT);
                        cmdCT.Parameters.AddWithValue("@MaDV", ct.MaDV);
                        cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                        cmdCT.Parameters.AddWithValue("@DonGia", ct.DonGia);
                        cmdCT.ExecuteNonQuery();
                    }
                }

                // Bước 4: UPDATE SanCa -> 'Đã đặt'
                string sqlUpdateSanCa = @"
                    UPDATE SanCa 
                    SET TrangThai = 'Đã đặt' 
                    WHERE MaSan = @MaSan AND Ngay = @Ngay AND STT = @STT_Ca";

                using (var cmdUpdateSC = new MySqlCommand(sqlUpdateSanCa, conn, trans))
                {
                    cmdUpdateSC.Parameters.AddWithValue("@MaSan", dk.MaSan);
                    cmdUpdateSC.Parameters.AddWithValue("@Ngay", dk.Ngay.Date);
                    cmdUpdateSC.Parameters.AddWithValue("@STT_Ca", dk.STT_Ca);
                    cmdUpdateSC.ExecuteNonQuery();
                }

                // Commit toàn bộ thay đổi an toàn
                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// CẬP NHẬT PHIẾU ĐĂNG KÝ VÀ DỊCH VỤ CHI TIẾT
        /// </summary>
        public bool CapNhatPhieuDangKyTransaction(DangKy dk)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                // 1. Cập nhật thông tin Master: TienCoc, GhiChu, MaTK_NV_XacNhan
                string sqlUpdateMaster = @"
                    UPDATE DangKy
                    SET TienCoc = @TienCoc,
                        GhiChu = @GhiChu,
                        MaTK_NV_XacNhan = @MaTK_NV_XacNhan
                    WHERE MaTK_KH = @MaTK_KH AND STT = @STT";

                using (var cmdMaster = new MySqlCommand(sqlUpdateMaster, conn, trans))
                {
                    cmdMaster.Parameters.AddWithValue("@TienCoc", dk.TienCoc);
                    cmdMaster.Parameters.AddWithValue("@GhiChu", (object?)dk.GhiChu ?? DBNull.Value);
                    cmdMaster.Parameters.AddWithValue("@MaTK_NV_XacNhan", (object?)dk.MaTK_NV_XacNhan ?? DBNull.Value);
                    cmdMaster.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                    cmdMaster.Parameters.AddWithValue("@STT", dk.STT);
                    cmdMaster.ExecuteNonQuery();
                }

                // 2. Xóa các chi tiết cũ
                string sqlDeleteDetail = "DELETE FROM ChiTietDangKy WHERE MaTK_KH = @MaTK_KH AND STT_DK = @STT";
                using (var cmdDel = new MySqlCommand(sqlDeleteDetail, conn, trans))
                {
                    cmdDel.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                    cmdDel.Parameters.AddWithValue("@STT", dk.STT);
                    cmdDel.ExecuteNonQuery();
                }

                // 3. Ghi lại các chi tiết mới
                if (dk.ChiTiets != null && dk.ChiTiets.Count > 0)
                {
                    string sqlInsertCT = @"
                        INSERT INTO ChiTietDangKy (MaTK_KH, STT_DK, MaDV, SoLuong, DonGia)
                        VALUES (@MaTK_KH, @STT_DK, @MaDV, @SoLuong, @DonGia)";

                    foreach (var ct in dk.ChiTiets)
                    {
                        using var cmdCT = new MySqlCommand(sqlInsertCT, conn, trans);
                        cmdCT.Parameters.AddWithValue("@MaTK_KH", dk.MaTK_KH);
                        cmdCT.Parameters.AddWithValue("@STT_DK", dk.STT);
                        cmdCT.Parameters.AddWithValue("@MaDV", ct.MaDV);
                        cmdCT.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                        cmdCT.Parameters.AddWithValue("@DonGia", ct.DonGia);
                        cmdCT.ExecuteNonQuery();
                    }
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        /// <summary>
        /// HỦY PHIẾU ĐĂNG KÝ VÀ TRẢ SÂN CA VỀ TRẠNG THÁI 'TRỐNG'
        /// </summary>
        public bool HuyPhieuDangKyTransaction(string maTK_KH, int sttDK)
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                // Kiểm tra xem đã lập hóa đơn chưa
                string sqlCheckHD = "SELECT COUNT(*) FROM HoaDon WHERE MaTK_KH = @MaTK_KH AND STT_DK = @STT_DK";
                using (var cmdHD = new MySqlCommand(sqlCheckHD, conn, trans))
                {
                    cmdHD.Parameters.AddWithValue("@MaTK_KH", maTK_KH);
                    cmdHD.Parameters.AddWithValue("@STT_DK", sttDK);
                    int countHD = Convert.ToInt32(cmdHD.ExecuteScalar());
                    if (countHD > 0)
                    {
                        throw new InvalidOperationException("Không thể hủy phiếu đăng ký này vì đã lập HÓA ĐƠN thanh toán!");
                    }
                }

                // Lấy thông tin SanCa để trả về 'Trống'
                string sqlGetSanCa = "SELECT MaSan, Ngay, STT_Ca FROM DangKy WHERE MaTK_KH = @MaTK_KH AND STT = @STT FOR UPDATE";
                string maSan = "";
                DateTime ngay = DateTime.MinValue;
                int sttCa = 0;

                using (var cmdSC = new MySqlCommand(sqlGetSanCa, conn, trans))
                {
                    cmdSC.Parameters.AddWithValue("@MaTK_KH", maTK_KH);
                    cmdSC.Parameters.AddWithValue("@STT", sttDK);
                    using var reader = cmdSC.ExecuteReader();
                    if (reader.Read())
                    {
                        maSan = reader["MaSan"].ToString() ?? "";
                        ngay = Convert.ToDateTime(reader["Ngay"]);
                        sttCa = Convert.ToInt32(reader["STT_Ca"]);
                    }
                    else
                    {
                        throw new InvalidOperationException("Không tìm thấy thông tin phiếu đăng ký cần hủy!");
                    }
                }

                // Xóa ChiTietDangKy
                string sqlDelCT = "DELETE FROM ChiTietDangKy WHERE MaTK_KH = @MaTK_KH AND STT_DK = @STT";
                using (var cmdDelCT = new MySqlCommand(sqlDelCT, conn, trans))
                {
                    cmdDelCT.Parameters.AddWithValue("@MaTK_KH", maTK_KH);
                    cmdDelCT.Parameters.AddWithValue("@STT", sttDK);
                    cmdDelCT.ExecuteNonQuery();
                }

                // Xóa DangKy
                string sqlDelDK = "DELETE FROM DangKy WHERE MaTK_KH = @MaTK_KH AND STT = @STT";
                using (var cmdDelDK = new MySqlCommand(sqlDelDK, conn, trans))
                {
                    cmdDelDK.Parameters.AddWithValue("@MaTK_KH", maTK_KH);
                    cmdDelDK.Parameters.AddWithValue("@STT", sttDK);
                    cmdDelDK.ExecuteNonQuery();
                }

                // Trả trạng thái SanCa về 'Trống'
                string sqlRestoreSanCa = "UPDATE SanCa SET TrangThai = 'Trống' WHERE MaSan = @MaSan AND Ngay = @Ngay AND STT = @STT_Ca";
                using (var cmdRestore = new MySqlCommand(sqlRestoreSanCa, conn, trans))
                {
                    cmdRestore.Parameters.AddWithValue("@MaSan", maSan);
                    cmdRestore.Parameters.AddWithValue("@Ngay", ngay.Date);
                    cmdRestore.Parameters.AddWithValue("@STT_Ca", sttCa);
                    cmdRestore.ExecuteNonQuery();
                }

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}

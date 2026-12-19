using System;
using System.Collections.Generic;
using System.Data;
using MySqlConnector;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class LoaiSanDAL
    {
        public List<LoaiSan> GetAll()
        {
            var list = new List<LoaiSan>();
            string sql = "SELECT MaLoai, TenLoai, MoTa FROM LoaiSan ORDER BY MaLoai";
            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LoaiSan
                {
                    MaLoai = row["MaLoai"].ToString() ?? "",
                    TenLoai = row["TenLoai"].ToString() ?? "",
                    MoTa = row["MoTa"] != DBNull.Value ? row["MoTa"].ToString() : null
                });
            }
            return list;
        }
    }
}

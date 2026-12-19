using System;
using System.Collections.Generic;
using System.Data;
using QuanLySanBong.Models;

namespace QuanLySanBong.DAL
{
    public class DichVuDAL
    {
        public List<DichVu> GetAll()
        {
            var list = new List<DichVu>();
            string sql = "SELECT MaDV, TenDV, DonGia, DonViTinh FROM DichVu ORDER BY MaDV";
            var dt = DatabaseHelper.ExecuteDataTable(sql);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DichVu
                {
                    MaDV = row["MaDV"].ToString() ?? "",
                    TenDV = row["TenDV"].ToString() ?? "",
                    DonGia = Convert.ToDouble(row["DonGia"]),
                    DonViTinh = row["DonViTinh"] != DBNull.Value ? row["DonViTinh"].ToString() : null
                });
            }
            return list;
        }
    }
}

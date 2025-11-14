using MySql.Data.MySqlClient;
using System.Data;

namespace DAL
{
    public class ChuyenNganhDAL
    {
        // Lấy toàn bộ danh sách chuyên ngành
        public static DataTable LayDanhSach()
        {
            string sql = "SELECT MaCN, TenCN FROM tblChuyenNganh ORDER BY TenCN";
            return DBHelper.GetDataTable(sql);
        }

        // Lấy tên chuyên ngành theo mã
        public static string LayTenCN(string maCN)
        {
            string sql = "SELECT TenCN FROM tblChuyenNganh WHERE MaCN = @maCN";
            var param = new MySqlParameter("@maCN", maCN);
            var dt = DBHelper.GetDataTable(sql, new[] { param });
            return dt.Rows.Count > 0 ? dt.Rows[0]["TenCN"].ToString() : "";
        }
    }
}
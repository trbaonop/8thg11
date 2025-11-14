using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace DAL
{
    public class SachDAL
    {
        // DAL/SachDAL.cs
        public static DataTable LayTheoMaCN(string maCN)
        {
            string sql = @"
        SELECT 
            s.MaSach, 
            s.TuaSach, 
            s.TacGia, 
            s.NamXB, 
            s.Gia, 
            s.MaCN,          -- BẮT BUỘC CÓ
            c.TenCN 
        FROM tblSach s
        JOIN tblChuyenNganh c ON s.MaCN = c.MaCN
        WHERE s.MaCN = @maCN
        ORDER BY s.TuaSach";

            var p = new MySqlParameter("@maCN", maCN);
            return DBHelper.GetDataTable(sql, new[] { p });
        }

        public static bool Them(string maSach, string tuaSach, string tacGia, int namXB, int gia, string maCN)
        {
            string sql = @"
                INSERT INTO tblSach (MaSach, TuaSach, TacGia, NamXB, Gia, MaCN)
                VALUES (@maSach, @tuaSach, @tacGia, @namXB, @gia, @maCN)";

            var parameters = new[]
            {
                new MySqlParameter("@maSach", maSach),
                new MySqlParameter("@tuaSach", tuaSach),
                new MySqlParameter("@tacGia", tacGia ?? (object)DBNull.Value),
                new MySqlParameter("@namXB", namXB),
                new MySqlParameter("@gia", gia),
                new MySqlParameter("@maCN", maCN)
            };

            return DBHelper.ExecuteNonQuery(sql, parameters);
        }

        public static bool Sua(string maSach, string tuaSach, string tacGia, int namXB, int gia, string maCN)
        {
            string sql = @"
                UPDATE tblSach 
                SET TuaSach = @tuaSach, TacGia = @tacGia, NamXB = @namXB, Gia = @gia, MaCN = @maCN
                WHERE MaSach = @maSach";

            var parameters = new[]
            {
                new MySqlParameter("@maSach", maSach),
                new MySqlParameter("@tuaSach", tuaSach),
                new MySqlParameter("@tacGia", tacGia ?? (object)DBNull.Value),
                new MySqlParameter("@namXB", namXB),
                new MySqlParameter("@gia", gia),
                new MySqlParameter("@maCN", maCN)
            };

            return DBHelper.ExecuteNonQuery(sql, parameters);
        }

        public static bool Xoa(string maSach)
        {
            string sql = "DELETE FROM tblSach WHERE MaSach = @maSach";
            var p = new MySqlParameter("@maSach", maSach);
            return DBHelper.ExecuteNonQuery(sql, new[] { p });
        }

        public static DataTable TimKiem(string tacGia, string maCN = null)
        {
            string sql = @"
                SELECT s.MaSach, s.TuaSach, s.TacGia, s.NamXB, s.Gia, s.MaCN, c.TenCN
                FROM tblSach s
                JOIN tblChuyenNganh c ON s.MaCN = c.MaCN
                WHERE LOWER(s.TacGia) LIKE LOWER(@tacGia)";

            var p = new MySqlParameter("@tacGia", $"%{tacGia}%");

            if (!string.IsNullOrEmpty(maCN))
            {
                sql += " AND s.MaCN = @maCN";
                var pCN = new MySqlParameter("@maCN", maCN);
                return DBHelper.GetDataTable(sql, new[] { p, pCN });
            }

            return DBHelper.GetDataTable(sql, new[] { p });
        }
    }
}
using System.Data;
using DAL;
using Entity;

namespace BLL
{
    public class SachBLL
    {
        public static DataTable LayTheoMaCN(string maCN)
        {
            return SachDAL.LayTheoMaCN(maCN); // ĐÚNG TÊN
        }

        public static bool Them(SachEntity sach)
        {
            if (string.IsNullOrWhiteSpace(sach.MaSach) ||
                string.IsNullOrWhiteSpace(sach.TuaSach) ||
                sach.NamXB < 0 || sach.Gia < 0)
                return false;

            return SachDAL.Them(
                sach.MaSach,
                sach.TuaSach,
                sach.TacGia,
                sach.NamXB,
                sach.Gia,
                sach.MaCN
            );
        }

        public static bool Sua(SachEntity sach)
        {
            if (string.IsNullOrWhiteSpace(sach.MaSach))
                return false;

            return SachDAL.Sua(
                sach.MaSach,
                sach.TuaSach,
                sach.TacGia,
                sach.NamXB,
                sach.Gia,
                sach.MaCN
            );
        }

        public static bool Xoa(string maSach)
        {
            if (string.IsNullOrWhiteSpace(maSach))
                return false;

            return SachDAL.Xoa(maSach);
        }

        public static DataTable TimKiem(string tuKhoa, string maCN = null)
        {
            return SachDAL.TimKiem(tuKhoa, maCN);
        }
    }
}
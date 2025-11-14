using System.Data;
using DAL;
using Entity;

namespace BLL
{
    public class ChuyenNganhBLL
    {
        public static DataTable LayDanhSach()
        {
            return ChuyenNganhDAL.LayDanhSach();
        }
    }
}
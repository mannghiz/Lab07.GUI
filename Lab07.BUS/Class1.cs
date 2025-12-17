using System.Collections.Generic;
using Lab07.DAL;

namespace Lab07.BUS
{
    public class NhanVienBUS
    {
        NhanVienDAL dal = new NhanVienDAL();

        public List<NHANVIEN> GetListNhanVien()
        {
            return dal.GetListNhanVien();
        }

        public List<CONGTY> GetListCongTy()
        {
            return dal.GetListCongTy();
        }

        public NHANVIEN FindNhanVien(string id)
        {
            return dal.FindNhanVien(id);
        }

        public void AddNhanVien(NHANVIEN nv)
        {
            dal.AddNhanVien(nv);
        }

        public void UpdateNhanVien(NHANVIEN nv)
        {
            dal.UpdateNhanVien(nv);
        }
    }
}
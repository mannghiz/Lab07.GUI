using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab07.DAL
{
    public class NhanVienDAL
    {
        // Khởi tạo Context kết nối CSDL
        // Kiem tra ten class trong Model1.Context.cs nhe
        QLXNEntities1 db = new QLXNEntities1();

        // 1. Lấy danh sách nhân viên
        public List<NHANVIEN> GetListNhanVien()
        {
            return db.NHANVIEN.ToList();
        }

        // 2. Lấy danh sách công ty (cho ComboBox)
        public List<CONGTY> GetListCongTy()
        {
            return db.CONGTY.ToList();
        }

        // 3. Tìm nhân viên theo ID
        public NHANVIEN FindNhanVien(string id)
        {
            return db.NHANVIEN.FirstOrDefault(x => x.ID == id);
        }

        // 4. Thêm nhân viên mới
        public void AddNhanVien(NHANVIEN nv)
        {
            db.NHANVIEN.Add(nv);
            db.SaveChanges();
        }

        // 5. Cập nhật nhân viên
        public void UpdateNhanVien(NHANVIEN nv)
        {
            var nvUpdate = db.NHANVIEN.FirstOrDefault(x => x.ID == nv.ID);
            if (nvUpdate != null)
            {
                nvUpdate.HoTen = nv.HoTen;
                nvUpdate.SoLanXN = nv.SoLanXN;
                nvUpdate.AmTinh = nv.AmTinh;
                nvUpdate.MaCty = nv.MaCty;
                db.SaveChanges();
            }
        }
    }
}
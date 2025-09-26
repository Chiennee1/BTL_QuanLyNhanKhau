using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class PhanQuyenBLL
    {
        private static PhanQuyenBLL instance;
        private readonly NguoiDungDAL _nguoiDungDAL;

        private PhanQuyenBLL()
        {
            _nguoiDungDAL = new NguoiDungDAL();
        }

        public static PhanQuyenBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new PhanQuyenBLL();
                return instance;
            }
        }

        public List<PhanQuyen> GetQuyenByNhomQuyen(string maNhomQuyen)
        {
            if (string.IsNullOrEmpty(maNhomQuyen))
                throw new ArgumentException("Mã nhóm quyền không được để trống!");

            return _nguoiDungDAL.GetQuyenNguoiDung(maNhomQuyen);
        }

        public bool KiemTraQuyen(string maNhomQuyen, string maChucNang, string loaiQuyen)
        {
            if (string.IsNullOrEmpty(maNhomQuyen) || string.IsNullOrEmpty(maChucNang) || string.IsNullOrEmpty(loaiQuyen))
                return false;

            var dsQuyen = _nguoiDungDAL.GetQuyenNguoiDung(maNhomQuyen);
            if (dsQuyen == null || dsQuyen.Count == 0)
                return false;

            foreach (var quyen in dsQuyen)
            {
                if (quyen.MaChucNang == maChucNang)
                {
                    switch (loaiQuyen.ToLower())
                    {
                        case "xem":
                            return quyen.Xem;
                        case "them":
                            return quyen.Them;
                        case "sua":
                            return quyen.Sua;
                        case "xoa":
                            return quyen.Xoa;
                        case "inbaocao":
                            return quyen.InBaoCao;
                        default:
                            return false;
                    }
                }
            }

            return false;
        }
    }
}

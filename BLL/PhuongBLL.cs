using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class PhuongBLL
    {
        private static PhuongBLL instance;
        private readonly PhuongDAL _phuongDAL;

        private PhuongBLL()
        {
            _phuongDAL = new PhuongDAL();
        }

        public static PhuongBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new PhuongBLL();
                return instance;
            }
        }

        public DataTable GetAllPhuong()
        {
            return _phuongDAL.GetAllPhuong();
        }

        public Phuong GetPhuongByMa(string maPhuong)
        {
            if (string.IsNullOrEmpty(maPhuong))
                throw new ArgumentException("Mã phường không được để trống!");

            return _phuongDAL.GetPhuongByMa(maPhuong);
        }

        public bool ThemPhuong(Phuong phuong)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuPhuong(phuong, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra mã phường đã tồn tại chưa
            if (_phuongDAL.GetPhuongByMa(phuong.MaPhuong) != null)
            {
                throw new Exception($"Mã phường {phuong.MaPhuong} đã tồn tại!");
            }

            return _phuongDAL.ThemPhuong(phuong);
        }

        public bool CapNhatPhuong(Phuong phuong)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuPhuong(phuong, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra phường có tồn tại không
            if (_phuongDAL.GetPhuongByMa(phuong.MaPhuong) == null)
            {
                throw new Exception($"Không tìm thấy phường có mã {phuong.MaPhuong}!");
            }

            return _phuongDAL.CapNhatPhuong(phuong);
        }

        public bool XoaPhuong(string maPhuong)
        {
            if (string.IsNullOrEmpty(maPhuong))
                throw new ArgumentException("Mã phường không được để trống!");

            // Kiểm tra phường có tồn tại không
            if (_phuongDAL.GetPhuongByMa(maPhuong) == null)
            {
                throw new Exception($"Không tìm thấy phường có mã {maPhuong}!");
            }

            return _phuongDAL.XoaPhuong(maPhuong);
        }

        private bool KiemTraDuLieuPhuong(Phuong phuong, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(phuong.MaPhuong))
            {
                errorMessage = "Mã phường không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(phuong.TenPhuong))
            {
                errorMessage = "Tên phường không được để trống!";
                return false;
            }

            return true;
        }
    }
}
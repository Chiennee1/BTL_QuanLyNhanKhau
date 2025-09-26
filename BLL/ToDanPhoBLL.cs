using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;

using System;
using System.Collections.Generic;
using System.Data;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class ToDanPhoBLL
    {
        private static ToDanPhoBLL instance;
        private readonly ToDanPhoDAL _toDanPhoDAL;

        private ToDanPhoBLL()
        {
            _toDanPhoDAL = new ToDanPhoDAL();
        }

        public static ToDanPhoBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new ToDanPhoBLL();
                return instance;
            }
        }

        public DataTable GetAllToDanPho()
        {
            return _toDanPhoDAL.GetAllToDanPho();
        }

        public DataTable GetToDanPhoByMaPhuong(string maPhuong)
        {
            if (string.IsNullOrEmpty(maPhuong))
                throw new ArgumentException("Mã phường không được để trống!");

            return _toDanPhoDAL.GetToDanPhoByMaPhuong(maPhuong);
        }

        public ToDanPho GetToDanPhoByMa(string maToDanPho)
        {
            if (string.IsNullOrEmpty(maToDanPho))
                throw new ArgumentException("Mã tổ dân phố không được để trống!");

            return _toDanPhoDAL.GetToDanPhoByMa(maToDanPho);
        }

        public bool ThemToDanPho(ToDanPho toDanPho)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuToDanPho(toDanPho, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra mã tổ dân phố đã tồn tại chưa
            if (_toDanPhoDAL.GetToDanPhoByMa(toDanPho.MaToDanPho) != null)
            {
                throw new Exception($"Mã tổ dân phố {toDanPho.MaToDanPho} đã tồn tại!");
            }

            return _toDanPhoDAL.ThemToDanPho(toDanPho);
        }

        public bool CapNhatToDanPho(ToDanPho toDanPho)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuToDanPho(toDanPho, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra tổ dân phố có tồn tại không
            if (_toDanPhoDAL.GetToDanPhoByMa(toDanPho.MaToDanPho) == null)
            {
                throw new Exception($"Không tìm thấy tổ dân phố có mã {toDanPho.MaToDanPho}!");
            }

            return _toDanPhoDAL.CapNhatToDanPho(toDanPho);
        }

        public bool XoaToDanPho(string maToDanPho)
        {
            if (string.IsNullOrEmpty(maToDanPho))
                throw new ArgumentException("Mã tổ dân phố không được để trống!");

            // Kiểm tra tổ dân phố có tồn tại không
            if (_toDanPhoDAL.GetToDanPhoByMa(maToDanPho) == null)
            {
                throw new Exception($"Không tìm thấy tổ dân phố có mã {maToDanPho}!");
            }

            return _toDanPhoDAL.XoaToDanPho(maToDanPho);
        }

        private bool KiemTraDuLieuToDanPho(ToDanPho toDanPho, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(toDanPho.MaToDanPho))
            {
                errorMessage = "Mã tổ dân phố không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(toDanPho.TenToDanPho))
            {
                errorMessage = "Tên tổ dân phố không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(toDanPho.MaPhuong))
            {
                errorMessage = "Mã phường không được để trống!";
                return false;
            }

            return true;
        }
    }
}

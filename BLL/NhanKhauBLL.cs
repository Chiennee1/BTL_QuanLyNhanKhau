using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class NhanKhauBLL
    {
        private static NhanKhauBLL instance;
        private readonly NhanKhauDAL _nhanKhauDAL;

        private NhanKhauBLL()
        {
            _nhanKhauDAL = new NhanKhauDAL();
        }

        public static NhanKhauBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new NhanKhauBLL();
                return instance;
            }
        }

        public DataTable GetAllNhanKhau()
        {
            return _nhanKhauDAL.GetAllNhanKhau();
        }

        public DataTable GetNhanKhauByMaHoKhau(string maHoKhau)
        {
            if (string.IsNullOrEmpty(maHoKhau))
                throw new ArgumentException("Mã hộ khẩu không được để trống!");

            return _nhanKhauDAL.GetNhanKhauByMaHoKhau(maHoKhau);
        }

        public NhanKhau GetNhanKhauByMa(string maNhanKhau)
        {
            if (string.IsNullOrEmpty(maNhanKhau))
                throw new ArgumentException("Mã nhân khẩu không được để trống!");

            return _nhanKhauDAL.GetNhanKhauByMa(maNhanKhau);
        }

        public bool ThemNhanKhau(NhanKhau nhanKhau)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuNhanKhau(nhanKhau, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra mã nhân khẩu đã tồn tại chưa
            if (_nhanKhauDAL.GetNhanKhauByMa(nhanKhau.MaNhanKhau) != null)
            {
                throw new Exception($"Mã nhân khẩu {nhanKhau.MaNhanKhau} đã tồn tại!");
            }

            return _nhanKhauDAL.ThemNhanKhau(nhanKhau);
        }

        public bool CapNhatNhanKhau(NhanKhau nhanKhau, string nguoiCapNhat)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuNhanKhau(nhanKhau, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra nhân khẩu có tồn tại không
            if (_nhanKhauDAL.GetNhanKhauByMa(nhanKhau.MaNhanKhau) == null)
            {
                throw new Exception($"Không tìm thấy nhân khẩu có mã {nhanKhau.MaNhanKhau}!");
            }

            return _nhanKhauDAL.CapNhatNhanKhau(nhanKhau, nguoiCapNhat);
        }

        public bool XoaNhanKhau(string maNhanKhau, string nguoiXoa)
        {
            if (string.IsNullOrEmpty(maNhanKhau))
                throw new ArgumentException("Mã nhân khẩu không được để trống!");

            // Kiểm tra nhân khẩu có tồn tại không
            if (_nhanKhauDAL.GetNhanKhauByMa(maNhanKhau) == null)
            {
                throw new Exception($"Không tìm thấy nhân khẩu có mã {maNhanKhau}!");
            }

            return _nhanKhauDAL.XoaNhanKhau(maNhanKhau, nguoiXoa);
        }

        public DataTable TimKiemNhanKhau(string hoTen = null, string cmnd = null, string maPhuong = null, string maToDanPho = null, int pageIndex = 1, int pageSize = 50)
        {
            return _nhanKhauDAL.TimKiemNhanKhau(hoTen, cmnd, maPhuong, maToDanPho, pageIndex, pageSize);
        }

        public int GetTotalRecords(string hoTen = null, string cmnd = null, string maPhuong = null, string maToDanPho = null)
        {
            return _nhanKhauDAL.GetTotalRecords(hoTen, cmnd, maPhuong, maToDanPho);
        }

        public DataTable GetLichSuThayDoi(string maNhanKhau)
        {
            if (string.IsNullOrEmpty(maNhanKhau))
                throw new ArgumentException("Mã nhân khẩu không được để trống!");

            return _nhanKhauDAL.GetLichSuThayDoi(maNhanKhau);
        }

        // Thêm phương thức này vào lớp NhanKhauBLL
        public DataTable GetCustomReport(string query, string maPhuong, string maToDanPho)
        {
            return _nhanKhauDAL.GetCustomReport(query, maPhuong, maToDanPho);
        }

        public DataTable GetCustomReportWithDateRange(string query, string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            return _nhanKhauDAL.GetCustomReportWithDateRange(query, maPhuong, maToDanPho, tuNgay, denNgay);
        }
        private bool KiemTraDuLieuNhanKhau(NhanKhau nhanKhau, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(nhanKhau.MaNhanKhau))
            {
                errorMessage = "Mã nhân khẩu không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(nhanKhau.HoTen))
            {
                errorMessage = "Họ tên không được để trống!";
                return false;
            }

            if (nhanKhau.NgaySinh == DateTime.MinValue)
            {
                errorMessage = "Ngày sinh không hợp lệ!";
                return false;
            }

            if (nhanKhau.NgaySinh > DateTime.Now)
            {
                errorMessage = "Ngày sinh không được lớn hơn ngày hiện tại!";
                return false;
            }

            if (string.IsNullOrEmpty(nhanKhau.GioiTinh))
            {
                errorMessage = "Giới tính không được để trống!";
                return false;
            }

            if (!nhanKhau.GioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase) &&
                !nhanKhau.GioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
            {
                errorMessage = "Giới tính phải là 'Nam' hoặc 'Nữ'!";
                return false;
            }

            if (string.IsNullOrEmpty(nhanKhau.MaHoKhau))
            {
                errorMessage = "Mã hộ khẩu không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(nhanKhau.QuanHeVoiChuHo))
            {
                errorMessage = "Quan hệ với chủ hộ không được để trống!";
                return false;
            }

            // Kiểm tra CMND nếu có (không bắt buộc)
            if (!string.IsNullOrEmpty(nhanKhau.CMND) && nhanKhau.CMND.Length < 9)
            {
                errorMessage = "Số CMND/CCCD không hợp lệ!";
                return false;
            }

            return true;
        }
    }
}

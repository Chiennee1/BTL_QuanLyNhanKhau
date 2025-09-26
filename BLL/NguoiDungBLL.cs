using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class NguoiDungBLL
    {
        private static NguoiDungBLL instance;
        private readonly NguoiDungDAL _nguoiDungDAL;

        private NguoiDungBLL()
        {
            _nguoiDungDAL = new NguoiDungDAL();
        }

        public static NguoiDungBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new NguoiDungBLL();
                return instance;
            }
        }

        public NguoiDung DangNhap(string tenDangNhap, string matKhau)
        {
            if (string.IsNullOrEmpty(tenDangNhap) || string.IsNullOrEmpty(matKhau))
                throw new ArgumentException("Tên đăng nhập và mật khẩu không được để trống!");

            return _nguoiDungDAL.DangNhap(tenDangNhap, matKhau);
        }

        public List<PhanQuyen> GetQuyenNguoiDung(string maNhomQuyen)
        {
            if (string.IsNullOrEmpty(maNhomQuyen))
                throw new ArgumentException("Mã nhóm quyền không được để trống!");

            return _nguoiDungDAL.GetQuyenNguoiDung(maNhomQuyen);
        }

        public DataTable GetAllNguoiDung()
        {
            return _nguoiDungDAL.GetAllNguoiDung();
        }

        public NguoiDung GetNguoiDungByMa(string maNguoiDung)
        {
            if (string.IsNullOrEmpty(maNguoiDung))
                throw new ArgumentException("Mã người dùng không được để trống!");

            return _nguoiDungDAL.GetNguoiDungByMa(maNguoiDung);
        }

        public bool ThemNguoiDung(NguoiDung nguoiDung)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuNguoiDung(nguoiDung, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            return _nguoiDungDAL.ThemNguoiDung(nguoiDung);
        }

        public bool CapNhatNguoiDung(NguoiDung nguoiDung)
        {
            // Kiểm tra dữ liệu cơ bản
            if (string.IsNullOrEmpty(nguoiDung.MaNguoiDung))
            {
                throw new ArgumentException("Mã người dùng không được để trống!");
            }

            // Kiểm tra người dùng có tồn tại không
            if (_nguoiDungDAL.GetNguoiDungByMa(nguoiDung.MaNguoiDung) == null)
            {
                throw new Exception($"Không tìm thấy người dùng có mã {nguoiDung.MaNguoiDung}!");
            }

            return _nguoiDungDAL.CapNhatNguoiDung(nguoiDung);
        }

        public bool DoiMatKhau(string maNguoiDung, string matKhauCu, string matKhauMoi)
        {
            if (string.IsNullOrEmpty(maNguoiDung) || string.IsNullOrEmpty(matKhauCu) || string.IsNullOrEmpty(matKhauMoi))
                throw new ArgumentException("Mã người dùng, mật khẩu cũ và mật khẩu mới không được để trống!");

            // Kiểm tra người dùng có tồn tại không
            var nguoiDung = _nguoiDungDAL.GetNguoiDungByMa(maNguoiDung);
            if (nguoiDung == null)
            {
                throw new Exception($"Không tìm thấy người dùng có mã {maNguoiDung}!");
            }

            // Kiểm tra mật khẩu cũ có đúng không
            if (!nguoiDung.MatKhau.Equals(matKhauCu))
            {
                throw new Exception("Mật khẩu cũ không đúng!");
            }

            // Kiểm tra mật khẩu mới có đủ an toàn không
            if (matKhauMoi.Length < 6)
            {
                throw new Exception("Mật khẩu mới phải có ít nhất 6 ký tự!");
            }

            return _nguoiDungDAL.DoiMatKhau(maNguoiDung, matKhauMoi);
        }

        public bool XoaNguoiDung(string maNguoiDung)
        {
            if (string.IsNullOrEmpty(maNguoiDung))
                throw new ArgumentException("Mã người dùng không được để trống!");

            // Kiểm tra người dùng có tồn tại không
            if (_nguoiDungDAL.GetNguoiDungByMa(maNguoiDung) == null)
            {
                throw new Exception($"Không tìm thấy người dùng có mã {maNguoiDung}!");
            }

            return _nguoiDungDAL.XoaNguoiDung(maNguoiDung);
        }

        public bool GhiNhatKy(NhatKyHeThong nhatKy)
        {
            // Kiểm tra dữ liệu
            if (string.IsNullOrEmpty(nhatKy.MaNguoiDung) || string.IsNullOrEmpty(nhatKy.HanhDong) || string.IsNullOrEmpty(nhatKy.ChucNang))
            {
                throw new ArgumentException("Thông tin nhật ký không đầy đủ!");
            }

            return _nguoiDungDAL.GhiNhatKy(nhatKy);
        }

        private bool KiemTraDuLieuNguoiDung(NguoiDung nguoiDung, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(nguoiDung.MaNguoiDung))
            {
                errorMessage = "Mã người dùng không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(nguoiDung.TenDangNhap))
            {
                errorMessage = "Tên đăng nhập không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(nguoiDung.MatKhau))
            {
                errorMessage = "Mật khẩu không được để trống!";
                return false;
            }

            if (nguoiDung.MatKhau.Length < 6)
            {
                errorMessage = "Mật khẩu phải có ít nhất 6 ký tự!";
                return false;
            }

            if (string.IsNullOrEmpty(nguoiDung.HoTen))
            {
                errorMessage = "Họ tên không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(nguoiDung.MaNhomQuyen))
            {
                errorMessage = "Nhóm quyền không được để trống!";
                return false;
            }

            return true;
        }

        public DataTable GetAllNhomQuyen()
        {
            return _nguoiDungDAL.GetAllNhomQuyen();
        }

        public bool KiemTraTenDangNhap(string tenDangNhap)
        {
            return _nguoiDungDAL.KiemTraTenDangNhap(tenDangNhap);
        }

        public bool KiemTraTaiKhoanTonTai(string tenDangNhap)
        {
            return _nguoiDungDAL.KiemTraTaiKhoanTonTai(tenDangNhap);
        }
    }
}

using BTL_QuanLyNhanKhau.DAL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class HoKhauBLL
    {
        private static HoKhauBLL instance;
        private readonly HoKhauDAL _hoKhauDAL;
        private readonly NhanKhauDAL _nhanKhauDAL;

        private HoKhauBLL()
        {
            _hoKhauDAL = new HoKhauDAL();
            _nhanKhauDAL = new NhanKhauDAL();
        }

        public static HoKhauBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new HoKhauBLL();
                return instance;
            }
        }
        // Thêm phương thức này vào lớp HoKhauBLL

        public DataTable GetAllHoKhau()
        {
            return _hoKhauDAL.GetAllHoKhau();
        }

        public HoKhau GetHoKhauByMa(string maHoKhau, bool includeNhanKhau = false)
        {
            if (string.IsNullOrEmpty(maHoKhau))
                throw new ArgumentException("Mã hộ khẩu không được để trống!");

            return _hoKhauDAL.GetHoKhauByMa(maHoKhau, includeNhanKhau);
        }

        public DataTable ChiTietHoKhau(string maHoKhau)
        {
            if (string.IsNullOrEmpty(maHoKhau))
                throw new ArgumentException("Mã hộ khẩu không được để trống!");

            return _hoKhauDAL.ChiTietHoKhau(maHoKhau);
        }

        public bool ThemHoKhau(HoKhau hoKhau, string nguoiTao)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuHoKhau(hoKhau, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra mã hộ khẩu đã tồn tại chưa
            if (_hoKhauDAL.GetHoKhauByMa(hoKhau.MaHoKhau) != null)
            {
                throw new Exception($"Mã hộ khẩu {hoKhau.MaHoKhau} đã tồn tại!");
            }

            return _hoKhauDAL.ThemHoKhau(hoKhau, nguoiTao);
        }

        public bool CapNhatHoKhau(HoKhau hoKhau)
        {
            // Kiểm tra dữ liệu
            if (!KiemTraDuLieuHoKhau(hoKhau, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra hộ khẩu có tồn tại không
            if (_hoKhauDAL.GetHoKhauByMa(hoKhau.MaHoKhau) == null)
            {
                throw new Exception($"Không tìm thấy hộ khẩu có mã {hoKhau.MaHoKhau}!");
            }

            return _hoKhauDAL.CapNhatHoKhau(hoKhau);
        }

        public bool XoaHoKhau(string maHoKhau)
        {
            if (string.IsNullOrEmpty(maHoKhau))
                throw new ArgumentException("Mã hộ khẩu không được để trống!");

            // Kiểm tra hộ khẩu có tồn tại không
            if (_hoKhauDAL.GetHoKhauByMa(maHoKhau) == null)
            {
                throw new Exception($"Không tìm thấy hộ khẩu có mã {maHoKhau}!");
            }

            // Kiểm tra xem còn nhân khẩu trong hộ không
            DataTable dsNhanKhau = _nhanKhauDAL.GetNhanKhauByMaHoKhau(maHoKhau);
            if (dsNhanKhau != null && dsNhanKhau.Rows.Count > 0)
            {
                throw new Exception("Không thể xóa hộ khẩu vì còn nhân khẩu trong hộ!");
            }

            return _hoKhauDAL.XoaHoKhau(maHoKhau);
        }

        public DataTable TimKiemHoKhau(string soHoKhau = null, string diaChi = null, string maPhuong = null, string maToDanPho = null, int pageIndex = 1, int pageSize = 50)
        {
            return _hoKhauDAL.TimKiemHoKhau(soHoKhau, diaChi, maPhuong, maToDanPho, pageIndex, pageSize);
        }

        public bool CapNhatChuHo(string maHoKhau, string maChuHoMoi)
        {
            if (string.IsNullOrEmpty(maHoKhau) || string.IsNullOrEmpty(maChuHoMoi))
                throw new ArgumentException("Mã hộ khẩu và mã chủ hộ không được để trống!");

            // Kiểm tra hộ khẩu có tồn tại không
            var hoKhau = _hoKhauDAL.GetHoKhauByMa(maHoKhau);
            if (hoKhau == null)
            {
                throw new Exception($"Không tìm thấy hộ khẩu có mã {maHoKhau}!");
            }

            // Kiểm tra nhân khẩu có tồn tại không
            var chuHo = _nhanKhauDAL.GetNhanKhauByMa(maChuHoMoi);
            if (chuHo == null)
            {
                throw new Exception($"Không tìm thấy nhân khẩu có mã {maChuHoMoi}!");
            }

            // Kiểm tra nhân khẩu có thuộc hộ khẩu không
            if (!chuHo.MaHoKhau.Equals(maHoKhau))
            {
                throw new Exception("Nhân khẩu phải thuộc hộ khẩu này mới có thể đặt làm chủ hộ!");
            }

            // Cập nhật chủ hộ mới
            hoKhau.ChuHo = maChuHoMoi;
            return _hoKhauDAL.CapNhatHoKhau(hoKhau);
        }

        public bool TachHoKhau(HoKhau hoKhauMoi, List<string> dsMaNhanKhau, string nguoiTao)
        {
            if (hoKhauMoi == null || dsMaNhanKhau == null || dsMaNhanKhau.Count == 0)
                throw new ArgumentException("Dữ liệu tách hộ khẩu không hợp lệ!");

            // Kiểm tra dữ liệu hộ khẩu mới
            if (!KiemTraDuLieuHoKhau(hoKhauMoi, out string errorMessage))
            {
                throw new Exception(errorMessage);
            }

            // Kiểm tra mã hộ khẩu mới đã tồn tại chưa
            if (_hoKhauDAL.GetHoKhauByMa(hoKhauMoi.MaHoKhau) != null)
            {
                throw new Exception($"Mã hộ khẩu {hoKhauMoi.MaHoKhau} đã tồn tại!");
            }

            // Thêm hộ khẩu mới
            if (!_hoKhauDAL.ThemHoKhau(hoKhauMoi, nguoiTao))
            {
                throw new Exception("Không thể tạo hộ khẩu mới!");
            }

            // Chuyển các nhân khẩu sang hộ khẩu mới
            bool success = true;
            foreach (var maNhanKhau in dsMaNhanKhau)
            {
                NhanKhau nhanKhau = _nhanKhauDAL.GetNhanKhauByMa(maNhanKhau);
                if (nhanKhau != null)
                {
                    nhanKhau.MaHoKhau = hoKhauMoi.MaHoKhau;
                    // Nếu là chủ hộ mới, thay đổi quan hệ với chủ hộ
                    if (maNhanKhau == hoKhauMoi.ChuHo)
                    {
                        nhanKhau.QuanHeVoiChuHo = "Chủ hộ";
                    }
                    if (!_nhanKhauDAL.CapNhatNhanKhau(nhanKhau, nguoiTao))
                    {
                        success = false;
                        break;
                    }
                }
            }

            // Nếu chuyển nhân khẩu không thành công, rollback
            if (!success)
            {
                _hoKhauDAL.XoaHoKhau(hoKhauMoi.MaHoKhau);
                throw new Exception("Không thể chuyển nhân khẩu sang hộ khẩu mới!");
            }

            return true;
        }

        public bool ChuyenHoKhau(string maHoKhau, string maToDanPhoMoi, string diaChiMoi, string lyDoChuyenDi, DateTime ngayChuyenDi)
        {
            if (string.IsNullOrEmpty(maHoKhau) || string.IsNullOrEmpty(maToDanPhoMoi) || string.IsNullOrEmpty(diaChiMoi))
                throw new ArgumentException("Thông tin chuyển hộ khẩu không đầy đủ!");

            // Kiểm tra hộ khẩu có tồn tại không
            var hoKhau = _hoKhauDAL.GetHoKhauByMa(maHoKhau);
            if (hoKhau == null)
            {
                throw new Exception($"Không tìm thấy hộ khẩu có mã {maHoKhau}!");
            }

            // Cập nhật thông tin chuyển đi
            hoKhau.NgayChuyenDi = ngayChuyenDi;
            hoKhau.LyDoChuyenDi = lyDoChuyenDi;
            hoKhau.MaToDanPho = maToDanPhoMoi;
            hoKhau.DiaChiThuongTru = diaChiMoi;

            return _hoKhauDAL.CapNhatHoKhau(hoKhau);
        }

        public DataTable GetCustomReport(string query, string maPhuong, string maToDanPho)
        {
            return _hoKhauDAL.GetCustomReport(query, maPhuong, maToDanPho);
        }

        // Thêm phương thức báo cáo với khoảng thời gian
        public DataTable GetCustomReportWithDateRange(string query, string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            return _hoKhauDAL.GetCustomReportWithDateRange(query, maPhuong, maToDanPho, tuNgay, denNgay);
        }

        private bool KiemTraDuLieuHoKhau(HoKhau hoKhau, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrEmpty(hoKhau.MaHoKhau))
            {
                errorMessage = "Mã hộ khẩu không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(hoKhau.SoHoKhau))
            {
                errorMessage = "Số hộ khẩu không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(hoKhau.MaToDanPho))
            {
                errorMessage = "Mã tổ dân phố không được để trống!";
                return false;
            }

            if (string.IsNullOrEmpty(hoKhau.DiaChiThuongTru))
            {
                errorMessage = "Địa chỉ thường trú không được để trống!";
                return false;
            }

            if (hoKhau.NgayLapHoKhau == DateTime.MinValue)
            {
                errorMessage = "Ngày lập hộ khẩu không hợp lệ!";
                return false;
            }

            if (hoKhau.NgayLapHoKhau > DateTime.Now)
            {
                errorMessage = "Ngày lập hộ khẩu không được lớn hơn ngày hiện tại!";
                return false;
            }

            return true;
        }
    }
}

using BTL_QuanLyNhanKhau.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.Object
{
    public class NguoiDung
    {
        public string MaNguoiDung { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public string HoTen { get; set; }
        public string ChucVu { get; set; }
        public string MaPhuong { get; set; }
        public string MaToDanPho { get; set; }
        public string SoDienThoai { get; set; }
        public string MaNhomQuyen { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }

        // Navigation properties
        public NhomQuyen NhomQuyen { get; set; }
        public Phuong Phuong { get; set; }
        public ToDanPho ToDanPho { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.Object
{
    public class ToDanPho
    {
        public string MaToDanPho { get; set; }
        public string TenToDanPho { get; set; }
        public string MaPhuong { get; set; }
        public string ToTruong { get; set; }
        public string SoDienThoai { get; set; }
        public DateTime NgayTao { get; set; }
        public bool TrangThai { get; set; }

        // Navigation property
        public Phuong Phuong { get; set; }
    }
}

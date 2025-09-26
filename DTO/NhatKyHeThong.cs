using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DTO
{
    public class NhatKyHeThong
    {
        public int ID { get; set; }
        public string MaNguoiDung { get; set; }
        public string HanhDong { get; set; }
        public string ChucNang { get; set; }
        public string DoiTuong { get; set; }
        public string MaDoiTuong { get; set; }
        public DateTime ThoiGian { get; set; }

        // Navigation property
        public NguoiDung NguoiDung { get; set; }
    }
}

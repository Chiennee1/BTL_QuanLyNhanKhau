using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DTO
{
    public class NhomQuyen
    {
        public string MaNhomQuyen { get; set; }
        public string TenNhomQuyen { get; set; }
        public DateTime NgayTao { get; set; }
        public bool TrangThai { get; set; }

        // Navigation properties
        public List<PhanQuyen> DanhSachPhanQuyen { get; set; }
        public List<NguoiDung> DanhSachNguoiDung { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DTO
{
    public class ChucNang
    {
        public string MaChucNang { get; set; }
        public string TenChucNang { get; set; }
        public DateTime NgayTao { get; set; }
        public bool TrangThai { get; set; }

        // Navigation property
        public List<PhanQuyen> DanhSachPhanQuyen { get; set; }
    }
}

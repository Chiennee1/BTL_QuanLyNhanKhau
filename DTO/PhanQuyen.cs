using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DTO
{
    public class PhanQuyen
    {
        public string MaNhomQuyen { get; set; }
        public string MaChucNang { get; set; }
        public bool Xem { get; set; }
        public bool Them { get; set; }
        public bool Sua { get; set; }
        public bool Xoa { get; set; }
        public bool InBaoCao { get; set; }

        // Navigation properties
        public NhomQuyen NhomQuyen { get; set; }
        public ChucNang ChucNang { get; set; }
    }
}

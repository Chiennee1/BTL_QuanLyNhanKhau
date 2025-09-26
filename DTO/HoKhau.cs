using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.Object
{
    public class HoKhau
    {
        public string MaHoKhau { get; set; }
        public string SoHoKhau { get; set; }
        public string MaToDanPho { get; set; }
        public string DiaChiThuongTru { get; set; }
        public string ChuHo { get; set; }
        public DateTime NgayLapHoKhau { get; set; }
        public DateTime? NgayChuyenDen { get; set; }
        public DateTime? NgayChuyenDi { get; set; }
        public string LyDoChuyenDen { get; set; }
        public string LyDoChuyenDi { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }

        // Navigation properties
        public ToDanPho ToDanPho { get; set; }
        public NhanKhau ChuHoNavigation { get; set; }
        public List<NhanKhau> DanhSachNhanKhau { get; set; }
    }
}

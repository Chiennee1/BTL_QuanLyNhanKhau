using BTL_QuanLyNhanKhau.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.Object
{
    public class NhanKhau
    {
        public string MaNhanKhau { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string NoiSinh { get; set; }
        public string DanToc { get; set; }
        public string QuocTich { get; set; }
        public string CMND { get; set; }
        public DateTime? NgayCapCMND { get; set; }
        public string NgheNghiep { get; set; }
        public string MaHoKhau { get; set; }
        public string QuanHeVoiChuHo { get; set; }
        public string TinhTrangCuTru { get; set; }
        public string SoDienThoai { get; set; }
        public bool TrangThai { get; set; }
        public DateTime NgayTao { get; set; }
        public string NguoiTao { get; set; }

        // Navigation property
        public HoKhau HoKhau { get; set; }
        public List<LichSuThayDoi> LichSuThayDoi { get; set; }
    }
}

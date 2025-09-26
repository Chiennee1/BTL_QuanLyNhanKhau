using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DTO
{
    public class LichSuThayDoi
    {
        public int ID { get; set; }
        public string MaNhanKhau { get; set; }
        public string LoaiThayDoi { get; set; }
        public string NoiDungThayDoi { get; set; }
        public DateTime NgayThayDoi { get; set; }
        public string NguoiThayDoi { get; set; }

        // Navigation property
        public NhanKhau NhanKhau { get; set; }
    }
}

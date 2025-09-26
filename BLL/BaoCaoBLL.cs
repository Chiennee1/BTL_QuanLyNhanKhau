using BTL_QuanLyNhanKhau.DAL;
using System;
using System.Data;

namespace BTL_QuanLyNhanKhau.BLL
{
    public class BaoCaoBLL
    {
        private static BaoCaoBLL instance;
        private readonly BaoCaoDAL _baoCaoDAL;

        private BaoCaoBLL()
        {
            _baoCaoDAL = new BaoCaoDAL();
        }

        public static BaoCaoBLL Instance
        {
            get
            {
                if (instance == null)
                    instance = new BaoCaoBLL();
                return instance;
            }
        }

        public DataTable ThongKeNhanKhauTheoPhuong(string maPhuong = null, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            return _baoCaoDAL.ThongKeNhanKhauTheoPhuong(maPhuong, tuNgay, denNgay);
        }

        public DataTable ThongKeNhanKhauTheoDoTuoiGioiTinh(string maPhuong = null, string maToDanPho = null)
        {
            return _baoCaoDAL.ThongKeNhanKhauTheoDoTuoiGioiTinh(maPhuong, maToDanPho);
        }

        public DataTable ThongKeNhanKhauTheoTrangThai(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            return _baoCaoDAL.ThongKeNhanKhauTheoTrangThai(tuNgay, denNgay);
        }

        public DataTable ThongKeTangGiamDanSo(int nam)
        {
            if (nam <= 0 || nam > DateTime.Now.Year)
                throw new ArgumentException($"Năm không hợp lệ! Năm phải từ 1 đến {DateTime.Now.Year}");

            return _baoCaoDAL.ThongKeTangGiamDanSo(nam);
        }

        public DataTable TinhTyLeGioiTinh()
        {
            DataTable dtDoTuoiGioiTinh = _baoCaoDAL.ThongKeNhanKhauTheoDoTuoiGioiTinh();
            DataTable result = new DataTable();
            
            // Tạo cấu trúc bảng kết quả
            result.Columns.Add("NhomDoTuoi", typeof(string));
            result.Columns.Add("TyLeNam", typeof(double));
            result.Columns.Add("TyLeNu", typeof(double));
            result.Columns.Add("TongSo", typeof(int));

            // Tính tỷ lệ cho mỗi nhóm tuổi
            foreach (DataRow row in dtDoTuoiGioiTinh.Rows)
            {
                int nam = Convert.ToInt32(row["Nam"]);
                int nu = Convert.ToInt32(row["Nu"]);
                int tong = Convert.ToInt32(row["Tong"]);
                
                double tyLeNam = tong > 0 ? Math.Round((double)nam / tong * 100, 2) : 0;
                double tyLeNu = tong > 0 ? Math.Round((double)nu / tong * 100, 2) : 0;

                DataRow newRow = result.NewRow();
                newRow["NhomDoTuoi"] = row["NhomDoTuoi"].ToString();
                newRow["TyLeNam"] = tyLeNam;
                newRow["TyLeNu"] = tyLeNu;
                newRow["TongSo"] = tong;

                result.Rows.Add(newRow);
            }

            return result;
        }
    }
}

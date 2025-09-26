using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DAL
{
    public class BaoCaoDAL
    {
        private readonly DatabaseHelper _db;

        public BaoCaoDAL()
        {
            _db = new DatabaseHelper();
        }

        public DataTable ThongKeNhanKhauTheoPhuong(string maPhuong = null, DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaPhuong", string.IsNullOrEmpty(maPhuong) ? DBNull.Value : (object)maPhuong),
                    new SqlParameter("@TuNgay", tuNgay ?? (object)DBNull.Value),
                    new SqlParameter("@DenNgay", denNgay ?? (object)DBNull.Value)
                };

                return _db.ExecuteStoredProcedure("sp_BaoCaoThongKePhuong", parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public DataTable ThongKeNhanKhauTheoDoTuoiGioiTinh(string maPhuong = null, string maToDanPho = null)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaPhuong", string.IsNullOrEmpty(maPhuong) ? DBNull.Value : (object)maPhuong),
                    new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho)
                };

                return _db.ExecuteStoredProcedure("sp_ThongKeNhanKhauTheoDoTuoiGioiTinh", parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public DataTable ThongKeNhanKhauTheoTrangThai(DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            try
            {
                string query = @"
                    SELECT 
                        CASE 
                            WHEN nk.TinhTrangCuTru = N'Thường trú' THEN N'Thường trú'
                            WHEN nk.TinhTrangCuTru = N'Tạm trú' THEN N'Tạm trú'
                            WHEN nk.TinhTrangCuTru = N'Tạm vắng' THEN N'Tạm vắng'
                            ELSE N'Khác'
                        END AS TinhTrang,
                        COUNT(*) AS SoLuong
                    FROM tblNhanKhau nk
                    WHERE nk.TrangThai = 1
                        AND (@TuNgay IS NULL OR nk.NgayTao >= @TuNgay)
                        AND (@DenNgay IS NULL OR nk.NgayTao <= @DenNgay)
                    GROUP BY nk.TinhTrangCuTru
                    ORDER BY TinhTrang";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@TuNgay", tuNgay ?? (object)DBNull.Value),
                    new SqlParameter("@DenNgay", denNgay ?? (object)DBNull.Value)
                };

                return _db.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public DataTable ThongKeTangGiamDanSo(int nam)
        {
            try
            {
                string query = @"
                    SELECT 
                        MONTH(ls.NgayThayDoi) AS Thang,
                        SUM(CASE WHEN ls.LoaiThayDoi = N'Thêm mới' THEN 1 ELSE 0 END) AS TangDanSo,
                        SUM(CASE WHEN ls.LoaiThayDoi IN (N'Chuyển đi', N'Tử vong') THEN 1 ELSE 0 END) AS GiamDanSo
                    FROM tblLichSuThayDoi ls
                    WHERE YEAR(ls.NgayThayDoi) = @Nam
                    GROUP BY MONTH(ls.NgayThayDoi)
                    ORDER BY Thang";

                SqlParameter parameter = new SqlParameter("@Nam", nam);
                return _db.ExecuteQuery(query, parameter);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
    }
}

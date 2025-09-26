using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DAL
{
    public class NhanKhauDAL
    {
        private readonly DatabaseHelper _db;

        public NhanKhauDAL()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetAllNhanKhau()
        {
            return _db.ExecuteQuery("SELECT * FROM tblNhanKhau WHERE TrangThai = 1");
        }

        public DataTable GetNhanKhauByMaHoKhau(string maHoKhau)
        {
            string query = @"
                SELECT nk.*, 
                      CASE WHEN nk.MaNhanKhau = hk.ChuHo THEN 1 ELSE 0 END AS LaChuHo
                FROM tblNhanKhau nk
                INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                WHERE nk.MaHoKhau = @MaHoKhau AND nk.TrangThai = 1";
            
            SqlParameter parameter = new SqlParameter("@MaHoKhau", maHoKhau);
            return _db.ExecuteQuery(query, parameter);
        }

        public NhanKhau GetNhanKhauByMa(string maNhanKhau)
        {
            string query = "SELECT * FROM tblNhanKhau WHERE MaNhanKhau = @MaNhanKhau";
            SqlParameter parameter = new SqlParameter("@MaNhanKhau", maNhanKhau);

            DataTable dt = _db.ExecuteQuery(query, parameter);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new NhanKhau
                {
                    MaNhanKhau = row["MaNhanKhau"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    NgaySinh = Convert.ToDateTime(row["NgaySinh"]),
                    GioiTinh = row["GioiTinh"].ToString(),
                    NoiSinh = row["NoiSinh"] != DBNull.Value ? row["NoiSinh"].ToString() : null,
                    DanToc = row["DanToc"] != DBNull.Value ? row["DanToc"].ToString() : null,
                    QuocTich = row["QuocTich"] != DBNull.Value ? row["QuocTich"].ToString() : "Việt Nam",
                    CMND = row["CMND"] != DBNull.Value ? row["CMND"].ToString() : null,
                    NgayCapCMND = row["NgayCapCMND"] != DBNull.Value ? Convert.ToDateTime(row["NgayCapCMND"]) : (DateTime?)null,
                    NgheNghiep = row["NgheNghiep"] != DBNull.Value ? row["NgheNghiep"].ToString() : null,
                    MaHoKhau = row["MaHoKhau"].ToString(),
                    QuanHeVoiChuHo = row["QuanHeVoiChuHo"].ToString(),
                    TinhTrangCuTru = row["TinhTrangCuTru"] != DBNull.Value ? row["TinhTrangCuTru"].ToString() : "Thường trú",
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : null,
                    TrangThai = Convert.ToBoolean(row["TrangThai"]),
                    NgayTao = Convert.ToDateTime(row["NgayTao"]),
                    NguoiTao = row["NguoiTao"] != DBNull.Value ? row["NguoiTao"].ToString() : null
                };
            }

            return null;
        }

        public bool ThemNhanKhau(NhanKhau nhanKhau)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNhanKhau", nhanKhau.MaNhanKhau),
                    new SqlParameter("@HoTen", nhanKhau.HoTen),
                    new SqlParameter("@NgaySinh", nhanKhau.NgaySinh),
                    new SqlParameter("@GioiTinh", nhanKhau.GioiTinh),
                    new SqlParameter("@MaHoKhau", nhanKhau.MaHoKhau),
                    new SqlParameter("@QuanHeVoiChuHo", nhanKhau.QuanHeVoiChuHo),
                    new SqlParameter("@CMND", (object)nhanKhau.CMND ?? DBNull.Value),
                    new SqlParameter("@NgheNghiep", (object)nhanKhau.NgheNghiep ?? DBNull.Value),
                    new SqlParameter("@SoDienThoai", (object)nhanKhau.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@NguoiTao", nhanKhau.NguoiTao)
                };

                _db.ExecuteStoredProcedureNonQuery("sp_ThemNhanKhau", parameters);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public DataTable GetCustomReport(string query, string maPhuong, string maToDanPho)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@MaPhuong", maPhuong),
            new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho)
                };

                return _db.ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện báo cáo tùy chỉnh: " + ex.Message);
            }
        }

        public DataTable GetCustomReportWithDateRange(string query, string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
            new SqlParameter("@MaPhuong", maPhuong),
            new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho),
            new SqlParameter("@TuNgay", tuNgay),
            new SqlParameter("@DenNgay", denNgay)
                };

                return _db.ExecuteQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thực hiện báo cáo tùy chỉnh: " + ex.Message);
            }
        }

        public bool CapNhatNhanKhau(NhanKhau nhanKhau, string nguoiThayDoi)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNhanKhau", nhanKhau.MaNhanKhau),
                    new SqlParameter("@HoTen", nhanKhau.HoTen),
                    new SqlParameter("@NgaySinh", nhanKhau.NgaySinh),
                    new SqlParameter("@GioiTinh", nhanKhau.GioiTinh),
                    new SqlParameter("@NoiSinh", (object)nhanKhau.NoiSinh ?? DBNull.Value),
                    new SqlParameter("@DanToc", (object)nhanKhau.DanToc ?? DBNull.Value),
                    new SqlParameter("@QuocTich", (object)nhanKhau.QuocTich ?? DBNull.Value),
                    new SqlParameter("@CMND", (object)nhanKhau.CMND ?? DBNull.Value),
                    new SqlParameter("@NgayCapCMND", (object)nhanKhau.NgayCapCMND ?? DBNull.Value),
                    new SqlParameter("@NgheNghiep", (object)nhanKhau.NgheNghiep ?? DBNull.Value),
                    new SqlParameter("@MaHoKhau", nhanKhau.MaHoKhau),
                    new SqlParameter("@QuanHeVoiChuHo", nhanKhau.QuanHeVoiChuHo),
                    new SqlParameter("@TinhTrangCuTru", (object)nhanKhau.TinhTrangCuTru ?? "Thường trú"),
                    new SqlParameter("@SoDienThoai", (object)nhanKhau.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@NguoiThayDoi", nguoiThayDoi)
                };

                _db.ExecuteStoredProcedureNonQuery("sp_CapNhatNhanKhau", parameters);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool XoaNhanKhau(string maNhanKhau, string nguoiXoa)
        {
            try
            {
                // Sử dụng transaction để đảm bảo tính nhất quán của dữ liệu
                string query = @"
                    BEGIN TRANSACTION;
                    
                    UPDATE tblNhanKhau 
                    SET TrangThai = 0 
                    WHERE MaNhanKhau = @MaNhanKhau;
                    
                    INSERT INTO tblLichSuThayDoi (MaNhanKhau, LoaiThayDoi, NoiDungThayDoi, NguoiThayDoi)
                    VALUES (@MaNhanKhau, N'Xóa', N'Đánh dấu xóa nhân khẩu', @NguoiThayDoi);
                    
                    COMMIT;";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNhanKhau", maNhanKhau),
                    new SqlParameter("@NguoiThayDoi", nguoiXoa)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataTable TimKiemNhanKhau(string hoTen, string cmnd, string maPhuong, string maToDanPho, int pageIndex, int pageSize)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@HoTen", string.IsNullOrEmpty(hoTen) ? DBNull.Value : (object)hoTen),
                    new SqlParameter("@CMND", string.IsNullOrEmpty(cmnd) ? DBNull.Value : (object)cmnd),
                    new SqlParameter("@MaPhuong", string.IsNullOrEmpty(maPhuong) ? DBNull.Value : (object)maPhuong),
                    new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho),
                    new SqlParameter("@PageIndex", pageIndex),
                    new SqlParameter("@PageSize", pageSize)
                };

                return _db.ExecuteStoredProcedure("sp_TimKiemNhanKhau", parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public int GetTotalRecords(string hoTen, string cmnd, string maPhuong, string maToDanPho)
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) as TongSoBanGhi
                    FROM tblNhanKhau nk
                    INNER JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                    INNER JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                    INNER JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
                    WHERE nk.TrangThai = 1
                        AND (@HoTen IS NULL OR nk.HoTen LIKE N'%' + @HoTen + '%')
                        AND (@CMND IS NULL OR nk.CMND LIKE '%' + @CMND + '%')
                        AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
                        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@HoTen", string.IsNullOrEmpty(hoTen) ? DBNull.Value : (object)hoTen),
                    new SqlParameter("@CMND", string.IsNullOrEmpty(cmnd) ? DBNull.Value : (object)cmnd),
                    new SqlParameter("@MaPhuong", string.IsNullOrEmpty(maPhuong) ? DBNull.Value : (object)maPhuong),
                    new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho)
                };

                object result = _db.ExecuteScalar(query, parameters);
                return Convert.ToInt32(result);
            }
            catch (Exception)
            {
                return 0;
            }
        }

        public DataTable GetLichSuThayDoi(string maNhanKhau)
        {
            try
            {
                string query = @"
                    SELECT ID, MaNhanKhau, LoaiThayDoi, NoiDungThayDoi, NgayThayDoi, NguoiThayDoi
                    FROM tblLichSuThayDoi
                    WHERE MaNhanKhau = @MaNhanKhau
                    ORDER BY NgayThayDoi DESC";

                SqlParameter parameter = new SqlParameter("@MaNhanKhau", maNhanKhau);
                return _db.ExecuteQuery(query, parameter);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
    }
}

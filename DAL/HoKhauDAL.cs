using BTL_QuanLyNhanKhau.DTO;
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
    public class HoKhauDAL
    {
        private readonly DatabaseHelper _db;
        private readonly ToDanPhoDAL _toDanPhoDAL;
        private readonly NhanKhauDAL _nhanKhauDAL;

        public HoKhauDAL()
        {
            _db = new DatabaseHelper();
            _toDanPhoDAL = new ToDanPhoDAL();
            _nhanKhauDAL = new NhanKhauDAL();
        }

        public DataTable GetAllHoKhau()
        {
            return _db.ExecuteQuery(@"
                SELECT hk.*, tdp.TenToDanPho, p.TenPhuong, nk.HoTen as TenChuHo
                FROM tblHoKhau hk
                JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
                LEFT JOIN tblNhanKhau nk ON hk.ChuHo = nk.MaNhanKhau
                WHERE hk.TrangThai = 1");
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
        public HoKhau GetHoKhauByMa(string maHoKhau, bool includeNhanKhau = false)
        {
            try
            {
                string query = "SELECT * FROM tblHoKhau WHERE MaHoKhau = @MaHoKhau";
                SqlParameter parameter = new SqlParameter("@MaHoKhau", maHoKhau);

                DataTable dt = _db.ExecuteQuery(query, parameter);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    HoKhau hoKhau = new HoKhau
                    {
                        MaHoKhau = row["MaHoKhau"].ToString(),
                        SoHoKhau = row["SoHoKhau"].ToString(),
                        MaToDanPho = row["MaToDanPho"].ToString(),
                        DiaChiThuongTru = row["DiaChiThuongTru"].ToString(),
                        ChuHo = row["ChuHo"] != DBNull.Value ? row["ChuHo"].ToString() : null,
                        NgayLapHoKhau = Convert.ToDateTime(row["NgayLapHoKhau"]),
                        NgayChuyenDen = row["NgayChuyenDen"] != DBNull.Value ? Convert.ToDateTime(row["NgayChuyenDen"]) : (DateTime?)null,
                        NgayChuyenDi = row["NgayChuyenDi"] != DBNull.Value ? Convert.ToDateTime(row["NgayChuyenDi"]) : (DateTime?)null,
                        LyDoChuyenDen = row["LyDoChuyenDen"] != DBNull.Value ? row["LyDoChuyenDen"].ToString() : null,
                        LyDoChuyenDi = row["LyDoChuyenDi"] != DBNull.Value ? row["LyDoChuyenDi"].ToString() : null,
                        TrangThai = Convert.ToBoolean(row["TrangThai"]),
                        NgayTao = Convert.ToDateTime(row["NgayTao"])
                    };

                    // Load related entities if needed
                    hoKhau.ToDanPho = _toDanPhoDAL.GetToDanPhoByMa(hoKhau.MaToDanPho);
                    
                    if (!string.IsNullOrEmpty(hoKhau.ChuHo))
                    {
                        hoKhau.ChuHoNavigation = _nhanKhauDAL.GetNhanKhauByMa(hoKhau.ChuHo);
                    }

                    if (includeNhanKhau)
                    {
                        // Load all members of the household
                        hoKhau.DanhSachNhanKhau = GetNhanKhauInHoKhau(hoKhau.MaHoKhau);
                    }

                    return hoKhau;
                }
            }
            catch (Exception)
            {
                // Handle exception
            }

            return null;
        }

        public List<NhanKhau> GetNhanKhauInHoKhau(string maHoKhau)
        {
            List<NhanKhau> result = new List<NhanKhau>();
            
            try
            {
                string query = "SELECT * FROM tblNhanKhau WHERE MaHoKhau = @MaHoKhau AND TrangThai = 1";
                SqlParameter parameter = new SqlParameter("@MaHoKhau", maHoKhau);
                
                DataTable dt = _db.ExecuteQuery(query, parameter);
                
                foreach (DataRow row in dt.Rows)
                {
                    NhanKhau nhanKhau = new NhanKhau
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
                    
                    result.Add(nhanKhau);
                }
            }
            catch (Exception)
            {
                // Handle exception
            }
            
            return result;
        }

        public bool ThemHoKhau(HoKhau hoKhau, string nguoiTao)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaHoKhau", hoKhau.MaHoKhau),
                    new SqlParameter("@SoHoKhau", hoKhau.SoHoKhau),
                    new SqlParameter("@MaToDanPho", hoKhau.MaToDanPho),
                    new SqlParameter("@DiaChiThuongTru", hoKhau.DiaChiThuongTru),
                    new SqlParameter("@NgayLapHoKhau", hoKhau.NgayLapHoKhau),
                    new SqlParameter("@NgayChuyenDen", (object)hoKhau.NgayChuyenDen ?? DBNull.Value),
                    new SqlParameter("@LyDoChuyenDen", (object)hoKhau.LyDoChuyenDen ?? DBNull.Value),
                    new SqlParameter("@NguoiTao", nguoiTao)
                };

                _db.ExecuteStoredProcedureNonQuery("sp_ThemHoKhau", parameters);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CapNhatHoKhau(HoKhau hoKhau)
        {
            try
            {
                string query = @"
                    UPDATE tblHoKhau
                    SET SoHoKhau = @SoHoKhau,
                        MaToDanPho = @MaToDanPho,
                        DiaChiThuongTru = @DiaChiThuongTru,
                        ChuHo = @ChuHo,
                        NgayLapHoKhau = @NgayLapHoKhau,
                        NgayChuyenDen = @NgayChuyenDen,
                        NgayChuyenDi = @NgayChuyenDi,
                        LyDoChuyenDen = @LyDoChuyenDen,
                        LyDoChuyenDi = @LyDoChuyenDi
                    WHERE MaHoKhau = @MaHoKhau";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaHoKhau", hoKhau.MaHoKhau),
                    new SqlParameter("@SoHoKhau", hoKhau.SoHoKhau),
                    new SqlParameter("@MaToDanPho", hoKhau.MaToDanPho),
                    new SqlParameter("@DiaChiThuongTru", hoKhau.DiaChiThuongTru),
                    new SqlParameter("@ChuHo", (object)hoKhau.ChuHo ?? DBNull.Value),
                    new SqlParameter("@NgayLapHoKhau", hoKhau.NgayLapHoKhau),
                    new SqlParameter("@NgayChuyenDen", (object)hoKhau.NgayChuyenDen ?? DBNull.Value),
                    new SqlParameter("@NgayChuyenDi", (object)hoKhau.NgayChuyenDi ?? DBNull.Value),
                    new SqlParameter("@LyDoChuyenDen", (object)hoKhau.LyDoChuyenDen ?? DBNull.Value),
                    new SqlParameter("@LyDoChuyenDi", (object)hoKhau.LyDoChuyenDi ?? DBNull.Value)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool XoaHoKhau(string maHoKhau)
        {
            try
            {
                string query = "UPDATE tblHoKhau SET TrangThai = 0 WHERE MaHoKhau = @MaHoKhau";
                SqlParameter parameter = new SqlParameter("@MaHoKhau", maHoKhau);

                int result = _db.ExecuteNonQuery(query, parameter);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataTable TimKiemHoKhau(string soHoKhau, string diaChi, string maPhuong, string maToDanPho, int pageIndex, int pageSize)
        {
            try
            {
                string query = @"
                    SELECT hk.*, tdp.TenToDanPho, p.TenPhuong, nk.HoTen as TenChuHo
                    FROM tblHoKhau hk
                    JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                    JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
                    LEFT JOIN tblNhanKhau nk ON hk.ChuHo = nk.MaNhanKhau
                    WHERE hk.TrangThai = 1
                      AND (@SoHoKhau IS NULL OR hk.SoHoKhau LIKE '%' + @SoHoKhau + '%')
                      AND (@DiaChi IS NULL OR hk.DiaChiThuongTru LIKE '%' + @DiaChi + '%')
                      AND (@MaPhuong IS NULL OR p.MaPhuong = @MaPhuong)
                      AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                    ORDER BY hk.SoHoKhau
                    OFFSET @Offset ROWS
                    FETCH NEXT @PageSize ROWS ONLY";

                int offset = (pageIndex - 1) * pageSize;
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@SoHoKhau", string.IsNullOrEmpty(soHoKhau) ? DBNull.Value : (object)soHoKhau),
                    new SqlParameter("@DiaChi", string.IsNullOrEmpty(diaChi) ? DBNull.Value : (object)diaChi),
                    new SqlParameter("@MaPhuong", string.IsNullOrEmpty(maPhuong) ? DBNull.Value : (object)maPhuong),
                    new SqlParameter("@MaToDanPho", string.IsNullOrEmpty(maToDanPho) ? DBNull.Value : (object)maToDanPho),
                    new SqlParameter("@Offset", offset),
                    new SqlParameter("@PageSize", pageSize)
                };

                return _db.ExecuteQuery(query, parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }

        public DataTable ChiTietHoKhau(string maHoKhau)
        {
            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaHoKhau", maHoKhau)
                };

                return _db.ExecuteStoredProcedure("sp_ChiTietHoKhau", parameters);
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
    }
}

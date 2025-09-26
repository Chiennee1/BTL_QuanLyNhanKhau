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
    public class NguoiDungDAL
    {
        private readonly DatabaseHelper _db;

        public NguoiDungDAL()
        {
            _db = new DatabaseHelper();
        }

        public NguoiDung DangNhap(string tenDangNhap, string matKhau)
        {
            try
            {
                // Sử dụng truy vấn SQL trực tiếp thay vì stored procedure để dễ debug
                string query = @"
                    SELECT nd.*, nq.TenNhomQuyen
                    FROM tblNguoiDung nd
                    JOIN tblNhomQuyen nq ON nd.MaNhomQuyen = nq.MaNhomQuyen
                    WHERE nd.TenDangNhap = @TenDangNhap 
                    AND nd.MatKhau = @MatKhau";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@TenDangNhap", tenDangNhap),
                    new SqlParameter("@MatKhau", matKhau)
                };

                DataTable dt = _db.ExecuteQuery(query, parameters);

                // Log để debug
                Console.WriteLine($"Login query executed. Rows returned: {dt.Rows.Count}");

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Log thông tin row để debug
                    Console.WriteLine($"User found: {row["HoTen"]}");

                    return new NguoiDung
                    {
                        MaNguoiDung = row["MaNguoiDung"].ToString(),
                        TenDangNhap = tenDangNhap,
                        MatKhau = matKhau,     
                        HoTen = row["HoTen"].ToString(),
                        ChucVu = row["ChucVu"] != DBNull.Value ? row["ChucVu"].ToString() : null,
                        MaPhuong = row["MaPhuong"] != DBNull.Value ? row["MaPhuong"].ToString() : null,
                        MaToDanPho = row["MaToDanPho"] != DBNull.Value ? row["MaToDanPho"].ToString() : null,
                        SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : null,
                        MaNhomQuyen = row["MaNhomQuyen"].ToString(),
                        TrangThai = row["TrangThai"] != DBNull.Value ? Convert.ToBoolean(row["TrangThai"]) : true,
                        NgayTao = row["NgayTao"] != DBNull.Value ? Convert.ToDateTime(row["NgayTao"]) : DateTime.Now,
                        NhomQuyen = new NhomQuyen
                        {
                            MaNhomQuyen = row["MaNhomQuyen"].ToString(),
                            TenNhomQuyen = row["TenNhomQuyen"].ToString()
                        }
                    };
                }
                else
                {
                    Console.WriteLine("No matching user found with provided credentials");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during login: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            return null;
        }

        public List<PhanQuyen> GetQuyenNguoiDung(string maNhomQuyen)
        {
            List<PhanQuyen> danhSachQuyen = new List<PhanQuyen>();

            try
            {
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNhomQuyen", maNhomQuyen)
                };

                DataTable dt = _db.ExecuteStoredProcedure("sp_LayQuyenNguoiDung", parameters);

                foreach (DataRow row in dt.Rows)
                {
                    PhanQuyen quyen = new PhanQuyen
                    {
                        MaNhomQuyen = maNhomQuyen,
                        MaChucNang = row["MaChucNang"].ToString(),
                        Xem = Convert.ToBoolean(row["Xem"]),
                        Them = Convert.ToBoolean(row["Them"]),
                        Sua = Convert.ToBoolean(row["Sua"]),
                        Xoa = Convert.ToBoolean(row["Xoa"]),
                        InBaoCao = Convert.ToBoolean(row["InBaoCao"]),
                        ChucNang = new ChucNang
                        {
                            MaChucNang = row["MaChucNang"].ToString(),
                            TenChucNang = row["TenChucNang"].ToString()
                        }
                    };

                    danhSachQuyen.Add(quyen);
                }
            }
            catch (Exception)
            {
                // Handle exception
            }

            return danhSachQuyen;
        }

        public DataTable GetAllNguoiDung()
        {
            return _db.ExecuteQuery(@"
                SELECT nd.*, nq.TenNhomQuyen, p.TenPhuong, tdp.TenToDanPho
                FROM tblNguoiDung nd
                JOIN tblNhomQuyen nq ON nd.MaNhomQuyen = nq.MaNhomQuyen
                LEFT JOIN tblPhuong p ON nd.MaPhuong = p.MaPhuong
                LEFT JOIN tblToDanPho tdp ON nd.MaToDanPho = tdp.MaToDanPho
                WHERE nd.TrangThai = 1");
        }

        public NguoiDung GetNguoiDungByMa(string maNguoiDung)
        {
            string query = "SELECT * FROM tblNguoiDung WHERE MaNguoiDung = @MaNguoiDung";
            SqlParameter parameter = new SqlParameter("@MaNguoiDung", maNguoiDung);

            DataTable dt = _db.ExecuteQuery(query, parameter);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new NguoiDung
                {
                    MaNguoiDung = row["MaNguoiDung"].ToString(),
                    TenDangNhap = row["TenDangNhap"].ToString(),
                    MatKhau = row["MatKhau"].ToString(),
                    HoTen = row["HoTen"].ToString(),
                    ChucVu = row["ChucVu"] != DBNull.Value ? row["ChucVu"].ToString() : null,
                    MaPhuong = row["MaPhuong"] != DBNull.Value ? row["MaPhuong"].ToString() : null,
                    MaToDanPho = row["MaToDanPho"] != DBNull.Value ? row["MaToDanPho"].ToString() : null,
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : null,
                    MaNhomQuyen = row["MaNhomQuyen"].ToString(),
                    TrangThai = Convert.ToBoolean(row["TrangThai"]),
                    NgayTao = Convert.ToDateTime(row["NgayTao"])
                };
            }

            return null;
        }

        public bool ThemNguoiDung(NguoiDung nguoiDung)
        {
            try
            {
                string query = @"
                    INSERT INTO tblNguoiDung (MaNguoiDung, TenDangNhap, MatKhau, HoTen, ChucVu, 
                                              MaPhuong, MaToDanPho, SoDienThoai, MaNhomQuyen)
                    VALUES (@MaNguoiDung, @TenDangNhap, @MatKhau, @HoTen, @ChucVu, 
                            @MaPhuong, @MaToDanPho, @SoDienThoai, @MaNhomQuyen)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNguoiDung", nguoiDung.MaNguoiDung),
                    new SqlParameter("@TenDangNhap", nguoiDung.TenDangNhap),
                    new SqlParameter("@MatKhau", nguoiDung.MatKhau),
                    new SqlParameter("@HoTen", nguoiDung.HoTen),
                    new SqlParameter("@ChucVu", (object)nguoiDung.ChucVu ?? DBNull.Value),
                    new SqlParameter("@MaPhuong", (object)nguoiDung.MaPhuong ?? DBNull.Value),
                    new SqlParameter("@MaToDanPho", (object)nguoiDung.MaToDanPho ?? DBNull.Value),
                    new SqlParameter("@SoDienThoai", (object)nguoiDung.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@MaNhomQuyen", nguoiDung.MaNhomQuyen)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CapNhatNguoiDung(NguoiDung nguoiDung)
        {
            try
            {
                string query = @"
                    UPDATE tblNguoiDung 
                    SET HoTen = @HoTen,
                        ChucVu = @ChucVu,
                        MaPhuong = @MaPhuong,
                        MaToDanPho = @MaToDanPho,
                        SoDienThoai = @SoDienThoai,
                        MaNhomQuyen = @MaNhomQuyen
                    WHERE MaNguoiDung = @MaNguoiDung";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNguoiDung", nguoiDung.MaNguoiDung),
                    new SqlParameter("@HoTen", nguoiDung.HoTen),
                    new SqlParameter("@ChucVu", (object)nguoiDung.ChucVu ?? DBNull.Value),
                    new SqlParameter("@MaPhuong", (object)nguoiDung.MaPhuong ?? DBNull.Value),
                    new SqlParameter("@MaToDanPho", (object)nguoiDung.MaToDanPho ?? DBNull.Value),
                    new SqlParameter("@SoDienThoai", (object)nguoiDung.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@MaNhomQuyen", nguoiDung.MaNhomQuyen)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool DoiMatKhau(string maNguoiDung, string matKhauMoi)
        {
            try
            {
                string query = "UPDATE tblNguoiDung SET MatKhau = @MatKhau WHERE MaNguoiDung = @MaNguoiDung";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNguoiDung", maNguoiDung),
                    new SqlParameter("@MatKhau", matKhauMoi)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool XoaNguoiDung(string maNguoiDung)
        {
            try
            {
                string query = "UPDATE tblNguoiDung SET TrangThai = 0 WHERE MaNguoiDung = @MaNguoiDung";
                SqlParameter parameter = new SqlParameter("@MaNguoiDung", maNguoiDung);

                int result = _db.ExecuteNonQuery(query, parameter);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool GhiNhatKy(NhatKyHeThong nhatKy)
        {
            try
            {
                string query = @"
                    INSERT INTO tblNhatKyHeThong (MaNguoiDung, HanhDong, ChucNang, DoiTuong, MaDoiTuong)
                    VALUES (@MaNguoiDung, @HanhDong, @ChucNang, @DoiTuong, @MaDoiTuong)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaNguoiDung", nhatKy.MaNguoiDung),
                    new SqlParameter("@HanhDong", nhatKy.HanhDong),
                    new SqlParameter("@ChucNang", nhatKy.ChucNang),
                    new SqlParameter("@DoiTuong", (object)nhatKy.DoiTuong ?? DBNull.Value),
                    new SqlParameter("@MaDoiTuong", (object)nhatKy.MaDoiTuong ?? DBNull.Value)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public DataTable GetAllNhomQuyen()
        {
            string query = "SELECT MaNhomQuyen, TenNhomQuyen FROM tblNhomQuyen WHERE TrangThai = 1";
            return _db.ExecuteQuery(query);
        }

        public bool KiemTraTenDangNhap(string tenDangNhap)
        {
            string query = "SELECT COUNT(*) FROM tblNguoiDung WHERE TenDangNhap = @TenDangNhap";
            var param = new SqlParameter("@TenDangNhap", tenDangNhap);
            int count = Convert.ToInt32(_db.ExecuteScalar(query, param));
            return count > 0;
        }

        public bool KiemTraTaiKhoanTonTai(string tenDangNhap)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM tblNguoiDung WHERE TenDangNhap = @TenDangNhap";
                SqlParameter parameter = new SqlParameter("@TenDangNhap", tenDangNhap);

                int count = Convert.ToInt32(_db.ExecuteScalar(query, parameter));
                return count > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi kiểm tra tài khoản: {ex.Message}");
                return false;
            }
        }
    }
}

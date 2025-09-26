using BTL_QuanLyNhanKhau.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BTL_QuanLyNhanKhau.Object;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTL_QuanLyNhanKhau.DAL
{
    public class ToDanPhoDAL
    {
        private readonly DatabaseHelper _db;
        private readonly PhuongDAL _phuongDAL;

        public ToDanPhoDAL()
        {
            _db = new DatabaseHelper();
            _phuongDAL = new PhuongDAL();
        }

        public DataTable GetAllToDanPho()
        {
            return _db.ExecuteQuery(@"
                SELECT tdp.*, p.TenPhuong
                FROM tblToDanPho tdp
                JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
                WHERE tdp.TrangThai = 1");
        }

        public DataTable GetToDanPhoByMaPhuong(string maPhuong)
        {
            string query = @"
                SELECT tdp.*, p.TenPhuong
                FROM tblToDanPho tdp
                JOIN tblPhuong p ON tdp.MaPhuong = p.MaPhuong
                WHERE tdp.MaPhuong = @MaPhuong AND tdp.TrangThai = 1";
            
            SqlParameter parameter = new SqlParameter("@MaPhuong", maPhuong);
            return _db.ExecuteQuery(query, parameter);
        }

        public ToDanPho GetToDanPhoByMa(string maToDanPho)
        {
            string query = @"
                SELECT tdp.* 
                FROM tblToDanPho tdp
                WHERE tdp.MaToDanPho = @MaToDanPho";
            
            SqlParameter parameter = new SqlParameter("@MaToDanPho", maToDanPho);
            DataTable dt = _db.ExecuteQuery(query, parameter);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                ToDanPho toDanPho = new ToDanPho
                {
                    MaToDanPho = row["MaToDanPho"].ToString(),
                    TenToDanPho = row["TenToDanPho"].ToString(),
                    MaPhuong = row["MaPhuong"].ToString(),
                    ToTruong = row["ToTruong"] != DBNull.Value ? row["ToTruong"].ToString() : null,
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : null,
                    NgayTao = Convert.ToDateTime(row["NgayTao"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                };

                // Load Phuong if needed
                toDanPho.Phuong = _phuongDAL.GetPhuongByMa(toDanPho.MaPhuong);
                
                return toDanPho;
            }

            return null;
        }

        public bool ThemToDanPho(ToDanPho toDanPho)
        {
            try
            {
                string query = @"
                    INSERT INTO tblToDanPho (MaToDanPho, TenToDanPho, MaPhuong, ToTruong, SoDienThoai, NgayTao, TrangThai)
                    VALUES (@MaToDanPho, @TenToDanPho, @MaPhuong, @ToTruong, @SoDienThoai, @NgayTao, @TrangThai)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaToDanPho", toDanPho.MaToDanPho),
                    new SqlParameter("@TenToDanPho", toDanPho.TenToDanPho),
                    new SqlParameter("@MaPhuong", toDanPho.MaPhuong),
                    new SqlParameter("@ToTruong", (object)toDanPho.ToTruong ?? DBNull.Value),
                    new SqlParameter("@SoDienThoai", (object)toDanPho.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@NgayTao", DateTime.Now),
                    new SqlParameter("@TrangThai", toDanPho.TrangThai)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CapNhatToDanPho(ToDanPho toDanPho)
        {
            try
            {
                string query = @"
                    UPDATE tblToDanPho 
                    SET TenToDanPho = @TenToDanPho,
                        MaPhuong = @MaPhuong,
                        ToTruong = @ToTruong,
                        SoDienThoai = @SoDienThoai,
                        TrangThai = @TrangThai
                    WHERE MaToDanPho = @MaToDanPho";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaToDanPho", toDanPho.MaToDanPho),
                    new SqlParameter("@TenToDanPho", toDanPho.TenToDanPho),
                    new SqlParameter("@MaPhuong", toDanPho.MaPhuong),
                    new SqlParameter("@ToTruong", (object)toDanPho.ToTruong ?? DBNull.Value),
                    new SqlParameter("@SoDienThoai", (object)toDanPho.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@TrangThai", toDanPho.TrangThai)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool XoaToDanPho(string maToDanPho)
        {
            try
            {
                string query = "UPDATE tblToDanPho SET TrangThai = 0 WHERE MaToDanPho = @MaToDanPho";
                SqlParameter parameter = new SqlParameter("@MaToDanPho", maToDanPho);

                int result = _db.ExecuteNonQuery(query, parameter);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}

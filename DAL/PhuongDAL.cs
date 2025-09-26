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
    public class PhuongDAL
    {
        private  DatabaseHelper _db;

        public PhuongDAL()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetAllPhuong()
        {
            return _db.ExecuteQuery("SELECT * FROM tblPhuong WHERE TrangThai = 1");
        }

        public Phuong GetPhuongByMa(string maPhuong)
        {
            string query = "SELECT * FROM tblPhuong WHERE MaPhuong = @MaPhuong";
            SqlParameter parameter = new SqlParameter("@MaPhuong", maPhuong);

            DataTable dt = _db.ExecuteQuery(query, parameter);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Phuong
                {
                    MaPhuong = row["MaPhuong"].ToString(),
                    TenPhuong = row["TenPhuong"].ToString(),
                    NgayTao = Convert.ToDateTime(row["NgayTao"]),
                    TrangThai = Convert.ToBoolean(row["TrangThai"])
                };
            }

            return null;
        }

        public bool ThemPhuong(Phuong phuong)
        {
            try
            {
                string query = @"
                    INSERT INTO tblPhuong (MaPhuong, TenPhuong, NgayTao, TrangThai)
                    VALUES (@MaPhuong, @TenPhuong, @NgayTao, @TrangThai)";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaPhuong", phuong.MaPhuong),
                    new SqlParameter("@TenPhuong", phuong.TenPhuong),
                    new SqlParameter("@NgayTao", phuong.NgayTao),
                    new SqlParameter("@TrangThai", phuong.TrangThai)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool CapNhatPhuong(Phuong phuong)
        {
            try
            {
                string query = @"
                    UPDATE tblPhuong 
                    SET TenPhuong = @TenPhuong, 
                        TrangThai = @TrangThai
                    WHERE MaPhuong = @MaPhuong";

                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@MaPhuong", phuong.MaPhuong),
                    new SqlParameter("@TenPhuong", phuong.TenPhuong),
                    new SqlParameter("@TrangThai", phuong.TrangThai)
                };

                int result = _db.ExecuteNonQuery(query, parameters);
                return result > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public bool XoaPhuong(string maPhuong)
        {
            try
            {
                string query = "UPDATE tblPhuong SET TrangThai = 0 WHERE MaPhuong = @MaPhuong";
                SqlParameter parameter = new SqlParameter("@MaPhuong", maPhuong);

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
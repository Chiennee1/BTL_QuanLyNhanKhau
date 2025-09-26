using BTL_QuanLyNhanKhau.BLL;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_QuanLyNhanKhau.GUI
{
    public partial class BaoCaoGUI : Form
    {
        private readonly PhuongBLL _phuongBLL;
        private readonly ToDanPhoBLL _toDanPhoBLL;
        private readonly NhanKhauBLL _nhanKhauBLL;
        private readonly HoKhauBLL _hoKhauBLL;

        private string _loaiBaoCao = "Báo cáo tổng hợp theo phường";

        public BaoCaoGUI()
        {
            InitializeComponent();
            _phuongBLL = PhuongBLL.Instance;
            _toDanPhoBLL = ToDanPhoBLL.Instance;
            _nhanKhauBLL = NhanKhauBLL.Instance;
            _hoKhauBLL = HoKhauBLL.Instance;

            // Ẩn tab biểu đồ vì không cần
            tabControlBaoCao.TabPages.Remove(tabBieuDo);
        }

        public void SetLoaiBaoCao(string loaiBaoCao)
        {
            _loaiBaoCao = loaiBaoCao;
            cbLoaiBaoCao.SelectedItem = loaiBaoCao;
        }

        private void BaoCaoGUI_Load(object sender, EventArgs e)
        {
            try
            {
                // Thiết lập ngày mặc định
                dtpTuNgay.Value = new DateTime(DateTime.Now.Year, 1, 1);
                dtpDenNgay.Value = DateTime.Now;

                // Thiết lập loại báo cáo mặc định
                if (cbLoaiBaoCao.Items.Count > 0 && !string.IsNullOrEmpty(_loaiBaoCao))
                {
                    for (int i = 0; i < cbLoaiBaoCao.Items.Count; i++)
                    {
                        if (cbLoaiBaoCao.Items[i].ToString() == _loaiBaoCao)
                        {
                            cbLoaiBaoCao.SelectedIndex = i;
                            break;
                        }
                    }
                }
                else
                {
                    cbLoaiBaoCao.SelectedIndex = 0;
                }

                // Load danh sách phường
                LoadPhuong();

                // Thiết lập tiêu đề form theo loại báo cáo
                UpdateFormTitle();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPhuong()
        {
            try
            {
                DataTable dt = _phuongBLL.GetAllPhuong();
                cbPhuong.DataSource = dt;
                cbPhuong.DisplayMember = "TenPhuong";
                cbPhuong.ValueMember = "MaPhuong";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phường: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbPhuong_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbPhuong.SelectedValue != null)
                {
                    string maPhuong = cbPhuong.SelectedValue.ToString();
                    LoadToDanPho(maPhuong);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn phường: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadToDanPho(string maPhuong)
        {
            try
            {
                DataTable dt = _toDanPhoBLL.GetToDanPhoByMaPhuong(maPhuong);
                cbToDanPho.DataSource = dt;
                cbToDanPho.DisplayMember = "TenToDanPho";
                cbToDanPho.ValueMember = "MaToDanPho";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách tổ dân phố: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateFormTitle()
        {
            if (cbLoaiBaoCao.SelectedItem != null)
            {
                _loaiBaoCao = cbLoaiBaoCao.SelectedItem.ToString();
                lblTitle.Text = _loaiBaoCao.ToUpper();
            }
        }

        private void cbLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFormTitle();
        }

        private void btnTaoBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                // Kiểm tra điều kiện lọc
                if (cbPhuong.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn phường!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cursor = Cursors.Default;
                    return;
                }

                // Lấy các giá trị lọc
                string loaiBaoCao = cbLoaiBaoCao.SelectedItem.ToString();
                string maPhuong = cbPhuong.SelectedValue.ToString();
                string maToDanPho = cbToDanPho.SelectedValue?.ToString();
                DateTime tuNgay = dtpTuNgay.Value;
                DateTime denNgay = dtpDenNgay.Value;

                // Gọi các phương thức tương ứng với loại báo cáo để lấy dữ liệu từ database
                DataTable dtResult = null;

                switch (loaiBaoCao)
                {
                    case "Báo cáo tổng hợp theo phường":
                        dtResult = LayDuLieuBaoCaoTongHop(maPhuong, maToDanPho, tuNgay, denNgay);
                        break;
                    case "Báo cáo phân tích độ tuổi, giới tính":
                        dtResult = LayDuLieuBaoCaoDoTuoiGioiTinh(maPhuong, maToDanPho, tuNgay, denNgay);
                        break;
                    case "Báo cáo nhân khẩu tạm trú/vắng":
                        dtResult = LayDuLieuBaoCaoTamTruVang(maPhuong, maToDanPho, tuNgay, denNgay);
                        break;
                    case "Báo cáo thống kê theo nghề nghiệp":
                        dtResult = LayDuLieuBaoCaoNgheNghiep(maPhuong, maToDanPho, tuNgay, denNgay);
                        break;
                    case "Báo cáo xuất nhập khẩu":
                        dtResult = LayDuLieuBaoCaoXuatNhapKhau(maPhuong, maToDanPho, tuNgay, denNgay);
                        break;
                }

                if (dtResult != null && dtResult.Rows.Count > 0)
                {
                    dgvBaoCao.DataSource = dtResult;
                    FormatDataGridView(loaiBaoCao);
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu báo cáo!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tạo báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView(string loaiBaoCao)
        {
            dgvBaoCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBaoCao.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;

            // Định dạng các cột dựa trên loại báo cáo
            switch (loaiBaoCao)
            {
                case "Báo cáo tổng hợp theo phường":
                    if (dgvBaoCao.Columns.Contains("TongSoNhanKhau"))
                        dgvBaoCao.Columns["TongSoNhanKhau"].DefaultCellStyle.Format = "N0";
                    if (dgvBaoCao.Columns.Contains("TongSoHoKhau"))
                        dgvBaoCao.Columns["TongSoHoKhau"].DefaultCellStyle.Format = "N0";
                    break;
                case "Báo cáo phân tích độ tuổi, giới tính":
                    if (dgvBaoCao.Columns.Contains("TyLePhanTram"))
                        dgvBaoCao.Columns["TyLePhanTram"].DefaultCellStyle.Format = "N1";
                    break;
                case "Báo cáo nhân khẩu tạm trú/vắng":
                    if (dgvBaoCao.Columns.Contains("TyLeTamTru"))
                        dgvBaoCao.Columns["TyLeTamTru"].DefaultCellStyle.Format = "N1";
                    if (dgvBaoCao.Columns.Contains("TyLeTamVang"))
                        dgvBaoCao.Columns["TyLeTamVang"].DefaultCellStyle.Format = "N1";
                    break;
            }
        }

        private void btnXuatBaoCao_Click(object sender, EventArgs e)
        {
            
                MessageBox.Show("Chức năng đang phát triển", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        #region Phương thức lấy dữ liệu báo cáo
        private DataTable LayDuLieuBaoCaoTongHop(string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            // SQL query để lấy dữ liệu tổng hợp từ database
            string query = @"
                SELECT 
                    p.TenPhuong,
                    tdp.TenToDanPho,
                    COUNT(DISTINCT hk.MaHoKhau) AS TongSoHoKhau,
                    COUNT(nk.MaNhanKhau) AS TongSoNhanKhau,
                    SUM(CASE WHEN nk.GioiTinh = 'Nam' THEN 1 ELSE 0 END) AS TongSoNam,
                    SUM(CASE WHEN nk.GioiTinh = 'Nữ' THEN 1 ELSE 0 END) AS TongSoNu
                FROM 
                    tblPhuong p
                    JOIN tblToDanPho tdp ON p.MaPhuong = tdp.MaPhuong
                    JOIN tblHoKhau hk ON tdp.MaToDanPho = hk.MaToDanPho
                    JOIN tblNhanKhau nk ON hk.MaHoKhau = nk.MaHoKhau
                WHERE 
                    p.MaPhuong = @MaPhuong
                    AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                    AND nk.TrangThai = 1
                    AND hk.TrangThai = 1
                GROUP BY 
                    p.TenPhuong, tdp.TenToDanPho";

            try
            {
                return _hoKhauBLL.GetCustomReport(query, maPhuong, maToDanPho);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu báo cáo tổng hợp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Trả về bảng giả lập trong trường hợp lỗi để tránh crash
                DataTable dt = new DataTable();
                dt.Columns.Add("TenPhuong", typeof(string));
                dt.Columns.Add("TenToDanPho", typeof(string));
                dt.Columns.Add("TongSoHoKhau", typeof(int));
                dt.Columns.Add("TongSoNhanKhau", typeof(int));
                dt.Columns.Add("TongSoNam", typeof(int));
                dt.Columns.Add("TongSoNu", typeof(int));
                return dt;
            }
        }

        private DataTable LayDuLieuBaoCaoDoTuoiGioiTinh(string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                WITH NhanKhauFiltered AS (
                    SELECT 
                        nk.MaNhanKhau,
                        nk.HoTen,
                        nk.NgaySinh,
                        nk.GioiTinh,
                        DATEDIFF(YEAR, nk.NgaySinh, GETDATE()) AS Tuoi
                    FROM 
                        tblNhanKhau nk
                        JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                        JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                    WHERE 
                        tdp.MaPhuong = @MaPhuong
                        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                        AND nk.TrangThai = 1
                        AND hk.TrangThai = 1
                )
                SELECT 
                    CASE 
                        WHEN Tuoi BETWEEN 0 AND 5 THEN '0-5 tuổi'
                        WHEN Tuoi BETWEEN 6 AND 18 THEN '6-18 tuổi'
                        WHEN Tuoi BETWEEN 19 AND 35 THEN '19-35 tuổi'
                        WHEN Tuoi BETWEEN 36 AND 60 THEN '36-60 tuổi'
                        ELSE 'Trên 60 tuổi'
                    END AS NhomTuoi,
                    COUNT(*) AS TongSo,
                    SUM(CASE WHEN GioiTinh = 'Nam' THEN 1 ELSE 0 END) AS SoLuongNam,
                    SUM(CASE WHEN GioiTinh = 'Nữ' THEN 1 ELSE 0 END) AS SoLuongNu,
                    CAST(COUNT(*) * 100.0 / (SELECT COUNT(*) FROM NhanKhauFiltered) AS DECIMAL(5,1)) AS TyLePhanTram
                FROM 
                    NhanKhauFiltered
                GROUP BY
                    CASE 
                        WHEN Tuoi BETWEEN 0 AND 5 THEN '0-5 tuổi'
                        WHEN Tuoi BETWEEN 6 AND 18 THEN '6-18 tuổi'
                        WHEN Tuoi BETWEEN 19 AND 35 THEN '19-35 tuổi'
                        WHEN Tuoi BETWEEN 36 AND 60 THEN '36-60 tuổi'
                        ELSE 'Trên 60 tuổi'
                    END
                ORDER BY
                    CASE NhomTuoi
                        WHEN '0-5 tuổi' THEN 1
                        WHEN '6-18 tuổi' THEN 2
                        WHEN '19-35 tuổi' THEN 3
                        WHEN '36-60 tuổi' THEN 4
                        ELSE 5
                    END";

            try
            {
                return _nhanKhauBLL.GetCustomReport(query, maPhuong, maToDanPho);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu báo cáo độ tuổi, giới tính: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DataTable dt = new DataTable();
                dt.Columns.Add("NhomTuoi", typeof(string));
                dt.Columns.Add("TongSo", typeof(int));
                dt.Columns.Add("SoLuongNam", typeof(int));
                dt.Columns.Add("SoLuongNu", typeof(int));
                dt.Columns.Add("TyLePhanTram", typeof(double));
                return dt;
            }
        }

        private DataTable LayDuLieuBaoCaoTamTruVang(string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                SELECT 
                    tdp.TenToDanPho,
                    COUNT(nk.MaNhanKhau) AS TongNhanKhau,
                    SUM(CASE WHEN nk.TinhTrangCuTru = 'Thường trú' THEN 1 ELSE 0 END) AS ThuongTru,
                    SUM(CASE WHEN nk.TinhTrangCuTru = 'Tạm trú' THEN 1 ELSE 0 END) AS TamTru,
                    SUM(CASE WHEN nk.TinhTrangCuTru = 'Tạm vắng' THEN 1 ELSE 0 END) AS TamVang,
                    CAST(SUM(CASE WHEN nk.TinhTrangCuTru = 'Tạm trú' THEN 1 ELSE 0 END) * 100.0 / COUNT(nk.MaNhanKhau) AS DECIMAL(5,1)) AS TyLeTamTru,
                    CAST(SUM(CASE WHEN nk.TinhTrangCuTru = 'Tạm vắng' THEN 1 ELSE 0 END) * 100.0 / COUNT(nk.MaNhanKhau) AS DECIMAL(5,1)) AS TyLeTamVang
                FROM 
                    tblNhanKhau nk
                    JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                    JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                WHERE 
                    tdp.MaPhuong = @MaPhuong
                    AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                    AND nk.TrangThai = 1
                    AND hk.TrangThai = 1
                GROUP BY 
                    tdp.TenToDanPho";

            try
            {
                return _nhanKhauBLL.GetCustomReport(query, maPhuong, maToDanPho);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu báo cáo tạm trú/vắng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DataTable dt = new DataTable();
                dt.Columns.Add("TenToDanPho", typeof(string));
                dt.Columns.Add("TongNhanKhau", typeof(int));
                dt.Columns.Add("ThuongTru", typeof(int));
                dt.Columns.Add("TamTru", typeof(int));
                dt.Columns.Add("TamVang", typeof(int));
                dt.Columns.Add("TyLeTamTru", typeof(double));
                dt.Columns.Add("TyLeTamVang", typeof(double));
                return dt;
            }
        }

        private DataTable LayDuLieuBaoCaoNgheNghiep(string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                WITH TotalCount AS (
                    SELECT 
                        COUNT(*) AS Total
                    FROM 
                        tblNhanKhau nk
                        JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                        JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                    WHERE 
                        tdp.MaPhuong = @MaPhuong
                        AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                        AND nk.TrangThai = 1
                        AND hk.TrangThai = 1
                )
                SELECT 
                    ISNULL(nk.NgheNghiep, 'Không có') AS NgheNghiep,
                    COUNT(*) AS SoLuong,
                    CAST(COUNT(*) * 100.0 / tc.Total AS DECIMAL(5,1)) AS TyLe
                FROM 
                    tblNhanKhau nk
                    JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                    JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                    CROSS JOIN TotalCount tc
                WHERE 
                    tdp.MaPhuong = @MaPhuong
                    AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                    AND nk.TrangThai = 1
                    AND hk.TrangThai = 1
                GROUP BY 
                    ISNULL(nk.NgheNghiep, 'Không có'), tc.Total
                ORDER BY 
                    SoLuong DESC";

            try
            {
                return _nhanKhauBLL.GetCustomReport(query, maPhuong, maToDanPho);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu báo cáo nghề nghiệp: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DataTable dt = new DataTable();
                dt.Columns.Add("NgheNghiep", typeof(string));
                dt.Columns.Add("SoLuong", typeof(int));
                dt.Columns.Add("TyLe", typeof(double));
                return dt;
            }
        }

        private DataTable LayDuLieuBaoCaoXuatNhapKhau(string maPhuong, string maToDanPho, DateTime tuNgay, DateTime denNgay)
        {
            string query = @"
                WITH MonthsList AS (
                    SELECT 1 AS MonthNumber, 'Tháng 1' AS MonthName UNION
                    SELECT 2, 'Tháng 2' UNION
                    SELECT 3, 'Tháng 3' UNION
                    SELECT 4, 'Tháng 4' UNION
                    SELECT 5, 'Tháng 5' UNION
                    SELECT 6, 'Tháng 6' UNION
                    SELECT 7, 'Tháng 7' UNION
                    SELECT 8, 'Tháng 8' UNION
                    SELECT 9, 'Tháng 9' UNION
                    SELECT 10, 'Tháng 10' UNION
                    SELECT 11, 'Tháng 11' UNION
                    SELECT 12, 'Tháng 12'
                )
                SELECT 
                    m.MonthName AS Thang,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Đăng ký thường trú' THEN 1 END) AS DangKyThuongTru,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Xóa đăng ký thường trú' THEN 1 END) AS XoaDangKyThuongTru,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Đăng ký tạm trú' THEN 1 END) AS DangKyTamTru,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Xóa đăng ký tạm trú' THEN 1 END) AS XoaDangKyTamTru,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Đăng ký tạm vắng' THEN 1 END) AS DangKyTamVang,
                    COUNT(CASE WHEN ls.LoaiThayDoi = 'Xóa đăng ký tạm vắng' THEN 1 END) AS XoaDangKyTamVang
                FROM 
                    MonthsList m
                    LEFT JOIN tblLichSuThayDoi ls ON MONTH(ls.NgayThayDoi) = m.MonthNumber
                                                  AND YEAR(ls.NgayThayDoi) = YEAR(@TuNgay)
                                                  AND ls.LoaiThayDoi IN ('Đăng ký thường trú', 'Xóa đăng ký thường trú', 
                                                                         'Đăng ký tạm trú', 'Xóa đăng ký tạm trú',
                                                                         'Đăng ký tạm vắng', 'Xóa đăng ký tạm vắng')
                    LEFT JOIN tblNhanKhau nk ON ls.MaNhanKhau = nk.MaNhanKhau
                    LEFT JOIN tblHoKhau hk ON nk.MaHoKhau = hk.MaHoKhau
                    LEFT JOIN tblToDanPho tdp ON hk.MaToDanPho = tdp.MaToDanPho
                WHERE
                    (@MaPhuong IS NULL OR tdp.MaPhuong = @MaPhuong)
                    AND (@MaToDanPho IS NULL OR tdp.MaToDanPho = @MaToDanPho)
                    AND (ls.NgayThayDoi IS NULL OR (ls.NgayThayDoi BETWEEN @TuNgay AND @DenNgay))
                GROUP BY
                    m.MonthNumber, m.MonthName
                ORDER BY
                    m.MonthNumber";

            try
            {
                // Thêm tham số cho khoảng thời gian
                return _nhanKhauBLL.GetCustomReportWithDateRange(query, maPhuong, maToDanPho, tuNgay, denNgay);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu báo cáo xuất nhập khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DataTable dt = new DataTable();
                dt.Columns.Add("Thang", typeof(string));
                dt.Columns.Add("DangKyThuongTru", typeof(int));
                dt.Columns.Add("XoaDangKyThuongTru", typeof(int));
                dt.Columns.Add("DangKyTamTru", typeof(int));
                dt.Columns.Add("XoaDangKyTamTru", typeof(int));
                dt.Columns.Add("DangKyTamVang", typeof(int));
                dt.Columns.Add("XoaDangKyTamVang", typeof(int));
                return dt;
            }
        }
        #endregion

       
    }
}
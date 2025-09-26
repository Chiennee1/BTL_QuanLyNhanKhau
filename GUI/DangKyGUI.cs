using BTL_QuanLyNhanKhau.BLL;
using BTL_QuanLyNhanKhau.DTO;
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
    public partial class DangKyGUI : Form
    {
        private readonly NguoiDungBLL _nguoiDungBLL;
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        public DangKyGUI()
        {
            InitializeComponent();
            _nguoiDungBLL = NguoiDungBLL.Instance;
        }

        // Hàm tạo góc bo tròn
        [System.Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn
        (
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        private void DangKyGUI_Load(object sender, EventArgs e)
        {
            // Áp dụng hiệu ứng đổ bóng cho form
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));

            // Tạo góc bo tròn cho các nút
            btnDangKy.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnDangKy.Width, btnDangKy.Height, 10, 10));
            btnHuyBo.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnHuyBo.Width, btnHuyBo.Height, 10, 10));
            btnDangNhap.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnDangNhap.Width, btnDangNhap.Height, 10, 10));

            // Load nhóm quyền
            LoadNhomQuyen();

            // Đặt focus vào ô tên đăng nhập
            txtTenDangNhap.Focus();
        }

        private void LoadNhomQuyen()
        {
            try
            {
                // Lấy danh sách nhóm quyền từ BLL
                DataTable dt = _nguoiDungBLL.GetAllNhomQuyen();

                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy nhóm quyền nào trong cơ sở dữ liệu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    // Add default values as fallback
                    DataTable defaultDt = new DataTable();
                    defaultDt.Columns.Add("MaNhomQuyen", typeof(string));
                    defaultDt.Columns.Add("TenNhomQuyen", typeof(string));
                    defaultDt.Rows.Add("ND", "Người dùng");

                    cbNhomQuyen.DisplayMember = "TenNhomQuyen";
                    cbNhomQuyen.ValueMember = "MaNhomQuyen";
                    cbNhomQuyen.DataSource = defaultDt;
                    return;
                }

                // Display debugging info
                Console.WriteLine($"Found {dt.Rows.Count} user groups");

                // Gán dữ liệu cho combobox
                cbNhomQuyen.DisplayMember = "TenNhomQuyen";
                cbNhomQuyen.ValueMember = "MaNhomQuyen";
                cbNhomQuyen.DataSource = dt;

                // Mặc định chọn người dùng thường (nếu có)
                bool foundDefault = false;
                foreach (DataRow row in dt.Rows)
                {
                    if (row["TenNhomQuyen"].ToString().ToLower().Contains("người dùng") ||
                        row["TenNhomQuyen"].ToString().ToLower().Contains("user"))
                    {
                        cbNhomQuyen.SelectedValue = row["MaNhomQuyen"];
                        foundDefault = true;
                        break;
                    }
                }

                if (!foundDefault && dt.Rows.Count > 0)
                {
                    // Select first item if no default found
                    cbNhomQuyen.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhóm quyền: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Add fallback values
                DataTable defaultDt = new DataTable();
                defaultDt.Columns.Add("MaNhomQuyen", typeof(string));
                defaultDt.Columns.Add("TenNhomQuyen", typeof(string));
                defaultDt.Rows.Add("ND", "Người dùng");

                cbNhomQuyen.DisplayMember = "TenNhomQuyen";
                cbNhomQuyen.ValueMember = "MaNhomQuyen";
                cbNhomQuyen.DataSource = defaultDt;
            }
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            try
            {
                // Verify selected value
                if (cbNhomQuyen.SelectedValue == null)
                {
                    MessageBox.Show("Không có nhóm quyền nào được chọn. Vui lòng chọn nhóm quyền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maNhomQuyen = cbNhomQuyen.SelectedValue.ToString();
                if (string.IsNullOrEmpty(maNhomQuyen))
                {
                    MessageBox.Show("Mã nhóm quyền không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng người dùng
                NguoiDung nguoiDung = new NguoiDung
                {
                    MaNguoiDung = GenerateUserId(),
                    TenDangNhap = txtTenDangNhap.Text.Trim(),
                    MatKhau = txtMatKhau.Text,
                    HoTen = txtHoTen.Text.Trim(),
                    ChucVu = txtChucVu.Text.Trim(),
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    MaNhomQuyen = maNhomQuyen,
                    TrangThai = true,
                    NgayTao = DateTime.Now
                };

                // Gọi BLL để đăng ký
                bool result = _nguoiDungBLL.ThemNguoiDung(nguoiDung);

                if (result)
                {
                    MessageBox.Show("Đăng ký tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Đăng ký tài khoản thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi đăng ký: {ex.Message}\n\nStack Trace: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateUserId()
        {
            // Tạo mã người dùng ngẫu nhiên theo format: ND + yyyyMMdd + 4 số ngẫu nhiên
            Random rd = new Random();
            return $"ND{DateTime.Now:yyyyMMdd}{rd.Next(1000, 9999)}";
        }

        private bool ValidateInput()
        {
            // Kiểm tra tên đăng nhập
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return false;
            }

            // Kiểm tra định dạng tên đăng nhập (chỉ cho phép chữ cái, số và dấu gạch dưới)
            if (!System.Text.RegularExpressions.Regex.IsMatch(txtTenDangNhap.Text.Trim(), @"^[a-zA-Z0-9_]+$"))
            {
                MessageBox.Show("Tên đăng nhập chỉ được phép chứa chữ cái, số và dấu gạch dưới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return false;
            }

            // Kiểm tra mật khẩu
            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return false;
            }

            // Kiểm tra độ dài mật khẩu
            if (txtMatKhau.Text.Length < 6)
            {
                MessageBox.Show("Mật khẩu phải có ít nhất 6 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return false;
            }

            // Kiểm tra xác nhận mật khẩu
            if (string.IsNullOrWhiteSpace(txtXacNhanMatKhau.Text))
            {
                MessageBox.Show("Vui lòng xác nhận mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtXacNhanMatKhau.Focus();
                return false;
            }

            // Kiểm tra mật khẩu và xác nhận mật khẩu có khớp nhau không
            if (txtMatKhau.Text != txtXacNhanMatKhau.Text)
            {
                MessageBox.Show("Xác nhận mật khẩu không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtXacNhanMatKhau.Focus();
                return false;
            }

            // Kiểm tra họ tên
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            // Kiểm tra số điện thoại (nếu có)
            if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text) &&
                !System.Text.RegularExpressions.Regex.IsMatch(txtSoDienThoai.Text.Trim(), @"^[0-9]+$"))
            {
                MessageBox.Show("Số điện thoại chỉ được phép chứa số!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoDienThoai.Focus();
                return false;
            }

            // Kiểm tra nhóm quyền
            if (cbNhomQuyen.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn nhóm quyền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cbNhomQuyen.Focus();
                return false;
            }

            // Kiểm tra xem tên đăng nhập đã tồn tại chưa
            try
            {
                bool existsUsername = _nguoiDungBLL.KiemTraTenDangNhap(txtTenDangNhap.Text.Trim());
                if (existsUsername)
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại. Vui lòng chọn tên đăng nhập khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTenDangNhap.Focus();
                    return false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra tên đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            // Xác nhận hủy bỏ
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn hủy đăng ký?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                ClearFields();
            }
        }

        private void ClearFields()
        {
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtXacNhanMatKhau.Clear();
            txtHoTen.Clear();
            txtChucVu.Clear();
            txtSoDienThoai.Clear();

            // Đặt focus vào ô tên đăng nhập
            txtTenDangNhap.Focus();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Drag Form
        private void panelLeft_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelLeft_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void panelLeft_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }
        #endregion

        private void cbNhomQuyen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void panelLeft_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
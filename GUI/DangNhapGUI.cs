using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BTL_QuanLyNhanKhau.BLL;
using BTL_QuanLyNhanKhau.DTO;
using BTL_QuanLyNhanKhau.Object;

namespace BTL_QuanLyNhanKhau.GUI
{
    public partial class DangNhapGUI : Form
    {
        private readonly NguoiDungBLL _nguoiDungBLL;

        public DangNhapGUI()
        {
            InitializeComponent();
            _nguoiDungBLL = NguoiDungBLL.Instance;
        }

        private void DangNhapGUI_Load(object sender, EventArgs e)
        {
            // Áp dụng hiệu ứng đổ bóng cho form
            this.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20));
            this.FormBorderStyle = FormBorderStyle.None;

            // Đặt focus vào ô tên đăng nhập
            txtTenDangNhap.Focus();

            // Tạo góc bo tròn cho các nút
            btnDangNhap.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnDangNhap.Width, btnDangNhap.Height, 10, 10));
            btnThoat.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btnThoat.Width, btnThoat.Height, 10, 10));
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

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            // Xử lý sự kiện nhấn Enter trong ô mật khẩu
            if (e.KeyCode == Keys.Enter)
            {
                DangNhap();
                e.SuppressKeyPress = true;
            }
        }

        private void DangNhap()
        {
            // Kiểm tra dữ liệu nhập
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhau.Focus();
                return;
            }

            try
            {
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text;
                bool userExists = _nguoiDungBLL.KiemTraTaiKhoanTonTai(tenDangNhap);
                if (!userExists)
                {
                    MessageBox.Show("Tài khoản không tồn tại trong hệ thống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Gọi phương thức đăng nhập từ BLL
                NguoiDung nguoiDung = _nguoiDungBLL.DangNhap(tenDangNhap, matKhau);

                if (nguoiDung != null)
                {
                    Console.WriteLine($"Đăng nhập thành công: {nguoiDung.HoTen}, Nhóm quyền: {nguoiDung.MaNhomQuyen}");

                    this.Hide();
                    MainForm mainForm = new MainForm(nguoiDung);
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát chương trình?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void linkDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form đăng ký
            DangKyGUI dangKyForm = new DangKyGUI();
            dangKyForm.ShowDialog();
        }

        // Cho phép kéo form khi click và giữ vào panel logo
        private bool dragging = false;
        private Point dragCursorPoint;
        private Point dragFormPoint;

        private void panelLogo_MouseDown(object sender, MouseEventArgs e)
        {
            dragging = true;
            dragCursorPoint = Cursor.Position;
            dragFormPoint = this.Location;
        }

        private void panelLogo_MouseMove(object sender, MouseEventArgs e)
        {
            if (dragging)
            {
                Point dif = Point.Subtract(Cursor.Position, new Size(dragCursorPoint));
                this.Location = Point.Add(dragFormPoint, new Size(dif));
            }
        }

        private void panelLogo_MouseUp(object sender, MouseEventArgs e)
        {
            dragging = false;
        }

        private void panelLogo_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
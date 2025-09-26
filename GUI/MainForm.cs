using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL_QuanLyNhanKhau.GUI
{
    public partial class MainForm : Form
    {
        private Object.NguoiDung _nguoiDung;

        public MainForm(Object.NguoiDung nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;

            // Set form properties
            this.Text = "Hệ Thống Quản Lý Nhân Khẩu";

            // Load user information
            LoadUserInfo();

            // Initialize the ComboBox
            cboUserOptions.SelectedIndex = 0;

            // Register event handlers
            cboUserOptions.SelectedIndexChanged += CboUserOptions_SelectedIndexChanged;

            // Register menu button event handlers
            btnQuanLyDanhMuc.Click += BtnQuanLyDanhMuc_Click;
            btnQuanLyHoKhau.Click += BtnQuanLyHoKhau_Click;
            btnQuanLyNhanKhau.Click += BtnQuanLyNhanKhau_Click;
            btnTimKiemTraCuu.Click += BtnTimKiemTraCuu_Click;
            btnBaoCaoThongKe.Click += BtnBaoCaoThongKe_Click;
            btnQuanLyHeThong.Click += BtnQuanLyHeThong_Click;
        }

        private void LoadUserInfo()
        {
            if (_nguoiDung != null)
            {
                lblTenNguoiDung.Text = _nguoiDung.HoTen;
                lblChucVu.Text = _nguoiDung.ChucVu;

                // Set default avatar if no custom avatar is available
                try
                {
                    string avatarPath = Path.Combine(Application.StartupPath, "Images", "avatar.png");
                    if (File.Exists(avatarPath))
                    {
                        picAvatar.Image = Image.FromFile(avatarPath);
                    }
                    else
                    {
                        // Use default system image if custom avatar doesn't exist
                        picAvatar.Image = Properties.Resources.logo;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể tải ảnh đại diện: " + ex.Message);
                }
            }
        }

        #region ComboBox Events
        private void CboUserOptions_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Handle the user options selection
            switch (cboUserOptions.SelectedIndex)
            {
                case 0: // "Tùy chọn" - do nothing, it's just a title
                    break;
                case 1: // "Cài đặt"
                    OpenCaiDat();
                    cboUserOptions.SelectedIndex = 0; // Reset selection
                    break;
                case 2: // "Đổi tài khoản"
                    DoiTaiKhoan();
                    cboUserOptions.SelectedIndex = 0; // Reset selection
                    break;
                case 3: // "Đăng xuất"
                    DangXuat();
                    // Don't reset index here as form might close
                    break;
            }
        }

        private void OpenCaiDat()
        {
            // Implement settings dialog
            MessageBox.Show("Chức năng cài đặt hệ thống đang được phát triển",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DoiTaiKhoan()
        {
            // Implement account switching logic
            MessageBox.Show("Chức năng đổi tài khoản đang được phát triển",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DangXuat()
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                this.Close();
                DangNhapGUI dangNhapForm = new DangNhapGUI();
                dangNhapForm.Show();
            }
            else
            {
                // Reset selection if user cancels logout
                cboUserOptions.SelectedIndex = 0;
            }
        }
        #endregion

        #region Main Menu Button Click Events
        private void BtnQuanLyDanhMuc_Click(object sender, EventArgs e)
        {
            // Open submenu form for Quản lý Danh mục hành chính
            using (var form = new Form())
            {
                form.Text = "Quản lý Danh mục hành chính";
                form.Size = new Size(300, 250);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var btnPhuong = new Button
                {
                    Text = "Quản lý Phường",
                    Size = new Size(200, 40),
                    Location = new Point(50, 20),
                };
                btnPhuong.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    OpenChildForm(new PhuongGUI());
                };

                var btnToDanPho = new Button
                {
                    Text = "Quản lý Tổ dân phố",
                    Size = new Size(200, 40),
                    Location = new Point(50, 70),
                };
                btnToDanPho.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    OpenChildForm(new ToDanPhoGUI());
                };

                var btnKhuVucCSKV = new Button
                {
                    Text = "Quản lý Khu vực CSKV",
                    Size = new Size(200, 40),
                    Location = new Point(50, 120),
                };
                btnKhuVucCSKV.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    MessageBox.Show("Chức năng Quản lý Khu vực CSKV đang được phát triển",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                var btnCancel = new Button
                {
                    Text = "Đóng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 170),
                };
                btnCancel.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.Add(btnPhuong);
                form.Controls.Add(btnToDanPho);
                form.Controls.Add(btnKhuVucCSKV);
                form.Controls.Add(btnCancel);

                form.ShowDialog();
            }
        }

        private void BtnQuanLyHoKhau_Click(object sender, EventArgs e)
        {
            try
            {
                // Create a new instance of HoKhauGUI and pass the current user
                HoKhauGUI hoKhauForm = new HoKhauGUI(_nguoiDung);
                OpenChildForm(hoKhauForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form Quản lý Hộ khẩu: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnQuanLyNhanKhau_Click(object sender, EventArgs e)
        {
            try
            {
                NhanKhauGUI nhanKhauForm = new NhanKhauGUI(_nguoiDung);
                OpenChildForm(nhanKhauForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở form Quản lý Nhân khẩu: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTimKiemTraCuu_Click(object sender, EventArgs e)
        {
            // Open submenu form for Tìm kiếm và Tra cứu
            using (var form = new Form())
            {
                form.Text = "Tìm kiếm và Tra cứu";
                form.Size = new Size(300, 270);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var btnTimKiemTheoHoTen = new Button
                {
                    Text = "Tìm kiếm theo họ tên, CCCD",
                    Size = new Size(200, 40),
                    Location = new Point(50, 20),
                };
                btnTimKiemTheoHoTen.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    OpenTimKiemForm("HoTen");
                };

                var btnTimKiemTheoDiaChi = new Button
                {
                    Text = "Tìm kiếm theo địa chỉ",
                    Size = new Size(200, 40),
                    Location = new Point(50, 70),
                };
                btnTimKiemTheoDiaChi.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    OpenTimKiemForm("DiaChi");
                };

                var btnTimKiemNangCao = new Button
                {
                    Text = "Tìm kiếm nâng cao",
                    Size = new Size(200, 40),
                    Location = new Point(50, 120),
                };
                btnTimKiemNangCao.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    OpenTimKiemForm("NangCao");
                };

                var btnLichSuThayDoi = new Button
                {
                    Text = "Lịch sử thay đổi thông tin",
                    Size = new Size(200, 40),
                    Location = new Point(50, 170),
                };
                btnLichSuThayDoi.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    MessageBox.Show("Chức năng Lịch sử thay đổi thông tin đang được phát triển",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                var btnCancel = new Button
                {
                    Text = "Đóng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 220),
                };
                btnCancel.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.Add(btnTimKiemTheoHoTen);
                form.Controls.Add(btnTimKiemTheoDiaChi);
                form.Controls.Add(btnTimKiemNangCao);
                form.Controls.Add(btnLichSuThayDoi);
                form.Controls.Add(btnCancel);

                form.ShowDialog();
            }
        }

        private void BtnBaoCaoThongKe_Click(object sender, EventArgs e)
        {
            // Open submenu form for Báo cáo và Thống kê
            using (var form = new Form())
            {
                form.Text = "Báo cáo và Thống kê";
                form.Size = new Size(300, 320);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var btnBaoCaoTongHop = new Button
                {
                    Text = "Báo cáo tổng hợp theo phường",
                    Size = new Size(200, 40),
                    Location = new Point(50, 20),
                };
                btnBaoCaoTongHop.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var baoCaoForm = new BaoCaoGUI();
                    baoCaoForm.SetLoaiBaoCao("Báo cáo tổng hợp theo phường");
                    OpenChildForm(baoCaoForm);
                };

                var btnBaoCaoPhanTich = new Button
                {
                    Text = "Báo cáo phân tích độ tuổi, giới tính",
                    Size = new Size(200, 40),
                    Location = new Point(50, 70),
                };
                btnBaoCaoPhanTich.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var baoCaoForm = new BaoCaoGUI();
                    baoCaoForm.SetLoaiBaoCao("Báo cáo phân tích độ tuổi, giới tính");
                    OpenChildForm(baoCaoForm);
                };

                var btnBaoCaoTamTru = new Button
                {
                    Text = "Báo cáo nhân khẩu tạm trú/vắng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 120),
                };
                btnBaoCaoTamTru.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var baoCaoForm = new BaoCaoGUI();
                    baoCaoForm.SetLoaiBaoCao("Báo cáo nhân khẩu tạm trú/vắng");
                    OpenChildForm(baoCaoForm);
                };

                var btnBaoCaoNgheNghiep = new Button
                {
                    Text = "Báo cáo thống kê theo nghề nghiệp",
                    Size = new Size(200, 40),
                    Location = new Point(50, 170),
                };
                btnBaoCaoNgheNghiep.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var baoCaoForm = new BaoCaoGUI();
                    baoCaoForm.SetLoaiBaoCao("Báo cáo thống kê theo nghề nghiệp");
                    OpenChildForm(baoCaoForm);
                };

                var btnBaoCaoXuatNhap = new Button
                {
                    Text = "Báo cáo xuất nhập khẩu",
                    Size = new Size(200, 40),
                    Location = new Point(50, 220),
                };
                btnBaoCaoXuatNhap.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var baoCaoForm = new BaoCaoGUI();
                    baoCaoForm.SetLoaiBaoCao("Báo cáo xuất nhập khẩu");
                    OpenChildForm(baoCaoForm);
                };

                var btnCancel = new Button
                {
                    Text = "Đóng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 270),
                };
                btnCancel.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.Add(btnBaoCaoTongHop);
                form.Controls.Add(btnBaoCaoPhanTich);
                form.Controls.Add(btnBaoCaoTamTru);
                form.Controls.Add(btnBaoCaoNgheNghiep);
                form.Controls.Add(btnBaoCaoXuatNhap);
                form.Controls.Add(btnCancel);

                form.ShowDialog();
            }
        }

        private void BtnQuanLyHeThong_Click(object sender, EventArgs e)
        {
            // Open submenu form for Quản lý Người dùng và Phân quyền
            using (var form = new Form())
            {
                form.Text = "Quản lý Người dùng và Phân quyền";
                form.Size = new Size(300, 220);
                form.StartPosition = FormStartPosition.CenterParent;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var btnQuanLyTaiKhoan = new Button
                {
                    Text = "Quản lý tài khoản người dùng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 20),
                };
                btnQuanLyTaiKhoan.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var heThongForm = new HeThongGUI();
                    // Set properties or call methods to indicate the TaiKhoan mode
                    OpenChildForm(heThongForm);
                };

                var btnPhanQuyen = new Button
                {
                    Text = "Phân quyền theo chức vụ",
                    Size = new Size(200, 40),
                    Location = new Point(50, 70),
                };
                btnPhanQuyen.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var heThongForm = new HeThongGUI();
                    // Set properties or call methods to indicate the PhanQuyen mode
                    OpenChildForm(heThongForm);
                };

                var btnNhatKyHoatDong = new Button
                {
                    Text = "Nhật ký hoạt động hệ thống",
                    Size = new Size(200, 40),
                    Location = new Point(50, 120),
                };
                btnNhatKyHoatDong.Click += (s, args) => {
                    form.DialogResult = DialogResult.OK;
                    var heThongForm = new HeThongGUI();
                    // Set properties or call methods to indicate the NhatKy mode
                    OpenChildForm(heThongForm);
                };

                var btnCancel = new Button
                {
                    Text = "Đóng",
                    Size = new Size(200, 40),
                    Location = new Point(50, 170),
                };
                btnCancel.Click += (s, args) => form.DialogResult = DialogResult.Cancel;

                form.Controls.Add(btnQuanLyTaiKhoan);
                form.Controls.Add(btnPhanQuyen);
                form.Controls.Add(btnNhatKyHoatDong);
                form.Controls.Add(btnCancel);

                form.ShowDialog();
            }
        }
        #endregion

        #region Helper Methods
        private Form activeForm = null;

        private void OpenChildForm(Form childForm)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelContent.Controls.Add(childForm);
            panelContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void OpenTimKiemForm(string searchType)
        {
            // This is a placeholder for implementing the search functionality
            Form timKiemForm = new Form();
            timKiemForm.Text = "Tìm kiếm";
            timKiemForm.Size = new Size(800, 600);
            timKiemForm.StartPosition = FormStartPosition.CenterScreen;

            // Create basic search interface
            Label lblTitle = new Label();
            lblTitle.Text = "Tìm kiếm và Tra cứu thông tin";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);

            Label lblSearchType = new Label();
            lblSearchType.Text = "Loại tìm kiếm:";
            lblSearchType.Font = new Font("Segoe UI", 10);
            lblSearchType.AutoSize = true;
            lblSearchType.Location = new Point(20, 70);

            ComboBox cboSearchType = new ComboBox();
            cboSearchType.Items.AddRange(new object[] { "Họ tên, CCCD", "Địa chỉ", "Nâng cao" });
            cboSearchType.Location = new Point(150, 70);
            cboSearchType.Size = new Size(200, 30);
            cboSearchType.DropDownStyle = ComboBoxStyle.DropDownList;

            // Select the appropriate search type
            switch (searchType)
            {
                case "HoTen":
                    cboSearchType.SelectedIndex = 0;
                    break;
                case "DiaChi":
                    cboSearchType.SelectedIndex = 1;
                    break;
                case "NangCao":
                    cboSearchType.SelectedIndex = 2;
                    break;
                default:
                    cboSearchType.SelectedIndex = 0;
                    break;
            }

            Label lblKeyword = new Label();
            lblKeyword.Text = "Từ khóa:";
            lblKeyword.Font = new Font("Segoe UI", 10);
            lblKeyword.AutoSize = true;
            lblKeyword.Location = new Point(20, 120);

            TextBox txtKeyword = new TextBox();
            txtKeyword.Location = new Point(150, 120);
            txtKeyword.Size = new Size(400, 30);

            Button btnSearch = new Button();
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Location = new Point(570, 120);
            btnSearch.Size = new Size(100, 30);

            DataGridView dgvResults = new DataGridView();
            dgvResults.Location = new Point(20, 170);
            dgvResults.Size = new Size(750, 350);
            dgvResults.AllowUserToAddRows = false;
            dgvResults.ReadOnly = true;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Add columns to the DataGridView
            dgvResults.Columns.Add("MaNhanKhau", "Mã nhân khẩu");
            dgvResults.Columns.Add("HoTen", "Họ tên");
            dgvResults.Columns.Add("NgaySinh", "Ngày sinh");
            dgvResults.Columns.Add("GioiTinh", "Giới tính");
            dgvResults.Columns.Add("CCCD", "CCCD/CMND");
            dgvResults.Columns.Add("DiaChi", "Địa chỉ");

            // Add search event handler
            btnSearch.Click += (sender, e) =>
            {
                MessageBox.Show($"Đang tìm kiếm '{txtKeyword.Text}' theo loại tìm kiếm: {cboSearchType.Text}",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Here you would implement the actual search functionality
                // and populate the dgvResults with search results
            };

            // Add controls to form
            timKiemForm.Controls.Add(lblTitle);
            timKiemForm.Controls.Add(lblSearchType);
            timKiemForm.Controls.Add(cboSearchType);
            timKiemForm.Controls.Add(lblKeyword);
            timKiemForm.Controls.Add(txtKeyword);
            timKiemForm.Controls.Add(btnSearch);
            timKiemForm.Controls.Add(dgvResults);

            OpenChildForm(timKiemForm);
        }
        #endregion
    }
}
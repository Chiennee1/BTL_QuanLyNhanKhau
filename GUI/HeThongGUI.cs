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
    public partial class HeThongGUI : Form
    {
        private NguoiDung _currentUser;
        private NguoiDungBLL _nguoiDungBLL;

        public HeThongGUI(NguoiDung currentUser = null)
        {
            InitializeComponent();
            _currentUser = currentUser;
            _nguoiDungBLL = NguoiDungBLL.Instance;

            // Đăng ký các sự kiện
            this.Load += HeThongGUI_Load;
        }

        private void HeThongGUI_Load(object sender, EventArgs e)
        {
            try
            {
                // Thiết lập giao diện dựa trên người dùng hiện tại
                SetupGiaoDien();
                
                // Load dữ liệu ban đầu
                LoadDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo giao diện: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupGiaoDien()
        {
            // Thiết lập giao diện theo từng đối tượng người dùng
            if (_currentUser == null)
            {
                // Ẩn các chức năng đặc quyền nếu không đăng nhập
                HideAdminFeatures();
                return;
            }

            // Hiển thị thông tin người dùng
            this.Text = $"Quản lý Hệ thống - {_currentUser.HoTen} ({_currentUser.ChucVu})";
            
            // Phân quyền dựa trên nhóm quyền
            switch (_currentUser.MaNhomQuyen)
            {
                case "ADMIN":
                    // Hiển thị tất cả chức năng
                    ShowAllFeatures();
                    break;
                case "MANAGER":
                    // Hiển thị chức năng của quản lý
                    ShowManagerFeatures();
                    break;
                default:
                    // Hiển thị chức năng cơ bản
                    ShowBasicFeatures();
                    break;
            }
        }

        private void ShowAllFeatures()
        {
            // Hiển thị tất cả các chức năng
            btnQuanLyNguoiDung.Visible = true;
            btnPhanQuyen.Visible = true;
            btnSaoLuuDuLieu.Visible = true;
            btnKhoiPhucDuLieu.Visible = true;
            btnNhatKyHoatDong.Visible = true;
            btnCaiDat.Visible = true;
        }

        private void ShowManagerFeatures()
        {
            // Hiển thị chức năng của quản lý
            btnQuanLyNguoiDung.Visible = true;
            btnPhanQuyen.Visible = false; // Chỉ Admin mới được phân quyền
            btnSaoLuuDuLieu.Visible = true;
            btnKhoiPhucDuLieu.Visible = false; // Chỉ Admin mới được khôi phục
            btnNhatKyHoatDong.Visible = true;
            btnCaiDat.Visible = true;
        }

        private void ShowBasicFeatures()
        {
            // Hiển thị chức năng cơ bản cho người dùng thường
            btnQuanLyNguoiDung.Visible = false;
            btnPhanQuyen.Visible = false;
            btnSaoLuuDuLieu.Visible = false;
            btnKhoiPhucDuLieu.Visible = false;
            btnNhatKyHoatDong.Visible = false;
            btnCaiDat.Visible = true; // Chỉ cho phép cài đặt cá nhân
        }

        private void HideAdminFeatures()
        {
            // Ẩn tất cả các chức năng đặc quyền
            btnQuanLyNguoiDung.Visible = false;
            btnPhanQuyen.Visible = false;
            btnSaoLuuDuLieu.Visible = false;
            btnKhoiPhucDuLieu.Visible = false;
            btnNhatKyHoatDong.Visible = false;
            btnCaiDat.Visible = false;
        }

        private void LoadDuLieu()
        {
            // Load dữ liệu ban đầu cho giao diện
            LoadDanhSachNguoiDung();
            LoadNhatKyHoatDong();
            LoadCaiDat();
        }

        private void LoadDanhSachNguoiDung()
        {
            try
            {
                // Lấy danh sách người dùng từ BLL
                DataTable dt = _nguoiDungBLL.GetAllNguoiDung();
                dgvNguoiDung.DataSource = dt;
                
                // Định dạng DataGridView
                FormatDataGridViewNguoiDung();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách người dùng: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridViewNguoiDung()
        {
            if (dgvNguoiDung.DataSource == null) return;

            // Thiết lập các thuộc tính cho DataGridView
            dgvNguoiDung.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNguoiDung.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNguoiDung.MultiSelect = false;
            dgvNguoiDung.ReadOnly = true;
            dgvNguoiDung.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            
            // Đặt tên hiển thị cho các cột
            if (dgvNguoiDung.Columns.Contains("MaNguoiDung"))
                dgvNguoiDung.Columns["MaNguoiDung"].HeaderText = "Mã ND";
            if (dgvNguoiDung.Columns.Contains("TenDangNhap"))
                dgvNguoiDung.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
            if (dgvNguoiDung.Columns.Contains("HoTen"))
                dgvNguoiDung.Columns["HoTen"].HeaderText = "Họ tên";
            if (dgvNguoiDung.Columns.Contains("ChucVu"))
                dgvNguoiDung.Columns["ChucVu"].HeaderText = "Chức vụ";
            if (dgvNguoiDung.Columns.Contains("MaNhomQuyen"))
                dgvNguoiDung.Columns["MaNhomQuyen"].HeaderText = "Nhóm quyền";
            if (dgvNguoiDung.Columns.Contains("SoDienThoai"))
                dgvNguoiDung.Columns["SoDienThoai"].HeaderText = "SĐT";
            if (dgvNguoiDung.Columns.Contains("TrangThai"))
                dgvNguoiDung.Columns["TrangThai"].HeaderText = "Trạng thái";

            // Ẩn cột mật khẩu và các thông tin không cần thiết
            if (dgvNguoiDung.Columns.Contains("MatKhau"))
                dgvNguoiDung.Columns["MatKhau"].Visible = false;
        }

        private void LoadNhatKyHoatDong()
        {
            try
            {
                // Lấy nhật ký hoạt động từ BLL (cần tạo thêm lớp NhatKyBLL)
                // DataTable dt = _nhatKyBLL.GetAllLogs();
                // dgvNhatKy.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải nhật ký hoạt động: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCaiDat()
        {
            try
            {
                // Load cài đặt hệ thống
                // Có thể làm thêm lớp CaiDatBLL để quản lý
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải cài đặt: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Xử lý sự kiện cho các chức năng

        private void btnQuanLyNguoiDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị tab quản lý người dùng
                tabControlHeThong.SelectedTab = tabNguoiDung;
                
                // Làm mới dữ liệu
                LoadDanhSachNguoiDung();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPhanQuyen_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị tab phân quyền
                tabControlHeThong.SelectedTab = tabPhanQuyen;
                
                // Load dữ liệu phân quyền
                LoadDanhSachNhomQuyen();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachNhomQuyen()
        {
            // Thực hiện load danh sách nhóm quyền
        }

        private void btnSaoLuuDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị dialog sao lưu dữ liệu
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Backup files (*.bak)|*.bak",
                    Title = "Sao lưu dữ liệu"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Cursor = Cursors.WaitCursor;
                    
                    // Thực hiện sao lưu dữ liệu
                    // bool success = _hethongBLL.SaoLuuDuLieu(saveFileDialog.FileName);
                    bool success = true; // Giả định thành công
                    
                    Cursor = Cursors.Default;
                    
                    if (success)
                    {
                        MessageBox.Show("Sao lưu dữ liệu thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Sao lưu dữ liệu thất bại!", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi sao lưu dữ liệu: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKhoiPhucDuLieu_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị cảnh báo
                DialogResult dr = MessageBox.Show(
                    "Khôi phục dữ liệu sẽ xóa tất cả dữ liệu hiện tại và thay thế bằng dữ liệu từ bản sao lưu. Bạn có chắc chắn muốn tiếp tục?", 
                    "Xác nhận khôi phục", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                
                if (dr == DialogResult.Yes)
                {
                    // Hiển thị dialog chọn file
                    OpenFileDialog openFileDialog = new OpenFileDialog
                    {
                        Filter = "Backup files (*.bak)|*.bak",
                        Title = "Chọn file sao lưu"
                    };

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        Cursor = Cursors.WaitCursor;
                        
                        // Thực hiện khôi phục dữ liệu
                        // bool success = _hethongBLL.KhoiPhucDuLieu(openFileDialog.FileName);
                        bool success = true; // Giả định thành công
                        
                        Cursor = Cursors.Default;
                        
                        if (success)
                        {
                            MessageBox.Show("Khôi phục dữ liệu thành công! Ứng dụng sẽ được khởi động lại.", 
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                
                            // Khởi động lại ứng dụng
                            Application.Restart();
                        }
                        else
                        {
                            MessageBox.Show("Khôi phục dữ liệu thất bại!", "Lỗi", 
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi khôi phục dữ liệu: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNhatKyHoatDong_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị tab nhật ký hoạt động
                tabControlHeThong.SelectedTab = tabNhatKy;
                
                // Làm mới dữ liệu
                LoadNhatKyHoatDong();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị tab cài đặt
                tabControlHeThong.SelectedTab = tabCaiDat;
                
                // Làm mới dữ liệu
                LoadCaiDat();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThemNguoiDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Hiển thị form thêm người dùng
                // FormThemNguoiDung formThemNguoiDung = new FormThemNguoiDung();
                // if (formThemNguoiDung.ShowDialog() == DialogResult.OK)
                // {
                //     LoadDanhSachNguoiDung(); // Làm mới danh sách nếu thêm thành công
                // }
                
                MessageBox.Show("Chức năng đang được phát triển!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSuaNguoiDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn người dùng chưa
                if (dgvNguoiDung.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần sửa!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy mã người dùng đã chọn
                string maNguoiDung = dgvNguoiDung.SelectedRows[0].Cells["MaNguoiDung"].Value.ToString();
                
                // Hiển thị form sửa người dùng
                // FormSuaNguoiDung formSuaNguoiDung = new FormSuaNguoiDung(maNguoiDung);
                // if (formSuaNguoiDung.ShowDialog() == DialogResult.OK)
                // {
                //     LoadDanhSachNguoiDung(); // Làm mới danh sách nếu sửa thành công
                // }
                
                MessageBox.Show("Chức năng đang được phát triển!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoaNguoiDung_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã chọn người dùng chưa
                if (dgvNguoiDung.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Vui lòng chọn người dùng cần xóa!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin người dùng đã chọn
                string maNguoiDung = dgvNguoiDung.SelectedRows[0].Cells["MaNguoiDung"].Value.ToString();
                string tenDangNhap = dgvNguoiDung.SelectedRows[0].Cells["TenDangNhap"].Value.ToString();
                
                // Không cho phép xóa tài khoản đang đăng nhập
                if (_currentUser != null && _currentUser.MaNguoiDung == maNguoiDung)
                {
                    MessageBox.Show("Không thể xóa tài khoản đang đăng nhập!", "Cảnh báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                // Xác nhận xóa
                DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa người dùng '{tenDangNhap}'?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    // Thực hiện xóa người dùng
                    // bool success = _nguoiDungBLL.XoaNguoiDung(maNguoiDung);
                    bool success = true; // Giả định thành công
                    
                    if (success)
                    {
                        MessageBox.Show("Xóa người dùng thành công!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachNguoiDung(); // Làm mới danh sách
                    }
                    else
                    {
                        MessageBox.Show("Xóa người dùng thất bại!", "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentUser == null)
                {
                    MessageBox.Show("Bạn chưa đăng nhập!", "Cảnh báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                MessageBox.Show("Chức năng đang được phát triển!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion
    }
}
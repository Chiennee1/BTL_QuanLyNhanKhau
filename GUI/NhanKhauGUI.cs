using BTL_QuanLyNhanKhau.BLL;
using BTL_QuanLyNhanKhau.Object;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace BTL_QuanLyNhanKhau.GUI
{
    public partial class NhanKhauGUI : Form
    {
        private readonly NhanKhauBLL _nhanKhauBLL;
        private readonly HoKhauBLL _hoKhauBLL;
        private bool _isEditing = false;
        private bool _isAdding = false;
        private string _currentNhanKhauId = null;
        private NguoiDung _currentUser;

        public NhanKhauGUI(NguoiDung currentUser = null)
        {
            InitializeComponent();
            _nhanKhauBLL = NhanKhauBLL.Instance;
            _hoKhauBLL = HoKhauBLL.Instance;
            _currentUser = currentUser;
        }

        private void NhanKhauGUI_Load(object sender, EventArgs e)
        {
            try
            {
                // Correct UI elements positioning issues if any
                SetupUIControls();

                // Khởi tạo ComboBox giới tính
                cbGioiTinh.Items.Clear();
                cbGioiTinh.Items.Add("Nam");
                cbGioiTinh.Items.Add("Nữ");
                cbGioiTinh.SelectedIndex = 0;

                // Khởi tạo ComboBox tình trạng cư trú
                cbTinhTrangCuTru.Items.Clear();
                cbTinhTrangCuTru.Items.Add("Thường trú");
                cbTinhTrangCuTru.Items.Add("Tạm trú");
                cbTinhTrangCuTru.Items.Add("Tạm vắng");
                cbTinhTrangCuTru.SelectedIndex = 0;

                // Khởi tạo ComboBox quan hệ với chủ hộ
                cbQuanHeChuHo.Items.Clear();
                cbQuanHeChuHo.Items.Add("Chủ hộ");
                cbQuanHeChuHo.Items.Add("Vợ/Chồng");
                cbQuanHeChuHo.Items.Add("Con");
                cbQuanHeChuHo.Items.Add("Bố/Mẹ");
                cbQuanHeChuHo.Items.Add("Ông/Bà");
                cbQuanHeChuHo.Items.Add("Cháu");
                cbQuanHeChuHo.Items.Add("Anh/Chị/Em");
                cbQuanHeChuHo.Items.Add("Người thân khác");
                cbQuanHeChuHo.SelectedIndex = 0;

                // Khởi tạo DateTimePicker
                dtpNgaySinh.Value = DateTime.Now.AddYears(-18); // Mặc định 18 tuổi
                dtpNgayCapCMND.Value = DateTime.Now;

                // Mặc định quốc tịch
                txtQuocTich.Text = "Việt Nam";

                // Load danh sách hộ khẩu
                LoadHoKhau();

                // Load danh sách nhân khẩu
                LoadDanhSachNhanKhau();

                // Thiết lập trạng thái các điều khiển
                SetControlState(false);

                // Display current user info if available
                DisplayUserInfo();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupUIControls()
        {
            try
            {
                // Fix positions for any misplaced controls
                // Ensure form elements are properly set up

                // Make sure event handlers are properly connected
                btnThem.Click += btnThem_Click;
                btnSua.Click += btnSua_Click;
                btnXoa.Click += btnXoa_Click;
                btnLuu.Click += btnLuu_Click;
                btnHuyBo.Click += btnHuyBo_Click;
                btnTimKiem.Click += btnTimKiem_Click;

                dgvNhanKhau.CellClick += dgvNhanKhau_CellClick;
                txtTimKiem.KeyPress += txtTimKiem_KeyPress;

                cbMaHoKhau.SelectedIndexChanged += cbMaHoKhau_SelectedIndexChanged;
                cbQuanHeChuHo.SelectedIndexChanged += cbQuanHeChuHo_SelectedIndexChanged;

                dgvNhanKhau.AutoGenerateColumns = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thiết lập điều khiển: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayUserInfo()
        {
            if (_currentUser != null)
            {
                // If needed, display current user information
                // This could be shown in a status bar or label
                this.Text = $"Quản lý Nhân khẩu - Người dùng: {_currentUser.HoTen} ({_currentUser.ChucVu})";
            }
        }

        private void LoadHoKhau()
        {
            try
            {
                DataTable dt = _hoKhauBLL.GetAllHoKhau();
                cbMaHoKhau.DisplayMember = "SoHoKhau";
                cbMaHoKhau.ValueMember = "MaHoKhau";
                cbMaHoKhau.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách hộ khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachNhanKhau()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                if (_nhanKhauBLL == null)
                {
                    MessageBox.Show("Đối tượng _nhanKhauBLL chưa được khởi tạo.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Cursor = Cursors.Default;
                    return;
                }
                DataTable dt = _nhanKhauBLL.GetAllNhanKhau();
                if (dt == null)
                {
                    MessageBox.Show("Không thể lấy dữ liệu từ cơ sở dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Cursor = Cursors.Default;
                    return;
                }
                dgvNhanKhau.DataSource = dt;
                FormatDataGridView();

                // Show record count
                lblTitle.Text = $"QUẢN LÝ NHÂN KHẨU - Tổng số: {dt.Rows.Count} nhân khẩu";

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tải danh sách nhân khẩu:" +
                    $" {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            dgvNhanKhau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhanKhau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanKhau.MultiSelect = false;
            dgvNhanKhau.ReadOnly = true;
            dgvNhanKhau.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
            if (dgvNhanKhau.DataSource == null)
            {
                MessageBox.Show("DataGridView không có nguồn dữ liệu.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (dgvNhanKhau.DataSource != null)
            {
                // Ẩn một số cột không cần hiển thị
                if (dgvNhanKhau.Columns.Contains("NoiSinh"))
                    dgvNhanKhau.Columns["NoiSinh"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("DanToc"))
                    dgvNhanKhau.Columns["DanToc"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("NgayCapCMND"))
                    dgvNhanKhau.Columns["NgayCapCMND"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("QuocTich"))
                    dgvNhanKhau.Columns["QuocTich"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("NgayTao"))
                    dgvNhanKhau.Columns["NgayTao"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("NguoiTao"))
                    dgvNhanKhau.Columns["NguoiTao"].Visible = false;
                if (dgvNhanKhau.Columns.Contains("TrangThai"))
                    dgvNhanKhau.Columns["TrangThai"].Visible = false;

                // Đổi tên tiêu đề các cột
                if (dgvNhanKhau.Columns.Contains("MaNhanKhau"))
                    dgvNhanKhau.Columns["MaNhanKhau"].HeaderText = "Mã NK";
                if (dgvNhanKhau.Columns.Contains("HoTen"))
                    dgvNhanKhau.Columns["HoTen"].HeaderText = "Họ tên";
                if (dgvNhanKhau.Columns.Contains("NgaySinh"))
                    dgvNhanKhau.Columns["NgaySinh"].HeaderText = "Ngày sinh";
                if (dgvNhanKhau.Columns.Contains("GioiTinh"))
                    dgvNhanKhau.Columns["GioiTinh"].HeaderText = "Giới tính";
                if (dgvNhanKhau.Columns.Contains("CMND"))
                    dgvNhanKhau.Columns["CMND"].HeaderText = "CMND/CCCD";
                if (dgvNhanKhau.Columns.Contains("NgheNghiep"))
                    dgvNhanKhau.Columns["NgheNghiep"].HeaderText = "Nghề nghiệp";
                if (dgvNhanKhau.Columns.Contains("MaHoKhau"))
                    dgvNhanKhau.Columns["MaHoKhau"].HeaderText = "Mã HK";
                if (dgvNhanKhau.Columns.Contains("QuanHeVoiChuHo"))
                    dgvNhanKhau.Columns["QuanHeVoiChuHo"].HeaderText = "QH với chủ hộ";
                if (dgvNhanKhau.Columns.Contains("TinhTrangCuTru"))
                    dgvNhanKhau.Columns["TinhTrangCuTru"].HeaderText = "Tình trạng";
                if (dgvNhanKhau.Columns.Contains("SoDienThoai"))
                    dgvNhanKhau.Columns["SoDienThoai"].HeaderText = "Số ĐT";
            }
        }

        private void SetControlState(bool enabled)
        {
            // Các điều khiển nhập liệu
            txtMaNhanKhau.Enabled = enabled && _isAdding;
            txtHoTen.Enabled = enabled;
            dtpNgaySinh.Enabled = enabled;
            cbGioiTinh.Enabled = enabled;
            txtNoiSinh.Enabled = enabled;
            txtDanToc.Enabled = enabled;
            txtQuocTich.Enabled = enabled;
            txtCMND.Enabled = enabled;
            dtpNgayCapCMND.Enabled = enabled;
            txtNgheNghiep.Enabled = enabled;
            cbMaHoKhau.Enabled = enabled;
            cbQuanHeChuHo.Enabled = enabled;
            txtSoDienThoai.Enabled = enabled;
            cbTinhTrangCuTru.Enabled = enabled;

            // Các nút chức năng
            btnLuu.Visible = enabled;
            btnHuyBo.Visible = enabled;
            btnThem.Enabled = !enabled;
            btnSua.Enabled = !enabled && dgvNhanKhau.SelectedRows.Count > 0;
            btnXoa.Enabled = !enabled && dgvNhanKhau.SelectedRows.Count > 0;
            btnTimKiem.Enabled = !enabled;
            txtTimKiem.Enabled = !enabled;

            // Thiết lập trạng thái DataGridView
            dgvNhanKhau.Enabled = !enabled;

            // Set focus on the appropriate field
            if (enabled)
            {
                if (_isAdding)
                {
                    txtHoTen.Focus();
                }
                else if (_isEditing)
                {
                    txtHoTen.Focus();
                }
            }
        }

        private void ClearInputs()
        {
            txtMaNhanKhau.Clear();
            txtHoTen.Clear();
            dtpNgaySinh.Value = DateTime.Now.AddYears(-18);
            cbGioiTinh.SelectedIndex = 0;
            txtNoiSinh.Clear();
            txtDanToc.Clear();
            txtQuocTich.Text = "Việt Nam";
            txtCMND.Clear();
            dtpNgayCapCMND.Value = DateTime.Now;
            txtNgheNghiep.Clear();
            if (cbMaHoKhau.Items.Count > 0)
                cbMaHoKhau.SelectedIndex = 0;
            cbQuanHeChuHo.SelectedIndex = 0;
            txtSoDienThoai.Clear();
            cbTinhTrangCuTru.SelectedIndex = 0;
        }

        private NhanKhau GetNhanKhauFromForm()
        {
            try
            {
                return new NhanKhau
                {
                    MaNhanKhau = txtMaNhanKhau.Text.Trim(),
                    HoTen = txtHoTen.Text.Trim(),
                    NgaySinh = dtpNgaySinh.Value,
                    GioiTinh = cbGioiTinh.SelectedItem.ToString(),
                    NoiSinh = txtNoiSinh.Text.Trim(),
                    DanToc = txtDanToc.Text.Trim(),
                    QuocTich = txtQuocTich.Text.Trim(),
                    CMND = txtCMND.Text.Trim(),
                    NgayCapCMND = txtCMND.Text.Trim() != string.Empty ? dtpNgayCapCMND.Value : (DateTime?)null,
                    NgheNghiep = txtNgheNghiep.Text.Trim(),
                    MaHoKhau = cbMaHoKhau.SelectedValue.ToString(),
                    QuanHeVoiChuHo = cbQuanHeChuHo.SelectedItem.ToString(),
                    TinhTrangCuTru = cbTinhTrangCuTru.SelectedItem.ToString(),
                    SoDienThoai = txtSoDienThoai.Text.Trim(),
                    TrangThai = true,
                    NguoiTao = _currentUser?.MaNguoiDung ?? "SYSTEM"
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy dữ liệu từ form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _isAdding = true;
            _isEditing = false;
            ClearInputs();
            SetControlState(true);

            // Tạo mã nhân khẩu mới theo định dạng NK + Năm tháng ngày + số ngẫu nhiên 4 chữ số
            Random rd = new Random();
            txtMaNhanKhau.Text = $"NK{DateTime.Now:yyMMdd}{rd.Next(1000, 9999)}";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanKhau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân khẩu cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;
            _isEditing = true;
            _currentNhanKhauId = dgvNhanKhau.SelectedRows[0].Cells["MaNhanKhau"].Value.ToString();
            LoadNhanKhauToForm(_currentNhanKhauId);
            SetControlState(true);
        }

        private void LoadNhanKhauToForm(string maNhanKhau)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                NhanKhau nhanKhau = _nhanKhauBLL.GetNhanKhauByMa(maNhanKhau);
                if (nhanKhau == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin nhân khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                txtMaNhanKhau.Text = nhanKhau.MaNhanKhau;
                txtHoTen.Text = nhanKhau.HoTen;
                dtpNgaySinh.Value = nhanKhau.NgaySinh;
                cbGioiTinh.SelectedItem = nhanKhau.GioiTinh;
                txtNoiSinh.Text = nhanKhau.NoiSinh ?? string.Empty;
                txtDanToc.Text = nhanKhau.DanToc ?? string.Empty;
                txtQuocTich.Text = nhanKhau.QuocTich ?? "Việt Nam";
                txtCMND.Text = nhanKhau.CMND ?? string.Empty;
                dtpNgayCapCMND.Value = nhanKhau.NgayCapCMND ?? DateTime.Now;
                txtNgheNghiep.Text = nhanKhau.NgheNghiep ?? string.Empty;
                cbMaHoKhau.SelectedValue = nhanKhau.MaHoKhau;
                cbQuanHeChuHo.SelectedItem = nhanKhau.QuanHeVoiChuHo;
                cbTinhTrangCuTru.SelectedItem = nhanKhau.TinhTrangCuTru ?? "Thường trú";
                txtSoDienThoai.Text = nhanKhau.SoDienThoai ?? string.Empty;

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tải thông tin nhân khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu nhập
                if (string.IsNullOrWhiteSpace(txtMaNhanKhau.Text))
                {
                    MessageBox.Show("Mã nhân khẩu không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtMaNhanKhau.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Họ tên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtHoTen.Focus();
                    return;
                }

                if (dtpNgaySinh.Value > DateTime.Now)
                {
                    MessageBox.Show("Ngày sinh không được lớn hơn ngày hiện tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dtpNgaySinh.Focus();
                    return;
                }

                if (cbMaHoKhau.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn hộ khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    cbMaHoKhau.Focus();
                    return;
                }

                Cursor = Cursors.WaitCursor;

                NhanKhau nhanKhau = GetNhanKhauFromForm();
                if (nhanKhau == null)
                {
                    Cursor = Cursors.Default;
                    return;
                }

                bool result;
                if (_isAdding)
                {
                    // Thêm mới nhân khẩu
                    result = _nhanKhauBLL.ThemNhanKhau(nhanKhau);
                    if (result)
                    {
                        MessageBox.Show("Thêm nhân khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thêm nhân khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                }
                else
                {
                    // Cập nhật nhân khẩu
                    result = _nhanKhauBLL.CapNhatNhanKhau(nhanKhau, _currentUser?.MaNguoiDung ?? "SYSTEM");
                    if (result)
                    {
                        MessageBox.Show("Cập nhật nhân khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _isAdding = false;
                        _isEditing = false;
                        SetControlState(false);
                        ClearInputs();
                        LoadDanhSachNhanKhau();
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật nhân khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                }

                // Reset trạng thái và tải lại danh sách
                _isAdding = false;
                _isEditing = false;
                SetControlState(false);
                ClearInputs();
                LoadDanhSachNhanKhau();

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            _isAdding = false;
            _isEditing = false;
            SetControlState(false);
            ClearInputs();

            // If any row is selected, reload its data
            if (dgvNhanKhau.SelectedRows.Count > 0)
            {
                string maNhanKhau = dgvNhanKhau.SelectedRows[0].Cells["MaNhanKhau"].Value.ToString();
                LoadNhanKhauToForm(maNhanKhau);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanKhau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân khẩu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maNhanKhau = dgvNhanKhau.SelectedRows[0].Cells["MaNhanKhau"].Value.ToString();
            string hoTen = dgvNhanKhau.SelectedRows[0].Cells["HoTen"].Value.ToString();

            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân khẩu \"{hoTen}\" (Mã: {maNhanKhau})?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    Cursor = Cursors.WaitCursor;

                    bool success = _nhanKhauBLL.XoaNhanKhau(maNhanKhau, _currentUser?.MaNguoiDung ?? "SYSTEM");
                    if (success)
                    {
                        MessageBox.Show("Xóa nhân khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachNhanKhau();
                        ClearInputs();
                    }
                    else
                    {
                        MessageBox.Show("Xóa nhân khẩu thất bại! Có thể nhân khẩu này là chủ hộ hoặc đang được sử dụng ở nơi khác.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    Cursor = Cursors.Default;
                }
                catch (Exception ex)
                {
                    Cursor = Cursors.Default;
                    MessageBox.Show($"Lỗi khi xóa nhân khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDanhSachNhanKhau();
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                // Tìm kiếm theo họ tên hoặc CMND
                DataTable dt = _nhanKhauBLL.TimKiemNhanKhau(tuKhoa, tuKhoa, null, null);
                dgvNhanKhau.DataSource = dt;
                FormatDataGridView();

                // Update title with search results count
                lblTitle.Text = $"QUẢN LÝ NHÂN KHẨU - Kết quả tìm kiếm: {dt.Rows.Count} nhân khẩu";

                Cursor = Cursors.Default;

                // Select first row if available
                if (dgvNhanKhau.Rows.Count > 0)
                {
                    dgvNhanKhau.Rows[0].Selected = true;
                    dgvNhanKhau.CurrentCell = dgvNhanKhau.Rows[0].Cells[0];
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanKhau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSua.Enabled = true;
                btnXoa.Enabled = true;

                // Load the selected row's data
                string maNhanKhau = dgvNhanKhau.Rows[e.RowIndex].Cells["MaNhanKhau"].Value.ToString();
                LoadNhanKhauToForm(maNhanKhau);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
                e.Handled = true;
            }
        }

        private void cbMaHoKhau_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Only perform this check when the form is in an active editing state 
                // and when "Chủ hộ" is selected
                if (!_isAdding && !_isEditing) return;

                if (cbQuanHeChuHo.SelectedItem != null &&
                    cbQuanHeChuHo.SelectedItem.ToString() == "Chủ hộ" &&
                    cbMaHoKhau.SelectedValue != null)
                {
                    // Kiểm tra xem hộ khẩu này đã có chủ hộ chưa
                    string maHoKhau = cbMaHoKhau.SelectedValue.ToString();
                    DataTable dt = _nhanKhauBLL.GetNhanKhauByMaHoKhau(maHoKhau);

                    bool foundExistingHead = false;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["QuanHeVoiChuHo"].ToString() == "Chủ hộ" &&
                            row["MaNhanKhau"].ToString() != txtMaNhanKhau.Text.Trim())
                        {
                            foundExistingHead = true;
                            break;
                        }
                    }

                    if (foundExistingHead)
                    {
                        MessageBox.Show("Hộ khẩu này đã có chủ hộ. Vui lòng chọn quan hệ khác hoặc chọn hộ khẩu khác!",
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        // Only change the relationship if we're in active editing mode
                        if (_isAdding || _isEditing)
                        {
                            cbQuanHeChuHo.SelectedIndex = 1; // Chọn "Vợ/Chồng" hoặc quan hệ khác
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra chủ hộ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbQuanHeChuHo_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // Only perform this check when the form is in an active editing state
                if (!_isAdding && !_isEditing) return;

                if (cbQuanHeChuHo.SelectedItem != null &&
                    cbQuanHeChuHo.SelectedItem.ToString() == "Chủ hộ" &&
                    cbMaHoKhau.SelectedValue != null)
                {
                    // Reuse the same logic from cbMaHoKhau_SelectedIndexChanged
                    string maHoKhau = cbMaHoKhau.SelectedValue.ToString();
                    DataTable dt = _nhanKhauBLL.GetNhanKhauByMaHoKhau(maHoKhau);

                    bool foundExistingHead = false;
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["QuanHeVoiChuHo"].ToString() == "Chủ hộ" &&
                            row["MaNhanKhau"].ToString() != txtMaNhanKhau.Text.Trim())
                        {
                            foundExistingHead = true;
                            break;
                        }
                    }

                    if (foundExistingHead)
                    {
                        MessageBox.Show("Hộ khẩu này đã có chủ hộ. Vui lòng chọn quan hệ khác hoặc chọn hộ khẩu khác!",
                            "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        // Only change the relationship if we're in active editing mode
                        if (_isAdding || _isEditing)
                        {
                            cbQuanHeChuHo.SelectedIndex = 1; // Chọn "Vợ/Chồng" hoặc quan hệ khác
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi kiểm tra chủ hộ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvNhanKhau_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
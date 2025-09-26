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
    public partial class HoKhauGUI : Form
    {
        private readonly HoKhauBLL _hoKhauBLL;
        private readonly NhanKhauBLL _nhanKhauBLL;
        private readonly PhuongBLL _phuongBLL;
        private readonly ToDanPhoBLL _toDanPhoBLL;

        private bool _isEditing = false;
        private bool _isAdding = false;
        private string _currentHoKhauId = null;
        private NguoiDung _currentUser;

        public HoKhauGUI(NguoiDung currentUser = null)
        {
            InitializeComponent();
            _hoKhauBLL = HoKhauBLL.Instance;
            _nhanKhauBLL = NhanKhauBLL.Instance;
            _phuongBLL = PhuongBLL.Instance;
            _toDanPhoBLL = ToDanPhoBLL.Instance;
            _currentUser = currentUser;

            // Add event handlers
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLuu.Click += btnLuu_Click;
            btnHuyBo.Click += btnHuyBo_Click;
            btnTimKiem.Click += btnTimKiem_Click;
            dgvHoKhau.CellClick += dgvHoKhau_CellClick;
            txtTimKiem.KeyPress += txtTimKiem_KeyPress;
            cbPhuong.SelectedIndexChanged += CbPhuong_SelectedIndexChanged;
        }

        private void HoKhauGUI_Load(object sender, EventArgs e)
        {
            try
            {
                // Set up user information in the form title if available
                if (_currentUser != null)
                {
                    this.Text = $"Quản lý Hộ khẩu - Người dùng: {_currentUser.HoTen} ({_currentUser.ChucVu})";
                }

                // Format DataGridView
                SetupDataGridView();

                // Khởi tạo DateTimePicker
                dtpNgayLapHoKhau.Value = DateTime.Now;
                dtpNgayChuyenDen.Value = DateTime.Now;
                dtpNgayChuyenDi.Value = DateTime.Now;

                // Load danh sách phường
                LoadPhuong();

                // Load danh sách hộ khẩu
                LoadDanhSachHoKhau();

                // Thiết lập trạng thái các điều khiển
                SetControlState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi khởi tạo form: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            // Set up DataGridView properties
            dgvHoKhau.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoKhau.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoKhau.MultiSelect = false;
            dgvHoKhau.ReadOnly = true;
            dgvHoKhau.AllowUserToAddRows = false;
            dgvHoKhau.AllowUserToDeleteRows = false;
            dgvHoKhau.AllowUserToResizeRows = false;
            dgvHoKhau.AlternatingRowsDefaultCellStyle.BackColor = Color.AliceBlue;
        }

        private void LoadPhuong()
        {
            try
            {
                DataTable dt = _phuongBLL.GetAllPhuong();
                cbPhuong.DisplayMember = "TenPhuong";
                cbPhuong.ValueMember = "MaPhuong";
                cbPhuong.DataSource = dt;

                // Select first item
                if (cbPhuong.Items.Count > 0)
                {
                    cbPhuong.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách phường: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbPhuong_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPhuong.SelectedValue != null && cbPhuong.SelectedValue is string maPhuong)
            {
                LoadToDanPho(maPhuong);
            }
        }

        private void LoadToDanPho(string maPhuong)
        {
            try
            {
                DataTable dt = _toDanPhoBLL.GetToDanPhoByMaPhuong(maPhuong);
                cbToDanPho.DisplayMember = "TenToDanPho";
                cbToDanPho.ValueMember = "MaToDanPho";
                cbToDanPho.DataSource = dt;

                // Select first item
                if (cbToDanPho.Items.Count > 0)
                {
                    cbToDanPho.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách tổ dân phố: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CbToDanPho_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Load danh sách nhân khẩu trong tổ dân phố đã chọn để chọn chủ hộ
            if (cbToDanPho.SelectedValue != null)
            {
                LoadNhanKhau();
            }
        }

        private void LoadNhanKhau()
        {
            try
            {
                // Get only people who are not already household heads elsewhere
                DataTable dt = _nhanKhauBLL.GetAllNhanKhau();

                // Add a new column to display full information
                dt.Columns.Add("ThongTinDayDu", typeof(string), "HoTen + ' - ' + CMND + ' - ' + CONVERT(varchar, NgaySinh, 103)");

                cbChuHo.DisplayMember = "ThongTinDayDu";
                cbChuHo.ValueMember = "MaNhanKhau";
                cbChuHo.DataSource = dt;

                // Select first item
                if (cbChuHo.Items.Count > 0)
                {
                    cbChuHo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhân khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachHoKhau()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                // Get household data
                DataTable dt = _hoKhauBLL.GetAllHoKhau();

                if (dt == null || dt.Rows.Count == 0)
                {
                    lblTitle.Text = "QUẢN LÝ HỘ KHẨU - Tổng số: 0 hộ khẩu";
                    Cursor = Cursors.Default;
                    return;
                }

                // Update UI with household count
                lblTitle.Text = $"QUẢN LÝ HỘ KHẨU - Tổng số: {dt.Rows.Count} hộ khẩu";

                // Assign data source to grid view
                dgvHoKhau.DataSource = dt;

                // Format grid view
                FormatDataGridView();

                // Select first row if available
                if (dgvHoKhau.Rows.Count > 0)
                {
                    dgvHoKhau.Rows[0].Selected = true;
                    dgvHoKhau.CurrentCell = dgvHoKhau.Rows[0].Cells[0];
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tải danh sách hộ khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridView()
        {
            if (dgvHoKhau.DataSource == null) return;

            // Đặt tiêu đề cột
            if (dgvHoKhau.Columns.Contains("MaHoKhau"))
                dgvHoKhau.Columns["MaHoKhau"].HeaderText = "Mã HK";

            if (dgvHoKhau.Columns.Contains("SoHoKhau"))
                dgvHoKhau.Columns["SoHoKhau"].HeaderText = "Số HK";

            if (dgvHoKhau.Columns.Contains("TenToDanPho"))
                dgvHoKhau.Columns["TenToDanPho"].HeaderText = "Tổ dân phố";

            if (dgvHoKhau.Columns.Contains("DiaChiThuongTru"))
                dgvHoKhau.Columns["DiaChiThuongTru"].HeaderText = "Địa chỉ";

            if (dgvHoKhau.Columns.Contains("ChuHo"))
                dgvHoKhau.Columns["ChuHo"].HeaderText = "Chủ hộ";

            if (dgvHoKhau.Columns.Contains("TenChuHo"))
                dgvHoKhau.Columns["TenChuHo"].HeaderText = "Tên chủ hộ";

            if (dgvHoKhau.Columns.Contains("NgayLapHoKhau"))
                dgvHoKhau.Columns["NgayLapHoKhau"].HeaderText = "Ngày lập";

            if (dgvHoKhau.Columns.Contains("NgayChuyenDen"))
                dgvHoKhau.Columns["NgayChuyenDen"].HeaderText = "Ngày chuyển đến";

            if (dgvHoKhau.Columns.Contains("NgayChuyenDi"))
                dgvHoKhau.Columns["NgayChuyenDi"].HeaderText = "Ngày chuyển đi";

            // Ẩn một số cột không cần thiết
            if (dgvHoKhau.Columns.Contains("LyDoChuyenDen"))
                dgvHoKhau.Columns["LyDoChuyenDen"].Visible = false;

            if (dgvHoKhau.Columns.Contains("LyDoChuyenDi"))
                dgvHoKhau.Columns["LyDoChuyenDi"].Visible = false;

            if (dgvHoKhau.Columns.Contains("NgayTao"))
                dgvHoKhau.Columns["NgayTao"].Visible = false;

            if (dgvHoKhau.Columns.Contains("TrangThai"))
                dgvHoKhau.Columns["TrangThai"].Visible = false;

            if (dgvHoKhau.Columns.Contains("MaToDanPho"))
                dgvHoKhau.Columns["MaToDanPho"].Visible = false;
        }

        private void SetControlState(bool enabled)
        {
            // Các điều khiển nhập liệu
            txtMaHoKhau.Enabled = enabled && _isAdding;
            txtSoHoKhau.Enabled = enabled;
            cbPhuong.Enabled = enabled;
            cbToDanPho.Enabled = enabled;
            txtDiaChi.Enabled = enabled;
            cbChuHo.Enabled = enabled;
            dtpNgayLapHoKhau.Enabled = enabled;
            dtpNgayChuyenDen.Enabled = enabled;
            dtpNgayChuyenDi.Enabled = enabled;
            txtLyDoChuyenDen.Enabled = enabled;
            txtLyDoChuyenDi.Enabled = enabled;

            // Các nút chức năng
            btnLuu.Visible = enabled;
            btnHuyBo.Visible = enabled;
            btnThem.Enabled = !enabled;
            btnSua.Enabled = !enabled && dgvHoKhau.SelectedRows.Count > 0;
            btnXoa.Enabled = !enabled && dgvHoKhau.SelectedRows.Count > 0;
            btnTimKiem.Enabled = !enabled;
            txtTimKiem.Enabled = !enabled;

            // Thiết lập trạng thái DataGridView
            dgvHoKhau.Enabled = !enabled;
        }

        private void ClearInputs()
        {
            txtMaHoKhau.Clear();
            txtSoHoKhau.Clear();
            if (cbPhuong.Items.Count > 0)
                cbPhuong.SelectedIndex = 0;
            txtDiaChi.Clear();
            if (cbChuHo.Items.Count > 0)
                cbChuHo.SelectedIndex = 0;
            dtpNgayLapHoKhau.Value = DateTime.Now;
            dtpNgayChuyenDen.Value = DateTime.Now;
            dtpNgayChuyenDi.Value = DateTime.Now;
            txtLyDoChuyenDen.Clear();
            txtLyDoChuyenDi.Clear();
        }

        private HoKhau GetHoKhauFromForm()
        {
            try
            {
                // Validate inputs before creating object
                if (string.IsNullOrWhiteSpace(txtMaHoKhau.Text))
                    throw new Exception("Mã hộ khẩu không được để trống!");

                if (string.IsNullOrWhiteSpace(txtSoHoKhau.Text))
                    throw new Exception("Số hộ khẩu không được để trống!");

                if (string.IsNullOrWhiteSpace(txtDiaChi.Text))
                    throw new Exception("Địa chỉ thường trú không được để trống!");

                if (cbToDanPho.SelectedValue == null)
                    throw new Exception("Vui lòng chọn tổ dân phố!");

                if (cbChuHo.SelectedValue == null)
                    throw new Exception("Vui lòng chọn chủ hộ!");

                return new HoKhau
                {
                    MaHoKhau = txtMaHoKhau.Text.Trim(),
                    SoHoKhau = txtSoHoKhau.Text.Trim(),
                    MaToDanPho = cbToDanPho.SelectedValue?.ToString(),
                    DiaChiThuongTru = txtDiaChi.Text.Trim(),
                    ChuHo = cbChuHo.SelectedValue?.ToString(),
                    NgayLapHoKhau = dtpNgayLapHoKhau.Value,
                    NgayChuyenDen = dtpNgayChuyenDen.Value,
                    NgayChuyenDi = dtpNgayChuyenDi.Value,
                    LyDoChuyenDen = txtLyDoChuyenDen.Text.Trim(),
                    LyDoChuyenDi = txtLyDoChuyenDi.Text.Trim(),
                    TrangThai = true,
                    NgayTao = DateTime.Now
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

            // Tạo mã hộ khẩu mới theo định dạng HK + Năm tháng ngày + số ngẫu nhiên 4 chữ số
            Random rd = new Random();
            txtMaHoKhau.Text = $"HK{DateTime.Now:yyMMdd}{rd.Next(1000, 9999)}";

            // Focus on the first input field
            txtSoHoKhau.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoKhau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hộ khẩu cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isAdding = false;
            _isEditing = true;

            try
            {
                // Get the household ID from selected row
                _currentHoKhauId = dgvHoKhau.SelectedRows[0].Cells["MaHoKhau"].Value.ToString();
                LoadHoKhauToForm(_currentHoKhauId);
                SetControlState(true);

                // Focus on the SoHoKhau field
                txtSoHoKhau.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hộ khẩu để sửa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadHoKhauToForm(string maHoKhau)
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                // Get household information
                HoKhau hoKhau = _hoKhauBLL.GetHoKhauByMa(maHoKhau);
                if (hoKhau == null)
                {
                    MessageBox.Show("Không tìm thấy thông tin hộ khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Cursor = Cursors.Default;
                    return;
                }

                // Fill form fields
                txtMaHoKhau.Text = hoKhau.MaHoKhau;
                txtSoHoKhau.Text = hoKhau.SoHoKhau;
                txtDiaChi.Text = hoKhau.DiaChiThuongTru;

                // Set dates
                dtpNgayLapHoKhau.Value = hoKhau.NgayLapHoKhau;
                dtpNgayChuyenDen.Value = hoKhau.NgayChuyenDen ?? DateTime.Now;
                dtpNgayChuyenDi.Value = hoKhau.NgayChuyenDi ?? DateTime.Now;

                // Set other fields
                txtLyDoChuyenDen.Text = hoKhau.LyDoChuyenDen ?? string.Empty;
                txtLyDoChuyenDi.Text = hoKhau.LyDoChuyenDi ?? string.Empty;

                // First need to select the appropriate Phuong
                if (hoKhau.ToDanPho != null && !string.IsNullOrEmpty(hoKhau.ToDanPho.MaPhuong))
                {
                    cbPhuong.SelectedValue = hoKhau.ToDanPho.MaPhuong;

                    // After loading ToDanPho based on selected Phuong, select the correct ToDanPho
                    cbToDanPho.SelectedValue = hoKhau.MaToDanPho;
                }

                // Select ChuHo
                cbChuHo.SelectedValue = hoKhau.ChuHo;

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tải thông tin hộ khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Get household data from form
                HoKhau hoKhau = GetHoKhauFromForm();
                if (hoKhau == null) return;

                Cursor = Cursors.WaitCursor;
                bool result;

                if (_isAdding)
                {
                    // Add new household
                    result = _hoKhauBLL.ThemHoKhau(hoKhau, _currentUser?.MaNguoiDung ?? "SYSTEM");
                    if (result)
                    {
                        // If successful, update the household reference for the selected head of household
                        _nhanKhauBLL.CapNhatNhanKhau(new NhanKhau
                        {
                            MaNhanKhau = hoKhau.ChuHo,
                            MaHoKhau = hoKhau.MaHoKhau,
                            QuanHeVoiChuHo = "Chủ hộ"
                        }, _currentUser?.MaNguoiDung ?? "SYSTEM");

                        MessageBox.Show("Thêm hộ khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Thêm hộ khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                }
                else
                {
                    // Update household
                    result = _hoKhauBLL.CapNhatHoKhau(hoKhau);
                    if (result)
                    {
                        MessageBox.Show("Cập nhật hộ khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Cập nhật hộ khẩu thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Cursor = Cursors.Default;
                        return;
                    }
                }

                // Reset state and reload data
                _isAdding = false;
                _isEditing = false;
                SetControlState(false);
                ClearInputs();
                LoadDanhSachHoKhau();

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
            // Cancel current operation
            _isAdding = false;
            _isEditing = false;
            SetControlState(false);
            ClearInputs();

            // If a row was selected before, reselect it
            if (!string.IsNullOrEmpty(_currentHoKhauId))
            {
                foreach (DataGridViewRow row in dgvHoKhau.Rows)
                {
                    if (row.Cells["MaHoKhau"].Value.ToString() == _currentHoKhauId)
                    {
                        row.Selected = true;
                        dgvHoKhau.CurrentCell = row.Cells[0];
                        LoadHoKhauToForm(_currentHoKhauId);
                        break;
                    }
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoKhau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hộ khẩu cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maHoKhau = dgvHoKhau.SelectedRows[0].Cells["MaHoKhau"].Value.ToString();
                string soHoKhau = dgvHoKhau.SelectedRows[0].Cells["SoHoKhau"].Value.ToString();

                // Check if household has members
                DataTable members = _nhanKhauBLL.GetNhanKhauByMaHoKhau(maHoKhau);
                if (members != null && members.Rows.Count > 0)
                {
                    MessageBox.Show($"Không thể xóa hộ khẩu này vì còn {members.Rows.Count} nhân khẩu đang cư trú trong hộ khẩu. Vui lòng di chuyển hoặc xóa các nhân khẩu trước.",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa hộ khẩu \"{soHoKhau}\"?",
                    "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Cursor = Cursors.WaitCursor;
                    bool success = _hoKhauBLL.XoaHoKhau(maHoKhau);

                    if (success)
                    {
                        MessageBox.Show("Xóa hộ khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDanhSachHoKhau();
                    }
                    else
                    {
                        MessageBox.Show("Xóa hộ khẩu thất bại! Có thể hộ khẩu này đang chứa nhân khẩu.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    Cursor = Cursors.Default;
                }
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi xóa hộ khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable dt;

                if (string.IsNullOrEmpty(tuKhoa))
                {
                    // If search term is empty, load all records
                    dt = _hoKhauBLL.GetAllHoKhau();
                    lblTitle.Text = $"QUẢN LÝ HỘ KHẨU - Tổng số: {dt.Rows.Count} hộ khẩu";
                }
                else
                {
                    // Search by household number or address
                    dt = _hoKhauBLL.TimKiemHoKhau(tuKhoa, tuKhoa, null, null);
                    lblTitle.Text = $"QUẢN LÝ HỘ KHẨU - Kết quả tìm kiếm \"{tuKhoa}\": {dt.Rows.Count} hộ khẩu";
                }

                dgvHoKhau.DataSource = dt;
                FormatDataGridView();

                // Select first row if available
                if (dgvHoKhau.Rows.Count > 0)
                {
                    dgvHoKhau.Rows[0].Selected = true;
                    dgvHoKhau.CurrentCell = dgvHoKhau.Rows[0].Cells[0];
                }
                else
                {
                    // Clear form fields if no results
                    ClearInputs();
                }

                Cursor = Cursors.Default;
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvHoKhau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && dgvHoKhau.Rows.Count > 0)
                {
                    // Enable edit and delete buttons
                    btnSua.Enabled = true;
                    btnXoa.Enabled = true;

                    // Get household ID from selected row
                    string maHoKhau = dgvHoKhau.Rows[e.RowIndex].Cells["MaHoKhau"].Value.ToString();
                    _currentHoKhauId = maHoKhau;

                    // Load household details to form
                    LoadHoKhauToForm(maHoKhau);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hộ khẩu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtTimKiem_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnTimKiem_Click(sender, e);
                e.Handled = true; // Prevent the beep sound
            }
        }

        // New feature: View household members
        private void XemThanhVienHoKhau()
        {
            if (dgvHoKhau.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hộ khẩu để xem danh sách thành viên!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string maHoKhau = dgvHoKhau.SelectedRows[0].Cells["MaHoKhau"].Value.ToString();
                string soHoKhau = dgvHoKhau.SelectedRows[0].Cells["SoHoKhau"].Value.ToString();

                // Get household members
                DataTable members = _nhanKhauBLL.GetNhanKhauByMaHoKhau(maHoKhau);

                if (members == null || members.Rows.Count == 0)
                {
                    MessageBox.Show($"Hộ khẩu {soHoKhau} không có thành viên nào!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Display members in a new form or dialog
                Form frmMembers = new Form();
                frmMembers.Text = $"Danh sách thành viên hộ khẩu {soHoKhau}";
                frmMembers.Size = new Size(800, 500);
                frmMembers.StartPosition = FormStartPosition.CenterParent;

                DataGridView dgvMembers = new DataGridView();
                dgvMembers.Dock = DockStyle.Fill;
                dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMembers.ReadOnly = true;
                dgvMembers.AllowUserToAddRows = false;
                dgvMembers.AllowUserToDeleteRows = false;
                dgvMembers.DataSource = members;

                frmMembers.Controls.Add(dgvMembers);
                frmMembers.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xem thành viên hộ khẩu: {ex.Message}",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Add a context menu to the DataGridView to provide more actions
        private void SetupContextMenu()
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem viewMembers = new ToolStripMenuItem("Xem thành viên hộ khẩu");
            viewMembers.Click += (sender, e) => XemThanhVienHoKhau();
            menu.Items.Add(viewMembers);

            ToolStripMenuItem editItem = new ToolStripMenuItem("Sửa hộ khẩu");
            editItem.Click += btnSua_Click;
            menu.Items.Add(editItem);

            ToolStripMenuItem deleteItem = new ToolStripMenuItem("Xóa hộ khẩu");
            deleteItem.Click += btnXoa_Click;
            menu.Items.Add(deleteItem);

            dgvHoKhau.ContextMenuStrip = menu;
        }
    }
}
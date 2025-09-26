namespace BTL_QuanLyNhanKhau.GUI
{
    partial class NhanKhauGUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelTop = new Panel();
            lblTitle = new Label();
            panelLeft = new Panel();
            cbTinhTrangCuTru = new ComboBox();
            lblTinhTrangCuTru = new Label();
            txtSoDienThoai = new TextBox();
            lblSoDienThoai = new Label();
            btnHuyBo = new Button();
            btnLuu = new Button();
            cbQuanHeChuHo = new ComboBox();
            lblQuanHeChuHo = new Label();
            cbMaHoKhau = new ComboBox();
            lblMaHoKhau = new Label();
            txtNgheNghiep = new TextBox();
            lblNgheNghiep = new Label();
            dtpNgayCapCMND = new DateTimePicker();
            lblNgayCapCMND = new Label();
            txtCMND = new TextBox();
            lblCMND = new Label();
            txtQuocTich = new TextBox();
            lblQuocTich = new Label();
            txtDanToc = new TextBox();
            lblDanToc = new Label();
            txtNoiSinh = new TextBox();
            lblNoiSinh = new Label();
            cbGioiTinh = new ComboBox();
            lblGioiTinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblNgaySinh = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            txtMaNhanKhau = new TextBox();
            lblMaNhanKhau = new Label();
            panelSearch = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            panelMain = new Panel();
            dgvNhanKhau = new DataGridView();
            panelBottom = new Panel();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            panelSearch.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanKhau).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(0, 150, 136);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(4);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1500, 75);
            panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 18);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(318, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÂN KHẨU";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(241, 241, 241);
            panelLeft.Controls.Add(cbTinhTrangCuTru);
            panelLeft.Controls.Add(lblTinhTrangCuTru);
            panelLeft.Controls.Add(txtSoDienThoai);
            panelLeft.Controls.Add(lblSoDienThoai);
            panelLeft.Controls.Add(btnHuyBo);
            panelLeft.Controls.Add(btnLuu);
            panelLeft.Controls.Add(cbQuanHeChuHo);
            panelLeft.Controls.Add(lblQuanHeChuHo);
            panelLeft.Controls.Add(cbMaHoKhau);
            panelLeft.Controls.Add(lblMaHoKhau);
            panelLeft.Controls.Add(txtNgheNghiep);
            panelLeft.Controls.Add(lblNgheNghiep);
            panelLeft.Controls.Add(dtpNgayCapCMND);
            panelLeft.Controls.Add(lblNgayCapCMND);
            panelLeft.Controls.Add(txtCMND);
            panelLeft.Controls.Add(lblCMND);
            panelLeft.Controls.Add(txtQuocTich);
            panelLeft.Controls.Add(lblQuocTich);
            panelLeft.Controls.Add(txtDanToc);
            panelLeft.Controls.Add(lblDanToc);
            panelLeft.Controls.Add(txtNoiSinh);
            panelLeft.Controls.Add(lblNoiSinh);
            panelLeft.Controls.Add(cbGioiTinh);
            panelLeft.Controls.Add(lblGioiTinh);
            panelLeft.Controls.Add(dtpNgaySinh);
            panelLeft.Controls.Add(lblNgaySinh);
            panelLeft.Controls.Add(txtHoTen);
            panelLeft.Controls.Add(lblHoTen);
            panelLeft.Controls.Add(txtMaNhanKhau);
            panelLeft.Controls.Add(lblMaNhanKhau);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 75);
            panelLeft.Margin = new Padding(4);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(500, 800);
            panelLeft.TabIndex = 1;
            // 
            // cbTinhTrangCuTru
            // 
            cbTinhTrangCuTru.Font = new Font("Segoe UI", 10F);
            cbTinhTrangCuTru.FormattingEnabled = true;
            cbTinhTrangCuTru.Location = new Point(185, 600);
            cbTinhTrangCuTru.Margin = new Padding(4);
            cbTinhTrangCuTru.Name = "cbTinhTrangCuTru";
            cbTinhTrangCuTru.Size = new Size(285, 36);
            cbTinhTrangCuTru.TabIndex = 14;
            // 
            // lblTinhTrangCuTru
            // 
            lblTinhTrangCuTru.AutoSize = true;
            lblTinhTrangCuTru.Font = new Font("Segoe UI", 10F);
            lblTinhTrangCuTru.Location = new Point(20, 600);
            lblTinhTrangCuTru.Margin = new Padding(4, 0, 4, 0);
            lblTinhTrangCuTru.Name = "lblTinhTrangCuTru";
            lblTinhTrangCuTru.Size = new Size(161, 28);
            lblTinhTrangCuTru.TabIndex = 29;
            lblTinhTrangCuTru.Text = "Tình trạng cư trú:";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Font = new Font("Segoe UI", 10F);
            txtSoDienThoai.Location = new Point(185, 550);
            txtSoDienThoai.Margin = new Padding(4);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(285, 34);
            txtSoDienThoai.TabIndex = 13;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Font = new Font("Segoe UI", 10F);
            lblSoDienThoai.Location = new Point(20, 550);
            lblSoDienThoai.Margin = new Padding(4, 0, 4, 0);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(132, 28);
            lblSoDienThoai.TabIndex = 27;
            lblSoDienThoai.Text = "Số điện thoại:";
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.FromArgb(255, 192, 192);
            btnHuyBo.FlatAppearance.BorderSize = 0;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuyBo.Location = new Point(250, 700);
            btnHuyBo.Margin = new Padding(4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(220, 50);
            btnHuyBo.TabIndex = 16;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(0, 150, 136);
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(20, 700);
            btnLuu.Margin = new Padding(4);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(220, 50);
            btnLuu.TabIndex = 15;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // cbQuanHeChuHo
            // 
            cbQuanHeChuHo.Font = new Font("Segoe UI", 10F);
            cbQuanHeChuHo.FormattingEnabled = true;
            cbQuanHeChuHo.Location = new Point(185, 500);
            cbQuanHeChuHo.Margin = new Padding(4);
            cbQuanHeChuHo.Name = "cbQuanHeChuHo";
            cbQuanHeChuHo.Size = new Size(285, 36);
            cbQuanHeChuHo.TabIndex = 12;
            cbQuanHeChuHo.SelectedIndexChanged += cbQuanHeChuHo_SelectedIndexChanged;
            // 
            // lblQuanHeChuHo
            // 
            lblQuanHeChuHo.AutoSize = true;
            lblQuanHeChuHo.Font = new Font("Segoe UI", 10F);
            lblQuanHeChuHo.Location = new Point(20, 500);
            lblQuanHeChuHo.Margin = new Padding(4, 0, 4, 0);
            lblQuanHeChuHo.Name = "lblQuanHeChuHo";
            lblQuanHeChuHo.Size = new Size(153, 28);
            lblQuanHeChuHo.TabIndex = 23;
            lblQuanHeChuHo.Text = "Quan hệ chủ hộ:";
            // 
            // cbMaHoKhau
            // 
            cbMaHoKhau.Font = new Font("Segoe UI", 10F);
            cbMaHoKhau.FormattingEnabled = true;
            cbMaHoKhau.Location = new Point(185, 450);
            cbMaHoKhau.Margin = new Padding(4);
            cbMaHoKhau.Name = "cbMaHoKhau";
            cbMaHoKhau.Size = new Size(285, 36);
            cbMaHoKhau.TabIndex = 11;
            cbMaHoKhau.SelectedIndexChanged += cbMaHoKhau_SelectedIndexChanged;
            // 
            // lblMaHoKhau
            // 
            lblMaHoKhau.AutoSize = true;
            lblMaHoKhau.Font = new Font("Segoe UI", 10F);
            lblMaHoKhau.Location = new Point(20, 450);
            lblMaHoKhau.Margin = new Padding(4, 0, 4, 0);
            lblMaHoKhau.Name = "lblMaHoKhau";
            lblMaHoKhau.Size = new Size(89, 28);
            lblMaHoKhau.TabIndex = 21;
            lblMaHoKhau.Text = "Hộ khẩu:";
            // 
            // txtNgheNghiep
            // 
            txtNgheNghiep.Font = new Font("Segoe UI", 10F);
            txtNgheNghiep.Location = new Point(185, 400);
            txtNgheNghiep.Margin = new Padding(4);
            txtNgheNghiep.Name = "txtNgheNghiep";
            txtNgheNghiep.Size = new Size(285, 34);
            txtNgheNghiep.TabIndex = 10;
            // 
            // lblNgheNghiep
            // 
            lblNgheNghiep.AutoSize = true;
            lblNgheNghiep.Font = new Font("Segoe UI", 10F);
            lblNgheNghiep.Location = new Point(20, 400);
            lblNgheNghiep.Margin = new Padding(4, 0, 4, 0);
            lblNgheNghiep.Name = "lblNgheNghiep";
            lblNgheNghiep.Size = new Size(130, 28);
            lblNgheNghiep.TabIndex = 19;
            lblNgheNghiep.Text = "Nghề nghiệp:";
            // 
            // dtpNgayCapCMND
            // 
            dtpNgayCapCMND.Font = new Font("Segoe UI", 10F);
            dtpNgayCapCMND.Format = DateTimePickerFormat.Short;
            dtpNgayCapCMND.Location = new Point(185, 350);
            dtpNgayCapCMND.Margin = new Padding(4);
            dtpNgayCapCMND.Name = "dtpNgayCapCMND";
            dtpNgayCapCMND.Size = new Size(285, 34);
            dtpNgayCapCMND.TabIndex = 9;
            // 
            // lblNgayCapCMND
            // 
            lblNgayCapCMND.AutoSize = true;
            lblNgayCapCMND.Font = new Font("Segoe UI", 10F);
            lblNgayCapCMND.Location = new Point(20, 350);
            lblNgayCapCMND.Margin = new Padding(4, 0, 4, 0);
            lblNgayCapCMND.Name = "lblNgayCapCMND";
            lblNgayCapCMND.Size = new Size(152, 28);
            lblNgayCapCMND.TabIndex = 17;
            lblNgayCapCMND.Text = "Ngày cấp CCCD:";
            // 
            // txtCMND
            // 
            txtCMND.Font = new Font("Segoe UI", 10F);
            txtCMND.Location = new Point(185, 300);
            txtCMND.Margin = new Padding(4);
            txtCMND.Name = "txtCMND";
            txtCMND.Size = new Size(285, 34);
            txtCMND.TabIndex = 8;
            // 
            // lblCMND
            // 
            lblCMND.AutoSize = true;
            lblCMND.Font = new Font("Segoe UI", 10F);
            lblCMND.Location = new Point(20, 300);
            lblCMND.Margin = new Padding(4, 0, 4, 0);
            lblCMND.Name = "lblCMND";
            lblCMND.Size = new Size(131, 28);
            lblCMND.TabIndex = 15;
            lblCMND.Text = "CMND/CCCD:";
            // 
            // txtQuocTich
            // 
            txtQuocTich.Font = new Font("Segoe UI", 10F);
            txtQuocTich.Location = new Point(185, 250);
            txtQuocTich.Margin = new Padding(4);
            txtQuocTich.Name = "txtQuocTich";
            txtQuocTich.Size = new Size(285, 34);
            txtQuocTich.TabIndex = 7;
            // 
            // lblQuocTich
            // 
            lblQuocTich.AutoSize = true;
            lblQuocTich.Font = new Font("Segoe UI", 10F);
            lblQuocTich.Location = new Point(20, 250);
            lblQuocTich.Margin = new Padding(4, 0, 4, 0);
            lblQuocTich.Name = "lblQuocTich";
            lblQuocTich.Size = new Size(100, 28);
            lblQuocTich.TabIndex = 13;
            lblQuocTich.Text = "Quốc tịch:";
            // 
            // txtDanToc
            // 
            txtDanToc.Font = new Font("Segoe UI", 10F);
            txtDanToc.Location = new Point(185, 200);
            txtDanToc.Margin = new Padding(4);
            txtDanToc.Name = "txtDanToc";
            txtDanToc.Size = new Size(285, 34);
            txtDanToc.TabIndex = 6;
            // 
            // lblDanToc
            // 
            lblDanToc.AutoSize = true;
            lblDanToc.Font = new Font("Segoe UI", 10F);
            lblDanToc.Location = new Point(20, 200);
            lblDanToc.Margin = new Padding(4, 0, 4, 0);
            lblDanToc.Name = "lblDanToc";
            lblDanToc.Size = new Size(84, 28);
            lblDanToc.TabIndex = 11;
            lblDanToc.Text = "Dân tộc:";
            // 
            // txtNoiSinh
            // 
            txtNoiSinh.Font = new Font("Segoe UI", 10F);
            txtNoiSinh.Location = new Point(185, 150);
            txtNoiSinh.Margin = new Padding(4);
            txtNoiSinh.Name = "txtNoiSinh";
            txtNoiSinh.Size = new Size(285, 34);
            txtNoiSinh.TabIndex = 5;
            // 
            // lblNoiSinh
            // 
            lblNoiSinh.AutoSize = true;
            lblNoiSinh.Font = new Font("Segoe UI", 10F);
            lblNoiSinh.Location = new Point(20, 150);
            lblNoiSinh.Margin = new Padding(4, 0, 4, 0);
            lblNoiSinh.Name = "lblNoiSinh";
            lblNoiSinh.Size = new Size(88, 28);
            lblNoiSinh.TabIndex = 9;
            lblNoiSinh.Text = "Nơi sinh:";
            // 
            // cbGioiTinh
            // 
            cbGioiTinh.Font = new Font("Segoe UI", 10F);
            cbGioiTinh.FormattingEnabled = true;
            cbGioiTinh.Location = new Point(185, 100);
            cbGioiTinh.Margin = new Padding(4);
            cbGioiTinh.Name = "cbGioiTinh";
            cbGioiTinh.Size = new Size(285, 36);
            cbGioiTinh.TabIndex = 4;
            // 
            // lblGioiTinh
            // 
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Font = new Font("Segoe UI", 10F);
            lblGioiTinh.Location = new Point(20, 100);
            lblGioiTinh.Margin = new Padding(4, 0, 4, 0);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Size = new Size(91, 28);
            lblGioiTinh.TabIndex = 7;
            lblGioiTinh.Text = "Giới tính:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Font = new Font("Segoe UI", 10F);
            dtpNgaySinh.Format = DateTimePickerFormat.Short;
            dtpNgaySinh.Location = new Point(185, 50);
            dtpNgaySinh.Margin = new Padding(4);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(285, 34);
            dtpNgaySinh.TabIndex = 3;
            // 
            // lblNgaySinh
            // 
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 10F);
            lblNgaySinh.Location = new Point(20, 50);
            lblNgaySinh.Margin = new Padding(4, 0, 4, 0);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(103, 28);
            lblNgaySinh.TabIndex = 5;
            lblNgaySinh.Text = "Ngày sinh:";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 10F);
            txtHoTen.Location = new Point(185, 0);
            txtHoTen.Margin = new Padding(4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(285, 34);
            txtHoTen.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Font = new Font("Segoe UI", 10F);
            lblHoTen.Location = new Point(20, 0);
            lblHoTen.Margin = new Padding(4, 0, 4, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(75, 28);
            lblHoTen.TabIndex = 3;
            lblHoTen.Text = "Họ tên:";
            // 
            // txtMaNhanKhau
            // 
            txtMaNhanKhau.Enabled = false;
            txtMaNhanKhau.Font = new Font("Segoe UI", 10F);
            txtMaNhanKhau.Location = new Point(185, 650);
            txtMaNhanKhau.Margin = new Padding(4);
            txtMaNhanKhau.Name = "txtMaNhanKhau";
            txtMaNhanKhau.Size = new Size(285, 34);
            txtMaNhanKhau.TabIndex = 1;
            // 
            // lblMaNhanKhau
            // 
            lblMaNhanKhau.AutoSize = true;
            lblMaNhanKhau.Font = new Font("Segoe UI", 10F);
            lblMaNhanKhau.Location = new Point(20, 650);
            lblMaNhanKhau.Margin = new Padding(4, 0, 4, 0);
            lblMaNhanKhau.Name = "lblMaNhanKhau";
            lblMaNhanKhau.Size = new Size(139, 28);
            lblMaNhanKhau.TabIndex = 1;
            lblMaNhanKhau.Text = "Mã nhân khẩu:";
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.WhiteSmoke;
            panelSearch.Controls.Add(btnTimKiem);
            panelSearch.Controls.Add(txtTimKiem);
            panelSearch.Controls.Add(lblTimKiem);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(500, 75);
            panelSearch.Margin = new Padding(4);
            panelSearch.Name = "panelSearch";
            panelSearch.Size = new Size(1000, 60);
            panelSearch.TabIndex = 2;
            // 
            // btnTimKiem
            // 
            btnTimKiem.BackColor = Color.FromArgb(0, 150, 136);
            btnTimKiem.FlatAppearance.BorderSize = 0;
            btnTimKiem.FlatStyle = FlatStyle.Flat;
            btnTimKiem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.Location = new Point(739, 10);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(125, 40);
            btnTimKiem.TabIndex = 17;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(211, 13);
            txtTimKiem.Margin = new Padding(4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(520, 34);
            txtTimKiem.TabIndex = 18;
            txtTimKiem.TextChanged += txtTimKiem_TextChanged;
            txtTimKiem.KeyPress += txtTimKiem_KeyPress;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 10F);
            lblTimKiem.Location = new Point(20, 15);
            lblTimKiem.Margin = new Padding(4, 0, 4, 0);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(190, 28);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm nhân khẩu:";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dgvNhanKhau);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(500, 135);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(1000, 680);
            panelMain.TabIndex = 3;
            // 
            // dgvNhanKhau
            // 
            dgvNhanKhau.AllowUserToAddRows = false;
            dgvNhanKhau.AllowUserToDeleteRows = false;
            dgvNhanKhau.BackgroundColor = Color.White;
            dgvNhanKhau.ColumnHeadersHeight = 34;
            dgvNhanKhau.Dock = DockStyle.Fill;
            dgvNhanKhau.Location = new Point(20, 20);
            dgvNhanKhau.Margin = new Padding(4);
            dgvNhanKhau.Name = "dgvNhanKhau";
            dgvNhanKhau.ReadOnly = true;
            dgvNhanKhau.RowHeadersWidth = 62;
            dgvNhanKhau.RowTemplate.Height = 25;
            dgvNhanKhau.Size = new Size(960, 640);
            dgvNhanKhau.TabIndex = 19;
            dgvNhanKhau.CellClick += dgvNhanKhau_CellClick;
            // 
            // panelBottom
            // 
            panelBottom.BackColor = Color.WhiteSmoke;
            panelBottom.Controls.Add(btnXoa);
            panelBottom.Controls.Add(btnSua);
            panelBottom.Controls.Add(btnThem);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(500, 815);
            panelBottom.Margin = new Padding(4);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1000, 60);
            panelBottom.TabIndex = 4;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.FromArgb(255, 80, 80);
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnXoa.ForeColor = Color.White;
            btnXoa.Location = new Point(870, 10);
            btnXoa.Margin = new Padding(4);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 40);
            btnXoa.TabIndex = 22;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.BackColor = Color.FromArgb(255, 193, 7);
            btnSua.FlatAppearance.BorderSize = 0;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSua.ForeColor = Color.White;
            btnSua.Location = new Point(750, 10);
            btnSua.Margin = new Padding(4);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 40);
            btnSua.TabIndex = 21;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.FromArgb(0, 150, 136);
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnThem.ForeColor = Color.White;
            btnThem.Location = new Point(630, 10);
            btnThem.Margin = new Padding(4);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 20;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // NhanKhauGUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 875);
            Controls.Add(panelMain);
            Controls.Add(panelBottom);
            Controls.Add(panelSearch);
            Controls.Add(panelLeft);
            Controls.Add(panelTop);
            Margin = new Padding(4);
            Name = "NhanKhauGUI";
            Text = "Quản lý Nhân khẩu";
            Load += NhanKhauGUI_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhanKhau).EndInit();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.TextBox txtMaNhanKhau;
        private System.Windows.Forms.Label lblMaNhanKhau;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.ComboBox cbGioiTinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.TextBox txtNoiSinh;
        private System.Windows.Forms.Label lblNoiSinh;
        private System.Windows.Forms.TextBox txtDanToc;
        private System.Windows.Forms.Label lblDanToc;
        private System.Windows.Forms.TextBox txtQuocTich;
        private System.Windows.Forms.Label lblQuocTich;
        private System.Windows.Forms.TextBox txtCMND;
        private System.Windows.Forms.Label lblCMND;
        private System.Windows.Forms.DateTimePicker dtpNgayCapCMND;
        private System.Windows.Forms.Label lblNgayCapCMND;
        private System.Windows.Forms.TextBox txtNgheNghiep;
        private System.Windows.Forms.Label lblNgheNghiep;
        private System.Windows.Forms.ComboBox cbMaHoKhau;
        private System.Windows.Forms.Label lblMaHoKhau;
        private System.Windows.Forms.ComboBox cbQuanHeChuHo;
        private System.Windows.Forms.Label lblQuanHeChuHo;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnHuyBo;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.DataGridView dgvNhanKhau;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.ComboBox cbTinhTrangCuTru;
        private System.Windows.Forms.Label lblTinhTrangCuTru;
    }
}
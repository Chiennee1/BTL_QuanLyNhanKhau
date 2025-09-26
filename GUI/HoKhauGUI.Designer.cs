namespace BTL_QuanLyNhanKhau.GUI
{
    partial class HoKhauGUI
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
            btnHuyBo = new Button();
            btnLuu = new Button();
            txtLyDoChuyenDi = new TextBox();
            lblLyDoChuyenDi = new Label();
            txtLyDoChuyenDen = new TextBox();
            lblLyDoChuyenDen = new Label();
            dtpNgayChuyenDi = new DateTimePicker();
            lblNgayChuyenDi = new Label();
            dtpNgayChuyenDen = new DateTimePicker();
            lblNgayChuyenDen = new Label();
            dtpNgayLapHoKhau = new DateTimePicker();
            lblNgayLapHoKhau = new Label();
            cbChuHo = new ComboBox();
            lblChuHo = new Label();
            txtDiaChi = new TextBox();
            lblDiaChi = new Label();
            cbToDanPho = new ComboBox();
            lblToDanPho = new Label();
            cbPhuong = new ComboBox();
            lblPhuong = new Label();
            txtSoHoKhau = new TextBox();
            lblSoHoKhau = new Label();
            txtMaHoKhau = new TextBox();
            lblMaHoKhau = new Label();
            panelSearch = new Panel();
            btnTimKiem = new Button();
            txtTimKiem = new TextBox();
            lblTimKiem = new Label();
            panelMain = new Panel();
            dgvHoKhau = new DataGridView();
            panelBottom = new Panel();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            panelSearch.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoKhau).BeginInit();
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
            lblTitle.Size = new Size(275, 38);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ HỘ KHẨU";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.FromArgb(241, 241, 241);
            panelLeft.Controls.Add(btnHuyBo);
            panelLeft.Controls.Add(btnLuu);
            panelLeft.Controls.Add(txtLyDoChuyenDi);
            panelLeft.Controls.Add(lblLyDoChuyenDi);
            panelLeft.Controls.Add(txtLyDoChuyenDen);
            panelLeft.Controls.Add(lblLyDoChuyenDen);
            panelLeft.Controls.Add(dtpNgayChuyenDi);
            panelLeft.Controls.Add(lblNgayChuyenDi);
            panelLeft.Controls.Add(dtpNgayChuyenDen);
            panelLeft.Controls.Add(lblNgayChuyenDen);
            panelLeft.Controls.Add(dtpNgayLapHoKhau);
            panelLeft.Controls.Add(lblNgayLapHoKhau);
            panelLeft.Controls.Add(cbChuHo);
            panelLeft.Controls.Add(lblChuHo);
            panelLeft.Controls.Add(txtDiaChi);
            panelLeft.Controls.Add(lblDiaChi);
            panelLeft.Controls.Add(cbToDanPho);
            panelLeft.Controls.Add(lblToDanPho);
            panelLeft.Controls.Add(cbPhuong);
            panelLeft.Controls.Add(lblPhuong);
            panelLeft.Controls.Add(txtSoHoKhau);
            panelLeft.Controls.Add(lblSoHoKhau);
            panelLeft.Controls.Add(txtMaHoKhau);
            panelLeft.Controls.Add(lblMaHoKhau);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 75);
            panelLeft.Margin = new Padding(4);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(500, 800);
            panelLeft.TabIndex = 1;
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
            btnHuyBo.TabIndex = 23;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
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
            btnLuu.TabIndex = 22;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            // 
            // txtLyDoChuyenDi
            // 
            txtLyDoChuyenDi.Font = new Font("Segoe UI", 10F);
            txtLyDoChuyenDi.Location = new Point(185, 590);
            txtLyDoChuyenDi.Margin = new Padding(4);
            txtLyDoChuyenDi.Multiline = true;
            txtLyDoChuyenDi.Name = "txtLyDoChuyenDi";
            txtLyDoChuyenDi.Size = new Size(285, 80);
            txtLyDoChuyenDi.TabIndex = 21;
            // 
            // lblLyDoChuyenDi
            // 
            lblLyDoChuyenDi.AutoSize = true;
            lblLyDoChuyenDi.Font = new Font("Segoe UI", 10F);
            lblLyDoChuyenDi.Location = new Point(20, 590);
            lblLyDoChuyenDi.Margin = new Padding(4, 0, 4, 0);
            lblLyDoChuyenDi.Name = "lblLyDoChuyenDi";
            lblLyDoChuyenDi.Size = new Size(152, 28);
            lblLyDoChuyenDi.TabIndex = 20;
            lblLyDoChuyenDi.Text = "Lý do chuyển đi:";
            // 
            // txtLyDoChuyenDen
            // 
            txtLyDoChuyenDen.Font = new Font("Segoe UI", 10F);
            txtLyDoChuyenDen.Location = new Point(185, 500);
            txtLyDoChuyenDen.Margin = new Padding(4);
            txtLyDoChuyenDen.Multiline = true;
            txtLyDoChuyenDen.Name = "txtLyDoChuyenDen";
            txtLyDoChuyenDen.Size = new Size(285, 80);
            txtLyDoChuyenDen.TabIndex = 19;
            // 
            // lblLyDoChuyenDen
            // 
            lblLyDoChuyenDen.AutoSize = true;
            lblLyDoChuyenDen.Font = new Font("Segoe UI", 10F);
            lblLyDoChuyenDen.Location = new Point(20, 500);
            lblLyDoChuyenDen.Margin = new Padding(4, 0, 4, 0);
            lblLyDoChuyenDen.Name = "lblLyDoChuyenDen";
            lblLyDoChuyenDen.Size = new Size(168, 28);
            lblLyDoChuyenDen.TabIndex = 18;
            lblLyDoChuyenDen.Text = "Lý do chuyển đến:";
            // 
            // dtpNgayChuyenDi
            // 
            dtpNgayChuyenDi.Font = new Font("Segoe UI", 10F);
            dtpNgayChuyenDi.Format = DateTimePickerFormat.Short;
            dtpNgayChuyenDi.Location = new Point(185, 450);
            dtpNgayChuyenDi.Margin = new Padding(4);
            dtpNgayChuyenDi.Name = "dtpNgayChuyenDi";
            dtpNgayChuyenDi.Size = new Size(285, 34);
            dtpNgayChuyenDi.TabIndex = 17;
            // 
            // lblNgayChuyenDi
            // 
            lblNgayChuyenDi.AutoSize = true;
            lblNgayChuyenDi.Font = new Font("Segoe UI", 10F);
            lblNgayChuyenDi.Location = new Point(20, 450);
            lblNgayChuyenDi.Margin = new Padding(4, 0, 4, 0);
            lblNgayChuyenDi.Name = "lblNgayChuyenDi";
            lblNgayChuyenDi.Size = new Size(152, 28);
            lblNgayChuyenDi.TabIndex = 16;
            lblNgayChuyenDi.Text = "Ngày chuyển đi:";
            // 
            // dtpNgayChuyenDen
            // 
            dtpNgayChuyenDen.Font = new Font("Segoe UI", 10F);
            dtpNgayChuyenDen.Format = DateTimePickerFormat.Short;
            dtpNgayChuyenDen.Location = new Point(185, 400);
            dtpNgayChuyenDen.Margin = new Padding(4);
            dtpNgayChuyenDen.Name = "dtpNgayChuyenDen";
            dtpNgayChuyenDen.Size = new Size(285, 34);
            dtpNgayChuyenDen.TabIndex = 15;
            // 
            // lblNgayChuyenDen
            // 
            lblNgayChuyenDen.AutoSize = true;
            lblNgayChuyenDen.Font = new Font("Segoe UI", 10F);
            lblNgayChuyenDen.Location = new Point(20, 400);
            lblNgayChuyenDen.Margin = new Padding(4, 0, 4, 0);
            lblNgayChuyenDen.Name = "lblNgayChuyenDen";
            lblNgayChuyenDen.Size = new Size(168, 28);
            lblNgayChuyenDen.TabIndex = 14;
            lblNgayChuyenDen.Text = "Ngày chuyển đến:";
            // 
            // dtpNgayLapHoKhau
            // 
            dtpNgayLapHoKhau.Font = new Font("Segoe UI", 10F);
            dtpNgayLapHoKhau.Format = DateTimePickerFormat.Short;
            dtpNgayLapHoKhau.Location = new Point(185, 350);
            dtpNgayLapHoKhau.Margin = new Padding(4);
            dtpNgayLapHoKhau.Name = "dtpNgayLapHoKhau";
            dtpNgayLapHoKhau.Size = new Size(285, 34);
            dtpNgayLapHoKhau.TabIndex = 13;
            // 
            // lblNgayLapHoKhau
            // 
            lblNgayLapHoKhau.AutoSize = true;
            lblNgayLapHoKhau.Font = new Font("Segoe UI", 10F);
            lblNgayLapHoKhau.Location = new Point(20, 350);
            lblNgayLapHoKhau.Margin = new Padding(4, 0, 4, 0);
            lblNgayLapHoKhau.Name = "lblNgayLapHoKhau";
            lblNgayLapHoKhau.Size = new Size(170, 28);
            lblNgayLapHoKhau.TabIndex = 12;
            lblNgayLapHoKhau.Text = "Ngày lập hộ khẩu:";
            // 
            // cbChuHo
            // 
            cbChuHo.Font = new Font("Segoe UI", 10F);
            cbChuHo.FormattingEnabled = true;
            cbChuHo.Location = new Point(185, 300);
            cbChuHo.Margin = new Padding(4);
            cbChuHo.Name = "cbChuHo";
            cbChuHo.Size = new Size(285, 36);
            cbChuHo.TabIndex = 11;
            // 
            // lblChuHo
            // 
            lblChuHo.AutoSize = true;
            lblChuHo.Font = new Font("Segoe UI", 10F);
            lblChuHo.Location = new Point(20, 300);
            lblChuHo.Margin = new Padding(4, 0, 4, 0);
            lblChuHo.Name = "lblChuHo";
            lblChuHo.Size = new Size(78, 28);
            lblChuHo.TabIndex = 10;
            lblChuHo.Text = "Chủ hộ:";
            // 
            // txtDiaChi
            // 
            txtDiaChi.Font = new Font("Segoe UI", 10F);
            txtDiaChi.Location = new Point(185, 250);
            txtDiaChi.Margin = new Padding(4);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(285, 34);
            txtDiaChi.TabIndex = 9;
            // 
            // lblDiaChi
            // 
            lblDiaChi.AutoSize = true;
            lblDiaChi.Font = new Font("Segoe UI", 10F);
            lblDiaChi.Location = new Point(20, 250);
            lblDiaChi.Margin = new Padding(4, 0, 4, 0);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(75, 28);
            lblDiaChi.TabIndex = 8;
            lblDiaChi.Text = "Địa chỉ:";
            // 
            // cbToDanPho
            // 
            cbToDanPho.Font = new Font("Segoe UI", 10F);
            cbToDanPho.FormattingEnabled = true;
            cbToDanPho.Location = new Point(185, 200);
            cbToDanPho.Margin = new Padding(4);
            cbToDanPho.Name = "cbToDanPho";
            cbToDanPho.Size = new Size(285, 36);
            cbToDanPho.TabIndex = 7;
            // 
            // lblToDanPho
            // 
            lblToDanPho.AutoSize = true;
            lblToDanPho.Font = new Font("Segoe UI", 10F);
            lblToDanPho.Location = new Point(20, 200);
            lblToDanPho.Margin = new Padding(4, 0, 4, 0);
            lblToDanPho.Name = "lblToDanPho";
            lblToDanPho.Size = new Size(116, 28);
            lblToDanPho.TabIndex = 6;
            lblToDanPho.Text = "Tổ dân phố:";
            // 
            // cbPhuong
            // 
            cbPhuong.Font = new Font("Segoe UI", 10F);
            cbPhuong.FormattingEnabled = true;
            cbPhuong.Location = new Point(185, 150);
            cbPhuong.Margin = new Padding(4);
            cbPhuong.Name = "cbPhuong";
            cbPhuong.Size = new Size(285, 36);
            cbPhuong.TabIndex = 5;
            // 
            // lblPhuong
            // 
            lblPhuong.AutoSize = true;
            lblPhuong.Font = new Font("Segoe UI", 10F);
            lblPhuong.Location = new Point(20, 150);
            lblPhuong.Margin = new Padding(4, 0, 4, 0);
            lblPhuong.Name = "lblPhuong";
            lblPhuong.Size = new Size(85, 28);
            lblPhuong.TabIndex = 4;
            lblPhuong.Text = "Phường:";
            // 
            // txtSoHoKhau
            // 
            txtSoHoKhau.Font = new Font("Segoe UI", 10F);
            txtSoHoKhau.Location = new Point(185, 100);
            txtSoHoKhau.Margin = new Padding(4);
            txtSoHoKhau.Name = "txtSoHoKhau";
            txtSoHoKhau.Size = new Size(285, 34);
            txtSoHoKhau.TabIndex = 3;
            // 
            // lblSoHoKhau
            // 
            lblSoHoKhau.AutoSize = true;
            lblSoHoKhau.Font = new Font("Segoe UI", 10F);
            lblSoHoKhau.Location = new Point(20, 100);
            lblSoHoKhau.Margin = new Padding(4, 0, 4, 0);
            lblSoHoKhau.Name = "lblSoHoKhau";
            lblSoHoKhau.Size = new Size(114, 28);
            lblSoHoKhau.TabIndex = 2;
            lblSoHoKhau.Text = "Số hộ khẩu:";
            // 
            // txtMaHoKhau
            // 
            txtMaHoKhau.Font = new Font("Segoe UI", 10F);
            txtMaHoKhau.Location = new Point(185, 50);
            txtMaHoKhau.Margin = new Padding(4);
            txtMaHoKhau.Name = "txtMaHoKhau";
            txtMaHoKhau.Size = new Size(285, 34);
            txtMaHoKhau.TabIndex = 1;
            // 
            // lblMaHoKhau
            // 
            lblMaHoKhau.AutoSize = true;
            lblMaHoKhau.Font = new Font("Segoe UI", 10F);
            lblMaHoKhau.Location = new Point(20, 50);
            lblMaHoKhau.Margin = new Padding(4, 0, 4, 0);
            lblMaHoKhau.Name = "lblMaHoKhau";
            lblMaHoKhau.Size = new Size(119, 28);
            lblMaHoKhau.TabIndex = 0;
            lblMaHoKhau.Text = "Mã hộ khẩu:";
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
            btnTimKiem.Location = new Point(716, 10);
            btnTimKiem.Margin = new Padding(4);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(125, 40);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = false;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Font = new Font("Segoe UI", 10F);
            txtTimKiem.Location = new Point(187, 13);
            txtTimKiem.Margin = new Padding(4);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(520, 34);
            txtTimKiem.TabIndex = 1;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Font = new Font("Segoe UI", 10F);
            lblTimKiem.Location = new Point(20, 15);
            lblTimKiem.Margin = new Padding(4, 0, 4, 0);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(170, 28);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm hộ khẩu:";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dgvHoKhau);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(500, 135);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(1000, 680);
            panelMain.TabIndex = 3;
            // 
            // dgvHoKhau
            // 
            dgvHoKhau.AllowUserToAddRows = false;
            dgvHoKhau.AllowUserToDeleteRows = false;
            dgvHoKhau.BackgroundColor = Color.White;
            dgvHoKhau.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoKhau.Dock = DockStyle.Fill;
            dgvHoKhau.Location = new Point(20, 20);
            dgvHoKhau.Margin = new Padding(4);
            dgvHoKhau.Name = "dgvHoKhau";
            dgvHoKhau.ReadOnly = true;
            dgvHoKhau.RowHeadersWidth = 51;
            dgvHoKhau.RowTemplate.Height = 29;
            dgvHoKhau.Size = new Size(960, 640);
            dgvHoKhau.TabIndex = 0;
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
            btnXoa.TabIndex = 2;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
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
            btnSua.TabIndex = 1;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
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
            btnThem.TabIndex = 0;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            // 
            // HoKhauGUI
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
            Name = "HoKhauGUI";
            Text = "Quản lý Hộ khẩu";
            Load += HoKhauGUI_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoKhau).EndInit();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.TextBox txtMaHoKhau;
        private System.Windows.Forms.Label lblMaHoKhau;
        private System.Windows.Forms.TextBox txtSoHoKhau;
        private System.Windows.Forms.Label lblSoHoKhau;
        private System.Windows.Forms.ComboBox cbPhuong;
        private System.Windows.Forms.Label lblPhuong;
        private System.Windows.Forms.ComboBox cbToDanPho;
        private System.Windows.Forms.Label lblToDanPho;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.ComboBox cbChuHo;
        private System.Windows.Forms.Label lblChuHo;
        private System.Windows.Forms.DateTimePicker dtpNgayLapHoKhau;
        private System.Windows.Forms.Label lblNgayLapHoKhau;
        private System.Windows.Forms.DateTimePicker dtpNgayChuyenDen;
        private System.Windows.Forms.Label lblNgayChuyenDen;
        private System.Windows.Forms.DateTimePicker dtpNgayChuyenDi;
        private System.Windows.Forms.Label lblNgayChuyenDi;
        private System.Windows.Forms.TextBox txtLyDoChuyenDen;
        private System.Windows.Forms.Label lblLyDoChuyenDen;
        private System.Windows.Forms.TextBox txtLyDoChuyenDi;
        private System.Windows.Forms.Label lblLyDoChuyenDi;
        private System.Windows.Forms.Button btnHuyBo;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.DataGridView dgvHoKhau;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
    }
}
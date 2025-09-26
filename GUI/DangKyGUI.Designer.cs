namespace BTL_QuanLyNhanKhau.GUI
{
    partial class DangKyGUI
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
            panelLeft = new Panel();
            lblVersion = new Label();
            lblAppName = new Label();
            pictureBox1 = new PictureBox();
            panelMain = new Panel();
            btnDong = new Button();
            btnDangNhap = new Button();
            lblDaCoTaiKhoan = new Label();
            btnHuyBo = new Button();
            btnDangKy = new Button();
            groupBox1 = new GroupBox();
            cbNhomQuyen = new ComboBox();
            lblNhomQuyen = new Label();
            txtSoDienThoai = new TextBox();
            lblSoDienThoai = new Label();
            txtChucVu = new TextBox();
            lblChucVu = new Label();
            txtHoTen = new TextBox();
            lblHoTen = new Label();
            groupBoxThongTinDangNhap = new GroupBox();
            txtXacNhanMatKhau = new TextBox();
            lblXacNhanMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblMatKhau = new Label();
            txtTenDangNhap = new TextBox();
            lblTenDangNhap = new Label();
            lblTieuDe = new Label();
            panelLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelMain.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBoxThongTinDangNhap.SuspendLayout();
            SuspendLayout();
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.Teal;
            panelLeft.Controls.Add(lblVersion);
            panelLeft.Controls.Add(lblAppName);
            panelLeft.Controls.Add(pictureBox1);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 0);
            panelLeft.Margin = new Padding(4);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(375, 750);
            panelLeft.TabIndex = 0;
            panelLeft.Paint += panelLeft_Paint;
            panelLeft.MouseDown += panelLeft_MouseDown;
            panelLeft.MouseMove += panelLeft_MouseMove;
            panelLeft.MouseUp += panelLeft_MouseUp;
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.ForeColor = Color.Silver;
            lblVersion.Location = new Point(122, 450);
            lblVersion.Margin = new Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(133, 25);
            lblVersion.TabIndex = 3;
            lblVersion.Text = "Phiên bản 1.0.0";
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(15, 400);
            lblAppName.Margin = new Padding(4, 0, 4, 0);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(408, 38);
            lblAppName.TabIndex = 2;
            lblAppName.Text = "HỆ THỐNG QUẢN LÝ DÂN CƯ";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(62, 125);
            pictureBox1.Margin = new Padding(4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 250);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(btnDong);
            panelMain.Controls.Add(btnDangNhap);
            panelMain.Controls.Add(lblDaCoTaiKhoan);
            panelMain.Controls.Add(btnHuyBo);
            panelMain.Controls.Add(btnDangKy);
            panelMain.Controls.Add(groupBox1);
            panelMain.Controls.Add(groupBoxThongTinDangNhap);
            panelMain.Controls.Add(lblTieuDe);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(375, 0);
            panelMain.Margin = new Padding(4);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(625, 750);
            panelMain.TabIndex = 1;
            // 
            // btnDong
            // 
            btnDong.BackColor = Color.White;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDong.ForeColor = Color.Red;
            btnDong.Location = new Point(588, 0);
            btnDong.Margin = new Padding(4);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(38, 38);
            btnDong.TabIndex = 10;
            btnDong.Text = "X";
            btnDong.UseVisualStyleBackColor = false;
            btnDong.Click += btnDong_Click;
            // 
            // btnDangNhap
            // 
            btnDangNhap.BackColor = Color.FromArgb(52, 73, 94);
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(332, 685);
            btnDangNhap.Margin = new Padding(4);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(150, 38);
            btnDangNhap.TabIndex = 9;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            // 
            // lblDaCoTaiKhoan
            // 
            lblDaCoTaiKhoan.AutoSize = true;
            lblDaCoTaiKhoan.Location = new Point(151, 694);
            lblDaCoTaiKhoan.Margin = new Padding(4, 0, 4, 0);
            lblDaCoTaiKhoan.Name = "lblDaCoTaiKhoan";
            lblDaCoTaiKhoan.Size = new Size(144, 25);
            lblDaCoTaiKhoan.TabIndex = 8;
            lblDaCoTaiKhoan.Text = "Đã có tài khoản?";
            // 
            // btnHuyBo
            // 
            btnHuyBo.BackColor = Color.Silver;
            btnHuyBo.FlatAppearance.BorderSize = 0;
            btnHuyBo.FlatStyle = FlatStyle.Flat;
            btnHuyBo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnHuyBo.ForeColor = Color.White;
            btnHuyBo.Location = new Point(165, 619);
            btnHuyBo.Margin = new Padding(4);
            btnHuyBo.Name = "btnHuyBo";
            btnHuyBo.Size = new Size(150, 50);
            btnHuyBo.TabIndex = 7;
            btnHuyBo.Text = "Hủy bỏ";
            btnHuyBo.UseVisualStyleBackColor = false;
            btnHuyBo.Click += btnHuyBo_Click;
            // 
            // btnDangKy
            // 
            btnDangKy.BackColor = Color.FromArgb(44, 62, 80);
            btnDangKy.FlatAppearance.BorderSize = 0;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(332, 619);
            btnDangKy.Margin = new Padding(4);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(150, 50);
            btnDangKy.TabIndex = 6;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cbNhomQuyen);
            groupBox1.Controls.Add(lblNhomQuyen);
            groupBox1.Controls.Add(txtSoDienThoai);
            groupBox1.Controls.Add(lblSoDienThoai);
            groupBox1.Controls.Add(txtChucVu);
            groupBox1.Controls.Add(lblChucVu);
            groupBox1.Controls.Add(txtHoTen);
            groupBox1.Controls.Add(lblHoTen);
            groupBox1.Font = new Font("Segoe UI", 9F);
            groupBox1.Location = new Point(38, 371);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(550, 225);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin cá nhân";
            // 
            // cbNhomQuyen
            // 
            cbNhomQuyen.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNhomQuyen.Font = new Font("Segoe UI", 10.2F);
            cbNhomQuyen.FormattingEnabled = true;
            cbNhomQuyen.Location = new Point(319, 164);
            cbNhomQuyen.Margin = new Padding(4);
            cbNhomQuyen.Name = "cbNhomQuyen";
            cbNhomQuyen.Size = new Size(208, 36);
            cbNhomQuyen.TabIndex = 5;
            cbNhomQuyen.SelectedIndexChanged += cbNhomQuyen_SelectedIndexChanged;
            // 
            // lblNhomQuyen
            // 
            lblNhomQuyen.AutoSize = true;
            lblNhomQuyen.Location = new Point(319, 138);
            lblNhomQuyen.Margin = new Padding(4, 0, 4, 0);
            lblNhomQuyen.Name = "lblNhomQuyen";
            lblNhomQuyen.Size = new Size(116, 25);
            lblNhomQuyen.TabIndex = 7;
            lblNhomQuyen.Text = "Nhóm quyền";
            // 
            // txtSoDienThoai
            // 
            txtSoDienThoai.Font = new Font("Segoe UI", 10.2F);
            txtSoDienThoai.Location = new Point(25, 164);
            txtSoDienThoai.Margin = new Padding(4);
            txtSoDienThoai.Name = "txtSoDienThoai";
            txtSoDienThoai.Size = new Size(249, 35);
            txtSoDienThoai.TabIndex = 4;
            // 
            // lblSoDienThoai
            // 
            lblSoDienThoai.AutoSize = true;
            lblSoDienThoai.Location = new Point(25, 138);
            lblSoDienThoai.Margin = new Padding(4, 0, 4, 0);
            lblSoDienThoai.Name = "lblSoDienThoai";
            lblSoDienThoai.Size = new Size(117, 25);
            lblSoDienThoai.TabIndex = 5;
            lblSoDienThoai.Text = "Số điện thoại";
            // 
            // txtChucVu
            // 
            txtChucVu.Font = new Font("Segoe UI", 10.2F);
            txtChucVu.Location = new Point(319, 81);
            txtChucVu.Margin = new Padding(4);
            txtChucVu.Name = "txtChucVu";
            txtChucVu.Size = new Size(208, 35);
            txtChucVu.TabIndex = 3;
            // 
            // lblChucVu
            // 
            lblChucVu.AutoSize = true;
            lblChucVu.Location = new Point(319, 50);
            lblChucVu.Margin = new Padding(4, 0, 4, 0);
            lblChucVu.Name = "lblChucVu";
            lblChucVu.Size = new Size(76, 25);
            lblChucVu.TabIndex = 3;
            lblChucVu.Text = "Chức vụ";
            // 
            // txtHoTen
            // 
            txtHoTen.Font = new Font("Segoe UI", 10.2F);
            txtHoTen.Location = new Point(25, 81);
            txtHoTen.Margin = new Padding(4);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(249, 35);
            txtHoTen.TabIndex = 2;
            // 
            // lblHoTen
            // 
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(25, 50);
            lblHoTen.Margin = new Padding(4, 0, 4, 0);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Size = new Size(89, 25);
            lblHoTen.TabIndex = 0;
            lblHoTen.Text = "Họ và tên";
            // 
            // groupBoxThongTinDangNhap
            // 
            groupBoxThongTinDangNhap.Controls.Add(txtXacNhanMatKhau);
            groupBoxThongTinDangNhap.Controls.Add(lblXacNhanMatKhau);
            groupBoxThongTinDangNhap.Controls.Add(txtMatKhau);
            groupBoxThongTinDangNhap.Controls.Add(lblMatKhau);
            groupBoxThongTinDangNhap.Controls.Add(txtTenDangNhap);
            groupBoxThongTinDangNhap.Controls.Add(lblTenDangNhap);
            groupBoxThongTinDangNhap.Font = new Font("Segoe UI", 9F);
            groupBoxThongTinDangNhap.Location = new Point(38, 95);
            groupBoxThongTinDangNhap.Margin = new Padding(4);
            groupBoxThongTinDangNhap.Name = "groupBoxThongTinDangNhap";
            groupBoxThongTinDangNhap.Padding = new Padding(4);
            groupBoxThongTinDangNhap.Size = new Size(550, 254);
            groupBoxThongTinDangNhap.TabIndex = 4;
            groupBoxThongTinDangNhap.TabStop = false;
            groupBoxThongTinDangNhap.Text = "Thông tin đăng nhập";
            // 
            // txtXacNhanMatKhau
            // 
            txtXacNhanMatKhau.Font = new Font("Segoe UI", 10.2F);
            txtXacNhanMatKhau.Location = new Point(25, 191);
            txtXacNhanMatKhau.Margin = new Padding(4);
            txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
            txtXacNhanMatKhau.PasswordChar = '•';
            txtXacNhanMatKhau.Size = new Size(499, 35);
            txtXacNhanMatKhau.TabIndex = 1;
            // 
            // lblXacNhanMatKhau
            // 
            lblXacNhanMatKhau.AutoSize = true;
            lblXacNhanMatKhau.Location = new Point(25, 162);
            lblXacNhanMatKhau.Margin = new Padding(4, 0, 4, 0);
            lblXacNhanMatKhau.Name = "lblXacNhanMatKhau";
            lblXacNhanMatKhau.Size = new Size(163, 25);
            lblXacNhanMatKhau.TabIndex = 4;
            lblXacNhanMatKhau.Text = "Xác nhận mật khẩu";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 10.2F);
            txtMatKhau.Location = new Point(25, 122);
            txtMatKhau.Margin = new Padding(4);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '•';
            txtMatKhau.Size = new Size(499, 35);
            txtMatKhau.TabIndex = 0;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(25, 94);
            lblMatKhau.Margin = new Padding(4, 0, 4, 0);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(86, 25);
            lblMatKhau.TabIndex = 2;
            lblMatKhau.Text = "Mật khẩu";
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Font = new Font("Segoe UI", 10.2F);
            txtTenDangNhap.Location = new Point(25, 52);
            txtTenDangNhap.Margin = new Padding(4);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(499, 35);
            txtTenDangNhap.TabIndex = 0;
            // 
            // lblTenDangNhap
            // 
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(25, 28);
            lblTenDangNhap.Margin = new Padding(4, 0, 4, 0);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(129, 25);
            lblTenDangNhap.TabIndex = 0;
            lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(44, 62, 80);
            lblTieuDe.Location = new Point(175, 25);
            lblTieuDe.Margin = new Padding(4, 0, 4, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(301, 45);
            lblTieuDe.TabIndex = 3;
            lblTieuDe.Text = "Đăng ký tài khoản";
            // 
            // DangKyGUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 750);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "DangKyGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng ký tài khoản";
            Load += DangKyGUI_Load;
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelMain.ResumeLayout(false);
            panelMain.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBoxThongTinDangNhap.ResumeLayout(false);
            groupBoxThongTinDangNhap.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.GroupBox groupBoxThongTinDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtXacNhanMatKhau;
        private System.Windows.Forms.Label lblXacNhanMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.ComboBox cbNhomQuyen;
        private System.Windows.Forms.Label lblNhomQuyen;
        private System.Windows.Forms.TextBox txtSoDienThoai;
        private System.Windows.Forms.Label lblSoDienThoai;
        private System.Windows.Forms.TextBox txtChucVu;
        private System.Windows.Forms.Label lblChucVu;
        private System.Windows.Forms.Button btnHuyBo;
        private System.Windows.Forms.Button btnDangKy;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Label lblDaCoTaiKhoan;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblAppName;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Button btnDong;
    }
}
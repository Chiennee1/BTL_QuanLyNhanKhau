namespace BTL_QuanLyNhanKhau.GUI
{
    partial class HeThongGUI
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
            btnCaiDat = new Button();
            btnNhatKyHoatDong = new Button();
            btnKhoiPhucDuLieu = new Button();
            btnSaoLuuDuLieu = new Button();
            btnPhanQuyen = new Button();
            btnQuanLyNguoiDung = new Button();
            panelMain = new Panel();
            tabControlHeThong = new TabControl();
            tabNguoiDung = new TabPage();
            panel1 = new Panel();
            btnXoaNguoiDung = new Button();
            btnSuaNguoiDung = new Button();
            btnThemNguoiDung = new Button();
            dgvNguoiDung = new DataGridView();
            tabPhanQuyen = new TabPage();
            tabNhatKy = new TabPage();
            dgvNhatKy = new DataGridView();
            tabCaiDat = new TabPage();
            groupBox1 = new GroupBox();
            btnDoiMatKhau = new Button();
            panelTop.SuspendLayout();
            panelLeft.SuspendLayout();
            panelMain.SuspendLayout();
            tabControlHeThong.SuspendLayout();
            tabNguoiDung.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).BeginInit();
            tabNhatKy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhatKy).BeginInit();
            tabCaiDat.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.FromArgb(0, 150, 136);
            panelTop.Controls.Add(lblTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(4, 5, 4, 5);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1500, 94);
            panelTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(15, 20);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(355, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ HỆ THỐNG";
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.LightSeaGreen;
            panelLeft.Controls.Add(btnCaiDat);
            panelLeft.Controls.Add(btnNhatKyHoatDong);
            panelLeft.Controls.Add(btnKhoiPhucDuLieu);
            panelLeft.Controls.Add(btnSaoLuuDuLieu);
            panelLeft.Controls.Add(btnPhanQuyen);
            panelLeft.Controls.Add(btnQuanLyNguoiDung);
            panelLeft.Dock = DockStyle.Left;
            panelLeft.Location = new Point(0, 94);
            panelLeft.Margin = new Padding(4, 5, 4, 5);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(312, 1000);
            panelLeft.TabIndex = 1;
            // 
            // btnCaiDat
            // 
            btnCaiDat.BackColor = Color.LightSeaGreen;
            btnCaiDat.Dock = DockStyle.Top;
            btnCaiDat.FlatAppearance.BorderSize = 0;
            btnCaiDat.FlatStyle = FlatStyle.Flat;
            btnCaiDat.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnCaiDat.ForeColor = Color.White;
            btnCaiDat.Location = new Point(0, 390);
            btnCaiDat.Margin = new Padding(4, 5, 4, 5);
            btnCaiDat.Name = "btnCaiDat";
            btnCaiDat.Size = new Size(312, 78);
            btnCaiDat.TabIndex = 5;
            btnCaiDat.Text = "Cài đặt";
            btnCaiDat.TextAlign = ContentAlignment.MiddleLeft;
            btnCaiDat.UseVisualStyleBackColor = false;
            btnCaiDat.Click += btnCaiDat_Click;
            // 
            // btnNhatKyHoatDong
            // 
            btnNhatKyHoatDong.BackColor = Color.LightSeaGreen;
            btnNhatKyHoatDong.Dock = DockStyle.Top;
            btnNhatKyHoatDong.FlatAppearance.BorderSize = 0;
            btnNhatKyHoatDong.FlatStyle = FlatStyle.Flat;
            btnNhatKyHoatDong.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnNhatKyHoatDong.ForeColor = Color.White;
            btnNhatKyHoatDong.Location = new Point(0, 312);
            btnNhatKyHoatDong.Margin = new Padding(4, 5, 4, 5);
            btnNhatKyHoatDong.Name = "btnNhatKyHoatDong";
            btnNhatKyHoatDong.Size = new Size(312, 78);
            btnNhatKyHoatDong.TabIndex = 4;
            btnNhatKyHoatDong.Text = "Nhật ký hoạt động";
            btnNhatKyHoatDong.TextAlign = ContentAlignment.MiddleLeft;
            btnNhatKyHoatDong.UseVisualStyleBackColor = false;
            btnNhatKyHoatDong.Click += btnNhatKyHoatDong_Click;
            // 
            // btnKhoiPhucDuLieu
            // 
            btnKhoiPhucDuLieu.BackColor = Color.LightSeaGreen;
            btnKhoiPhucDuLieu.Dock = DockStyle.Top;
            btnKhoiPhucDuLieu.FlatAppearance.BorderSize = 0;
            btnKhoiPhucDuLieu.FlatStyle = FlatStyle.Flat;
            btnKhoiPhucDuLieu.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnKhoiPhucDuLieu.ForeColor = Color.White;
            btnKhoiPhucDuLieu.Location = new Point(0, 234);
            btnKhoiPhucDuLieu.Margin = new Padding(4, 5, 4, 5);
            btnKhoiPhucDuLieu.Name = "btnKhoiPhucDuLieu";
            btnKhoiPhucDuLieu.Size = new Size(312, 78);
            btnKhoiPhucDuLieu.TabIndex = 3;
            btnKhoiPhucDuLieu.Text = "Khôi phục dữ liệu";
            btnKhoiPhucDuLieu.TextAlign = ContentAlignment.MiddleLeft;
            btnKhoiPhucDuLieu.UseVisualStyleBackColor = false;
            btnKhoiPhucDuLieu.Click += btnKhoiPhucDuLieu_Click;
            // 
            // btnSaoLuuDuLieu
            // 
            btnSaoLuuDuLieu.BackColor = Color.LightSeaGreen;
            btnSaoLuuDuLieu.Dock = DockStyle.Top;
            btnSaoLuuDuLieu.FlatAppearance.BorderSize = 0;
            btnSaoLuuDuLieu.FlatStyle = FlatStyle.Flat;
            btnSaoLuuDuLieu.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnSaoLuuDuLieu.ForeColor = Color.White;
            btnSaoLuuDuLieu.Location = new Point(0, 156);
            btnSaoLuuDuLieu.Margin = new Padding(4, 5, 4, 5);
            btnSaoLuuDuLieu.Name = "btnSaoLuuDuLieu";
            btnSaoLuuDuLieu.Size = new Size(312, 78);
            btnSaoLuuDuLieu.TabIndex = 2;
            btnSaoLuuDuLieu.Text = "Sao lưu dữ liệu";
            btnSaoLuuDuLieu.TextAlign = ContentAlignment.MiddleLeft;
            btnSaoLuuDuLieu.UseVisualStyleBackColor = false;
            btnSaoLuuDuLieu.Click += btnSaoLuuDuLieu_Click;
            // 
            // btnPhanQuyen
            // 
            btnPhanQuyen.BackColor = Color.LightSeaGreen;
            btnPhanQuyen.Dock = DockStyle.Top;
            btnPhanQuyen.FlatAppearance.BorderSize = 0;
            btnPhanQuyen.FlatStyle = FlatStyle.Flat;
            btnPhanQuyen.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnPhanQuyen.ForeColor = Color.White;
            btnPhanQuyen.Location = new Point(0, 78);
            btnPhanQuyen.Margin = new Padding(4, 5, 4, 5);
            btnPhanQuyen.Name = "btnPhanQuyen";
            btnPhanQuyen.Size = new Size(312, 78);
            btnPhanQuyen.TabIndex = 1;
            btnPhanQuyen.Text = "Phân quyền";
            btnPhanQuyen.TextAlign = ContentAlignment.MiddleLeft;
            btnPhanQuyen.UseVisualStyleBackColor = false;
            btnPhanQuyen.Click += btnPhanQuyen_Click;
            // 
            // btnQuanLyNguoiDung
            // 
            btnQuanLyNguoiDung.BackColor = Color.LightSeaGreen;
            btnQuanLyNguoiDung.Dock = DockStyle.Top;
            btnQuanLyNguoiDung.FlatAppearance.BorderSize = 0;
            btnQuanLyNguoiDung.FlatStyle = FlatStyle.Flat;
            btnQuanLyNguoiDung.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            btnQuanLyNguoiDung.ForeColor = Color.White;
            btnQuanLyNguoiDung.Location = new Point(0, 0);
            btnQuanLyNguoiDung.Margin = new Padding(4, 5, 4, 5);
            btnQuanLyNguoiDung.Name = "btnQuanLyNguoiDung";
            btnQuanLyNguoiDung.Size = new Size(312, 78);
            btnQuanLyNguoiDung.TabIndex = 0;
            btnQuanLyNguoiDung.Text = "Quản lý người dùng";
            btnQuanLyNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            btnQuanLyNguoiDung.UseVisualStyleBackColor = false;
            btnQuanLyNguoiDung.Click += btnQuanLyNguoiDung_Click;
            // 
            // panelMain
            // 
            panelMain.Controls.Add(tabControlHeThong);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(312, 94);
            panelMain.Margin = new Padding(4, 5, 4, 5);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(1188, 1000);
            panelMain.TabIndex = 2;
            // 
            // tabControlHeThong
            // 
            tabControlHeThong.Controls.Add(tabNguoiDung);
            tabControlHeThong.Controls.Add(tabPhanQuyen);
            tabControlHeThong.Controls.Add(tabNhatKy);
            tabControlHeThong.Controls.Add(tabCaiDat);
            tabControlHeThong.Dock = DockStyle.Fill;
            tabControlHeThong.Location = new Point(0, 0);
            tabControlHeThong.Margin = new Padding(4, 5, 4, 5);
            tabControlHeThong.Name = "tabControlHeThong";
            tabControlHeThong.SelectedIndex = 0;
            tabControlHeThong.Size = new Size(1188, 1000);
            tabControlHeThong.TabIndex = 0;
            // 
            // tabNguoiDung
            // 
            tabNguoiDung.Controls.Add(panel1);
            tabNguoiDung.Controls.Add(dgvNguoiDung);
            tabNguoiDung.Location = new Point(4, 34);
            tabNguoiDung.Margin = new Padding(4, 5, 4, 5);
            tabNguoiDung.Name = "tabNguoiDung";
            tabNguoiDung.Padding = new Padding(4, 5, 4, 5);
            tabNguoiDung.Size = new Size(1180, 962);
            tabNguoiDung.TabIndex = 0;
            tabNguoiDung.Text = "Quản lý người dùng";
            tabNguoiDung.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnXoaNguoiDung);
            panel1.Controls.Add(btnSuaNguoiDung);
            panel1.Controls.Add(btnThemNguoiDung);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(4, 895);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1172, 62);
            panel1.TabIndex = 1;
            // 
            // btnXoaNguoiDung
            // 
            btnXoaNguoiDung.BackColor = Color.FromArgb(231, 76, 60);
            btnXoaNguoiDung.FlatStyle = FlatStyle.Flat;
            btnXoaNguoiDung.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnXoaNguoiDung.ForeColor = Color.White;
            btnXoaNguoiDung.Location = new Point(311, 5);
            btnXoaNguoiDung.Margin = new Padding(4, 5, 4, 5);
            btnXoaNguoiDung.Name = "btnXoaNguoiDung";
            btnXoaNguoiDung.Size = new Size(150, 53);
            btnXoaNguoiDung.TabIndex = 2;
            btnXoaNguoiDung.Text = "Xóa";
            btnXoaNguoiDung.UseVisualStyleBackColor = false;
            btnXoaNguoiDung.Click += btnXoaNguoiDung_Click;
            // 
            // btnSuaNguoiDung
            // 
            btnSuaNguoiDung.BackColor = Color.FromArgb(255, 193, 7);
            btnSuaNguoiDung.FlatStyle = FlatStyle.Flat;
            btnSuaNguoiDung.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnSuaNguoiDung.ForeColor = Color.White;
            btnSuaNguoiDung.Location = new Point(158, 5);
            btnSuaNguoiDung.Margin = new Padding(4, 5, 4, 5);
            btnSuaNguoiDung.Name = "btnSuaNguoiDung";
            btnSuaNguoiDung.Size = new Size(150, 53);
            btnSuaNguoiDung.TabIndex = 1;
            btnSuaNguoiDung.Text = "Sửa";
            btnSuaNguoiDung.UseVisualStyleBackColor = false;
            btnSuaNguoiDung.Click += btnSuaNguoiDung_Click;
            // 
            // btnThemNguoiDung
            // 
            btnThemNguoiDung.BackColor = Color.FromArgb(0, 150, 136);
            btnThemNguoiDung.FlatStyle = FlatStyle.Flat;
            btnThemNguoiDung.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnThemNguoiDung.ForeColor = Color.White;
            btnThemNguoiDung.Location = new Point(4, 5);
            btnThemNguoiDung.Margin = new Padding(4, 5, 4, 5);
            btnThemNguoiDung.Name = "btnThemNguoiDung";
            btnThemNguoiDung.Size = new Size(150, 53);
            btnThemNguoiDung.TabIndex = 0;
            btnThemNguoiDung.Text = "Thêm";
            btnThemNguoiDung.UseVisualStyleBackColor = false;
            btnThemNguoiDung.Click += btnThemNguoiDung_Click;
            // 
            // dgvNguoiDung
            // 
            dgvNguoiDung.AllowUserToAddRows = false;
            dgvNguoiDung.AllowUserToDeleteRows = false;
            dgvNguoiDung.BackgroundColor = Color.White;
            dgvNguoiDung.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNguoiDung.Dock = DockStyle.Fill;
            dgvNguoiDung.Location = new Point(4, 5);
            dgvNguoiDung.Margin = new Padding(4, 5, 4, 5);
            dgvNguoiDung.Name = "dgvNguoiDung";
            dgvNguoiDung.ReadOnly = true;
            dgvNguoiDung.RowHeadersWidth = 51;
            dgvNguoiDung.RowTemplate.Height = 24;
            dgvNguoiDung.Size = new Size(1172, 952);
            dgvNguoiDung.TabIndex = 0;
            // 
            // tabPhanQuyen
            // 
            tabPhanQuyen.Location = new Point(4, 34);
            tabPhanQuyen.Margin = new Padding(4, 5, 4, 5);
            tabPhanQuyen.Name = "tabPhanQuyen";
            tabPhanQuyen.Padding = new Padding(4, 5, 4, 5);
            tabPhanQuyen.Size = new Size(1180, 962);
            tabPhanQuyen.TabIndex = 1;
            tabPhanQuyen.Text = "Phân quyền";
            tabPhanQuyen.UseVisualStyleBackColor = true;
            // 
            // tabNhatKy
            // 
            tabNhatKy.Controls.Add(dgvNhatKy);
            tabNhatKy.Location = new Point(4, 34);
            tabNhatKy.Margin = new Padding(4, 5, 4, 5);
            tabNhatKy.Name = "tabNhatKy";
            tabNhatKy.Padding = new Padding(4, 5, 4, 5);
            tabNhatKy.Size = new Size(1180, 962);
            tabNhatKy.TabIndex = 2;
            tabNhatKy.Text = "Nhật ký hoạt động";
            tabNhatKy.UseVisualStyleBackColor = true;
            // 
            // dgvNhatKy
            // 
            dgvNhatKy.AllowUserToAddRows = false;
            dgvNhatKy.AllowUserToDeleteRows = false;
            dgvNhatKy.BackgroundColor = Color.White;
            dgvNhatKy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNhatKy.Dock = DockStyle.Fill;
            dgvNhatKy.Location = new Point(4, 5);
            dgvNhatKy.Margin = new Padding(4, 5, 4, 5);
            dgvNhatKy.Name = "dgvNhatKy";
            dgvNhatKy.ReadOnly = true;
            dgvNhatKy.RowHeadersWidth = 51;
            dgvNhatKy.RowTemplate.Height = 24;
            dgvNhatKy.Size = new Size(1172, 952);
            dgvNhatKy.TabIndex = 0;
            // 
            // tabCaiDat
            // 
            tabCaiDat.Controls.Add(groupBox1);
            tabCaiDat.Location = new Point(4, 34);
            tabCaiDat.Margin = new Padding(4, 5, 4, 5);
            tabCaiDat.Name = "tabCaiDat";
            tabCaiDat.Padding = new Padding(4, 5, 4, 5);
            tabCaiDat.Size = new Size(1180, 962);
            tabCaiDat.TabIndex = 3;
            tabCaiDat.Text = "Cài đặt";
            tabCaiDat.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnDoiMatKhau);
            groupBox1.Location = new Point(28, 31);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(750, 156);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tài khoản";
            // 
            // btnDoiMatKhau
            // 
            btnDoiMatKhau.BackColor = Color.FromArgb(0, 150, 136);
            btnDoiMatKhau.FlatStyle = FlatStyle.Flat;
            btnDoiMatKhau.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold);
            btnDoiMatKhau.ForeColor = Color.White;
            btnDoiMatKhau.Location = new Point(24, 58);
            btnDoiMatKhau.Margin = new Padding(4, 5, 4, 5);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(188, 53);
            btnDoiMatKhau.TabIndex = 1;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.UseVisualStyleBackColor = false;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            // 
            // HeThongGUI
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 1094);
            Controls.Add(panelMain);
            Controls.Add(panelLeft);
            Controls.Add(panelTop);
            Margin = new Padding(4, 5, 4, 5);
            Name = "HeThongGUI";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý Hệ thống";
            Load += HeThongGUI_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelLeft.ResumeLayout(false);
            panelMain.ResumeLayout(false);
            tabControlHeThong.ResumeLayout(false);
            tabNguoiDung.ResumeLayout(false);
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNguoiDung).EndInit();
            tabNhatKy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvNhatKy).EndInit();
            tabCaiDat.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelLeft;
        private System.Windows.Forms.Button btnQuanLyNguoiDung;
        private System.Windows.Forms.Button btnCaiDat;
        private System.Windows.Forms.Button btnNhatKyHoatDong;
        private System.Windows.Forms.Button btnKhoiPhucDuLieu;
        private System.Windows.Forms.Button btnSaoLuuDuLieu;
        private System.Windows.Forms.Button btnPhanQuyen;
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.TabControl tabControlHeThong;
        private System.Windows.Forms.TabPage tabNguoiDung;
        private System.Windows.Forms.TabPage tabPhanQuyen;
        private System.Windows.Forms.TabPage tabNhatKy;
        private System.Windows.Forms.TabPage tabCaiDat;
        private System.Windows.Forms.DataGridView dgvNguoiDung;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnXoaNguoiDung;
        private System.Windows.Forms.Button btnSuaNguoiDung;
        private System.Windows.Forms.Button btnThemNguoiDung;
        private System.Windows.Forms.DataGridView dgvNhatKy;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDoiMatKhau;
    }
}
namespace BTL_QuanLyNhanKhau.GUI
{
    partial class BaoCaoGUI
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
            panelHeader = new Panel();
            lblTitle = new Label();
            panelFilter = new Panel();
            btnXuatBaoCao = new Button();
            btnTaoBaoCao = new Button();
            dtpDenNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblTuNgay = new Label();
            cbToDanPho = new ComboBox();
            lblToDanPho = new Label();
            cbPhuong = new ComboBox();
            lblPhuong = new Label();
            cbLoaiBaoCao = new ComboBox();
            lblLoaiBaoCao = new Label();
            panelContent = new Panel();
            tabControlBaoCao = new TabControl();
            tabDuLieu = new TabPage();
            dgvBaoCao = new DataGridView();
            tabBieuDo = new TabPage();
            panelBieuDo = new Panel();
            panelHeader.SuspendLayout();
            panelFilter.SuspendLayout();
            panelContent.SuspendLayout();
            tabControlBaoCao.SuspendLayout();
            tabDuLieu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).BeginInit();
            tabBieuDo.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(0, 150, 136);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1000, 60);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(245, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "BÁO CÁO THỐNG KÊ";
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.WhiteSmoke;
            panelFilter.Controls.Add(btnXuatBaoCao);
            panelFilter.Controls.Add(btnTaoBaoCao);
            panelFilter.Controls.Add(dtpDenNgay);
            panelFilter.Controls.Add(lblDenNgay);
            panelFilter.Controls.Add(dtpTuNgay);
            panelFilter.Controls.Add(lblTuNgay);
            panelFilter.Controls.Add(cbToDanPho);
            panelFilter.Controls.Add(lblToDanPho);
            panelFilter.Controls.Add(cbPhuong);
            panelFilter.Controls.Add(lblPhuong);
            panelFilter.Controls.Add(cbLoaiBaoCao);
            panelFilter.Controls.Add(lblLoaiBaoCao);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(0, 60);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(1000, 120);
            panelFilter.TabIndex = 1;
            // 
            // btnXuatBaoCao
            // 
            btnXuatBaoCao.BackColor = Color.FromArgb(46, 139, 87);
            btnXuatBaoCao.FlatStyle = FlatStyle.Flat;
            btnXuatBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnXuatBaoCao.ForeColor = Color.White;
            btnXuatBaoCao.Location = new Point(870, 75);
            btnXuatBaoCao.Name = "btnXuatBaoCao";
            btnXuatBaoCao.Size = new Size(115, 35);
            btnXuatBaoCao.TabIndex = 11;
            btnXuatBaoCao.Text = "Xuất báo cáo";
            btnXuatBaoCao.UseVisualStyleBackColor = false;
            btnXuatBaoCao.Click += btnXuatBaoCao_Click;
            // 
            // btnTaoBaoCao
            // 
            btnTaoBaoCao.BackColor = Color.FromArgb(0, 150, 136);
            btnTaoBaoCao.FlatStyle = FlatStyle.Flat;
            btnTaoBaoCao.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnTaoBaoCao.ForeColor = Color.White;
            btnTaoBaoCao.Location = new Point(750, 75);
            btnTaoBaoCao.Name = "btnTaoBaoCao";
            btnTaoBaoCao.Size = new Size(115, 35);
            btnTaoBaoCao.TabIndex = 10;
            btnTaoBaoCao.Text = "Tạo báo cáo";
            btnTaoBaoCao.UseVisualStyleBackColor = false;
            btnTaoBaoCao.Click += btnTaoBaoCao_Click;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(485, 75);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(150, 27);
            dtpDenNgay.TabIndex = 9;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(410, 80);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(73, 20);
            lblDenNgay.TabIndex = 8;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(244, 75);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(150, 27);
            dtpTuNgay.TabIndex = 7;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(183, 80);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(61, 20);
            lblTuNgay.TabIndex = 6;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // cbToDanPho
            // 
            cbToDanPho.DropDownStyle = ComboBoxStyle.DropDownList;
            cbToDanPho.FormattingEnabled = true;
            cbToDanPho.Location = new Point(583, 28);
            cbToDanPho.Name = "cbToDanPho";
            cbToDanPho.Size = new Size(200, 28);
            cbToDanPho.TabIndex = 5;
            // 
            // lblToDanPho
            // 
            lblToDanPho.AutoSize = true;
            lblToDanPho.Location = new Point(503, 32);
            lblToDanPho.Name = "lblToDanPho";
            lblToDanPho.Size = new Size(80, 20);
            lblToDanPho.TabIndex = 4;
            lblToDanPho.Text = "Tổ dân phố:";
            // 
            // cbPhuong
            // 
            cbPhuong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbPhuong.FormattingEnabled = true;
            cbPhuong.Location = new Point(305, 28);
            cbPhuong.Name = "cbPhuong";
            cbPhuong.Size = new Size(180, 28);
            cbPhuong.TabIndex = 3;
            cbPhuong.SelectedIndexChanged += cbPhuong_SelectedIndexChanged;
            // 
            // lblPhuong
            // 
            lblPhuong.AutoSize = true;
            lblPhuong.Location = new Point(246, 32);
            lblPhuong.Name = "lblPhuong";
            lblPhuong.Size = new Size(59, 20);
            lblPhuong.TabIndex = 2;
            lblPhuong.Text = "Phường:";
            // 
            // cbLoaiBaoCao
            // 
            cbLoaiBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLoaiBaoCao.FormattingEnabled = true;
            cbLoaiBaoCao.Items.AddRange(new object[] { "Báo cáo tổng hợp theo phường", "Báo cáo phân tích độ tuổi, giới tính", "Báo cáo nhân khẩu tạm trú/vắng", "Báo cáo thống kê theo nghề nghiệp", "Báo cáo xuất nhập khẩu" });
            cbLoaiBaoCao.Location = new Point(96, 28);
            cbLoaiBaoCao.Name = "cbLoaiBaoCao";
            cbLoaiBaoCao.Size = new Size(130, 28);
            cbLoaiBaoCao.TabIndex = 1;
            cbLoaiBaoCao.SelectedIndexChanged += cbLoaiBaoCao_SelectedIndexChanged;
            // 
            // lblLoaiBaoCao
            // 
            lblLoaiBaoCao.AutoSize = true;
            lblLoaiBaoCao.Location = new Point(14, 32);
            lblLoaiBaoCao.Name = "lblLoaiBaoCao";
            lblLoaiBaoCao.Size = new Size(82, 20);
            lblLoaiBaoCao.TabIndex = 0;
            lblLoaiBaoCao.Text = "Loại báo cáo:";
            // 
            // panelContent
            // 
            panelContent.Controls.Add(tabControlBaoCao);
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(0, 180);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(1000, 470);
            panelContent.TabIndex = 2;
            // 
            // tabControlBaoCao
            // 
            tabControlBaoCao.Controls.Add(tabDuLieu);
            tabControlBaoCao.Controls.Add(tabBieuDo);
            tabControlBaoCao.Dock = DockStyle.Fill;
            tabControlBaoCao.Location = new Point(0, 0);
            tabControlBaoCao.Name = "tabControlBaoCao";
            tabControlBaoCao.SelectedIndex = 0;
            tabControlBaoCao.Size = new Size(1000, 470);
            tabControlBaoCao.TabIndex = 0;
            // 
            // tabDuLieu
            // 
            tabDuLieu.Controls.Add(dgvBaoCao);
            tabDuLieu.Location = new Point(4, 29);
            tabDuLieu.Name = "tabDuLieu";
            tabDuLieu.Padding = new Padding(3);
            tabDuLieu.Size = new Size(992, 437);
            tabDuLieu.TabIndex = 0;
            tabDuLieu.Text = "Dữ liệu";
            tabDuLieu.UseVisualStyleBackColor = true;
            // 
            // dgvBaoCao
            // 
            dgvBaoCao.AllowUserToAddRows = false;
            dgvBaoCao.AllowUserToDeleteRows = false;
            dgvBaoCao.BackgroundColor = Color.White;
            dgvBaoCao.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoCao.Dock = DockStyle.Fill;
            dgvBaoCao.Location = new Point(3, 3);
            dgvBaoCao.Name = "dgvBaoCao";
            dgvBaoCao.ReadOnly = true;
            dgvBaoCao.RowHeadersWidth = 51;
            dgvBaoCao.RowTemplate.Height = 29;
            dgvBaoCao.Size = new Size(986, 431);
            dgvBaoCao.TabIndex = 0;
            // 
            // tabBieuDo
            // 
            tabBieuDo.Controls.Add(panelBieuDo);
            tabBieuDo.Location = new Point(4, 29);
            tabBieuDo.Name = "tabBieuDo";
            tabBieuDo.Padding = new Padding(3);
            tabBieuDo.Size = new Size(992, 437);
            tabBieuDo.TabIndex = 1;
            tabBieuDo.Text = "Biểu đồ";
            tabBieuDo.UseVisualStyleBackColor = true;
            // 
            // panelBieuDo
            // 
            panelBieuDo.Dock = DockStyle.Fill;
            panelBieuDo.Location = new Point(3, 3);
            panelBieuDo.Name = "panelBieuDo";
            panelBieuDo.Size = new Size(986, 431);
            panelBieuDo.TabIndex = 0;
            // 
            // BaoCaoGUI
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 650);
            Controls.Add(panelContent);
            Controls.Add(panelFilter);
            Controls.Add(panelHeader);
            Name = "BaoCaoGUI";
            Text = "Báo cáo thống kê";
            Load += BaoCaoGUI_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelContent.ResumeLayout(false);
            tabControlBaoCao.ResumeLayout(false);
            tabDuLieu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoCao).EndInit();
            tabBieuDo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelFilter;
        private Panel panelContent;
        private TabControl tabControlBaoCao;
        private TabPage tabDuLieu;
        private TabPage tabBieuDo;
        private DataGridView dgvBaoCao;
        private Panel panelBieuDo;
        private Label lblLoaiBaoCao;
        private ComboBox cbLoaiBaoCao;
        private ComboBox cbToDanPho;
        private Label lblToDanPho;
        private ComboBox cbPhuong;
        private Label lblPhuong;
        private DateTimePicker dtpDenNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblTuNgay;
        private Button btnTaoBaoCao;
        private Button btnXuatBaoCao;
    }
}
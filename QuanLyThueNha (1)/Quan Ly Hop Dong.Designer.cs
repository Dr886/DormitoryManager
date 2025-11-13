namespace QuanLyThueNha
{
    partial class Quan_Ly_Hop_Dong
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Quan_Ly_Hop_Dong));
            this.bT_TimKiem_HD = new System.Windows.Forms.Button();
            this.lblTenPhong = new System.Windows.Forms.Label();
            this.lblNguoiThue = new System.Windows.Forms.Label();
            this.lblNgayBD = new System.Windows.Forms.Label();
            this.lblNgayKT = new System.Windows.Forms.Label();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.txtMaPhong_HD = new System.Windows.Forms.TextBox();
            this.txtMaHD_HD = new System.Windows.Forms.TextBox();
            this.bT_XuatHD = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.tB_TienCoc_HD = new System.Windows.Forms.TextBox();
            this.dgv_HopDong = new System.Windows.Forms.DataGridView();
            this.txtGhiChu_HD = new System.Windows.Forms.TextBox();
            this.dTP_QLHP_BD = new System.Windows.Forms.DateTimePicker();
            this.dTP_QLHP_KT = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cB_TrangThai_HD = new System.Windows.Forms.ComboBox();
            this.BT_KTraHD_HD = new System.Windows.Forms.Button();
            this.panelMenu = new System.Windows.Forms.Panel();
            this.tblMenu = new System.Windows.Forms.TableLayoutPanel();
            this.btnCaiDat = new Guna.UI2.WinForms.Guna2Button();
            this.btnBaoCao = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyBaoTri = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyHopDong = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyThanhToan = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyPhong = new Guna.UI2.WinForms.Guna2Button();
            this.btnTongquan = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyNguoiThue = new Guna.UI2.WinForms.Guna2Button();
            this.btnQuanLyTaiChinh = new Guna.UI2.WinForms.Guna2Button();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button4 = new Guna.UI2.WinForms.Guna2Button();
            this.btnSua = new Guna.UI2.WinForms.Guna2Button();
            this.btnXoa = new Guna.UI2.WinForms.Guna2Button();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.timerCollapse = new System.Windows.Forms.Timer(this.components);
            this.timerExpand = new System.Windows.Forms.Timer(this.components);
            this.tB_TimKiem_HD = new System.Windows.Forms.TextBox();
            this.bT_TimKiem_Ph = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HopDong)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.tblMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // bT_TimKiem_HD
            // 
            this.bT_TimKiem_HD.BackColor = System.Drawing.Color.LightSteelBlue;
            this.bT_TimKiem_HD.Location = new System.Drawing.Point(959, 676);
            this.bT_TimKiem_HD.Name = "bT_TimKiem_HD";
            this.bT_TimKiem_HD.Size = new System.Drawing.Size(80, 40);
            this.bT_TimKiem_HD.TabIndex = 2;
            this.bT_TimKiem_HD.Text = "Tìm";
            this.bT_TimKiem_HD.UseVisualStyleBackColor = false;
            this.bT_TimKiem_HD.Click += new System.EventHandler(this.bT_TimKiem_HD_Click);
            // 
            // lblTenPhong
            // 
            this.lblTenPhong.Location = new System.Drawing.Point(852, 243);
            this.lblTenPhong.Name = "lblTenPhong";
            this.lblTenPhong.Size = new System.Drawing.Size(128, 23);
            this.lblTenPhong.TabIndex = 7;
            this.lblTenPhong.Text = "Mã Phòng";
            // 
            // lblNguoiThue
            // 
            this.lblNguoiThue.Location = new System.Drawing.Point(852, 295);
            this.lblNguoiThue.Name = "lblNguoiThue";
            this.lblNguoiThue.Size = new System.Drawing.Size(100, 23);
            this.lblNguoiThue.TabIndex = 9;
            this.lblNguoiThue.Text = "Mã Hợp Đồng";
            // 
            // lblNgayBD
            // 
            this.lblNgayBD.Location = new System.Drawing.Point(852, 404);
            this.lblNgayBD.Name = "lblNgayBD";
            this.lblNgayBD.Size = new System.Drawing.Size(100, 23);
            this.lblNgayBD.TabIndex = 11;
            this.lblNgayBD.Text = "Ngày bắt đầu";
            // 
            // lblNgayKT
            // 
            this.lblNgayKT.Location = new System.Drawing.Point(852, 454);
            this.lblNgayKT.Name = "lblNgayKT";
            this.lblNgayKT.Size = new System.Drawing.Size(100, 23);
            this.lblNgayKT.TabIndex = 13;
            this.lblNgayKT.Text = "Ngày kết thúc";
            // 
            // lblTrangThai
            // 
            this.lblTrangThai.Location = new System.Drawing.Point(852, 497);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Size = new System.Drawing.Size(100, 23);
            this.lblTrangThai.TabIndex = 15;
            this.lblTrangThai.Text = "Trạng thái";
            // 
            // txtMaPhong_HD
            // 
            this.txtMaPhong_HD.BackColor = System.Drawing.Color.Lavender;
            this.txtMaPhong_HD.Location = new System.Drawing.Point(1165, 235);
            this.txtMaPhong_HD.Name = "txtMaPhong_HD";
            this.txtMaPhong_HD.Size = new System.Drawing.Size(180, 31);
            this.txtMaPhong_HD.TabIndex = 8;
            this.txtMaPhong_HD.TextChanged += new System.EventHandler(this.txtTenPhong_TextChanged);
            // 
            // txtMaHD_HD
            // 
            this.txtMaHD_HD.BackColor = System.Drawing.Color.Lavender;
            this.txtMaHD_HD.Location = new System.Drawing.Point(1165, 287);
            this.txtMaHD_HD.Name = "txtMaHD_HD";
            this.txtMaHD_HD.Size = new System.Drawing.Size(180, 31);
            this.txtMaHD_HD.TabIndex = 10;
            // 
            // bT_XuatHD
            // 
            this.bT_XuatHD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.bT_XuatHD.Location = new System.Drawing.Point(690, 612);
            this.bT_XuatHD.Name = "bT_XuatHD";
            this.bT_XuatHD.Size = new System.Drawing.Size(126, 60);
            this.bT_XuatHD.TabIndex = 17;
            this.bT_XuatHD.Text = "Xuất Hợp Đồng";
            this.bT_XuatHD.UseVisualStyleBackColor = false;
            this.bT_XuatHD.Click += new System.EventHandler(this.bT_MoHD_Click);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(852, 354);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 18;
            this.label1.Text = "Tiền Cọc";
            // 
            // tB_TienCoc_HD
            // 
            this.tB_TienCoc_HD.BackColor = System.Drawing.Color.Lavender;
            this.tB_TienCoc_HD.Location = new System.Drawing.Point(1165, 346);
            this.tB_TienCoc_HD.Name = "tB_TienCoc_HD";
            this.tB_TienCoc_HD.Size = new System.Drawing.Size(180, 31);
            this.tB_TienCoc_HD.TabIndex = 19;
            // 
            // dgv_HopDong
            // 
            this.dgv_HopDong.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_HopDong.Location = new System.Drawing.Point(260, 245);
            this.dgv_HopDong.Name = "dgv_HopDong";
            this.dgv_HopDong.RowHeadersWidth = 51;
            this.dgv_HopDong.RowTemplate.Height = 24;
            this.dgv_HopDong.Size = new System.Drawing.Size(577, 374);
            this.dgv_HopDong.TabIndex = 20;
            // 
            // txtGhiChu_HD
            // 
            this.txtGhiChu_HD.BackColor = System.Drawing.Color.Lavender;
            this.txtGhiChu_HD.Location = new System.Drawing.Point(1165, 553);
            this.txtGhiChu_HD.Name = "txtGhiChu_HD";
            this.txtGhiChu_HD.Size = new System.Drawing.Size(180, 31);
            this.txtGhiChu_HD.TabIndex = 22;
            // 
            // dTP_QLHP_BD
            // 
            this.dTP_QLHP_BD.Location = new System.Drawing.Point(1165, 396);
            this.dTP_QLHP_BD.Name = "dTP_QLHP_BD";
            this.dTP_QLHP_BD.Size = new System.Drawing.Size(180, 31);
            this.dTP_QLHP_BD.TabIndex = 23;
            // 
            // dTP_QLHP_KT
            // 
            this.dTP_QLHP_KT.Location = new System.Drawing.Point(1167, 449);
            this.dTP_QLHP_KT.Name = "dTP_QLHP_KT";
            this.dTP_QLHP_KT.Size = new System.Drawing.Size(180, 31);
            this.dTP_QLHP_KT.TabIndex = 24;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(852, 556);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 26;
            this.label3.Text = "Ghi chú";
            // 
            // cB_TrangThai_HD
            // 
            this.cB_TrangThai_HD.FormattingEnabled = true;
            this.cB_TrangThai_HD.Location = new System.Drawing.Point(1167, 494);
            this.cB_TrangThai_HD.Name = "cB_TrangThai_HD";
            this.cB_TrangThai_HD.Size = new System.Drawing.Size(178, 33);
            this.cB_TrangThai_HD.TabIndex = 27;
            // 
            // BT_KTraHD_HD
            // 
            this.BT_KTraHD_HD.BackColor = System.Drawing.Color.LightSkyBlue;
            this.BT_KTraHD_HD.Location = new System.Drawing.Point(452, 625);
            this.BT_KTraHD_HD.Name = "BT_KTraHD_HD";
            this.BT_KTraHD_HD.Size = new System.Drawing.Size(151, 60);
            this.BT_KTraHD_HD.TabIndex = 28;
            this.BT_KTraHD_HD.Text = "Kiểm Tra Hợp Đồng";
            this.BT_KTraHD_HD.UseVisualStyleBackColor = false;
            this.BT_KTraHD_HD.Click += new System.EventHandler(this.BT_KTraHD_HD_Click);
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.Teal;
            this.panelMenu.Controls.Add(this.tblMenu);
            this.panelMenu.Controls.Add(this.guna2PictureBox1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 813);
            this.panelMenu.TabIndex = 81;
            this.panelMenu.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.panelMenu.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // tblMenu
            // 
            this.tblMenu.ColumnCount = 1;
            this.tblMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblMenu.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tblMenu.Controls.Add(this.btnCaiDat, 0, 8);
            this.tblMenu.Controls.Add(this.btnBaoCao, 0, 7);
            this.tblMenu.Controls.Add(this.btnQuanLyBaoTri, 0, 6);
            this.tblMenu.Controls.Add(this.btnQuanLyHopDong, 0, 5);
            this.tblMenu.Controls.Add(this.btnQuanLyThanhToan, 0, 4);
            this.tblMenu.Controls.Add(this.btnQuanLyPhong, 0, 1);
            this.tblMenu.Controls.Add(this.btnTongquan, 0, 0);
            this.tblMenu.Controls.Add(this.btnQuanLyNguoiThue, 0, 2);
            this.tblMenu.Controls.Add(this.btnQuanLyTaiChinh, 0, 3);
            this.tblMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblMenu.Location = new System.Drawing.Point(0, 72);
            this.tblMenu.Name = "tblMenu";
            this.tblMenu.RowCount = 11;
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.090909F));
            this.tblMenu.Size = new System.Drawing.Size(200, 741);
            this.tblMenu.TabIndex = 10;
            this.tblMenu.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.tblMenu.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnCaiDat
            // 
            this.btnCaiDat.BorderRadius = 30;
            this.btnCaiDat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCaiDat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCaiDat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCaiDat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCaiDat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnCaiDat.FillColor = System.Drawing.Color.Transparent;
            this.btnCaiDat.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCaiDat.ForeColor = System.Drawing.Color.White;
            this.btnCaiDat.Image = ((System.Drawing.Image)(resources.GetObject("btnCaiDat.Image")));
            this.btnCaiDat.ImageSize = new System.Drawing.Size(30, 30);
            this.btnCaiDat.Location = new System.Drawing.Point(3, 539);
            this.btnCaiDat.Name = "btnCaiDat";
            this.btnCaiDat.Size = new System.Drawing.Size(194, 61);
            this.btnCaiDat.TabIndex = 18;
            this.btnCaiDat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnCaiDat.TextOffset = new System.Drawing.Point(15, 0);
            this.btnCaiDat.Click += new System.EventHandler(this.btnCaiDat_Click_1);
            this.btnCaiDat.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnCaiDat.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnBaoCao
            // 
            this.btnBaoCao.BorderRadius = 30;
            this.btnBaoCao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnBaoCao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnBaoCao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnBaoCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnBaoCao.FillColor = System.Drawing.Color.Transparent;
            this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnBaoCao.ForeColor = System.Drawing.Color.White;
            this.btnBaoCao.Image = ((System.Drawing.Image)(resources.GetObject("btnBaoCao.Image")));
            this.btnBaoCao.ImageSize = new System.Drawing.Size(30, 30);
            this.btnBaoCao.Location = new System.Drawing.Point(3, 472);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(194, 61);
            this.btnBaoCao.TabIndex = 17;
            this.btnBaoCao.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnBaoCao.TextOffset = new System.Drawing.Point(15, 0);
            this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click_1);
            this.btnBaoCao.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnBaoCao.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyBaoTri
            // 
            this.btnQuanLyBaoTri.BorderRadius = 30;
            this.btnQuanLyBaoTri.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyBaoTri.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyBaoTri.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyBaoTri.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyBaoTri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyBaoTri.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyBaoTri.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyBaoTri.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyBaoTri.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyBaoTri.Image")));
            this.btnQuanLyBaoTri.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyBaoTri.Location = new System.Drawing.Point(3, 405);
            this.btnQuanLyBaoTri.Name = "btnQuanLyBaoTri";
            this.btnQuanLyBaoTri.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyBaoTri.TabIndex = 16;
            this.btnQuanLyBaoTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyBaoTri.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyBaoTri.Click += new System.EventHandler(this.btnQuanLyBaoTri_Click);
            this.btnQuanLyBaoTri.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyBaoTri.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyHopDong
            // 
            this.btnQuanLyHopDong.BorderRadius = 30;
            this.btnQuanLyHopDong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHopDong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyHopDong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyHopDong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyHopDong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyHopDong.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyHopDong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyHopDong.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyHopDong.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyHopDong.Image")));
            this.btnQuanLyHopDong.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyHopDong.Location = new System.Drawing.Point(3, 338);
            this.btnQuanLyHopDong.Name = "btnQuanLyHopDong";
            this.btnQuanLyHopDong.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyHopDong.TabIndex = 15;
            this.btnQuanLyHopDong.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyHopDong.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyHopDong.Click += new System.EventHandler(this.btnQuanLyHopDong_Click);
            this.btnQuanLyHopDong.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyHopDong.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyThanhToan
            // 
            this.btnQuanLyThanhToan.BorderRadius = 30;
            this.btnQuanLyThanhToan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyThanhToan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyThanhToan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyThanhToan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyThanhToan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyThanhToan.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyThanhToan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyThanhToan.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyThanhToan.Image")));
            this.btnQuanLyThanhToan.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyThanhToan.Location = new System.Drawing.Point(3, 271);
            this.btnQuanLyThanhToan.Name = "btnQuanLyThanhToan";
            this.btnQuanLyThanhToan.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyThanhToan.TabIndex = 14;
            this.btnQuanLyThanhToan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyThanhToan.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyThanhToan.Click += new System.EventHandler(this.btnQuanLyThanhToan_Click);
            this.btnQuanLyThanhToan.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyThanhToan.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyPhong
            // 
            this.btnQuanLyPhong.BorderRadius = 30;
            this.btnQuanLyPhong.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyPhong.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyPhong.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyPhong.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyPhong.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyPhong.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyPhong.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyPhong.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyPhong.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyPhong.Image")));
            this.btnQuanLyPhong.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyPhong.Location = new System.Drawing.Point(3, 70);
            this.btnQuanLyPhong.Name = "btnQuanLyPhong";
            this.btnQuanLyPhong.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyPhong.TabIndex = 11;
            this.btnQuanLyPhong.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyPhong.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyPhong.Click += new System.EventHandler(this.btnQuanLyPhong_Click);
            this.btnQuanLyPhong.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyPhong.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnTongquan
            // 
            this.btnTongquan.BorderRadius = 30;
            this.btnTongquan.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTongquan.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTongquan.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTongquan.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTongquan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTongquan.FillColor = System.Drawing.Color.Transparent;
            this.btnTongquan.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnTongquan.ForeColor = System.Drawing.Color.White;
            this.btnTongquan.Image = ((System.Drawing.Image)(resources.GetObject("btnTongquan.Image")));
            this.btnTongquan.ImageSize = new System.Drawing.Size(30, 30);
            this.btnTongquan.Location = new System.Drawing.Point(3, 3);
            this.btnTongquan.Name = "btnTongquan";
            this.btnTongquan.Size = new System.Drawing.Size(194, 61);
            this.btnTongquan.TabIndex = 10;
            this.btnTongquan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTongquan.TextOffset = new System.Drawing.Point(15, 0);
            this.btnTongquan.Click += new System.EventHandler(this.btnTongquan_Click_1);
            this.btnTongquan.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnTongquan.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyNguoiThue
            // 
            this.btnQuanLyNguoiThue.BorderRadius = 30;
            this.btnQuanLyNguoiThue.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyNguoiThue.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyNguoiThue.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyNguoiThue.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyNguoiThue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyNguoiThue.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyNguoiThue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyNguoiThue.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyNguoiThue.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyNguoiThue.Image")));
            this.btnQuanLyNguoiThue.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyNguoiThue.Location = new System.Drawing.Point(3, 137);
            this.btnQuanLyNguoiThue.Name = "btnQuanLyNguoiThue";
            this.btnQuanLyNguoiThue.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyNguoiThue.TabIndex = 12;
            this.btnQuanLyNguoiThue.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyNguoiThue.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyNguoiThue.Click += new System.EventHandler(this.btnQuanLyNguoiThue_Click);
            this.btnQuanLyNguoiThue.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyNguoiThue.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // btnQuanLyTaiChinh
            // 
            this.btnQuanLyTaiChinh.BorderRadius = 30;
            this.btnQuanLyTaiChinh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyTaiChinh.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyTaiChinh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyTaiChinh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyTaiChinh.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnQuanLyTaiChinh.FillColor = System.Drawing.Color.Transparent;
            this.btnQuanLyTaiChinh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnQuanLyTaiChinh.ForeColor = System.Drawing.Color.White;
            this.btnQuanLyTaiChinh.Image = ((System.Drawing.Image)(resources.GetObject("btnQuanLyTaiChinh.Image")));
            this.btnQuanLyTaiChinh.ImageSize = new System.Drawing.Size(30, 30);
            this.btnQuanLyTaiChinh.Location = new System.Drawing.Point(3, 204);
            this.btnQuanLyTaiChinh.Name = "btnQuanLyTaiChinh";
            this.btnQuanLyTaiChinh.Size = new System.Drawing.Size(194, 61);
            this.btnQuanLyTaiChinh.TabIndex = 13;
            this.btnQuanLyTaiChinh.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyTaiChinh.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyTaiChinh.Click += new System.EventHandler(this.btnQuanLyTaiChinh_Click);
            this.btnQuanLyTaiChinh.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.btnQuanLyTaiChinh.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // guna2PictureBox1
            // 
            this.guna2PictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2PictureBox1.ImageRotate = 0F;
            this.guna2PictureBox1.Location = new System.Drawing.Point(0, 0);
            this.guna2PictureBox1.Name = "guna2PictureBox1";
            this.guna2PictureBox1.Size = new System.Drawing.Size(200, 72);
            this.guna2PictureBox1.TabIndex = 9;
            this.guna2PictureBox1.TabStop = false;
            this.guna2PictureBox1.MouseEnter += new System.EventHandler(this.panelMenu_MouseEnter);
            this.guna2PictureBox1.MouseLeave += new System.EventHandler(this.panelMenu_MouseLeave);
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelHeader.BorderThickness = 1;
            this.panelHeader.Controls.Add(this.guna2Button4);
            this.panelHeader.Controls.Add(this.btnSua);
            this.panelHeader.Controls.Add(this.btnXoa);
            this.panelHeader.Controls.Add(this.label6);
            this.panelHeader.Controls.Add(this.btnDangXuat);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(200, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1335, 72);
            this.panelHeader.TabIndex = 82;
            // 
            // guna2Button4
            // 
            this.guna2Button4.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.guna2Button4.BorderRadius = 10;
            this.guna2Button4.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button4.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button4.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button4.FillColor = System.Drawing.Color.Silver;
            this.guna2Button4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button4.ForeColor = System.Drawing.Color.Black;
            this.guna2Button4.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Button4.Location = new System.Drawing.Point(820, 20);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(121, 32);
            this.guna2Button4.TabIndex = 6;
            this.guna2Button4.Text = "Thêm";
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // btnSua
            // 
            this.btnSua.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnSua.BorderRadius = 10;
            this.btnSua.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnSua.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnSua.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnSua.FillColor = System.Drawing.Color.Silver;
            this.btnSua.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSua.ForeColor = System.Drawing.Color.Black;
            this.btnSua.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnSua.Location = new System.Drawing.Point(957, 20);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(121, 32);
            this.btnSua.TabIndex = 5;
            this.btnSua.Text = "Sửa";
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // btnXoa
            // 
            this.btnXoa.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnXoa.BorderRadius = 10;
            this.btnXoa.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXoa.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXoa.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXoa.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXoa.FillColor = System.Drawing.Color.Silver;
            this.btnXoa.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXoa.ForeColor = System.Drawing.Color.Black;
            this.btnXoa.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnXoa.Location = new System.Drawing.Point(1084, 20);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(121, 32);
            this.btnXoa.TabIndex = 4;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(314, 78);
            this.label6.TabIndex = 0;
            this.label6.Text = "Hợp đồng";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnDangXuat.BorderRadius = 10;
            this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnDangXuat.FillColor = System.Drawing.Color.Teal;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnDangXuat.Location = new System.Drawing.Point(1211, 20);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(121, 32);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // timerCollapse
            // 
            this.timerCollapse.Tick += new System.EventHandler(this.timerCollapse_Tick);
            // 
            // timerExpand
            // 
            this.timerExpand.Tick += new System.EventHandler(this.timerExpand_Tick);
            // 
            // tB_TimKiem_HD
            // 
            this.tB_TimKiem_HD.Location = new System.Drawing.Point(452, 140);
            this.tB_TimKiem_HD.Name = "tB_TimKiem_HD";
            this.tB_TimKiem_HD.Size = new System.Drawing.Size(252, 31);
            this.tB_TimKiem_HD.TabIndex = 1;
            // 
            // bT_TimKiem_Ph
            // 
            this.bT_TimKiem_Ph.BackColor = System.Drawing.Color.LightSteelBlue;
            this.bT_TimKiem_Ph.Location = new System.Drawing.Point(279, 124);
            this.bT_TimKiem_Ph.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.bT_TimKiem_Ph.Name = "bT_TimKiem_Ph";
            this.bT_TimKiem_Ph.Size = new System.Drawing.Size(120, 62);
            this.bT_TimKiem_Ph.TabIndex = 83;
            this.bT_TimKiem_Ph.Text = "Tìm kiếm";
            this.bT_TimKiem_Ph.UseVisualStyleBackColor = false;
            // 
            // Quan_Ly_Hop_Dong
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1535, 813);
            this.Controls.Add(this.bT_TimKiem_Ph);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.BT_KTraHD_HD);
            this.Controls.Add(this.cB_TrangThai_HD);
            this.Controls.Add(this.tB_TimKiem_HD);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dTP_QLHP_KT);
            this.Controls.Add(this.dTP_QLHP_BD);
            this.Controls.Add(this.txtGhiChu_HD);
            this.Controls.Add(this.dgv_HopDong);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tB_TienCoc_HD);
            this.Controls.Add(this.bT_XuatHD);
            this.Controls.Add(this.bT_TimKiem_HD);
            this.Controls.Add(this.lblTenPhong);
            this.Controls.Add(this.txtMaPhong_HD);
            this.Controls.Add(this.lblNguoiThue);
            this.Controls.Add(this.txtMaHD_HD);
            this.Controls.Add(this.lblNgayBD);
            this.Controls.Add(this.lblNgayKT);
            this.Controls.Add(this.lblTrangThai);
            this.Name = "Quan_Ly_Hop_Dong";
            this.Text = "Quản lý Hợp đồng";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Quan_Ly_Hop_Dong_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_HopDong)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.tblMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button bT_TimKiem_HD;
        private System.Windows.Forms.Label lblTenPhong;
        private System.Windows.Forms.Label lblNguoiThue;
        private System.Windows.Forms.Label lblNgayBD;
        private System.Windows.Forms.Label lblNgayKT;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.TextBox txtMaPhong_HD;
        private System.Windows.Forms.TextBox txtMaHD_HD;
        private System.Windows.Forms.Button bT_XuatHD;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tB_TienCoc_HD;
        private System.Windows.Forms.DataGridView dgv_HopDong;
        private System.Windows.Forms.TextBox txtGhiChu_HD;
        private System.Windows.Forms.DateTimePicker dTP_QLHP_BD;
        private System.Windows.Forms.DateTimePicker dTP_QLHP_KT;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cB_TrangThai_HD;
        private System.Windows.Forms.Button BT_KTraHD_HD;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.TableLayoutPanel tblMenu;
        private Guna.UI2.WinForms.Guna2Button btnCaiDat;
        private Guna.UI2.WinForms.Guna2Button btnBaoCao;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyBaoTri;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyHopDong;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyThanhToan;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyPhong;
        private Guna.UI2.WinForms.Guna2Button btnTongquan;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyNguoiThue;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyTaiChinh;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private Guna.UI2.WinForms.Guna2Button guna2Button4;
        private Guna.UI2.WinForms.Guna2Button btnSua;
        private Guna.UI2.WinForms.Guna2Button btnXoa;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private System.Windows.Forms.Timer timerCollapse;
        private System.Windows.Forms.Timer timerExpand;
        private System.Windows.Forms.TextBox tB_TimKiem_HD;
        private System.Windows.Forms.Button bT_TimKiem_Ph;
    }
}
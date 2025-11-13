namespace QuanLyThueNha
{
    partial class Quan_Ly_Nguoi_Thue
    {
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Quan_Ly_Nguoi_Thue));
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.lblSDT = new System.Windows.Forms.Label();
            this.lblPhong = new System.Windows.Forms.Label();
            this.lblNgayVao = new System.Windows.Forms.Label();
            this.txtHoTen_NT = new System.Windows.Forms.TextBox();
            this.txtSDT_NT = new System.Windows.Forms.TextBox();
            this.txt_QLNT_MaKH = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tB_QLNT_MaPh = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tB_CCCD_NT = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tB_QLNT_TT = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dTP_QLNT_NgayVao = new System.Windows.Forms.DateTimePicker();
            this.dTP_QLNT_NgayTra = new System.Windows.Forms.DateTimePicker();
            this.dgv_NgThue = new System.Windows.Forms.DataGridView();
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
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.timerCollapse = new System.Windows.Forms.Timer(this.components);
            this.timerExpand = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_NgThue)).BeginInit();
            this.panelMenu.SuspendLayout();
            this.tblMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.Location = new System.Drawing.Point(341, 330);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(180, 31);
            this.txtTimKiem.TabIndex = 1;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.LightSteelBlue;
            this.btnTim.Location = new System.Drawing.Point(543, 318);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 40);
            this.btnTim.TabIndex = 2;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.bTTimKiem_NT_Click);
            // 
            // lblHoTen
            // 
            this.lblHoTen.Location = new System.Drawing.Point(1026, 565);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Size = new System.Drawing.Size(80, 23);
            this.lblHoTen.TabIndex = 7;
            this.lblHoTen.Text = "Họ tên";
            // 
            // lblSDT
            // 
            this.lblSDT.Location = new System.Drawing.Point(1026, 619);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Size = new System.Drawing.Size(62, 23);
            this.lblSDT.TabIndex = 8;
            this.lblSDT.Text = "SĐT";
            // 
            // lblPhong
            // 
            this.lblPhong.Location = new System.Drawing.Point(1026, 510);
            this.lblPhong.Name = "lblPhong";
            this.lblPhong.Size = new System.Drawing.Size(112, 23);
            this.lblPhong.TabIndex = 9;
            this.lblPhong.Text = "Mã khách hàng";
            this.lblPhong.Click += new System.EventHandler(this.lblPhong_Click);
            // 
            // lblNgayVao
            // 
            this.lblNgayVao.Location = new System.Drawing.Point(1026, 743);
            this.lblNgayVao.Name = "lblNgayVao";
            this.lblNgayVao.Size = new System.Drawing.Size(80, 23);
            this.lblNgayVao.TabIndex = 10;
            this.lblNgayVao.Text = "Ngày vào";
            this.lblNgayVao.Click += new System.EventHandler(this.lblNgayVao_Click);
            // 
            // txtHoTen_NT
            // 
            this.txtHoTen_NT.BackColor = System.Drawing.Color.Lavender;
            this.txtHoTen_NT.Location = new System.Drawing.Point(1205, 557);
            this.txtHoTen_NT.Name = "txtHoTen_NT";
            this.txtHoTen_NT.Size = new System.Drawing.Size(180, 31);
            this.txtHoTen_NT.TabIndex = 11;
            this.txtHoTen_NT.TextChanged += new System.EventHandler(this.txtHoTen_TextChanged);
            // 
            // txtSDT_NT
            // 
            this.txtSDT_NT.BackColor = System.Drawing.Color.Lavender;
            this.txtSDT_NT.Location = new System.Drawing.Point(1205, 616);
            this.txtSDT_NT.Name = "txtSDT_NT";
            this.txtSDT_NT.Size = new System.Drawing.Size(180, 31);
            this.txtSDT_NT.TabIndex = 12;
            // 
            // txt_QLNT_MaKH
            // 
            this.txt_QLNT_MaKH.BackColor = System.Drawing.Color.Lavender;
            this.txt_QLNT_MaKH.Location = new System.Drawing.Point(1205, 510);
            this.txt_QLNT_MaKH.Name = "txt_QLNT_MaKH";
            this.txt_QLNT_MaKH.Size = new System.Drawing.Size(180, 31);
            this.txt_QLNT_MaKH.TabIndex = 13;
            this.txt_QLNT_MaKH.TextChanged += new System.EventHandler(this.txtPhong_TextChanged);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(1026, 457);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 23);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mã Phòng";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // tB_QLNT_MaPh
            // 
            this.tB_QLNT_MaPh.BackColor = System.Drawing.Color.Lavender;
            this.tB_QLNT_MaPh.Location = new System.Drawing.Point(1205, 454);
            this.tB_QLNT_MaPh.Name = "tB_QLNT_MaPh";
            this.tB_QLNT_MaPh.Size = new System.Drawing.Size(180, 31);
            this.tB_QLNT_MaPh.TabIndex = 16;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(1026, 683);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 23);
            this.label2.TabIndex = 17;
            this.label2.Text = "CCCD/CMND";
            // 
            // tB_CCCD_NT
            // 
            this.tB_CCCD_NT.BackColor = System.Drawing.Color.Lavender;
            this.tB_CCCD_NT.Location = new System.Drawing.Point(1205, 680);
            this.tB_CCCD_NT.Name = "tB_CCCD_NT";
            this.tB_CCCD_NT.Size = new System.Drawing.Size(180, 31);
            this.tB_CCCD_NT.TabIndex = 18;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(1026, 795);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 23);
            this.label4.TabIndex = 21;
            this.label4.Text = "Ngày trả ";
            // 
            // tB_QLNT_TT
            // 
            this.tB_QLNT_TT.BackColor = System.Drawing.Color.Lavender;
            this.tB_QLNT_TT.Location = new System.Drawing.Point(1205, 850);
            this.tB_QLNT_TT.Name = "tB_QLNT_TT";
            this.tB_QLNT_TT.Size = new System.Drawing.Size(180, 31);
            this.tB_QLNT_TT.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.Location = new System.Drawing.Point(1026, 856);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(80, 23);
            this.label5.TabIndex = 24;
            this.label5.Text = "Trạng thái";
            // 
            // dTP_QLNT_NgayVao
            // 
            this.dTP_QLNT_NgayVao.Location = new System.Drawing.Point(1205, 743);
            this.dTP_QLNT_NgayVao.Name = "dTP_QLNT_NgayVao";
            this.dTP_QLNT_NgayVao.Size = new System.Drawing.Size(180, 31);
            this.dTP_QLNT_NgayVao.TabIndex = 25;
            // 
            // dTP_QLNT_NgayTra
            // 
            this.dTP_QLNT_NgayTra.Location = new System.Drawing.Point(1205, 795);
            this.dTP_QLNT_NgayTra.Name = "dTP_QLNT_NgayTra";
            this.dTP_QLNT_NgayTra.Size = new System.Drawing.Size(180, 31);
            this.dTP_QLNT_NgayTra.TabIndex = 27;
            // 
            // dgv_NgThue
            // 
            this.dgv_NgThue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_NgThue.Location = new System.Drawing.Point(341, 454);
            this.dgv_NgThue.Name = "dgv_NgThue";
            this.dgv_NgThue.RowHeadersWidth = 51;
            this.dgv_NgThue.RowTemplate.Height = 24;
            this.dgv_NgThue.Size = new System.Drawing.Size(579, 400);
            this.dgv_NgThue.TabIndex = 28;
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.Teal;
            this.panelMenu.Controls.Add(this.tblMenu);
            this.panelMenu.Controls.Add(this.guna2PictureBox1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 879);
            this.panelMenu.TabIndex = 29;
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
            this.tblMenu.Size = new System.Drawing.Size(200, 807);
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
            this.btnCaiDat.Location = new System.Drawing.Point(3, 587);
            this.btnCaiDat.Name = "btnCaiDat";
            this.btnCaiDat.Size = new System.Drawing.Size(194, 67);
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
            this.btnBaoCao.Location = new System.Drawing.Point(3, 514);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyBaoTri.Location = new System.Drawing.Point(3, 441);
            this.btnQuanLyBaoTri.Name = "btnQuanLyBaoTri";
            this.btnQuanLyBaoTri.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyHopDong.Location = new System.Drawing.Point(3, 368);
            this.btnQuanLyHopDong.Name = "btnQuanLyHopDong";
            this.btnQuanLyHopDong.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyThanhToan.Location = new System.Drawing.Point(3, 295);
            this.btnQuanLyThanhToan.Name = "btnQuanLyThanhToan";
            this.btnQuanLyThanhToan.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyPhong.Location = new System.Drawing.Point(3, 76);
            this.btnQuanLyPhong.Name = "btnQuanLyPhong";
            this.btnQuanLyPhong.Size = new System.Drawing.Size(194, 67);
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
            this.btnTongquan.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyNguoiThue.Location = new System.Drawing.Point(3, 149);
            this.btnQuanLyNguoiThue.Name = "btnQuanLyNguoiThue";
            this.btnQuanLyNguoiThue.Size = new System.Drawing.Size(194, 67);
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
            this.btnQuanLyTaiChinh.Location = new System.Drawing.Point(3, 222);
            this.btnQuanLyTaiChinh.Name = "btnQuanLyTaiChinh";
            this.btnQuanLyTaiChinh.Size = new System.Drawing.Size(194, 67);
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
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelHeader.BorderThickness = 1;
            this.panelHeader.Controls.Add(this.guna2Button4);
            this.panelHeader.Controls.Add(this.guna2Button1);
            this.panelHeader.Controls.Add(this.guna2Button2);
            this.panelHeader.Controls.Add(this.label6);
            this.panelHeader.Controls.Add(this.btnDangXuat);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(200, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1442, 72);
            this.panelHeader.TabIndex = 31;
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
            this.guna2Button4.Location = new System.Drawing.Point(927, 20);
            this.guna2Button4.Name = "guna2Button4";
            this.guna2Button4.Size = new System.Drawing.Size(121, 32);
            this.guna2Button4.TabIndex = 6;
            this.guna2Button4.Text = "Thêm";
            this.guna2Button4.Click += new System.EventHandler(this.guna2Button4_Click);
            // 
            // guna2Button1
            // 
            this.guna2Button1.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.guna2Button1.BorderRadius = 10;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.Silver;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button1.ForeColor = System.Drawing.Color.Black;
            this.guna2Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Button1.Location = new System.Drawing.Point(1064, 20);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(121, 32);
            this.guna2Button1.TabIndex = 5;
            this.guna2Button1.Text = "Sửa";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.guna2Button2.BorderRadius = 10;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.Silver;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.guna2Button2.ForeColor = System.Drawing.Color.Black;
            this.guna2Button2.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Button2.Location = new System.Drawing.Point(1191, 20);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(121, 32);
            this.guna2Button2.TabIndex = 4;
            this.guna2Button2.Text = "Xóa";
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(3, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(187, 41);
            this.label6.TabIndex = 0;
            this.label6.Text = "Người Thuê";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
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
            this.btnDangXuat.Location = new System.Drawing.Point(1318, 20);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(121, 32);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click_1);
            // 
            // timerCollapse
            // 
            this.timerCollapse.Interval = 10;
            this.timerCollapse.Tick += new System.EventHandler(this.timerCollapse_Tick);
            // 
            // timerExpand
            // 
            this.timerExpand.Tick += new System.EventHandler(this.timerExpand_Tick);
            // 
            // Quan_Ly_Nguoi_Thue
            // 
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1642, 879);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.dgv_NgThue);
            this.Controls.Add(this.dTP_QLNT_NgayTra);
            this.Controls.Add(this.dTP_QLNT_NgayVao);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tB_QLNT_TT);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tB_CCCD_NT);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tB_QLNT_MaPh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.lblHoTen);
            this.Controls.Add(this.lblSDT);
            this.Controls.Add(this.lblPhong);
            this.Controls.Add(this.lblNgayVao);
            this.Controls.Add(this.txtHoTen_NT);
            this.Controls.Add(this.txtSDT_NT);
            this.Controls.Add(this.txt_QLNT_MaKH);
            this.Name = "Quan_Ly_Nguoi_Thue";
            this.Text = "Quản lý người thuê";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Quan_Ly_Nguoi_Thue_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_NgThue)).EndInit();
            this.panelMenu.ResumeLayout(false);
            this.tblMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.Label lblPhong;
        private System.Windows.Forms.Label lblNgayVao;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.TextBox txtHoTen_NT;
        private System.Windows.Forms.TextBox txtSDT_NT;
        private System.Windows.Forms.TextBox txt_QLNT_MaKH;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tB_QLNT_MaPh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_CCCD_NT;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tB_QLNT_TT;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dTP_QLNT_NgayVao;
        private System.Windows.Forms.DateTimePicker dTP_QLNT_NgayTra;
        private System.Windows.Forms.DataGridView dgv_NgThue;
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
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private System.Windows.Forms.Label label6;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private System.Windows.Forms.Timer timerCollapse;
        private System.Windows.Forms.Timer timerExpand;
    }
}
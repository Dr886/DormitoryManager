using System.Windows.Forms;

namespace QuanLyThueNha
{
    partial class TongQuan
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelMenu;

        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TongQuan));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
            this.timerCollapse = new System.Windows.Forms.Timer(this.components);
            this.timerExpand = new System.Windows.Forms.Timer(this.components);
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.dGV_TB_TQ = new Guna.UI2.WinForms.Guna2DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.lbCN = new System.Windows.Forms.Label();
            this.dGV_CN_TQ = new Guna.UI2.WinForms.Guna2DataGridView();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lbTB = new System.Windows.Forms.Label();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.dGV_DT_TQ = new Guna.UI2.WinForms.Guna2DataGridView();
            this.panelMenu.SuspendLayout();
            this.tblMenu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_TB_TQ)).BeginInit();
            this.guna2Panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_CN_TQ)).BeginInit();
            this.guna2Panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_DT_TQ)).BeginInit();
            this.SuspendLayout();
            // 
            // panelMenu
            // 
            this.panelMenu.BackColor = System.Drawing.Color.Teal;
            this.panelMenu.Controls.Add(this.tblMenu);
            this.panelMenu.Controls.Add(this.guna2PictureBox1);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 912);
            this.panelMenu.TabIndex = 0;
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
            this.tblMenu.Size = new System.Drawing.Size(200, 840);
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
            this.btnCaiDat.Location = new System.Drawing.Point(3, 611);
            this.btnCaiDat.Name = "btnCaiDat";
            this.btnCaiDat.Size = new System.Drawing.Size(194, 70);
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
            this.btnBaoCao.Location = new System.Drawing.Point(3, 535);
            this.btnBaoCao.Name = "btnBaoCao";
            this.btnBaoCao.Size = new System.Drawing.Size(194, 70);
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
            this.btnQuanLyBaoTri.Location = new System.Drawing.Point(3, 459);
            this.btnQuanLyBaoTri.Name = "btnQuanLyBaoTri";
            this.btnQuanLyBaoTri.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyBaoTri.TabIndex = 16;
            this.btnQuanLyBaoTri.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyBaoTri.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyBaoTri.Click += new System.EventHandler(this.btnQuanLyBaoTri_Click_1);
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
            this.btnQuanLyHopDong.Location = new System.Drawing.Point(3, 383);
            this.btnQuanLyHopDong.Name = "btnQuanLyHopDong";
            this.btnQuanLyHopDong.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyHopDong.TabIndex = 15;
            this.btnQuanLyHopDong.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyHopDong.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyHopDong.Click += new System.EventHandler(this.btnQuanLyHopDong_Click_1);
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
            this.btnQuanLyThanhToan.Location = new System.Drawing.Point(3, 307);
            this.btnQuanLyThanhToan.Name = "btnQuanLyThanhToan";
            this.btnQuanLyThanhToan.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyThanhToan.TabIndex = 14;
            this.btnQuanLyThanhToan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyThanhToan.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyThanhToan.Click += new System.EventHandler(this.btnQuanLyThanhToan_Click_1);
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
            this.btnQuanLyPhong.Location = new System.Drawing.Point(3, 79);
            this.btnQuanLyPhong.Name = "btnQuanLyPhong";
            this.btnQuanLyPhong.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyPhong.TabIndex = 11;
            this.btnQuanLyPhong.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyPhong.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyPhong.Click += new System.EventHandler(this.btnQuanLyPhong_Click_1);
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
            this.btnTongquan.Size = new System.Drawing.Size(194, 70);
            this.btnTongquan.TabIndex = 10;
            this.btnTongquan.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnTongquan.TextOffset = new System.Drawing.Point(15, 0);
            this.btnTongquan.Click += new System.EventHandler(this.btnTongquan_Click);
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
            this.btnQuanLyNguoiThue.Location = new System.Drawing.Point(3, 155);
            this.btnQuanLyNguoiThue.Name = "btnQuanLyNguoiThue";
            this.btnQuanLyNguoiThue.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyNguoiThue.TabIndex = 12;
            this.btnQuanLyNguoiThue.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyNguoiThue.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyNguoiThue.Click += new System.EventHandler(this.btnQuanLyNguoiThue_Click_1);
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
            this.btnQuanLyTaiChinh.Location = new System.Drawing.Point(3, 231);
            this.btnQuanLyTaiChinh.Name = "btnQuanLyTaiChinh";
            this.btnQuanLyTaiChinh.Size = new System.Drawing.Size(194, 70);
            this.btnQuanLyTaiChinh.TabIndex = 13;
            this.btnQuanLyTaiChinh.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnQuanLyTaiChinh.TextOffset = new System.Drawing.Point(15, 0);
            this.btnQuanLyTaiChinh.Click += new System.EventHandler(this.btnQuanLyTaiChinh_Click_1);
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
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(3, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(162, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Trang Chủ";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panelHeader.BorderThickness = 1;
            this.panelHeader.Controls.Add(this.tableLayoutPanel1);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(200, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1529, 72);
            this.panelHeader.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.BackColor = System.Drawing.Color.White;
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Controls.Add(this.lblTitle, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.btnDangXuat, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(1529, 72);
            this.tableLayoutPanel1.TabIndex = 0;
            this.tableLayoutPanel1.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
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
            this.btnDangXuat.Location = new System.Drawing.Point(1405, 20);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(121, 32);
            this.btnDangXuat.TabIndex = 3;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click_2);
            // 
            // timerCollapse
            // 
            this.timerCollapse.Interval = 10;
            this.timerCollapse.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // timerExpand
            // 
            this.timerExpand.Interval = 10;
            this.timerExpand.Tick += new System.EventHandler(this.timerExpand_Tick_1);
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderRadius = 10;
            this.guna2Panel3.Controls.Add(this.dGV_TB_TQ);
            this.guna2Panel3.Controls.Add(this.label1);
            this.guna2Panel3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel3.Location = new System.Drawing.Point(397, 454);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.ShadowDecoration.Enabled = true;
            this.guna2Panel3.Size = new System.Drawing.Size(1146, 316);
            this.guna2Panel3.TabIndex = 8;
            // 
            // dGV_TB_TQ
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.dGV_TB_TQ.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dGV_TB_TQ.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGV_TB_TQ.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dGV_TB_TQ.ColumnHeadersHeight = 4;
            this.dGV_TB_TQ.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGV_TB_TQ.DefaultCellStyle = dataGridViewCellStyle3;
            this.dGV_TB_TQ.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_TB_TQ.Location = new System.Drawing.Point(22, 36);
            this.dGV_TB_TQ.Name = "dGV_TB_TQ";
            this.dGV_TB_TQ.RowHeadersVisible = false;
            this.dGV_TB_TQ.RowHeadersWidth = 82;
            this.dGV_TB_TQ.RowTemplate.Height = 33;
            this.dGV_TB_TQ.Size = new System.Drawing.Size(1091, 268);
            this.dGV_TB_TQ.TabIndex = 1;
            this.dGV_TB_TQ.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_TB_TQ.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dGV_TB_TQ.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dGV_TB_TQ.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dGV_TB_TQ.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dGV_TB_TQ.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dGV_TB_TQ.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dGV_TB_TQ.ThemeStyle.HeaderStyle.Height = 4;
            this.dGV_TB_TQ.ThemeStyle.ReadOnly = false;
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.Height = 33;
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_TB_TQ.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(17, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(132, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Thông Báo";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel2.BorderRadius = 10;
            this.guna2Panel2.Controls.Add(this.lbCN);
            this.guna2Panel2.Controls.Add(this.dGV_CN_TQ);
            this.guna2Panel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel2.Location = new System.Drawing.Point(1056, 140);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.ShadowDecoration.Enabled = true;
            this.guna2Panel2.Size = new System.Drawing.Size(487, 274);
            this.guna2Panel2.TabIndex = 7;
            // 
            // lbCN
            // 
            this.lbCN.AutoSize = true;
            this.lbCN.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbCN.Location = new System.Drawing.Point(17, 11);
            this.lbCN.Name = "lbCN";
            this.lbCN.Size = new System.Drawing.Size(109, 29);
            this.lbCN.TabIndex = 4;
            this.lbCN.Text = "Công Nợ";
            // 
            // dGV_CN_TQ
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.dGV_CN_TQ.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dGV_CN_TQ.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGV_CN_TQ.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dGV_CN_TQ.ColumnHeadersHeight = 4;
            this.dGV_CN_TQ.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGV_CN_TQ.DefaultCellStyle = dataGridViewCellStyle6;
            this.dGV_CN_TQ.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_CN_TQ.Location = new System.Drawing.Point(22, 39);
            this.dGV_CN_TQ.Name = "dGV_CN_TQ";
            this.dGV_CN_TQ.RowHeadersVisible = false;
            this.dGV_CN_TQ.RowHeadersWidth = 82;
            this.dGV_CN_TQ.RowTemplate.Height = 33;
            this.dGV_CN_TQ.Size = new System.Drawing.Size(450, 221);
            this.dGV_CN_TQ.TabIndex = 3;
            this.dGV_CN_TQ.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_CN_TQ.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dGV_CN_TQ.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dGV_CN_TQ.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dGV_CN_TQ.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dGV_CN_TQ.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dGV_CN_TQ.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.dGV_CN_TQ.ThemeStyle.HeaderStyle.Height = 4;
            this.dGV_CN_TQ.ThemeStyle.ReadOnly = false;
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.Height = 33;
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_CN_TQ.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderRadius = 10;
            this.guna2Panel1.BorderStyle = System.Drawing.Drawing2D.DashStyle.Custom;
            this.guna2Panel1.Controls.Add(this.dGV_DT_TQ);
            this.guna2Panel1.Controls.Add(this.lbTB);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.guna2Panel1.Location = new System.Drawing.Point(397, 140);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.ShadowDecoration.BorderRadius = 0;
            this.guna2Panel1.ShadowDecoration.Enabled = true;
            this.guna2Panel1.Size = new System.Drawing.Size(614, 274);
            this.guna2Panel1.TabIndex = 6;
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            // 
            // lbTB
            // 
            this.lbTB.AutoSize = true;
            this.lbTB.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTB.Location = new System.Drawing.Point(17, 11);
            this.lbTB.Name = "lbTB";
            this.lbTB.Size = new System.Drawing.Size(131, 29);
            this.lbTB.TabIndex = 1;
            this.lbTB.Text = "Doanh Thu";
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel4.BorderRadius = 12;
            this.guna2Panel4.FillColor = System.Drawing.Color.White;
            this.guna2Panel4.Location = new System.Drawing.Point(330, 98);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.ShadowDecoration.Enabled = true;
            this.guna2Panel4.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(0, 0, 5, 5);
            this.guna2Panel4.Size = new System.Drawing.Size(1339, 776);
            this.guna2Panel4.TabIndex = 9;
            this.guna2Panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel4_Paint);
            // 
            // dGV_DT_TQ
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.dGV_DT_TQ.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dGV_DT_TQ.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.dGV_DT_TQ.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dGV_DT_TQ.DefaultCellStyle = dataGridViewCellStyle9;
            this.dGV_DT_TQ.GridColor = System.Drawing.Color.Gainsboro;
            this.dGV_DT_TQ.Location = new System.Drawing.Point(22, 58);
            this.dGV_DT_TQ.Name = "dGV_DT_TQ";
            this.dGV_DT_TQ.RowHeadersVisible = false;
            this.dGV_DT_TQ.Size = new System.Drawing.Size(540, 191);
            this.dGV_DT_TQ.TabIndex = 2;
            this.dGV_DT_TQ.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_DT_TQ.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dGV_DT_TQ.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dGV_DT_TQ.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dGV_DT_TQ.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dGV_DT_TQ.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dGV_DT_TQ.ThemeStyle.GridColor = System.Drawing.Color.Gainsboro;
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGV_DT_TQ.ThemeStyle.HeaderStyle.Height = 4;
            this.dGV_DT_TQ.ThemeStyle.ReadOnly = false;
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.Height = 22;
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.dGV_DT_TQ.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // TongQuan
            // 
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1729, 912);
            this.Controls.Add(this.guna2Panel3);
            this.Controls.Add(this.guna2Panel2);
            this.Controls.Add(this.guna2Panel1);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelMenu);
            this.Controls.Add(this.guna2Panel4);
            this.Name = "TongQuan";
            this.Text = "Tổng quan";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.TongQuan_Load);
            this.panelMenu.ResumeLayout(false);
            this.tblMenu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_TB_TQ)).EndInit();
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_CN_TQ)).EndInit();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dGV_DT_TQ)).EndInit();
            this.ResumeLayout(false);

        }
        private Guna.UI2.WinForms.Guna2Panel panelHeader;
        private TableLayoutPanel tableLayoutPanel1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2Button btnTongquan;
        private TableLayoutPanel tblMenu;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyPhong;
        private Timer timerCollapse;
        private Timer timerExpand;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyNguoiThue;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyTaiChinh;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyBaoTri;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyHopDong;
        private Guna.UI2.WinForms.Guna2Button btnQuanLyThanhToan;
        private Guna.UI2.WinForms.Guna2Button btnCaiDat;
        private Guna.UI2.WinForms.Guna2Button btnBaoCao;
        private Guna.UI2.WinForms.Guna2Button btnDangXuat;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2DataGridView dGV_TB_TQ;
        private Label label1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private Label lbCN;
        private Guna.UI2.WinForms.Guna2DataGridView dGV_CN_TQ;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Label lbTB;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private Guna.UI2.WinForms.Guna2DataGridView dGV_DT_TQ;
    }
}
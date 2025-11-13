namespace Quanlythuenha
{
    partial class DangNhap
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTenDN;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox tB_TenDN;
        private System.Windows.Forms.TextBox tB_MatKhau;
        private RoundButton btnDangNhap;
        private RoundButton btnQuenMK;
        private RoundButton btnThoat;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DangNhap));
            this.lblTenDN = new System.Windows.Forms.Label();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.tB_TenDN = new System.Windows.Forms.TextBox();
            this.tB_MatKhau = new System.Windows.Forms.TextBox();
            this.btnThoat = new Quanlythuenha.RoundButton();
            this.btnQuenMK = new Quanlythuenha.RoundButton();
            this.btnDangNhap = new Quanlythuenha.RoundButton();
            this.SuspendLayout();
            // 
            // lblTenDN
            // 
            this.lblTenDN.AutoSize = true;
            this.lblTenDN.Location = new System.Drawing.Point(103, 66);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Size = new System.Drawing.Size(101, 16);
            this.lblTenDN.TabIndex = 0;
            this.lblTenDN.Text = "Tên đăng nhập:";
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(103, 106);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(64, 16);
            this.lblMatKhau.TabIndex = 1;
            this.lblMatKhau.Text = "Mật khẩu:";
            // 
            // tB_TenDN
            // 
            this.tB_TenDN.Location = new System.Drawing.Point(233, 64);
            this.tB_TenDN.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tB_TenDN.Name = "tB_TenDN";
            this.tB_TenDN.Size = new System.Drawing.Size(220, 22);
            this.tB_TenDN.TabIndex = 2;
            // 
            // tB_MatKhau
            // 
            this.tB_MatKhau.Location = new System.Drawing.Point(233, 104);
            this.tB_MatKhau.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tB_MatKhau.Name = "tB_MatKhau";
            this.tB_MatKhau.PasswordChar = '*';
            this.tB_MatKhau.Size = new System.Drawing.Size(220, 22);
            this.tB_MatKhau.TabIndex = 3;
            // 
            // btnThoat
            // 
            this.btnThoat.BackColor = System.Drawing.Color.SkyBlue;
            this.btnThoat.BorderRadius = 20;
            this.btnThoat.ClickBackColor = System.Drawing.Color.DodgerBlue;
            this.btnThoat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThoat.ForeColor = System.Drawing.Color.White;
            this.btnThoat.HoverBackColor = System.Drawing.Color.LightBlue;
            this.btnThoat.Location = new System.Drawing.Point(470, 170);
            this.btnThoat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(110, 32);
            this.btnThoat.TabIndex = 6;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = false;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnQuenMK
            // 
            this.btnQuenMK.BackColor = System.Drawing.Color.SkyBlue;
            this.btnQuenMK.BorderRadius = 20;
            this.btnQuenMK.ClickBackColor = System.Drawing.Color.DodgerBlue;
            this.btnQuenMK.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuenMK.ForeColor = System.Drawing.Color.White;
            this.btnQuenMK.HoverBackColor = System.Drawing.Color.LightBlue;
            this.btnQuenMK.Location = new System.Drawing.Point(257, 170);
            this.btnQuenMK.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnQuenMK.Name = "btnQuenMK";
            this.btnQuenMK.Size = new System.Drawing.Size(140, 32);
            this.btnQuenMK.TabIndex = 5;
            this.btnQuenMK.Text = "Quên mật khẩu";
            this.btnQuenMK.UseVisualStyleBackColor = false;
            this.btnQuenMK.Click += new System.EventHandler(this.btnQuenMK_Click);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.BackColor = System.Drawing.Color.SkyBlue;
            this.btnDangNhap.BorderRadius = 20;
            this.btnDangNhap.ClickBackColor = System.Drawing.Color.DodgerBlue;
            this.btnDangNhap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangNhap.ForeColor = System.Drawing.Color.White;
            this.btnDangNhap.HoverBackColor = System.Drawing.Color.LightBlue;
            this.btnDangNhap.Location = new System.Drawing.Point(75, 170);
            this.btnDangNhap.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(110, 32);
            this.btnDangNhap.TabIndex = 4;
            this.btnDangNhap.Text = "Đăng nhập";
            this.btnDangNhap.UseVisualStyleBackColor = false;
            this.btnDangNhap.Click += new System.EventHandler(this.BtnDangNhap_Click);
            // 
            // DangNhap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(647, 335);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnQuenMK);
            this.Controls.Add(this.btnDangNhap);
            this.Controls.Add(this.tB_MatKhau);
            this.Controls.Add(this.tB_TenDN);
            this.Controls.Add(this.lblMatKhau);
            this.Controls.Add(this.lblTenDN);
            this.DoubleBuffered = true;
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "DangNhap";
            this.Text = "Đăng nhập hệ thống";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

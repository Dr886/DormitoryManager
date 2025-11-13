using QuanLyThueNha;
using QuanLyThueNha.DAO;
using System;
using System.Windows.Forms;

namespace Quanlythuenha
{
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            string username = tB_TenDN.Text.Trim();
            string password = tB_MatKhau.Text.Trim();

            if (UserDAO.Instance.Login(username, password))
            {
                this.Hide();
                TongQuan mainForm = new TongQuan();

                // Đăng ký tổng quan làm form chính
                FormManager.SetMainForm(mainForm);
                FormManager.ShowForm(mainForm);

                mainForm.FormClosed += (s, args) => this.Show(); // quay lại đăng nhập khi tổng quan đóng
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnQuenMK_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng Quên mật khẩu chưa được triển khai.");
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit(); // đóng toàn bộ ứng dụng
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Có thể thêm code khởi tạo ở đây nếu cần
        }
    }
}

using QuanLyThueNha.DAO;
using QuanLyThueNha.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThueNha
{
    public partial class CaiDat : Form
    {
        int menuWidthMax = 200;
        int menuWidthMin = 70;
        int animationStep = 30;
        private PrivateFontCollection pfc = new PrivateFontCollection();

        // Biến để lưu phông chữ
        Font montserratItalic;
        Font montserratBold;
        Font montserratRegular;
        FontFamily montserratItalicFamily;
        FontFamily montserratRegularFamily;
        FontFamily montserratBoldFamily;
        public CaiDat()
        {
            InitializeComponent();
            LoadCustomFont();
        }

        private void LoadCustomFont()
        {
            try
            {
                // Tạo đường dẫn đến tệp phông chữ trong thư mục build
                string fontPathItalic = Path.Combine(Application.StartupPath, "Fonts", "Montserrat-Italic-VariableFont_wght.ttf");
                string fontPathBold = Path.Combine(Application.StartupPath, "Fonts", "Montserrat-VariableFont_wght.ttf");
                string fontPathRegular = Path.Combine(Application.StartupPath, "Fonts", "Montserrat-Regular.ttf");
                // Tải phông chữ vào PrivateFontCollection
                pfc.AddFontFile(fontPathItalic);
                pfc.AddFontFile(fontPathBold);
                pfc.AddFontFile(fontPathRegular);

                // Tạo đối tượng Font từ phông chữ đã tải
                // Lấy tên Family đầu tiên (pfc.Families[0])
                montserratItalic = new Font(pfc.Families[0], 10, FontStyle.Italic);
                montserratRegular = new Font(pfc.Families[2], 12, FontStyle.Regular);
                // Lấy tên Family thứ hai (pfc.Families[1])
                montserratBold = new Font(pfc.Families[1], 14, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                // Xử lý lỗi nếu không tìm thấy tệp phông chữ
                MessageBox.Show("Không thể tải phông chữ. Lỗi: " + ex.Message);
            }
        }

        private void ApplyFontsToSpecificControls()
        {
            // Kiểm tra xem phông chữ đã được tải chưa
            if (montserratItalicFamily == null || montserratBoldFamily == null || montserratRegularFamily == null)
            {
                // Nếu tải lỗi, thì không làm gì cả
                return;
            }




            // Ví dụ: Áp dụng cho nút "Đăng Xuất"
            // Giả sử tên của Button đó là: buttonDangXuat
            // Bạn muốn nó: Thường (Regular), Cỡ 10
            // Chú ý: Chúng ta dùng montserratRegularFamily
            btnTongquan.Font = new Font(montserratBoldFamily, 10, FontStyle.Regular);
            btnQuanLyPhong.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnBaoCao.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnQuanLyBaoTri.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnQuanLyHopDong.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnCaiDat.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnQuanLyThanhToan.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnQuanLyTaiChinh.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnTongquan.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            btnBaoCao.Font = new Font(montserratBoldFamily, 12, FontStyle.Bold);
            
        }

        private void SetMenuState(bool isExpanded)
        {
            if (isExpanded)
            {
                // --- TRẠNG THÁI MỞ RỘNG (HIỆN TEXT) ---
                btnTongquan.Text = "Trang Chủ";
                btnQuanLyPhong.Text = "Phòng";
                btnBaoCao.Text = "Báo Cáo";
                btnQuanLyBaoTri.Text = "Bảo Trì";
                btnQuanLyHopDong.Text = "Hợp Đồng";
                btnCaiDat.Text = "Cài Đặt";
                btnQuanLyThanhToan.Text = "Thanh Toán";
                btnQuanLyTaiChinh.Text = "Tài Chính";
                btnQuanLyNguoiThue.Text = "Người Thuê";


                // Căn chỉnh lại icon và text
                foreach (Guna.UI2.WinForms.Guna2Button btn in tblMenu.Controls.OfType<Guna.UI2.WinForms.Guna2Button>())
                {
                    btn.ImageAlign = HorizontalAlignment.Left;
                    btn.Font = montserratBold;
                    btn.TextOffset = new Point(10, 0); // Khoảng cách giữa icon và text
                }
            }
            else
            {
                // --- TRẠNG THÁI THU NHỎ (ẨN TEXT) ---
                foreach (Guna.UI2.WinForms.Guna2Button btn in tblMenu.Controls.OfType<Guna.UI2.WinForms.Guna2Button>())
                {
                    btn.Text = "";
                    btn.ImageAlign = HorizontalAlignment.Center;
                    btn.TextOffset = new Point(0, 0);
                }
            }
        }

        // Khi chuột đi vào Panel
        private void panelMenu_MouseEnter(object sender, EventArgs e)
        {

            timerCollapse.Stop(); // Dừng timer thu lại (nếu đang chạy)
            SetMenuState(true);   // Hiện text ngay lập tức
            timerExpand.Start();    // Bắt đầu mở rộng
        }

        // Khi chuột đi ra khỏi Panel
        private void panelMenu_MouseLeave(object sender, EventArgs e)
        {

            timerExpand.Stop();   // Dừng timer mở rộng (nếu đang chạy)
            SetMenuState(false);  // Ẩn text ngay lập tức
            timerCollapse.Start();  // Bắt đầu thu nhỏ
        }

        private void CaiDat_Load(object sender, EventArgs e)
        {
            LoadServiceFees();
            LoadTemplatePath();
            LoadSettings();
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
            cB_NN_CD.Items.AddRange(new string[] { "Tiếng Việt", "English" });
            cB_Mau_CD.Items.AddRange(new string[] { "LightBlue", "Teal", "White", "Gray" });
        }

        private void LoadSettings()
        {
            cB_NN_CD.Text = AppSettingsDAO.Instance.GetValue("Language");
            cB_Mau_CD.Text = AppSettingsDAO.Instance.GetValue("Theme");
            chB_DT_CD.Checked = AppSettingsDAO.Instance.GetValue("ShowRevenue") == "true";
            chB_CN_CD.Checked = AppSettingsDAO.Instance.GetValue("ShowDebt") == "true";
            chB_TT_CD.Checked = AppSettingsDAO.Instance.GetValue("ShowNotifications") == "true";
        }

        private void LoadServiceFees()
        {
            List<ServiceFeeDTO> fees = ServiceFeeDAO.Instance.GetAll();
            foreach (var fee in fees)
            {
                switch (fee.FeeName)
                {
                    case "Giá thuê mặc định":
                        cB_GiaThue_CD.Text = fee.Amount.ToString();
                        break;
                    case "Phí điện (kWh)":
                        cB_Dien_CD.Text = fee.Amount.ToString();
                        break;
                    case "Phí nước (m³)":
                        cB_Nuoc_CD.Text = fee.Amount.ToString();
                        break;
                    case "Phí giữ xe":
                        cB_Xe_CD.Text = fee.Amount.ToString();
                        break;
                }
            }
        }


        private void UpdateFee(string feeName, decimal value)
        {
            string query = "UPDATE ServiceFee SET amount = @amount WHERE fee_name = @name";
            DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@amount", value),
                new SqlParameter("@name", feeName));
        }


        private void LoadTemplatePath()
        {
            string path = AppSettingsDAO.Instance.GetValue("NotificationTemplate");
            tB_File_CD.Text = path;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bT_TongQuan_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void bTQuanLyPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void bTQL_NguoiThue_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void bTQL_HopDong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());

        }

        private void bTQL_TaiChinh_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void bT_QL_ThanhToan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void bT_QL_BaoTri_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void bT_BaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

        }

        private void bT_Phuchoi_CD_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog
            {
                Filter = "Backup Files|*.bak",
                Title = "Chọn file sao lưu để phục hồi"
            };

            if (open.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = open.FileName;
                    string query = $@"
                ALTER DATABASE RoomManagementDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                RESTORE DATABASE RoomManagementDB FROM DISK = '{filePath}' WITH REPLACE;
                ALTER DATABASE RoomManagementDB SET MULTI_USER;
            ";
                    DataProvider.Instance.ExecuteNonQuery(query);
                    MessageBox.Show("Phục hồi dữ liệu thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi phục hồi: " + ex.Message);
                }
            }
        }

        private void bT_DoiMK_CD_Click(object sender, EventArgs e)
        {
            string username = tB_TenDN_CD.Text.Trim();
            string oldPass = tB_MK_CD.Text.Trim();
            string newPass = tB_MKM_CD.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(oldPass) || string.IsNullOrEmpty(newPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo");
                return;
            }

            bool result = UserDAO.Instance.ChangePassword(username, oldPass, newPass);
            if (result)
                MessageBox.Show("Đổi mật khẩu thành công!");
            else
                MessageBox.Show("Sai mật khẩu cũ hoặc tên đăng nhập không tồn tại!");
        }

        private void bT_Saoluu_CD_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "Backup Files|*.bak",
                Title = "Chọn nơi lưu file sao lưu"
            };

            if (save.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string filePath = save.FileName;
                    string query = $@"BACKUP DATABASE RoomManagementDB TO DISK = '{filePath}'";
                    DataProvider.Instance.ExecuteNonQuery(query);
                    MessageBox.Show("Sao lưu dữ liệu thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sao lưu: " + ex.Message);
                }
            }
        }

        private void tB_Luu_CD_TextChanged(object sender, EventArgs e)
        {

        }

        private void bT_LuuCH_CD_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateFee("Giá thuê mặc định", decimal.Parse(cB_GiaThue_CD.Text));
                UpdateFee("Phí điện (kWh)", decimal.Parse(cB_Dien_CD.Text));
                UpdateFee("Phí nước (m³)", decimal.Parse(cB_Nuoc_CD.Text));
                UpdateFee("Phí giữ xe", decimal.Parse(cB_Xe_CD.Text));

                MessageBox.Show("Lưu cấu hình phí thành công!", "Thông báo");
            }
            catch
            {
                MessageBox.Show("Vui lòng nhập đúng định dạng số!", "Lỗi");
            }
        }

        private void bT_LuuMau_CD_Click(object sender, EventArgs e)
        {
            if (AppSettingsDAO.Instance.SetValue("NotificationTemplate", tB_File_CD.Text))
            {
                MessageBox.Show("Đã lưu mẫu thông báo thành công!", "Thông báo");
            }
            else
            {
                MessageBox.Show("Không thể lưu mẫu!", "Lỗi");
            }
        }

        private void bT_Chontep_CD_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Word Documents|*.docx|Text Files|*.txt|All Files|*.*"
            };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                tB_File_CD.Text = ofd.FileName;
            }
        }

        private void bT_LuuTD_CD_Click(object sender, EventArgs e)
        {
            AppSettingsDAO.Instance.SetValue("Language", cB_NN_CD.Text);
            AppSettingsDAO.Instance.SetValue("Theme", cB_Mau_CD.Text);
            AppSettingsDAO.Instance.SetValue("ShowRevenue", chB_DT_CD.Checked ? "true" : "false");
            AppSettingsDAO.Instance.SetValue("ShowDebt", chB_CN_CD.Checked ? "true" : "false");
            AppSettingsDAO.Instance.SetValue("ShowNotifications", chB_TT_CD.Checked ? "true" : "false");

            MessageBox.Show("Đã lưu thay đổi thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void bT_KPMD_CD_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn khôi phục cài đặt mặc định?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Gán lại giá trị mặc định
                AppSettingsDAO.Instance.SetValue("Language", "Tiếng Việt");
                AppSettingsDAO.Instance.SetValue("Theme", "LightBlue");
                AppSettingsDAO.Instance.SetValue("ShowRevenue", "true");
                AppSettingsDAO.Instance.SetValue("ShowDebt", "true");
                AppSettingsDAO.Instance.SetValue("ShowNotifications", "true");

                LoadSettings();
                MessageBox.Show("Đã khôi phục mặc định!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tblMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timerExpand_Tick(object sender, EventArgs e)
        {
            if (panelMenu.Width < menuWidthMax)
            {
                panelMenu.Width += animationStep;
                // Đảm bảo không vượt quá
                if (panelMenu.Width > menuWidthMax)
                    panelMenu.Width = menuWidthMax;
            }
            else
            {
                timerExpand.Stop();
            }
        }

        private void timerCollapse_Tick(object sender, EventArgs e)
        {
            if (panelMenu.Width > menuWidthMin)
            {
                panelMenu.Width -= animationStep;
                // Đảm bảo không nhỏ hơn
                if (panelMenu.Width < menuWidthMin)
                    panelMenu.Width = menuWidthMin;
            }
            else
            {
                timerCollapse.Stop();
            }
        }

        private void btnQuanLyNguoiThue_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void btnQuanLyBaoTri_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void btnTongquan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new TongQuan());
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void btnQuanLyTaiChinh_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void btnQuanLyThanhToan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void btnQuanLyHopDong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

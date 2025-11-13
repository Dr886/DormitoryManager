using Quanlythuenha;
using QuanLyThueNha.DAO;
using QuanLyThueNha.DTO;
using System;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;


namespace QuanLyThueNha
{
    public partial class Quan_Ly_Nguoi_Thue : Form
    {
        int menuWidthMax = 200;
        int menuWidthMin = 70;
        int animationStep = 30;
        private PrivateFontCollection pfc = new PrivateFontCollection();
        private BindingSource tenantSource = new BindingSource();

        // Biến để lưu phông chữ
        Font montserratItalic;
        Font montserratBold;
        Font montserratRegular;
        FontFamily montserratItalicFamily;
        FontFamily montserratRegularFamily;
        FontFamily montserratBoldFamily;

        public Quan_Ly_Nguoi_Thue()
        {
            InitializeComponent();
            dgv_NgThue.DataSource = tenantSource;

            // Gọi hàm khởi tạo dữ liệu
            LoadTenantList();
            AddTenantBinding();
            LoadCustomFont();
        }

       

        private void LoadTenantList()
        {
            tenantSource.DataSource = TenantDAO.Instance.LoadTenantList(); // Trả về List<TenantDTO>
            dgv_NgThue.DataSource = tenantSource;
        }

        private void AddTenantBinding()
        {
            // Xóa binding cũ để tránh trùng lỗi
            txt_QLNT_MaKH.DataBindings.Clear();
            tB_CCCD_NT.DataBindings.Clear();
            txtHoTen_NT.DataBindings.Clear();
            txtSDT_NT.DataBindings.Clear();
            dTP_QLNT_NgayVao.DataBindings.Clear();
            dTP_QLNT_NgayTra.DataBindings.Clear();
            tB_QLNT_TT.DataBindings.Clear();

            // Gắn binding theo PROPERTY NAME trong TenantDTO (phải viết đúng chữ HOA)
            txt_QLNT_MaKH.DataBindings.Add(new Binding("Text", tenantSource, "TenantId", true, DataSourceUpdateMode.Never));
            tB_CCCD_NT.DataBindings.Add(new Binding("Text", tenantSource, "CIN", true, DataSourceUpdateMode.Never));
            txtHoTen_NT.DataBindings.Add(new Binding("Text", tenantSource, "FullName", true, DataSourceUpdateMode.Never));
            txtSDT_NT.DataBindings.Add(new Binding("Text", tenantSource, "Phone", true, DataSourceUpdateMode.Never));
            dTP_QLNT_NgayVao.DataBindings.Add(new Binding("Value", tenantSource, "StartDate", true, DataSourceUpdateMode.Never));
            dTP_QLNT_NgayTra.DataBindings.Add(new Binding("Value", tenantSource, "EndDate", true, DataSourceUpdateMode.Never));
            tB_QLNT_TT.DataBindings.Add(new Binding("Text", tenantSource, "Status", true, DataSourceUpdateMode.Never));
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
            btnDangXuat.Font = new Font(montserratRegularFamily, 12, FontStyle.Regular);
        }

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
        private void Quan_Ly_Nguoi_Thue_Load(object sender, EventArgs e)
        {
            LoadTenantList();
            AddTenantBinding();
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
        }

        



        private void bTTimKiem_NT_Click(object sender, EventArgs e)
        {
            tenantSource.DataSource = TenantDAO.Instance.SearchTenant(txtTimKiem.Text); // Trả về List<TenantDTO>
            dgv_NgThue.DataSource = tenantSource;
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtHoTen_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void lblPhong_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPhong_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblNgayVao_Click(object sender, EventArgs e)
        {

        }

        private void txtNgayVao_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnTongQuan_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void btnPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());

        }

        private void btnHopDong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());
        }

        private void btnTaiChinh_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void btnBaoTri_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void btnTongquan_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new TongQuan());
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void btnQuanLyNguoiThue_Click(object sender, EventArgs e)
        {
            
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

        private void btnQuanLyBaoTri_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void btnBaoCao_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnCaiDat_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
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

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            string tenantId = Utils.GenerateId("T");
            if (string.IsNullOrWhiteSpace(txtHoTen_NT.Text))
            {
                MessageBox.Show("Vui lòng nhập tên người thuê!");
                return;
            }
            TenantDTO t = new TenantDTO
            {
                TenantId = txt_QLNT_MaKH.Text,
                CIN = tB_CCCD_NT.Text,
                FullName = txtHoTen_NT.Text,
                Phone = txtSDT_NT.Text,
                StartDate = dTP_QLNT_NgayVao.Value,
                EndDate = dTP_QLNT_NgayTra.Value,
                Status = tB_QLNT_TT.Text
            };

            if (TenantDAO.Instance.InsertTenant(t))
            {
                MessageBox.Show("Thêm người thuê thành công!");
                LoadTenantList();
            }
            else
            {
                MessageBox.Show("Lỗi khi thêm người thuê!");
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string id = txt_QLNT_MaKH.Text;
            if (TenantDAO.Instance.DeleteTenant(id))
            {
                MessageBox.Show("Xóa người thuê thành công!");
                LoadTenantList();
            }
            else
            {
                MessageBox.Show("Xóa thất bại!");
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            TenantDTO t = new TenantDTO
            {
                TenantId = txt_QLNT_MaKH.Text,
                CIN = tB_CCCD_NT.Text,
                FullName = txtHoTen_NT.Text,
                Phone = txtSDT_NT.Text,
                StartDate = dTP_QLNT_NgayVao.Value,
                EndDate = dTP_QLNT_NgayTra.Value,
                Status = tB_QLNT_TT.Text
            };

            if (TenantDAO.Instance.UpdateTenant(t))
            {
                MessageBox.Show("Cập nhật người thuê thành công!");
                LoadTenantList();
            }
            else
            {
                MessageBox.Show("Cập nhật thất bại!");
            }
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new DangNhap());
        }
    }
}
using QuanLyThueNha.DAO;
using QuanLyThueNha.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThueNha
{
    public partial class Quan_Ly_Bao_Tri : Form
    {
        private TongQuan parentForm;
        private BindingSource maintenanceList = new BindingSource();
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
        public Quan_Ly_Bao_Tri()
        {
            InitializeComponent();
            LoadMaintenanceList();
            AddMaintenanceBinding();
            LoadCustomFont();
        }

        private void LoadMaintenanceList()
        {
            maintenanceList.DataSource = MaintenanceDAO.Instance.LoadMaintenanceList();
            dataGV_SuCo.DataSource = maintenanceList;
        }


        private void AddMaintenanceBinding()
        {
            tB_MaDon_BT.DataBindings.Clear();
            tB_MaPh_BT.DataBindings.Clear();
            tB_SuCo_BT.DataBindings.Clear();
            tB_MoTa_BT.DataBindings.Clear();
            tB_TrangThai_BT.DataBindings.Clear();
            dTP_NgayBao_BT.DataBindings.Clear();
            dTP_NgayCN_BT.DataBindings.Clear();

            tB_MaDon_BT.DataBindings.Add(new Binding("Text", maintenanceList, "MaintenanceId"));
            tB_MaPh_BT.DataBindings.Add(new Binding("Text", maintenanceList, "RoomId"));
            tB_SuCo_BT.DataBindings.Add(new Binding("Text", maintenanceList, "Report"));
            tB_MoTa_BT.DataBindings.Add(new Binding("Text", maintenanceList, "Description"));
            tB_TrangThai_BT.DataBindings.Add(new Binding("Text", maintenanceList, "Status"));
            dTP_NgayBao_BT.DataBindings.Add(new Binding("Value", maintenanceList, "CreatedAt"));
            dTP_NgayCN_BT.DataBindings.Add(new Binding("Value", maintenanceList, "UpdatedAt"));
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
            btnDangXuat.Font = new Font(montserratRegularFamily, 12, FontStyle.Regular);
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

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Quan_Ly_Bao_Tri_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void bT_TongQuan_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void bTQuanLyPhong_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void bTQL_NguoiThue_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void bTQL_HopDong_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());
        }

        private void bT_TaiChinh_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void bT_ThanhToan_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void bT_BaoCao_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void bT_CaiDat_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void bT_TimKiem_Ph_Click(object sender, EventArgs e)
        {
            maintenanceList.DataSource = MaintenanceDAO.Instance.SearchMaintenance(tB_Tim_BT.Text);
            dataGV_SuCo.DataSource = maintenanceList;
        }

        private void bT_Them_Ph_Click(object sender, EventArgs e)
        {
            MaintenanceDTO m = new MaintenanceDTO()
            {
                MaintenanceId = Guid.NewGuid().ToString().Substring(0, 8),
                RoomId = tB_MaPh_BT.Text,
                Report = tB_SuCo_BT.Text,
                Description = tB_MoTa_BT.Text,
                Status = tB_TrangThai_BT.Text,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (MaintenanceDAO.Instance.InsertMaintenance(m))
            {
                MessageBox.Show("Thêm phiếu bảo trì thành công!");
                LoadMaintenanceList();
            }
        }

        private void bT_Xoa_Ph_Click(object sender, EventArgs e)
        {
            string id = tB_MaDon_BT.Text;
            if (MaintenanceDAO.Instance.DeleteMaintenance(id))
            {
                MessageBox.Show("Xóa phiếu bảo trì thành công!");
                LoadMaintenanceList();
            }
        }

        private void bT_Sua_Ph_Click(object sender, EventArgs e)
        {
            if (dataGV_SuCo.CurrentRow == null) return;

            MaintenanceDTO m = new MaintenanceDTO()
            {
                MaintenanceId = tB_MaDon_BT.Text,
                RoomId = tB_MaPh_BT.Text,
                Report = tB_SuCo_BT.Text,
                Description = tB_MoTa_BT.Text,
                Status = tB_TrangThai_BT.Text,
                CreatedAt = dTP_NgayBao_BT.Value,
                UpdatedAt = DateTime.Now
            };

            if (MaintenanceDAO.Instance.UpdateMaintenance(m))
            {
                MessageBox.Show("Cập nhật phiếu bảo trì thành công!");
                LoadMaintenanceList();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tblMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTongquan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new TongQuan());
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void btnQuanLyNguoiThue_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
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

        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            MaintenanceDTO m = new MaintenanceDTO()
            {
                MaintenanceId = Guid.NewGuid().ToString().Substring(0, 8),
                RoomId = tB_MaPh_BT.Text,
                Report = tB_SuCo_BT.Text,
                Description = tB_MoTa_BT.Text,
                Status = tB_TrangThai_BT.Text,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            };

            if (MaintenanceDAO.Instance.InsertMaintenance(m))
            {
                MessageBox.Show("Thêm phiếu bảo trì thành công!");
                LoadMaintenanceList();
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGV_SuCo.CurrentRow == null) return;

            MaintenanceDTO m = new MaintenanceDTO()
            {
                MaintenanceId = tB_MaDon_BT.Text,
                RoomId = tB_MaPh_BT.Text,
                Report = tB_SuCo_BT.Text,
                Description = tB_MoTa_BT.Text,
                Status = tB_TrangThai_BT.Text,
                CreatedAt = dTP_NgayBao_BT.Value,
                UpdatedAt = DateTime.Now
            };

            if (MaintenanceDAO.Instance.UpdateMaintenance(m))
            {
                MessageBox.Show("Cập nhật phiếu bảo trì thành công!");
                LoadMaintenanceList();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string id = tB_MaDon_BT.Text;
            if (MaintenanceDAO.Instance.DeleteMaintenance(id))
            {
                MessageBox.Show("Xóa phiếu bảo trì thành công!");
                LoadMaintenanceList();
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
    }
}

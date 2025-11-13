using Quanlythuenha;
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
    public partial class Quan_Ly_Tai_Chinh : Form
    {
        int menuWidthMax = 200;
        int menuWidthMin = 70;
        int animationStep = 30;
        private PrivateFontCollection pfc = new PrivateFontCollection();
        private BindingSource paymentList = new BindingSource();
        private BindingSource costList = new BindingSource();
        // Biến để lưu phông chữ
        Font montserratItalic;
        Font montserratBold;
        Font montserratRegular;
        FontFamily montserratItalicFamily;
        FontFamily montserratRegularFamily;
        FontFamily montserratBoldFamily;
        public Quan_Ly_Tai_Chinh()
        {
            InitializeComponent();

            LoadPaymentList();
            LoadCostList();

            AddPaymentBinding();
            AddCostBinding();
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


        private void LoadPaymentList()
        {
            paymentList.DataSource = PaymentDAO.Instance.LoadPaymentList();
            dgv_Thu_TC.DataSource = paymentList;
        }

        private void LoadCostList()
        {
            costList.DataSource = CostDAO.Instance.LoadCostList();
            dGV_Chi_TC.DataSource = costList;
        }

        private void AddPaymentBinding()
        {
            tB_MaTT_TCT.DataBindings.Add(new Binding("Text", paymentList, "PaymentId", true, DataSourceUpdateMode.Never));
            tB_MaHD_TCT.DataBindings.Add(new Binding("Text", paymentList, "ContractId", true, DataSourceUpdateMode.Never));
            tB_Thang_TCT.DataBindings.Add(new Binding("Text", paymentList, "Month", true, DataSourceUpdateMode.Never));
            tB_ChiPhi_TCT.DataBindings.Add(new Binding("Text", paymentList, "RentAmount", true, DataSourceUpdateMode.Never));
            tB_Dien_TCT.DataBindings.Add(new Binding("Text", paymentList, "ElecFee", true, DataSourceUpdateMode.Never));
            tB_Nuoc_TCT.DataBindings.Add(new Binding("Text", paymentList, "WaterFee", true, DataSourceUpdateMode.Never));
            tB_Xe_TCT.DataBindings.Add(new Binding("Text", paymentList, "ParkingFee", true, DataSourceUpdateMode.Never));
            tB_DaTra_TCT.DataBindings.Add(new Binding("Text", paymentList, "PaidAmount", true, DataSourceUpdateMode.Never));
            tB_TrangThai_TCT.DataBindings.Add(new Binding("Text", paymentList, "Status", true, DataSourceUpdateMode.Never));
        }


        private void AddCostBinding()
        {
            tB_MaChi_TCC.DataBindings.Add(new Binding("Text", costList, "ExpenseId", true, DataSourceUpdateMode.Never));
            tB_Phong_TCC.DataBindings.Add(new Binding("Text", costList, "RoomId", true, DataSourceUpdateMode.Never));
            tB_Kieu_TCC.DataBindings.Add(new Binding("Text", costList, "Type", true, DataSourceUpdateMode.Never));
            dTP_NgayChi_TCC.DataBindings.Add(new Binding("Value", costList, "Date", true, DataSourceUpdateMode.Never));
            tB_SoLuong_TCC.DataBindings.Add(new Binding("Text", costList, "Quantity", true, DataSourceUpdateMode.Never));
            tB_Tien_TCC.DataBindings.Add(new Binding("Text", costList, "UnitPrice", true, DataSourceUpdateMode.Never));
            tB_Ghichu_TCC.DataBindings.Add(new Binding("Text", costList, "Note", true, DataSourceUpdateMode.Never));
        }


        private void Quan_Ly_Tai_Chinh_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
        }

        private void bTQuanLyPhong_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());

        }

        private void bT_QL_TaiChinh_TCT_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bT_TongQuan_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void bTQL_NguoiThue_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void bTQL_HopDong_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());
        }

        private void bT_QL_ThanhToan_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void bT_QL_BaoTri_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void bT_BaoCao_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void bT_CaiDat_TCT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void bT_TimKiem_TCT_Click(object sender, EventArgs e)
        {
            paymentList.DataSource = PaymentDAO.Instance.SearchPayment(tB_TimKiem_TCT.Text);
            dgv_Thu_TC.DataSource = paymentList;
        }

        private void bT_Them_TCT_Click(object sender, EventArgs e)
        {
            try
            {
                PaymentDTO p = new PaymentDTO()
                {
                    PaymentId = Guid.NewGuid().ToString().Substring(0, 8),
                    ContractId = tB_MaHD_TCT.Text,
                    Month = DateTime.Now.Month.ToString(),
                    RentAmount = decimal.Parse(tB_ChiPhi_TCT.Text),
                    PaidAmount = decimal.Parse(tB_DaTra_TCT.Text),
                    ElecFee = 0,
                    WaterFee = 0,
                    ParkingFee = 0,
                    Status = tB_TrangThai_TCT.Text
                };

                if (PaymentDAO.Instance.InsertPayment(p))
                {
                    MessageBox.Show("Thêm khoản thu thành công!");
                    LoadPaymentList();
                }
            }
            catch
            {
                MessageBox.Show("Lỗi khi thêm khoản thu. Vui lòng kiểm tra dữ liệu nhập!");
            }
        }

        private void bT_Xoa_TCT_Click(object sender, EventArgs e)
        {
            if (dgv_Thu_TC.CurrentRow != null)
            {
                string id = ((PaymentDTO)dgv_Thu_TC.CurrentRow.DataBoundItem).PaymentId;
                if (PaymentDAO.Instance.DeletePayment(id))
                {
                    MessageBox.Show("Xóa khoản thu thành công!");
                    LoadPaymentList();
                }
            }
        }

        private void bT_Sua_TCT_Click(object sender, EventArgs e)
        {
            if (dgv_Thu_TC.CurrentRow == null) return;

            PaymentDTO p = new PaymentDTO()
            {
                PaymentId = ((PaymentDTO)dgv_Thu_TC.CurrentRow.DataBoundItem).PaymentId,
                ContractId = tB_MaHD_TCT.Text,
                Month = DateTime.Now.Month.ToString(),
                RentAmount = decimal.Parse(tB_ChiPhi_TCT.Text),
                PaidAmount = decimal.Parse(tB_DaTra_TCT.Text),
                ElecFee = 0,
                WaterFee = 0,
                ParkingFee = 0,
                Status = tB_TrangThai_TCT.Text
            };

            if (PaymentDAO.Instance.UpdatePayment(p))
            {
                MessageBox.Show("Cập nhật khoản thu thành công!");
                LoadPaymentList();
            }
        }

        private void bt_Tim_TCC_Click(object sender, EventArgs e)
        {
            costList.DataSource = CostDAO.Instance.SearchCost(tB_TimKiem_TCC.Text);
            dGV_Chi_TC.DataSource = costList;
        }

        private void bT_Them_TCC_Click(object sender, EventArgs e)
        {
            
            try
            {
                CostDTO c = new CostDTO()
                {
                    ExpenseId = Guid.NewGuid().ToString().Substring(0, 8),
                    RoomId = "ROOM_1",
                    Type = tB_Kieu_TCC.Text,
                    Date = DateTime.Now,
                    Quantity = 1,
                    UnitPrice = decimal.Parse(tB_Tien_TCC.Text),
                    Note = tB_Ghichu_TCC.Text
                };

                if (CostDAO.Instance.InsertCost(c))
                {
                    MessageBox.Show("Thêm khoản chi thành công!");
                    LoadCostList();
                }
            }
            catch
            {
                MessageBox.Show("Lỗi khi thêm khoản chi!");
            }
        }

        private void bT_Xoa_TCC_Click(object sender, EventArgs e)
        {
            if (dGV_Chi_TC.CurrentRow != null)
            {
                string id = ((CostDTO)dGV_Chi_TC.CurrentRow.DataBoundItem).ExpenseId;
                if (CostDAO.Instance.DeleteCost(id))
                {
                    MessageBox.Show("Xóa khoản chi thành công!");
                    LoadCostList();
                }
            }
        }

        private void bT_Sua_TCC_Click(object sender, EventArgs e)
        {
            if (dGV_Chi_TC.CurrentRow == null) return;

            CostDTO c = new CostDTO()
            {
                ExpenseId = ((CostDTO)dGV_Chi_TC.CurrentRow.DataBoundItem).ExpenseId,
                RoomId = "ROOM_1",
                Type = tB_Kieu_TCC.Text,
                Date = DateTime.Now,
                Quantity = 1,
                UnitPrice = decimal.Parse(tB_Tien_TCC.Text),
                Note = tB_Ghichu_TCC.Text
            };

            if (CostDAO.Instance.UpdateCost(c))
            {
                MessageBox.Show("Cập nhật khoản chi thành công!");
                LoadCostList();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void dGV_Chi_TC_CellContentClick(object sender, DataGridViewCellEventArgs e)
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

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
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

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new DangNhap());
        }

        private void tblMenu_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

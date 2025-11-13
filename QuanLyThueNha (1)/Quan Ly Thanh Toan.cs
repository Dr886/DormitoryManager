using QuanLyThueNha.DAO;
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
    public partial class Quan_Ly_Thanh_Toan : Form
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
        public Quan_Ly_Thanh_Toan()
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

        private void LoadPaymentList()
        {
            dGV_ThanhToan.DataSource = PaymentManagerDAO.Instance.GetPaymentSummary();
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Quan_Ly_Thanh_Toan_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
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

        private void bT_BaoTri_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());
        }

        private void bT_BaoCao_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void bT_CaiDat_TT_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void bT_ThanhToan_TT_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            if (PaymentManagerDAO.Instance.InsertPaymentRecord(
         Phong_TT.Text, decimal.Parse(TongThu_TT.Text), decimal.Parse(tB_PhiPhatSinh_TT.Text), cB_TrangThai_TT.Text))
            {
                MessageBox.Show("Thêm thành công!");
                LoadPaymentList();
            }
        }

        private void Them_TT_Click(object sender, EventArgs e)
        {

        }

        private void Xoa_TT_Click(object sender, EventArgs e)
        {

        }

        private void Sua_TT_Click(object sender, EventArgs e)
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

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (PaymentManagerDAO.Instance.UpdatePaymentRecord(
        Phong_TT.Text, decimal.Parse(TongThu_TT.Text), decimal.Parse(tB_PhiPhatSinh_TT.Text), cB_TrangThai_TT.Text))
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadPaymentList();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (PaymentManagerDAO.Instance.DeletePaymentRecord(Phong_TT.Text))
            {
                MessageBox.Show("Xóa thành công!");
                LoadPaymentList();
            }
        }

        private string GetCellString(DataGridView grid, string columnName)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains(columnName))
                return string.Empty;

            object value = grid.CurrentRow.Cells[columnName].Value;
            return value?.ToString() ?? string.Empty;
        }
        private void bT_GuiTB_TT_Click(object sender, EventArgs e)
        {
            try
            {
                // Lấy tên phòng từ DataGridView (cột hiển thị là “Phòng”)
                string roomName = GetCellString(dGV_ThanhToan, "Phòng");
                if (string.IsNullOrEmpty(roomName))
                {
                    MessageBox.Show("Vui lòng chọn phòng cần gửi thông báo!", "Thông báo");
                    return;
                }

                // Lấy số điện thoại người thuê từ DAO
                string phone = PaymentNoticeDAO.Instance.GetTenantPhoneByRoomName(roomName);

                if (string.IsNullOrWhiteSpace(phone))
                {
                    MessageBox.Show($"Không tìm thấy số điện thoại cho phòng {roomName}!", "Lỗi");
                    return;
                }

                // Giả lập gửi SMS
                MessageBox.Show($"Đang gửi thông báo tiền phòng cho phòng {roomName} tới số điện thoại {phone}.",
                                "Gửi thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi thông báo: " + ex.Message);
            }
        }

        private void bT_XuatHD_TT_Click(object sender, EventArgs e)
        {
            // nếu chưa chọn dòng nào thì chọn dòng hiện tại đầu tiên
            if (dGV_ThanhToan.SelectedRows.Count == 0 && dGV_ThanhToan.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phòng trong bảng trước khi in hóa đơn!",
                                "Chưa chọn phòng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // lấy dòng đang chọn
            DataGridViewRow selectedRow = dGV_ThanhToan.SelectedRows.Count > 0
                ? dGV_ThanhToan.SelectedRows[0]
                : dGV_ThanhToan.CurrentRow;

            string room = selectedRow.Cells["Phòng"].Value?.ToString() ?? "Không rõ";
            string revenue = selectedRow.Cells["Tổng thu"].Value?.ToString() ?? "0";
            string extra = selectedRow.Cells["Phí phát sinh"].Value?.ToString() ?? "0";
            string total = selectedRow.Cells["Tổng phải trả"].Value?.ToString() ?? "0";
            string status = selectedRow.Cells["Trạng thái"].Value?.ToString() ?? "";

            // tên file
            string fileName = $"{room}_HoaDon_{DateTime.Now:MM_yyyy}.txt";
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
            string filePath = Path.Combine(desktop, fileName);

            using (var sw = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                sw.WriteLine("==============================================");
                sw.WriteLine("                 HÓA ĐƠN THU TIỀN");
                sw.WriteLine("==============================================");
                sw.WriteLine($"Phòng: {room}");
                sw.WriteLine($"Ngày: {DateTime.Now:dd/MM/yyyy}");
                sw.WriteLine("----------------------------------------------");
                sw.WriteLine($"Tổng thu: {revenue}");
                sw.WriteLine($"Phí phát sinh: {extra}");
                sw.WriteLine($"Tổng phải trả: {total}");
                sw.WriteLine($"Tình trạng: {status}");
                sw.WriteLine("----------------------------------------------");
                sw.WriteLine("Ghi chú:");
                sw.WriteLine("- Vui lòng thanh toán trước ngày 10 của tháng.");
                sw.WriteLine();
                sw.WriteLine("PLUMERIA FAMILY");
                sw.WriteLine("E: plumeriafamily@outlook.com | T: 84 (0) 09 0808 3890");
            }

            MessageBox.Show($"Đã xuất hóa đơn ra Desktop:\n{fileName}", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}

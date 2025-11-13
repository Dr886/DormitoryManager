using QuanLyThueNha.DAO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyThueNha
{
    public partial class Bao_Cao : Form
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
        public Bao_Cao()
        {
            InitializeComponent();
            LoadCustomFont();
        }


        private void Bao_Cao_Load(object sender, EventArgs e)
        {
            dTP_DT_From.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dTP_To_DT.Value = DateTime.Now;

            dTP_From_CP.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dTP_To_CP.Value = DateTime.Now;

            dTP_From_LN.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dTP_To_LN.Value = DateTime.Now;

            dTP_From_CN.Value = new DateTime(DateTime.Now.Year, 1, 1);
            dTP_To_CN.Value = DateTime.Now;
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));

            LoadDefaultReport();
        }

        private void LoadDefaultReport()
        {
            DateTime start = new DateTime(DateTime.Now.Year, 1, 1);
            DateTime end = DateTime.Now;

            dGV_DT_BC.DataSource = ReportDAO.Instance.GetRevenueByDateRange(start, end);
            dGV_CP_BC.DataSource = ReportDAO.Instance.GetCostByDateRange(start, end);
            dGV_LN_BC.DataSource = ReportDAO.Instance.GetProfitByDateRange(start, end);
            dGV_TT_BC.DataSource = ReportDAO.Instance.GetRoomStatus();
            dGV_CN_BC.DataSource = ReportDAO.Instance.GetDebtsByDateRange(start, end);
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

        private void bTQuanLyPhong_Click(object sender, EventArgs e)
        {
            
        }

        private void bT_ThanhToan_TQ_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bT_TongQuan_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void bTQuanLyPhong_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void bTQL_NguoiThue_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void bTQL_HopDong_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Hop_Dong());
        }

        private void bTQL_TaiChinh_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void bT_QL_ThanhToan_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void bT_QL_BaoTri_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Bao_Tri());

        }

        private void bT_BaoCao_TCC_Click(object sender, EventArgs e)
        {
           
        }

        private void bT_CaiDat_TCC_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dGV_TT_BC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dGV_DT_BC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker9_ValueChanged(object sender, EventArgs e)
        {

        }

        private void bT_DThu_BC_Click(object sender, EventArgs e)
        {
            dGV_DT_BC.DataSource = ReportDAO.Instance.GetRevenueByDateRange(dTP_DT_From.Value, dTP_To_DT.Value);
        }

        private void bT_CPhi_BC_Click(object sender, EventArgs e)
        {
            dGV_CP_BC.DataSource = ReportDAO.Instance.GetCostByDateRange(dTP_From_CP.Value, dTP_To_CP.Value);
        }

        private void bT_LNhuan_BC_Click(object sender, EventArgs e)
        {
            dGV_LN_BC.DataSource = ReportDAO.Instance.GetProfitByDateRange(dTP_From_LN.Value, dTP_To_LN.Value);
        }

        private void bT_TTrang_BC_Click(object sender, EventArgs e)
        {
            dGV_TT_BC.DataSource = ReportDAO.Instance.GetRoomStatus();
        }

        private void bT_CNo_BC_Click(object sender, EventArgs e)
        {
            dGV_CN_BC.DataSource = ReportDAO.Instance.GetDebtsByDateRange(dTP_From_CN.Value, dTP_To_CN.Value);
        }

        private DataGridView GetCurrentGrid()
        {
            switch (tabCon_Bao_Cao.SelectedTab.Name)
            {
                case "tabPage1": return dGV_DT_BC;
                case "tabPage2": return dGV_CP_BC;
                case "tabPage3": return dGV_LN_BC;
                case "tabPage4": return dGV_TT_BC;
                case "tabPage5": return dGV_CN_BC;
                default: return null;
            }
        }

        private void ExportToExcelCSV(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "Excel CSV|*.csv",
                Title = "Lưu báo cáo Excel (CSV)"
            };

            if (save.ShowDialog() != DialogResult.OK) return;

            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(save.FileName, false, Encoding.UTF8))
            {
                // Ghi dòng tiêu đề
                for (int i = 0; i < grid.Columns.Count; i++)
                {
                    writer.Write(grid.Columns[i].HeaderText);
                    if (i < grid.Columns.Count - 1) writer.Write(",");
                }
                writer.WriteLine();

                // Ghi dữ liệu
                foreach (DataGridViewRow row in grid.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        for (int i = 0; i < grid.Columns.Count; i++)
                        {
                            var cellValue = row.Cells[i].Value?.ToString()?.Replace(",", " ") ?? "";
                            writer.Write(cellValue);
                            if (i < grid.Columns.Count - 1) writer.Write(",");
                        }
                        writer.WriteLine();
                    }
                }
            }

            MessageBox.Show("Xuất file CSV thành công!", "Thành công");
        }

        private void ExportToRealPDF(DataGridView grid)
        {
            if (grid == null || grid.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "PDF File|*.pdf",
                Title = "Lưu báo cáo PDF"
            };

            if (save.ShowDialog() != DialogResult.OK) return;

            // --- Chuẩn bị nội dung cần in ---
            StringBuilder content = new StringBuilder();
            content.AppendLine("========================================");
            content.AppendLine($"BÁO CÁO - {tabCon_Bao_Cao.SelectedTab.Text.ToUpper()}");
            content.AppendLine($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}");
            content.AppendLine("========================================");
            content.AppendLine();

            // Ghi tiêu đề cột
            foreach (DataGridViewColumn col in grid.Columns)
            {
                content.Append(col.HeaderText.PadRight(20));
            }
            content.AppendLine();
            content.AppendLine(new string('-', 20 * grid.Columns.Count));

            // Ghi dữ liệu
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (!row.IsNewRow)
                {
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        content.Append((cell.Value?.ToString() ?? "").PadRight(20));
                    }
                    content.AppendLine();
                }
            }

            content.AppendLine();
            content.AppendLine("========================================");
            content.AppendLine("BÁO CÁO HOÀN THÀNH");

            // --- In ra PDF ---
            PrintDocument doc = new PrintDocument();
            doc.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            doc.PrinterSettings.PrintToFile = true;
            doc.PrinterSettings.PrintFileName = save.FileName;

            string text = content.ToString();
            int currentChar = 0;

            doc.PrintPage += (sender, e) =>
            {
                int chars, lines;
                Font font = new Font("Consolas", 10);
                RectangleF marginBounds = e.MarginBounds;

                e.Graphics.MeasureString(text.Substring(currentChar), font, marginBounds.Size, StringFormat.GenericTypographic, out chars, out lines);
                e.Graphics.DrawString(text.Substring(currentChar, chars), font, Brushes.Black, marginBounds, StringFormat.GenericTypographic);
                currentChar += chars;
                e.HasMorePages = currentChar < text.Length;
            };

            doc.Print();

            MessageBox.Show("Xuất file PDF thành công!", "Thông báo");
        }

        private void buttonExcel_Click(object sender, EventArgs e)
        {
            DataGridView grid = GetCurrentGrid();
            ExportToExcelCSV(grid);
        }

        private void buttonPDF_Click(object sender, EventArgs e)
        {
            DataGridView grid = GetCurrentGrid();
            ExportToRealPDF(grid);
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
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

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

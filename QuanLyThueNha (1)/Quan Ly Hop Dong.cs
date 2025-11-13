using Quanlythuenha;
using QuanLyThueNha.DAO;
using QuanLyThueNha.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyThueNha
{
    public partial class Quan_Ly_Hop_Dong : Form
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
        BindingSource contractList = new BindingSource();
        
        public Quan_Ly_Hop_Dong()
        {
            InitializeComponent();
            LoadContractList();
            AddContractBinding();
            LoadCustomFont();
        }

        
        private void AddContractBinding()
        {
            txtMaHD_HD.DataBindings.Clear();
            txtMaPhong_HD.DataBindings.Clear();
            dTP_QLHP_BD.DataBindings.Clear();
            dTP_QLHP_KT.DataBindings.Clear();
            tB_TienCoc_HD.DataBindings.Clear();
            txtGhiChu_HD.DataBindings.Clear();
            cB_TrangThai_HD.DataBindings.Clear();

            txtMaHD_HD.DataBindings.Add(new Binding("Text", contractList, "ContractId", true, DataSourceUpdateMode.Never));
            txtMaPhong_HD.DataBindings.Add(new Binding("Text", contractList, "RoomId", true, DataSourceUpdateMode.Never));
            dTP_QLHP_BD.DataBindings.Add(new Binding("Value", contractList, "StartDate", true, DataSourceUpdateMode.Never));
            dTP_QLHP_KT.DataBindings.Add(new Binding("Value", contractList, "EndDate", true, DataSourceUpdateMode.Never));
            tB_TienCoc_HD.DataBindings.Add(new Binding("Text", contractList, "Deposit", true, DataSourceUpdateMode.Never));
            txtGhiChu_HD.DataBindings.Add(new Binding("Text", contractList, "Note", true, DataSourceUpdateMode.Never));
            cB_TrangThai_HD.DataBindings.Add(new Binding("Text", contractList, "Status", true, DataSourceUpdateMode.Never));
        }



        private void LoadContractList()
        {
            contractList.DataSource = ContractDAO.Instance.GetAllContracts();
            dgv_HopDong.DataSource = contractList;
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

        private void Quan_Ly_Hop_Dong_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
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

        private void bT_Xoa_HD_Click(object sender, EventArgs e)
        {
            string id = txtMaHD_HD.Text;
            if (ContractDAO.Instance.DeleteContract(id))
            {
                MessageBox.Show("Xóa hợp đồng thành công!");
                LoadContractList();
            }
            else
                MessageBox.Show("Xóa thất bại!");
        }

        

        private void bT_TimKiem_HD_Click(object sender, EventArgs e)
        {
            contractList.DataSource = ContractDAO.Instance.SearchContract(tB_TimKiem_HD.Text);
            dgv_HopDong.DataSource = contractList;
        }

        private void btnTongQuan_Click(object sender, EventArgs e)
        {
            FormManager.ShowMainForm(); // trở về form Tổng quan
            this.Close();
        }

        private void txtTenPhong_TextChanged(object sender, EventArgs e)
        {

        }

        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnTaiChinh_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Tai_Chinh());
        }

        private void bT_MoHD_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHD_HD.Text))
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần xuất!");
                return;
            }

            DataTable dt = ContractDAO.Instance.GetContractById(txtMaHD_HD.Text);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hợp đồng này!");
                return;
            }

            DataRow row = dt.Rows[0];
            string templatePath = Path.Combine(Application.StartupPath, "Templates", "HopDong_Mau.txt");

            if (!File.Exists(templatePath))
            {
                MessageBox.Show("Không tìm thấy mẫu hợp đồng!");
                return;
            }

            string content = File.ReadAllText(templatePath);
            content = content.Replace("[MAHD]", row["contract_id"].ToString());
            content = content.Replace("[MAPHONG]", row["room_id"].ToString());
            content = content.Replace("[NGAYBD]", Convert.ToDateTime(row["start_date"]).ToString("dd/MM/yyyy"));
            content = content.Replace("[NGAYKT]", Convert.ToDateTime(row["end_date"]).ToString("dd/MM/yyyy"));
            content = content.Replace("[TIENCOC]", string.Format("{0:N0}", row["deposit"]));
            content = content.Replace("[TRANGTHAI]", row["status"].ToString());
            content = content.Replace("[GHICHU]", row["note"].ToString());

            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "Text file|*.txt|Word file|*.docx",
                Title = "Lưu hợp đồng thuê nhà"
            };

            if (save.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllText(save.FileName, content, Encoding.UTF8);
                MessageBox.Show("Xuất hợp đồng thành công!");
            }
        }

        private void btnPhong_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Phong());
        }

        private void btnNguoiThue_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Nguoi_Thue());
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Quan_Ly_Thanh_Toan());
        }

        private void btnBaoTri_Click(object sender, EventArgs e)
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

        private void BT_KTraHD_HD_Click(object sender, EventArgs e)
        {
            var data = ContractDAO.Instance.GetExpiringContracts();
            dgv_HopDong.DataSource = data;
            MessageBox.Show($"Có {data.Rows.Count} hợp đồng sắp hết hạn!");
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

        private void btnTongquan_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new TongQuan());
        }

        private void btnQuanLyHopDong_Click(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new DangNhap());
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

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            string roomId = txtMaPhong_HD.Text.Trim();

            // --- (1) Kiểm tra phòng có tồn tại ---
            if (!RoomDAO.Instance.CheckRoomExists(roomId))
            {
                MessageBox.Show("Mã phòng không tồn tại trong hệ thống. Vui lòng nhập đúng Room ID!",
                                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- (2) Kiểm tra phòng có đang được thuê hay không ---
            if (RoomDAO.Instance.HasActiveContract(roomId))
            {
                MessageBox.Show("Phòng này đang có hợp đồng hiệu lực, không thể tạo hợp đồng mới!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- (3) Kiểm tra thời gian hợp đồng hợp lệ (>= 6 tháng) ---
            DateTime start = dTP_QLHP_BD.Value;
            DateTime end = dTP_QLHP_KT.Value;
            if (!Utils.IsValidContractDuration(start, end))
            {
                MessageBox.Show("Hợp đồng tối thiểu phải có thời hạn ít nhất 6 tháng!",
                                "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- (4) Kiểm tra tiền cọc hợp lệ ---
            if (!decimal.TryParse(tB_TienCoc_HD.Text, out decimal deposit) || deposit <= 0)
            {
                MessageBox.Show("Vui lòng nhập số tiền cọc hợp lệ!",
                                "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // --- (5) Tạo đối tượng hợp đồng ---
                ContractDTO c = new ContractDTO
                {
                    ContractId = Utils.GenerateId("C"), // sinh mã tự động
                    RoomId = roomId,
                    StartDate = start,
                    EndDate = end,
                    Deposit = deposit,
                    Note = txtGhiChu_HD.Text,
                    Status = cB_TrangThai_HD.Text
                };

                // --- (6) Thêm hợp đồng ---
                if (ContractDAO.Instance.InsertContract(c))
                {
                    MessageBox.Show("Thêm hợp đồng thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadContractList();
                }
                else
                {
                    MessageBox.Show("Không thể thêm hợp đồng. Vui lòng kiểm tra lại dữ liệu!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            ContractDTO c = new ContractDTO
            {
                ContractId = txtMaHD_HD.Text,
                RoomId = txtMaPhong_HD.Text,
                StartDate = dTP_QLHP_BD.Value,
                EndDate = dTP_QLHP_KT.Value,
                Deposit = decimal.Parse(tB_TienCoc_HD.Text),
                Note = txtGhiChu_HD.Text,
                Status = cB_TrangThai_HD.Text
            };

            if (ContractDAO.Instance.UpdateContract(c))
            {
                MessageBox.Show("Cập nhật hợp đồng thành công!");
                LoadContractList();
            }
            else
                MessageBox.Show("Cập nhật thất bại!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string id = txtMaHD_HD.Text;
            if (ContractDAO.Instance.DeleteContract(id))
            {
                MessageBox.Show("Xóa hợp đồng thành công!");
                LoadContractList();
            }
            else
                MessageBox.Show("Xóa thất bại!");
        }
    }
}
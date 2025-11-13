using Quanlythuenha;
using QuanLyThueNha.DAO;
using QuanLyThueNha.DTO;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Windows.Forms.MonthCalendar;


namespace QuanLyThueNha
{
    public partial class Quan_Ly_Phong : Form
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
        BindingSource roomSource = new BindingSource();


        public Quan_Ly_Phong()
        {
            InitializeComponent();
            LoadCustomFont();
            //dgv_Phong.DataSource = roomSource;
            panelMenu.Width = menuWidthMin;

        }

        private void LoadRoomList()
        {
            roomSource.DataSource = RoomDAO.Instance.GetRoomList();
            dgv_Phong.DataSource = roomSource;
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

        private void Quan_Ly_Phong_Load(object sender, EventArgs e)
        {
            LoadRoomList();
            AddRoomBinding();
            this.BackColor = Color.FromName(AppSettingsDAO.Instance.GetValue("Theme"));
        }

        private void AddRoomBinding()
        {
            // Xóa binding cũ (tránh lỗi trùng)
            txtMaPhong_QLP.DataBindings.Clear();
            txtGia_QLP.DataBindings.Clear();
            tB_DienTich_QLP.DataBindings.Clear();
            tB_TrangThai_QLP.DataBindings.Clear();
            tB_LoaiPh_QLP.DataBindings.Clear();
            tB_GhiChu_QLP.DataBindings.Clear();

            // Thêm binding mới – DÙNG PROPERTY NAME của RoomDTO (viết hoa chữ đầu)
            txtMaPhong_QLP.DataBindings.Add(new Binding("Text", roomSource, "RoomId", true, DataSourceUpdateMode.Never));
            txtGia_QLP.DataBindings.Add(new Binding("Text", roomSource, "Price", true, DataSourceUpdateMode.Never));
            tB_DienTich_QLP.DataBindings.Add(new Binding("Text", roomSource, "Area", true, DataSourceUpdateMode.Never));
            tB_TrangThai_QLP.DataBindings.Add(new Binding("Text", roomSource, "Status", true, DataSourceUpdateMode.Never));
            tB_LoaiPh_QLP.DataBindings.Add(new Binding("Text", roomSource, "RoomType", true, DataSourceUpdateMode.Never));
            tB_GhiChu_QLP.DataBindings.Add(new Binding("Text", roomSource, "Note", true, DataSourceUpdateMode.Never));
        }



        private void bT_TimKiem_Ph_Click(object sender, EventArgs e)
        {
            roomSource.DataSource = RoomDAO.Instance.SearchRoom(tB_TimPhong.Text);
            dgv_Phong.DataSource = roomSource;
        }

        private void bT_Them_Ph_Click(object sender, EventArgs e)
        {
            try
            {
                RoomDTO r = new RoomDTO
                {
                    RoomId = txtMaPhong_QLP.Text,
                    RoomName = tB_LoaiPh_QLP.Text,
                    Price = decimal.Parse(txtGia_QLP.Text),
                    Area = decimal.Parse(tB_DienTich_QLP.Text),
                    BonusFee = 0,
                    Note = tB_GhiChu_QLP.Text,
                    Quantity = int.Parse(tB_SoNguoi_QLP.Text),
                    Status = tB_TrangThai_QLP.Text,
                    RoomType = tB_LoaiPh_QLP.Text
                };

                if (RoomDAO.Instance.InsertRoom(r))
                {
                    MessageBox.Show("Thêm phòng thành công!");
                    LoadRoomList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void bT_Xoa_Ph_Click(object sender, EventArgs e)
        {
            
        }

        
        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTenPhong_Click(object sender, EventArgs e)
        {

        }

        private void lblNguoiThue_Click(object sender, EventArgs e)
        {

        }

        private void txtGia_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTrangThai_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {

        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {

        }



        private void txtMaPhong_QLP_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgv_Phong_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void tB_TimPhong_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string roomId = txtMaPhong_QLP.Text;
            if (!RoomDAO.Instance.DeleteRoom(roomId))
                return;
            MessageBox.Show("Xóa phòng thành công!");
            LoadRoomList();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string roomId = txtMaPhong_QLP.Text;
            if (RoomDAO.Instance.HasActiveContract(roomId))
            {
                MessageBox.Show("Không thể sửa giá thuê khi phòng đang có hợp đồng hiệu lực!");
                return;
            }
            try
            {
                RoomDTO r = new RoomDTO
                {
                    RoomId = txtMaPhong_QLP.Text,
                    RoomName = tB_LoaiPh_QLP.Text,
                    Price = decimal.Parse(txtGia_QLP.Text),
                    Area = decimal.Parse(tB_DienTich_QLP.Text),
                    BonusFee = 0,
                    Note = tB_GhiChu_QLP.Text,
                    Quantity = int.Parse(tB_SoNguoi_QLP.Text),
                    Status = tB_TrangThai_QLP.Text,
                    RoomType = tB_LoaiPh_QLP.Text
                };

                if (RoomDAO.Instance.UpdateRoom(r))
                {
                    MessageBox.Show("Cập nhật thành công!");
                    LoadRoomList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật: " + ex.Message);
            }
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                RoomDTO r = new RoomDTO
                {
                    RoomId = txtMaPhong_QLP.Text,
                    RoomName = tB_LoaiPh_QLP.Text,
                    Price = decimal.Parse(txtGia_QLP.Text),
                    Area = decimal.Parse(tB_DienTich_QLP.Text),
                    BonusFee = 0,
                    Note = tB_GhiChu_QLP.Text,
                    Quantity = int.Parse(tB_SoNguoi_QLP.Text),
                    Status = tB_TrangThai_QLP.Text,
                    RoomType = tB_LoaiPh_QLP.Text
                };

                if (RoomDAO.Instance.InsertRoom(r))
                {
                    MessageBox.Show("Thêm phòng thành công!");
                    LoadRoomList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            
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

        private void btnTongquan_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new TongQuan()); // trở về form Tổng quan
        }

        private void btnQuanLyPhong_Click(object sender, EventArgs e)
        {
            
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

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new Bao_Cao());
        }

        private void btnCaiDat_Click(object sender, EventArgs e)
        {
            FormManager.ShowForm(new CaiDat());
        }

        private void btnDangXuat_Click_1(object sender, EventArgs e)
        {
            FormManager.ShowForm(new DangNhap());
        }

        private void panelHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
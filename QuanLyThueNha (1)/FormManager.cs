using System;
using System.Windows.Forms;

namespace QuanLyThueNha
{
    public static class FormManager
    {
        private static Form currentForm;   // Form đang hiển thị hiện tại
        private static Form mainForm;      // Form tổng quan

        public static void SetMainForm(Form form)
        {
            mainForm = form;
        }

        public static void ShowForm(Form newForm)
        {
            // Ẩn form hiện tại (nếu có)
            currentForm?.Hide();

            // Lưu lại form hiện tại
            currentForm = newForm;

            // Khi form mới đóng, quay lại tổng quan
            newForm.FormClosed += (s, e) =>
            {
                currentForm = mainForm;
                mainForm.Show();
            };

            newForm.Show();
        }

        public static void ShowMainForm()
        {
            // Ẩn form hiện tại (nếu không phải tổng quan)
            if (currentForm != null && currentForm != mainForm)
                currentForm.Hide();

            mainForm.Show();
            currentForm = mainForm;
        }
    }
}

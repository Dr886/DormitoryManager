using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Quanlythuenha
{
    public class RoundButton : Button
    {
        public Color HoverBackColor { get; set; } = Color.LightBlue;
        public Color ClickBackColor { get; set; } = Color.DodgerBlue;
        private Color originalBackColor;

        public int BorderRadius { get; set; } = 20; // bán kính bo góc

        public RoundButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.SkyBlue; // màu gốc
            ForeColor = Color.White;   // màu chữ
            originalBackColor = BackColor;

            Resize += (s, e) => UpdateRegion(); // khi resize thì bo lại
        }

        private void UpdateRegion()
        {
            int radius = BorderRadius;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.StartFigure();
                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(Width - radius, 0, radius, radius, 270, 90);
                path.AddArc(Width - radius, Height - radius, radius, radius, 0, 90);
                path.AddArc(0, Height - radius, radius, radius, 90, 90);
                path.CloseFigure();
                this.Region = new Region(path);
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            UpdateRegion(); // chỉ cập nhật region, KHÔNG gọi Invalidate
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            originalBackColor = BackColor;
            BackColor = HoverBackColor;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            BackColor = originalBackColor;
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            BackColor = ClickBackColor;
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            BackColor = HoverBackColor;
        }
    }
}

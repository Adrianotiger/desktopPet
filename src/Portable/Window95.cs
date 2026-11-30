using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

// Todo: create a new form that looks like Windows 95, with a title bar, a menu bar, and a status bar.
// The form can be fixed or resizable.
// The form should have a light gray background color and should use the default Windows 95 font.

namespace DesktopPet.Portable
{
    class Window95 : Form
    {
        // Windows 95 fonts
        static public Font FontTitle { get; private set; } = new Font(FontFamily.GenericSansSerif, 15, FontStyle.Bold, GraphicsUnit.Pixel);
        static public Font FontText { get; private set; } = new Font(FontFamily.GenericSansSerif, 14, FontStyle.Regular, GraphicsUnit.Pixel);
        static public Font FontDetail { get; private set; } = new Font(FontFamily.GenericSansSerif, 12, FontStyle.Regular, GraphicsUnit.Pixel);

        // Windows 95 colors:
        static public Pen PenGray = new Pen(Color.FromArgb(193, 196, 200), 3);
        static public Pen PenBlue = new Pen(Color.FromArgb(13, 6, 164), 2);
        static public Pen PenWhite = new Pen(Color.FromArgb(255, 255, 255), 1);
        static public Pen PenBlack = new Pen(Color.FromArgb(150, 150, 150), 1);

        private string infoText = "Ready";
        /// <summary>
		/// Infotext used to show some debug info or status on the status bar.
		/// </summary>
		public string InfoText { get { return infoText; } set { var different = (infoText != value); infoText = value; if (different) this.Invalidate(new Rectangle(0, this.Height - 25, this.Width, 25)); } }

        public bool IsDialog { get; private set; }

        protected Icon iconImage;

        // Rectangles for the close button, resize button, and title bar
        private Rectangle _closeButtonRect;
        private Rectangle _resizeRect;
        private Rectangle _titleRect;

        // Helpers for moving and resizing the window
        private Point _moves;
        private Point _resizes;
        private Point _moveStart;

        public Window95()
        {
            this.Text = "DesktopPet - Windows 95";
            this.Width = 800;
            this.Height = 600;

            FormBorderStyle = FormBorderStyle.None;
            ShowIcon = false;
            AutoScaleMode = AutoScaleMode.Font;
            StartPosition = FormStartPosition.CenterScreen;
            iconImage = new Icon(Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location), 32, 32);

            IsDialog = false;

            OnResize(null);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            _closeButtonRect = new Rectangle(Width - 28, 8, 20, 20);
            _resizeRect = new Rectangle(Width - 28, Height - 28, 28, 28);
            _titleRect = new Rectangle(6, 6, Width - 12, 24);

            //Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (_closeButtonRect.Contains(e.Location))
            {
                if (IsDialog) this.DialogResult = DialogResult.Cancel;
                Close();
            }
            else if (_titleRect.Contains(e.Location) && _moves.X < 0)
            {
                _moves = new Point(e.Location.X, e.Location.Y);
                _moveStart = new Point(Left, Top);
            }
            else if (_resizeRect.Contains(e.Location))
            {
                _resizes = new Point(e.Location.X, e.Location.Y);
                _moveStart = new Point(Width, Height);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (_moves.X >= 0)
            {
                _moves = new Point(-1, -1);
            }
            if (_resizes.X >= 0)
            {
                _resizes = new Point(-1, -1);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (_closeButtonRect.Contains(e.Location))
                Cursor = Cursors.Hand;
            else if (_resizeRect.Contains(e.Location))
                Cursor = Cursors.SizeNWSE;
            else
                Cursor = Cursors.Default;

            if (_moves.X >= 0)
            {
                Left = _moveStart.X + (e.Location.X - _moves.X);
                Top = _moveStart.Y + (e.Location.Y - _moves.Y);
                _moveStart = new Point(Left, Top);
            }
            else if (_resizes.X >= 0)
            {
                Width = _resizes.X + (e.Location.X - _resizes.X);
                Height = _resizes.Y + (e.Location.Y - _resizes.Y);
                if (Width < 400) Width = 400;
                if (Height < 350) Height = 350;
                _moveStart = new Point(Width, Height);
                //RecalculateSizes();
                Invalidate();
            }

            if (IsDialog && e.Button == MouseButtons.Left)
            {
                
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;

            // Background
            g.Clear(PenGray.Color);

            // Border
            ControlPaint.DrawBorder(
                g,
                ClientRectangle,
                Color.LightGray, 3, ButtonBorderStyle.Solid,
                Color.LightGray, 3, ButtonBorderStyle.Solid,
                Color.Black, 3, ButtonBorderStyle.Outset,
                Color.Black, 3, ButtonBorderStyle.Outset);

            ControlPaint.DrawBorder(
                g,
                new Rectangle(2, 2, ClientRectangle.Width - 3, ClientRectangle.Height - 3),
                Color.White, 1, ButtonBorderStyle.Outset,
                Color.White, 1, ButtonBorderStyle.Outset,
                Color.Gray, 2, ButtonBorderStyle.Solid,
                Color.Gray, 2, ButtonBorderStyle.Solid);

            // Title
            g.FillRectangle(
                PenBlue.Brush,
                _titleRect);

            g.DrawIcon(iconImage, new Rectangle(10, 6, 24, 24));

            g.DrawString(
                Text,
                FontTitle,
                PenWhite.Brush,
                34,
                8);

            ControlPaint.DrawButton(
                g,
                _closeButtonRect,
                ButtonState.Normal);

            // draw X
            using (var pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen,
                _closeButtonRect.Left + 4,
                _closeButtonRect.Top + 4,
                _closeButtonRect.Right - 6,
                _closeButtonRect.Bottom - 6);

                g.DrawLine(pen,
                _closeButtonRect.Right - 6,
                _closeButtonRect.Top + 4,
                _closeButtonRect.Left + 4,
                _closeButtonRect.Bottom - 6);
            }

            // Bottom
            ControlPaint.DrawBorder(
                g,
                new Rectangle(6, ClientRectangle.Height - 32, ClientRectangle.Width / 2 - 8, 26),
                Color.Gray, 3, ButtonBorderStyle.Outset,
                Color.Gray, 3, ButtonBorderStyle.Outset,
                Color.White, 1, ButtonBorderStyle.Inset,
                Color.White, 1, ButtonBorderStyle.Inset);

            g.DrawString(InfoText, FontDetail, Brushes.Black, 12, ClientRectangle.Height - 27);

            ControlPaint.DrawBorder(
                g,
                new Rectangle(ClientRectangle.Width / 2, ClientRectangle.Height - 32, ClientRectangle.Width / 2 - 8, 26),
                Color.Gray, 3, ButtonBorderStyle.Outset,
                Color.Gray, 3, ButtonBorderStyle.Outset,
                Color.White, 1, ButtonBorderStyle.Inset,
                Color.White, 1, ButtonBorderStyle.Inset);

            ControlPaint.DrawSizeGrip(g, PenWhite.Color, new Rectangle(Width - 29, Height - 26, 20, 20));

            // Resize
            /*
            g.DrawLine(PenGray, new Point(ClientRectangle.Width - 11, ClientRectangle.Height - 6), new Point(ClientRectangle.Width - 8, ClientRectangle.Height - 9));
            g.DrawLine(PenGray, new Point(ClientRectangle.Width - 17, ClientRectangle.Height - 6), new Point(ClientRectangle.Width - 8, ClientRectangle.Height - 15));
            g.DrawLine(PenGray, new Point(ClientRectangle.Width - 23, ClientRectangle.Height - 6), new Point(ClientRectangle.Width - 8, ClientRectangle.Height - 21));

            g.DrawLine(PenBlack, new Point(ClientRectangle.Width - 13, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 11));
            g.DrawLine(PenWhite, new Point(ClientRectangle.Width - 15, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 13));

            g.DrawLine(PenBlack, new Point(ClientRectangle.Width - 19, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 17));
            g.DrawLine(PenWhite, new Point(ClientRectangle.Width - 21, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 19));

            g.DrawLine(PenBlack, new Point(ClientRectangle.Width - 25, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 23));
            g.DrawLine(PenWhite, new Point(ClientRectangle.Width - 27, ClientRectangle.Height - 7), new Point(ClientRectangle.Width - 9, ClientRectangle.Height - 25));
            */
        }
    }
}

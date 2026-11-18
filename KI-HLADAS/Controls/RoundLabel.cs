using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Windows.Forms;
using System.ComponentModel;

namespace KI_HLADAS
{
    public class RoundLabel : Button
    {

        private int HEAD_UP = 1;
        private int HEAD_DOWN = 2;
        private int HEAD_LEFT = 3;
        private int HEAD_RIGHT = 4;

        private int HEAD_HOR = 5;
        private int HEAD_VER = 6;
        private int HEAD_DIAG = 7;  // 전/후 대각선 ↗↙

        //Fields
        private int borderSize = 0;
        private int borderRadius = 1;
        private String bottomText = "";
        private int bottomTextSize = 10;
        private Color bottomColor = Color.White;
        private Color borderColor = Color.Gray;
        private Color headColor = Color.White;

        private int headDisplay = 0;
        //Properties


        public Color BottomColor
        {
            get { return bottomColor; }
            set
            {
                bottomColor = value;
                this.Invalidate();
            }
        }
        public Color HeadColor
        {
            get { return headColor; }
            set
            {
                headColor = value;
                this.Invalidate();
            }
        }

        public String BottomText
        {
            get { return bottomText; }
            set
            {
                bottomText = value;
                this.Invalidate();
            }
        }
        public int HeadDisplay
        {
            get { return headDisplay; }
            set
            {
                headDisplay = value;
                this.Invalidate();
            }
        }
        public int BottomTextSize
        {
            get { return bottomTextSize; }
            set
            {
                bottomTextSize = value;
                this.Invalidate();
            }
        }
        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                borderSize = value;
                this.Invalidate();
            }
        }


        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }


        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }


        public Color BackgroundColor
        {
            get { return this.BackColor; }
            set { this.BackColor = value; }
        }


        public Color TextColor
        {
            get { return this.ForeColor; }
            set { this.ForeColor = value; }
        }

        //Constructor
        public RoundLabel()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Size = new Size(150, 40);
            this.BackColor = Color.MediumSlateBlue;
            this.ForeColor = Color.White;
            this.Resize += new EventHandler(Button_Resize);


            this.SetStyle(ControlStyles.AllPaintingInWmPaint
              | ControlStyles.UserPaint
              | ControlStyles.OptimizedDoubleBuffer
              | ControlStyles.ResizeRedraw, true);
            this.DoubleBuffered = true;
        }

        //Methods
        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);


            Rectangle rectSurface = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);
            int smoothSize = 2;
            if (borderSize > 0)
                smoothSize = borderSize;

            if (borderRadius > 2) //Rounded button
            {
                using (GraphicsPath pathSurface = GetFigurePath(rectSurface, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
                using (Pen penSurface = new Pen(this.Parent.BackColor, smoothSize))
                //using (Pen penSurface = new Pen(this.BackColor, smoothSize))
                using (Pen penBorder = new Pen(borderColor, borderSize))
                {
                    pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    //Button surface
                    this.Region = new Region(pathSurface);
                    //Draw surface border for HD result
                    pevent.Graphics.DrawPath(penSurface, pathSurface);

                    //Button border                    
                    if (borderSize >= 1)
                        //Draw control border
                        pevent.Graphics.DrawPath(penBorder, pathBorder);
                }
            }
            else //Normal button
            {
                pevent.Graphics.SmoothingMode = SmoothingMode.None;
                //Button surface
                this.Region = new Region(rectSurface);
                //Button border
                if (borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        penBorder.Alignment = PenAlignment.Inset;
                        pevent.Graphics.DrawRectangle(penBorder, 0, 0, this.Width - 1, this.Height - 1);
                    }
                }
            }
            if (String.IsNullOrWhiteSpace(bottomText) != true)
            {
                using (SolidBrush textBrush = new SolidBrush(bottomColor))
                using (Font font = new Font("맑은 고딕", bottomTextSize, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Far;
                    sf.LineAlignment = StringAlignment.Far;

                    Rectangle rect = this.ClientRectangle;
                    rect.Inflate(-16, -5);

                    pevent.Graphics.DrawString(bottomText, font, textBrush, rect, sf);
                }

            }
            if (headDisplay == HEAD_UP || headDisplay == HEAD_DOWN || headDisplay == HEAD_LEFT || headDisplay == HEAD_RIGHT)
            {
                String strText = "";
                if (headDisplay == HEAD_UP) strText = "상";
                if (headDisplay == HEAD_DOWN) strText = "하";
                if (headDisplay == HEAD_LEFT) strText = "좌";
                if (headDisplay == HEAD_RIGHT) strText = "우";

                using (SolidBrush textBrush = new SolidBrush(headColor))
                using (Font font = new Font("맑은 고딕", 40, FontStyle.Bold))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Near;
                    sf.LineAlignment = StringAlignment.Center;

                    Rectangle rect = this.ClientRectangle;
                    rect.Inflate(-10, 0); // (선택) 왼쪽 여백 조금 주기

                    pevent.Graphics.DrawString(strText, font, textBrush, rect, sf);
                }

            }

            if (headDisplay == HEAD_HOR || headDisplay == HEAD_VER || headDisplay == HEAD_DIAG)
            {
                int arrowSize = 12;
                using (Pen pen = new Pen(headColor, 5))
                using (SolidBrush brush = new SolidBrush(headColor))
                {
                    int centerY = this.Height / 2;
                    int centerX = 60; // 왼쪽 위치 (조절 가능)
                    int size = 40;    // 화살표 크기

                    if (headDisplay == HEAD_HOR)
                    {
                        // ===== 좌우 화살표 =====
                        // 가운데 선
                        pevent.Graphics.DrawLine(pen, centerX - size + 2, centerY, centerX + size - 2, centerY);

                        // 왼쪽 화살촉
                        Point[] leftArrow = new Point[]
                        {
                            new Point(centerX - size, centerY),
                            new Point(centerX - size + arrowSize, centerY - arrowSize),
                            new Point(centerX - size + arrowSize, centerY + arrowSize)
                        };

                        // 오른쪽 화살촉
                        Point[] rightArrow = new Point[]
                        {
                            new Point(centerX + size, centerY),
                            new Point(centerX + size - arrowSize, centerY - arrowSize),
                            new Point(centerX + size - arrowSize, centerY + arrowSize)
                        };

                        pevent.Graphics.FillPolygon(brush, leftArrow);
                        pevent.Graphics.FillPolygon(brush, rightArrow);
                    }
                    else if (headDisplay == HEAD_VER)
                    {
                        // ===== 상하 화살표 =====
                        // 가운데 선
                        pevent.Graphics.DrawLine(pen, centerX, centerY - size + 2, centerX, centerY + size - 2);

                        // 위쪽 화살촉
                        Point[] upArrow = new Point[]
                        {
                            new Point(centerX, centerY - size),
                            new Point(centerX - arrowSize, centerY - size + arrowSize),
                            new Point(centerX + arrowSize, centerY - size + arrowSize)
                        };

                        // 아래쪽 화살촉
                        Point[] downArrow = new Point[]
                        {
                            new Point(centerX, centerY + size),
                            new Point(centerX - arrowSize, centerY + size - arrowSize),
                            new Point(centerX + arrowSize, centerY + size - arrowSize)
                        };

                        pevent.Graphics.FillPolygon(brush, upArrow);
                        pevent.Graphics.FillPolygon(brush, downArrow);
                    }
                    else if (headDisplay == HEAD_DIAG)
                    {
                        // ===== 대각선 전/후 화살표 (↗↙) =====
                        int d = (int)(size * 0.7);
                        using (Pen diagPen = new Pen(Color.Gold, 5))
                        using (SolidBrush diagBrush = new SolidBrush(Color.Gold))
                        {
                            diagPen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                            diagPen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

                            pevent.Graphics.DrawLine(diagPen,
                                centerX - d, centerY + d,
                                centerX + d, centerY - d);

                            Point[] frontArrow = new Point[]
                            {
                                new Point(centerX + d, centerY - d),
                                new Point(centerX + d - arrowSize, centerY - d),
                                new Point(centerX + d, centerY - d + arrowSize)
                            };

                            Point[] backArrow = new Point[]
                            {
                                new Point(centerX - d, centerY + d),
                                new Point(centerX - d + arrowSize, centerY + d),
                                new Point(centerX - d, centerY + d - arrowSize)
                            };

                            pevent.Graphics.FillPolygon(diagBrush, frontArrow);
                            pevent.Graphics.FillPolygon(diagBrush, backArrow);
                        }
                    }
                }
            }

        }
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.Parent.BackColorChanged += new EventHandler(Container_BackColorChanged);
        }

        private void Container_BackColorChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }
        private void Button_Resize(object sender, EventArgs e)
        {
            // Region은 리사이즈 시 한 번만 설정
            int r = borderRadius;
            if (r > this.Height) r = this.Height;
            if (r < 0) r = 0;

            using (GraphicsPath path = GetFigurePath(new Rectangle(0, 0, this.Width, this.Height), r))
            {
                this.Region?.Dispose();
                this.Region = new Region(path);
            }
            this.Invalidate();
        }
    }

}
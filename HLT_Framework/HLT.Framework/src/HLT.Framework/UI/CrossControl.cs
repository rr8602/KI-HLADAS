using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace HLT.Framework.UI
{
    /// <summary>헤드라이트 정렬 결과를 십자선+합격 범위로 시각화하는 컨트롤</summary>
    public class CrossControl : Control
    {
        private float CenterX = 0f;
        private float CenterY = 0f;

        private float zoom = 1f;
        private PointF pan = new PointF(0, 0);

        private PointF crossWorld = new PointF(0, 0);

        private PointF mouseWorld;

        public float GridBaseSize { get; set; } = 500f;

        /// <summary>true = DMS 각도 표시, false = cm 표시</summary>
        public bool ShowDegree { get; set; } = false;
        private const double CM_PER_DEGREE = 17.45;
        private const int MajorGridMultiplier = 5;

        private float originYOffset = 0f;
        private float targetZoom = 1f;

        private float _limitLeft = 100f;
        private float _limitRight = 100f;
        private float _limitUp = 100f;
        private float _limitDown = 100f;

        /// <summary>
        /// 합격 범위 설정 (mm 단위)
        /// </summary>
        public void SetPassRange(int leftMM, int rightMM, int upMM, int downMM)
        {
            _limitLeft = leftMM;
            _limitRight = rightMM;
            _limitUp = upMM;
            _limitDown = downMM;
            Invalidate();
        }

        public CrossControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        /// <summary>캔버스 크기 설정 (중심점 계산용)</summary>
        public void SetCanvas(float width, float height)
        {
            CenterX = width / 2.0f;
            CenterY = height / 2.0f;
        }

        // =====================================================
        // Public API
        // =====================================================
        /// <summary>십자선 위치 업데이트 (cm 단위 입력 → 내부 mm 변환)</summary>
        public void SetCrossPosition(float x, float y)
        {
            x = x * 10;
            y = y * 10;
            crossWorld = new PointF(x, y);
            UpdateZoomTarget();
            Invalidate();
        }

        private void UpdateZoomTarget()
        {
            if (IsCrossInsideZoomArea())
                targetZoom = 2.0f;
            else
                targetZoom = 1f;
        }

        private bool IsCrossInsideZoomArea()
        {
            float half = 150f;
            return crossWorld.X >= -half &&
                   crossWorld.X <= half &&
                   crossWorld.Y >= -half &&
                   crossWorld.Y <= half;
        }

        // =====================================================
        // Coordinate Conversion
        // =====================================================
        private PointF WorldToScreen(PointF world)
        {
            float screenX = Width / 2f + world.X * zoom;
            float screenY = Height / 2f
                            - world.Y * zoom
                            + originYOffset;
            return new PointF(screenX, screenY);
        }

        private PointF ScreenToWorld(PointF screen)
        {
            float x = (screen.X - Width / 2f) / zoom;
            float y = (Height / 2f
                       - (screen.Y - originYOffset)) / zoom;
            return new PointF(x, y);
        }

        // =====================================================
        // Dynamic Grid Size
        // =====================================================
        private float GetDynamicGridSize()
        {
            float size = GridBaseSize;

            while (size * zoom < 40)
                size *= 2;

            while (size * zoom > 160)
                size /= 2;

            return size;
        }

        private bool IsCrossInsideCenterSquare()
        {
            return crossWorld.X >= -_limitLeft &&
                   crossWorld.X <= _limitRight &&
                   crossWorld.Y >= -_limitDown &&
                   crossWorld.Y <= _limitUp;
        }

        private bool IsCenterCrossOK()
        {
            return true;
        }

        // =====================================================
        // Paint
        // =====================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            zoom += (targetZoom - zoom) * 0.1f;

            g.Clear(Color.Black);

            DrawSquare(g);
            DrawAxis(g);

            DrawCross(g);
            DrawDirectionArrow(g);
            DrawVerticalDirectionArrow(g);

            DrawAxisTicks(g);
            DrawYAxisTicks(g);

            DrawHUD(g);
            if (Math.Abs(targetZoom - zoom) > 0.01f)
                Invalidate();
        }

        private void DrawAxis(Graphics g)
        {
            var leftWorld = ScreenToWorld(new PointF(0, 0));
            var rightWorld = ScreenToWorld(new PointF(Width, Height));

            using (Pen axisPen = new Pen(Color.DarkGray, 1.5f))
            {
                var x1 = WorldToScreen(new PointF(leftWorld.X, 0));
                var x2 = WorldToScreen(new PointF(rightWorld.X, 0));
                g.DrawLine(axisPen, x1, x2);

                var y1 = WorldToScreen(new PointF(0, leftWorld.Y));
                var y2 = WorldToScreen(new PointF(0, rightWorld.Y));
                g.DrawLine(axisPen, y1, y2);
            }
        }

        // =====================================================
        // Grid
        // =====================================================
        private void DrawGrid(Graphics g)
        {
            float gridSize = GetDynamicGridSize();

            var topLeft = ScreenToWorld(new PointF(0, 0));
            var bottomRight = ScreenToWorld(new PointF(Width, Height));

            float startX = (float)Math.Floor(topLeft.X / gridSize) * gridSize;
            float endX = bottomRight.X;

            float startY = (float)Math.Floor(bottomRight.Y / gridSize) * gridSize;
            float endY = topLeft.Y;

            for (float x = startX; x < endX; x += gridSize)
            {
                bool major = Math.Abs(x % (gridSize * MajorGridMultiplier)) < 0.01f;

                using (Pen pen = new Pen(
                    major ? Color.Gray : Color.Gainsboro,
                    major ? 1.4f : 1f))
                {
                    var p1 = WorldToScreen(new PointF(x, startY));
                    var p2 = WorldToScreen(new PointF(x, endY));
                    g.DrawLine(pen, p1, p2);
                }
            }

            for (float y = startY; y < endY; y += gridSize)
            {
                bool major = Math.Abs(y % (gridSize * MajorGridMultiplier)) < 0.01f;

                using (Pen pen = new Pen(
                        major ? Color.Gray : Color.Gainsboro,
                        major ? 1.4f : 1f))
                {
                    var p1 = WorldToScreen(new PointF(startX, y));
                    var p2 = WorldToScreen(new PointF(endX, y));
                    g.DrawLine(pen, p1, p2);
                }
            }
        }

        // =====================================================
        // Center Square (World based)
        // =====================================================
        private void DrawSquare(Graphics g)
        {
            bool inside = IsCrossInsideCenterSquare();

            var topLeft = WorldToScreen(new PointF(-_limitLeft, _limitUp));
            float width = (_limitLeft + _limitRight) * zoom;
            float height = (_limitUp + _limitDown) * zoom;

            using (Brush brush = new SolidBrush(
                inside ? Color.Ivory : Color.DimGray))
            {
                g.FillRectangle(brush, topLeft.X, topLeft.Y, width, height);
            }

            g.DrawRectangle(Pens.Black, topLeft.X, topLeft.Y, width, height);
            if (IsCenterCrossOK() && inside) DrawGoodText(g);
        }

        private void DrawGoodText(Graphics g)
        {
            PointF textWorldPos = new PointF(0, -_limitDown - 30f);
            PointF screenPos = WorldToScreen(textWorldPos);

            using (Font font = new Font("Segoe UI", 18f, FontStyle.Bold))
            using (Brush brush = new SolidBrush(Color.White))
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString("Good", font, brush, screenPos, sf);
            }
        }

        // =====================================================
        // Cross (Pixel fixed)
        // =====================================================
        private void DrawCross(Graphics g)
        {
            bool inside = IsCrossInsideCenterSquare();
            Color crossColor = inside ? Color.LimeGreen : Color.Red;

            float size = 80f;
            float slope = 0.3f;

            var center = WorldToScreen(crossWorld);

            using (Pen pen = new Pen(crossColor, 2f))
            {
                var vTop = WorldToScreen(
                    new PointF(crossWorld.X, crossWorld.Y - size));
                var vBottom = WorldToScreen(
                    new PointF(crossWorld.X, crossWorld.Y + size));
                g.DrawLine(pen, vTop, vBottom);

                var hLeftStart = WorldToScreen(
                    new PointF(crossWorld.X - size, crossWorld.Y));
                var hLeftEnd = WorldToScreen(crossWorld);
                g.DrawLine(pen, hLeftStart, hLeftEnd);

                var hRightEnd = WorldToScreen(
                    new PointF(
                        crossWorld.X + size,
                        crossWorld.Y + size * slope));
                g.DrawLine(pen, center, hRightEnd);
            }
        }

        private void DrawDirectionArrow(Graphics g)
        {
            float threshold = 5f;

            if (Math.Abs(crossWorld.X) < threshold)
                return;

            bool crossIsRight = crossWorld.X > 0;
            float arrowSize = 50f;
            float centerX = Width / 2f;
            float bottomY = Height - 40f;

            using (Pen pen = new Pen(Color.Red, 3f))
            {
                if (crossIsRight)
                {
                    g.DrawLine(pen,
                        centerX + arrowSize, bottomY,
                        centerX - arrowSize, bottomY);
                    g.DrawLine(pen,
                        centerX - arrowSize, bottomY,
                        centerX - arrowSize + 10, bottomY - 10);
                    g.DrawLine(pen,
                        centerX - arrowSize, bottomY,
                        centerX - arrowSize + 10, bottomY + 10);
                }
                else
                {
                    g.DrawLine(pen,
                        centerX - arrowSize, bottomY,
                        centerX + arrowSize, bottomY);
                    g.DrawLine(pen,
                        centerX + arrowSize, bottomY,
                        centerX + arrowSize - 10, bottomY - 10);
                    g.DrawLine(pen,
                        centerX + arrowSize, bottomY,
                        centerX + arrowSize - 10, bottomY + 10);
                }
            }
        }

        private void DrawVerticalDirectionArrow(Graphics g)
        {
            float threshold = 5f;

            if (Math.Abs(crossWorld.Y) < threshold)
                return;

            bool crossIsUp = crossWorld.Y > 0;
            float arrowSize = 40f;
            float centerX = Width - Width / 20f;
            float bottomY = Height - 60f;

            using (Pen pen = new Pen(Color.Red, 3f))
            {
                if (crossIsUp)
                {
                    g.DrawLine(pen,
                        centerX, bottomY - arrowSize,
                        centerX, bottomY + arrowSize);
                    g.DrawLine(pen,
                        centerX, bottomY + arrowSize,
                        centerX - 10, bottomY + arrowSize - 10);
                    g.DrawLine(pen,
                        centerX, bottomY + arrowSize,
                        centerX + 10, bottomY + arrowSize - 10);
                }
                else
                {
                    g.DrawLine(pen,
                        centerX, bottomY - arrowSize,
                        centerX, bottomY + arrowSize);
                    g.DrawLine(pen,
                        centerX, bottomY - arrowSize,
                        centerX - 10, bottomY - arrowSize + 10);
                    g.DrawLine(pen,
                        centerX, bottomY - arrowSize,
                        centerX + 10, bottomY - arrowSize + 10);
                }
            }
        }

        // =====================================================
        // HUD
        // =====================================================
        private void DrawHUD(Graphics g)
        {
            mouseWorld = ScreenToWorld(PointToClient(MousePosition));

            g.ResetTransform();

            g.DrawString($"Zoom: {zoom:F2}",
                Font, Brushes.White, 10, 10);

            string crossLabel = ShowDegree
                ? string.Format("Cross: {0}, {1}", FormatTickLabel(crossWorld.X), FormatTickLabel(crossWorld.Y))
                : string.Format("Cross: {0:F1}cm, {1:F1}cm", crossWorld.X, crossWorld.Y);
            g.DrawString(crossLabel, Font, Brushes.White, Width - 300, 10);

            g.DrawString($"Mouse: {mouseWorld.X:F2}, {mouseWorld.Y:F2}",
                Font, Brushes.White, 10, Height - 40);
        }

        private string FormatTickLabel(float worldValue)
        {
            if (!ShowDegree)
            {
                worldValue = worldValue / 10;
                return worldValue.ToString("0");
            }

            double deg = worldValue / CM_PER_DEGREE;

            bool neg = deg < 0;
            double abs = Math.Abs(deg);
            int d = (int)abs;
            int m = (int)((abs - d) * 60.0);
            if (m == 60) { d++; m = 0; }

            return string.Format("{0}{1}\u00B0{2}'", neg ? "-" : "", d, m);
        }

        private void DrawAxisTicks(Graphics g)
        {
            float tickStep = 100f;

            var topLeft = ScreenToWorld(new PointF(0, 0));
            var bottomRight = ScreenToWorld(new PointF(Width, Height));

            float startX = (float)Math.Floor(topLeft.X / tickStep) * tickStep;
            float endX = bottomRight.X;

            using (Pen tickPen = new Pen(Color.Gray, 1))
            using (Font font = new Font("Segoe UI", 8))
            using (Brush brush = new SolidBrush(Color.Red))
            {
                for (float x = startX; x <= endX; x += tickStep)
                {
                    if (Math.Abs(x) < 0.001f)
                        continue;

                    var p = WorldToScreen(new PointF(x, 0));
                    g.DrawLine(tickPen, p.X, p.Y - 5, p.X, p.Y + 5);

                    string label = FormatTickLabel(x);
                    g.DrawString(label, font, brush, p.X - 10, p.Y + 8);
                }
            }
        }

        private void DrawYAxisTicks(Graphics g)
        {
            float tickStep = 100f;

            var topLeft = ScreenToWorld(new PointF(0, 0));
            var bottomRight = ScreenToWorld(new PointF(Width, Height));

            float startY = (float)Math.Floor(bottomRight.Y / tickStep) * tickStep;
            float endY = topLeft.Y;

            using (Pen tickPen = new Pen(Color.Gray, 1))
            using (Font font = new Font("Segoe UI", 8))
            using (Brush brush = new SolidBrush(Color.Red))
            {
                for (float y = startY; y <= endY; y += tickStep)
                {
                    if (Math.Abs(y) < 0.001f)
                        continue;

                    var p = WorldToScreen(new PointF(0, y));
                    g.DrawLine(tickPen, p.X - 5, p.Y, p.X + 5, p.Y);

                    string label = FormatTickLabel(y);
                    g.DrawString(label, font, brush, p.X + 6, p.Y - 6);
                }
            }
        }
    }
}

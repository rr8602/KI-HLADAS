using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public class CrossControl : Control
    {

        // ===== 고정 Center =====
        //private  float CenterX = 700f;
        //private  float CenterY = 460f;

        private float CenterX = 0f;
        private float CenterY = 0f;


        // ===== Camera =====
        private float zoom = 1f;
        private PointF pan = new PointF(0, 0);

        // ===== World Objects =====
        private PointF crossWorld = new PointF(0, 0);

        // ===== Mouse =====
        private PointF mouseWorld;

        // ===== Grid =====
        public float GridBaseSize { get; set; } = 500f;
        private const int MajorGridMultiplier = 5;


        private float originYOffset = -100f;
        private float targetZoom = 1f;

        public CrossControl()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }
        public void SetCanvas(float width, float height)
        {
            CenterX = width /  2.0f;
            CenterY = height / 2.0f;
        }

        // =====================================================
        // Public API - 외부에서 Cross 이동
        // =====================================================
        public void SetCrossPosition(float x, float y)
        {
            crossWorld = new PointF(x, y);
            UpdateZoomTarget();
            Invalidate();
        }
        private void UpdateZoomTarget()
        {
            //float distance = (float)Math.Sqrt(
            //    crossWorld.X * crossWorld.X +
            //    crossWorld.Y * crossWorld.Y);

            //float influence = 150f;

            //float t = 1f - distance / influence;
            //t = Math.Max(0f, Math.Min(1f, t));

            //targetZoom = 1f + t * 1.5f;

            if (IsCrossInsideZoomArea())
            {
                targetZoom = 2.0f;   // 원하는 확대값
            }
            else
            {
                targetZoom = 1f;
            }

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
            //float x = (world.X + pan.X) * zoom + CenterX;
            //float y = CenterY - (world.Y + pan.Y) * zoom;
            //return new PointF(x, y);

            float screenX = Width / 2f + world.X * zoom;
            float screenY = Height / 2f
                            - world.Y * zoom
                            + originYOffset;   // ⭐ 여기 추가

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
            float half = 200f;

            return crossWorld.X >= -half &&
                   crossWorld.X <= half &&
                   crossWorld.Y >= -half &&
                   crossWorld.Y <= half;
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
            g.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            zoom += (targetZoom - zoom) * 0.1f;

            g.Clear(Color.Black);

            

            DrawSquare(g);
            DrawAxis(g);
            //DrawGrid(g);


            DrawCross(g);
            DrawDirectionArrow(g);   // ⭐ 추가
            DrawVerticalDirectionArrow(g);   // 상하

            DrawAxisTicks(g);
            DrawYAxisTicks(g);

            DrawHUD(g);
            if (Math.Abs(targetZoom - zoom) > 0.01f)
                Invalidate();
        }
        private void DrawAxis(Graphics g)
        {
            // 화면 양 끝의 월드 좌표 계산
            var leftWorld = ScreenToWorld(new PointF(0, 0));
            var rightWorld = ScreenToWorld(new PointF(Width, Height));

            using (Pen axisPen = new Pen(Color.DarkGray, 1.5f))
            {
                // X축 (Y = 0)
                var x1 = WorldToScreen(new PointF(leftWorld.X, 0));
                var x2 = WorldToScreen(new PointF(rightWorld.X, 0));

                g.DrawLine(axisPen, x1, x2);

                // Y축 (X = 0)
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
            float half = 100f; // 400 크기

            bool inside = IsCrossInsideCenterSquare();

            var topLeft = WorldToScreen(new PointF(-half, half));
            float size = 200f * zoom;

            // ⭐ 배경색 변경
            using (Brush brush = new SolidBrush(
                inside ? Color.Ivory : Color.DimGray))
            {
                g.FillRectangle(brush,
                    topLeft.X,
                    topLeft.Y,
                    size,
                    size);
            }

            g.DrawRectangle(Pens.Black,
                topLeft.X,
                topLeft.Y,
                size,
                size);
            if (IsCenterCrossOK() && inside) DrawGoodText(g);
        }
        private void DrawGoodText(Graphics g)
        {
            float half = 200f / 2f;

            // ⭐ 사각형 아래 중앙 (월드 좌표)
            PointF textWorldPos = new PointF(
                0,
                -half - 30f   // 사각형 아래쪽으로 30 단위
            );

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
            //var p = WorldToScreen(crossWorld);

            //float size = 100f;

            //g.DrawLine(Pens.Red,
            //    p.X - size, p.Y,
            //    p.X + size, p.Y);

            //g.DrawLine(Pens.Red,
            //    p.X, p.Y - size,
            //    p.X, p.Y + size);
            bool inside = IsCrossInsideCenterSquare();
            Color crossColor = inside ? Color.LimeGreen : Color.Red;

            float size = 80f;     // 월드 단위
            float slope = 0.3f;   // ⭐ 기울기 (조절 가능)

            var center = WorldToScreen(crossWorld);

            using (Pen pen = new Pen(crossColor, 2f))
            {
                // ✅ 세로선 (정상)
                var vTop = WorldToScreen(
                    new PointF(crossWorld.X, crossWorld.Y - size));
                var vBottom = WorldToScreen(
                    new PointF(crossWorld.X, crossWorld.Y + size));

                g.DrawLine(pen, vTop, vBottom);

                // ✅ 왼쪽 수평선
                var hLeftStart = WorldToScreen(
                    new PointF(crossWorld.X - size, crossWorld.Y));
                var hLeftEnd = WorldToScreen(crossWorld);

                g.DrawLine(pen, hLeftStart, hLeftEnd);

                // ✅ 오른쪽 살짝 올라가는 선
                var hRightEnd = WorldToScreen(
                    new PointF(
                        crossWorld.X + size,
                        crossWorld.Y + size * slope));  // ⭐ 여기

                g.DrawLine(pen, center, hRightEnd);
            }
        }
        private void DrawDirectionArrow(Graphics g)
        {
            float threshold = 5f;  // 거의 중앙일 때는 표시 안함

            if (Math.Abs(crossWorld.X) < threshold)
                return;

            bool crossIsRight = crossWorld.X > 0;

            float arrowSize = 50f;

            float centerX = Width / 2f;
            float bottomY = Height - 40f;   // 화면 하단 위치

            using (Pen pen = new Pen(Color.Red, 3f))
            {
                if (crossIsRight)
                {
                    // 🔹 Cross가 오른쪽 → 왼쪽 화살표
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
                    // 🔹 Cross가 왼쪽 → 오른쪽 화살표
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
            float bottomY = Height - 60f;   // 하단 위치 (조금 위)

            using (Pen pen = new Pen(Color.Red, 3f))
            {
                if (crossIsUp)
                {
                    // 🔹 Cross가 위쪽 → 아래 화살표 (↓)

                    // 세로선
                    g.DrawLine(pen,
                        centerX, bottomY - arrowSize,
                        centerX, bottomY + arrowSize);

                    // 화살촉
                    g.DrawLine(pen,
                        centerX, bottomY + arrowSize,
                        centerX - 10, bottomY + arrowSize - 10);

                    g.DrawLine(pen,
                        centerX, bottomY + arrowSize,
                        centerX + 10, bottomY + arrowSize - 10);
                }
                else
                {
                    // 🔹 Cross가 아래쪽 → 위 화살표 (↑)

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

            g.DrawString($"Cross: {crossWorld.X:F2}, {crossWorld.Y:F2}",
                Font, Brushes.White, Width - 300, 10);

            g.DrawString($"Mouse: {mouseWorld.X:F2}, {mouseWorld.Y:F2}",
                Font, Brushes.White, 10, Height - 40);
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

                    string label = x.ToString("0");

                    g.DrawString(label, font, brush,
                        p.X - 10, p.Y + 8);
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

                    string label = y.ToString("0");

                    g.DrawString(label, font, brush,
                        p.X + 6, p.Y - 6);
                }
            }
        }

    }
}

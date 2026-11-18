using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using KI_HLADAS.HLT.Camera;

namespace KI_HLADAS.HLT.Helpers
{
    public static class ControlHelper
    {
        public static bool IsReallyVisible(Control ctrl)
        {
            while (ctrl != null)
            {
                if (!ctrl.Visible) return false;
                ctrl = ctrl.Parent;
            }
            return true;
        }
    }

    public static class CameraDisplayHelper
    {
        [DllImport("user32.dll")]
        private static extern int SendMessage(IntPtr hWnd, int msg, bool wParam, int lParam);
        private const int WM_SETREDRAW = 0x000B;

        /// <summary>
        /// 카메라 raw 바이트 → 24bpp Bitmap 변환 (mono 8bpp 자동 변환 포함)
        /// </summary>
        public static Bitmap ConvertRawToBitmap(byte[] data, int w, int h, bool isMono)
        {
            Bitmap bmp = IDSCamera.CreateBitmapFromRaw(data, w, h, isMono);
            if (isMono)
            {
                Bitmap rgb = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(rgb))
                    g.DrawImage(bmp, 0, 0, w, h);
                bmp.Dispose();
                return rgb;
            }
            return bmp;
        }

        /// <summary>
        /// 밝기 보정 (ColorMatrix). gain=1.0이면 원본 복사만 수행.
        /// </summary>
        public static Bitmap ApplyBrightness(Bitmap src, float gain)
        {
            int w = src.Width;
            int h = src.Height;

            try
            {
                Bitmap dst = new Bitmap(w, h, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(dst))
                {
                    ColorMatrix cm = new ColorMatrix(new float[][]
                    {
                        new float[] { gain, 0, 0, 0, 0 },
                        new float[] { 0, gain, 0, 0, 0 },
                        new float[] { 0, 0, gain, 0, 0 },
                        new float[] { 0, 0, 0, 1, 0 },
                        new float[] { 0, 0, 0, 0, 1 }
                    });

                    using (ImageAttributes ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        g.DrawImage(src, new Rectangle(0, 0, w, h),
                            0, 0, w, h, GraphicsUnit.Pixel, ia);
                    }
                }
                return dst;
            }
            catch
            {
                return (Bitmap)src.Clone();
            }
        }

        /// <summary>
        /// zeroPoint가 화면 중앙에 오도록 이미지 전체를 평행이동
        /// </summary>
        public static Bitmap ShiftImage(Bitmap src, Point zeroPoint)
        {
            if (zeroPoint.IsEmpty || (zeroPoint.X == 0 && zeroPoint.Y == 0))
                return src;

            int w = src.Width;
            int h = src.Height;
            int dx = w / 2 - zeroPoint.X;
            int dy = h / 2 - zeroPoint.Y;

            if (dx == 0 && dy == 0) return src;

            Bitmap dst = new Bitmap(w, h, src.PixelFormat);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.Clear(Color.Black);
                g.DrawImage(src, dx, dy, w, h);
            }
            src.Dispose();
            return dst;
        }

        /// <summary>
        /// 카메라 오버레이 그리기
        /// - 중앙 십자선 (DarkGray): 항상 표시
        /// - 상향등: HotPoint 위치에 Yellow 십자선
        /// - 하향등: MeasurementPoint 위치에 Cyan 꺾은선
        /// </summary>
        public static void DrawOverlay(Bitmap frame, bool isHighBeam, Point hotPoint, Point measurePoint, bool hasData, Point zeroPoint = default)
        {
            int bw = frame.Width;
            int bh = frame.Height;

            // gray 선: 항상 화면 중앙 고정 (절대 변하지 않음)
            float grayX = bw / 2f;
            float grayY = bh / 2f;

            using (Graphics g = Graphics.FromImage(frame))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                if (!hasData) return;

                // 기준 십자선 — 항상 화면 중앙 고정
                using (Pen axisPen = new Pen(Color.FromArgb(150, Color.DarkGray), 3f))
                {
                    g.DrawLine(axisPen, 0, grayY, bw, grayY);
                    g.DrawLine(axisPen, grayX, 0, grayX, bh);
                }

                if (isHighBeam)
                {
                    if (hotPoint.X > 0 && hotPoint.Y > 0)
                    {
                        float yellowX, yellowY;
                        if (!zeroPoint.IsEmpty)
                        {
                            // 영점 설정: hotPoint를 화면 중앙 기준 상대 위치로 변환
                            // 영점 클릭 직후 hotPoint==zeroPoint → yellow가 화면 중앙(0,0)에 위치
                            yellowX = grayX + (hotPoint.X - zeroPoint.X);
                            yellowY = grayY + (hotPoint.Y - zeroPoint.Y);
                        }
                        else
                        {
                            // 영점 미설정: hotPoint 절대 위치로 표시
                            yellowX = hotPoint.X;
                            yellowY = hotPoint.Y;
                        }

                        float armLen = 50f;
                        using (Pen hotPen = new Pen(Color.Yellow, 6f))
                        {
                            g.DrawLine(hotPen, yellowX, yellowY - armLen, yellowX, yellowY + armLen);
                            g.DrawLine(hotPen, yellowX - armLen, yellowY, yellowX + armLen, yellowY);
                        }
                    }
                }
                else
                {
                    if (measurePoint.X > 0 && measurePoint.Y > 0)
                    {
                        float cx, cy;
                        if (!zeroPoint.IsEmpty)
                        {
                            cx = grayX + (measurePoint.X - zeroPoint.X);
                            cy = grayY + (measurePoint.Y - zeroPoint.Y);
                        }
                        else
                        {
                            cx = measurePoint.X;
                            cy = measurePoint.Y;
                        }

                        float clArm = 80f;
                        float clSlope = 0.3f;
                        using (Pen crossPen = new Pen(Color.Cyan, 6f))
                        {
                            g.DrawLine(crossPen, cx, cy - clArm, cx, cy + clArm);
                            g.DrawLine(crossPen, cx - clArm, cy, cx, cy);
                            g.DrawLine(crossPen, cx, cy, cx + clArm, cy - clArm * clSlope);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// PictureBox 이미지 교체 (WM_SETREDRAW로 깜빡임 방지)
        /// </summary>
        public static void SwapImage(PictureBox pb, Bitmap newImage)
        {
            if (pb == null || pb.IsDisposed)
            {
                if (newImage != null) newImage.Dispose();
                return;
            }

            SendMessage(pb.Handle, WM_SETREDRAW, false, 0);
            Image oldImage = pb.Image;
            pb.Image = newImage;
            if (oldImage != null && oldImage != newImage)
                oldImage.Dispose();
            SendMessage(pb.Handle, WM_SETREDRAW, true, 0);
            pb.Refresh();
        }
    }
}

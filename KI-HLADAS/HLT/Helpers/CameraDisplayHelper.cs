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
        /// 카메라 오버레이 그리기
        /// - 중앙 십자선 (DarkGray): 항상 표시
        /// - 상향등: HotPoint 위치에 Yellow 십자선
        /// - 하향등: MeasurementPoint 위치에 Cyan 꺾은선
        /// </summary>
        public static void DrawOverlay(Bitmap frame, bool isHighBeam, Point hotPoint, Point measurePoint, bool hasData)
        {
            int bw = frame.Width;
            int bh = frame.Height;
            float centerX = bw / 2f;
            float centerY = bh / 2f;

            using (Graphics g = Graphics.FromImage(frame))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // 중앙 십자선 — 항상 표시
                using (Pen axisPen = new Pen(Color.FromArgb(150, Color.DarkGray), 3f))
                {
                    g.DrawLine(axisPen, 0, centerY, bw, centerY);
                    g.DrawLine(axisPen, centerX, 0, centerX, bh);
                }

                if (!hasData) return;

                if (isHighBeam)
                {
                    if (hotPoint.X > 0 && hotPoint.Y > 0)
                    {
                        float armLen = 50f;
                        using (Pen hotPen = new Pen(Color.Yellow, 6f))
                        {
                            g.DrawLine(hotPen, hotPoint.X, hotPoint.Y - armLen, hotPoint.X, hotPoint.Y + armLen);
                            g.DrawLine(hotPen, hotPoint.X - armLen, hotPoint.Y, hotPoint.X + armLen, hotPoint.Y);
                        }
                    }
                }
                else
                {
                    if (measurePoint.X > 0 && measurePoint.Y > 0)
                    {
                        float clArm = 80f;
                        float clSlope = 0.3f;
                        using (Pen crossPen = new Pen(Color.Cyan, 6f))
                        {
                            g.DrawLine(crossPen, measurePoint.X, measurePoint.Y - clArm, measurePoint.X, measurePoint.Y + clArm);
                            g.DrawLine(crossPen, measurePoint.X - clArm, measurePoint.Y, measurePoint.X, measurePoint.Y);
                            g.DrawLine(crossPen, measurePoint.X, measurePoint.Y, measurePoint.X + clArm, measurePoint.Y - clArm * clSlope);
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

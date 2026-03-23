using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using OpenCvSharp;

namespace KI_HLADAS.HLT.Helpers
{
    /// <summary>
    /// System.Drawing.Bitmap ↔ OpenCvSharp.Mat 변환 헬퍼
    /// OpenCvSharp.Extensions 패키지 대체 (System.Drawing.Common 의존 제거)
    /// </summary>
    public static class BitmapMatConverter
    {
        /// <summary>
        /// Bitmap → Mat 변환
        /// </summary>
        public static Mat ToMat(Bitmap bitmap)
        {
            if (bitmap == null)
                throw new ArgumentNullException("bitmap");

            PixelFormat pf = bitmap.PixelFormat;
            BitmapData bmpData = null;

            try
            {
                if (pf == PixelFormat.Format8bppIndexed)
                {
                    // 그레이스케일
                    bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        PixelFormat.Format8bppIndexed);

                    Mat mat = new Mat(bitmap.Height, bitmap.Width, MatType.CV_8UC1);

                    // stride가 width와 다를 수 있으므로 행별 복사
                    if (bmpData.Stride == bitmap.Width)
                    {
                        CopyMemory(mat.Data, bmpData.Scan0, (uint)(bitmap.Width * bitmap.Height));
                    }
                    else
                    {
                        for (int y = 0; y < bitmap.Height; y++)
                        {
                            IntPtr srcRow = new IntPtr(bmpData.Scan0.ToInt64() + y * bmpData.Stride);
                            IntPtr dstRow = new IntPtr(mat.Data.ToInt64() + y * bitmap.Width);
                            CopyMemory(dstRow, srcRow, (uint)bitmap.Width);
                        }
                    }

                    return mat;
                }
                else if (pf == PixelFormat.Format24bppRgb)
                {
                    // BGR 24bit
                    bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        PixelFormat.Format24bppRgb);

                    Mat mat = new Mat(bitmap.Height, bitmap.Width, MatType.CV_8UC3);
                    int rowBytes = bitmap.Width * 3;

                    if (bmpData.Stride == rowBytes)
                    {
                        CopyMemory(mat.Data, bmpData.Scan0, (uint)(rowBytes * bitmap.Height));
                    }
                    else
                    {
                        for (int y = 0; y < bitmap.Height; y++)
                        {
                            IntPtr srcRow = new IntPtr(bmpData.Scan0.ToInt64() + y * bmpData.Stride);
                            IntPtr dstRow = new IntPtr(mat.Data.ToInt64() + y * rowBytes);
                            CopyMemory(dstRow, srcRow, (uint)rowBytes);
                        }
                    }

                    return mat;
                }
                else if (pf == PixelFormat.Format32bppArgb || pf == PixelFormat.Format32bppRgb)
                {
                    // 32bit → BGR 변환
                    bmpData = bitmap.LockBits(
                        new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                        ImageLockMode.ReadOnly,
                        pf);

                    Mat mat4 = new Mat(bitmap.Height, bitmap.Width, MatType.CV_8UC4);
                    int rowBytes = bitmap.Width * 4;

                    if (bmpData.Stride == rowBytes)
                    {
                        CopyMemory(mat4.Data, bmpData.Scan0, (uint)(rowBytes * bitmap.Height));
                    }
                    else
                    {
                        for (int y = 0; y < bitmap.Height; y++)
                        {
                            IntPtr srcRow = new IntPtr(bmpData.Scan0.ToInt64() + y * bmpData.Stride);
                            IntPtr dstRow = new IntPtr(mat4.Data.ToInt64() + y * rowBytes);
                            CopyMemory(dstRow, srcRow, (uint)rowBytes);
                        }
                    }

                    Mat mat3 = new Mat();
                    Cv2.CvtColor(mat4, mat3, ColorConversionCodes.BGRA2BGR);
                    mat4.Dispose();
                    return mat3;
                }
                else
                {
                    // 기타 포맷 → 24bpp로 변환 후 재귀 호출
                    using (Bitmap converted = new Bitmap(bitmap.Width, bitmap.Height, PixelFormat.Format24bppRgb))
                    {
                        using (Graphics g = Graphics.FromImage(converted))
                        {
                            g.DrawImage(bitmap, 0, 0, bitmap.Width, bitmap.Height);
                        }
                        return ToMat(converted);
                    }
                }
            }
            finally
            {
                if (bmpData != null)
                {
                    bitmap.UnlockBits(bmpData);
                }
            }
        }

        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        private static extern void CopyMemory(IntPtr dest, IntPtr src, uint count);
    }
}

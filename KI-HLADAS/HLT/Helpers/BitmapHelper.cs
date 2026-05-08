using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace KI_HLADAS.HLT.Helpers
{
    /// <summary>
    /// Bitmap 변환 및 PictureBox 이미지 교체 유틸리티
    /// </summary>
    public static class BitmapHelper
    {
        /// <summary>
        /// Indexed 비트맵(8bpp 등)을 32bppArgb로 변환. 비Indexed면 원본 반환.
        /// </summary>
        public static Bitmap ConvertTo32bpp(Bitmap src)
        {
            if ((src.PixelFormat & PixelFormat.Indexed) == 0)
                return src;

            Bitmap dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(dst))
                g.DrawImage(src, 0, 0, src.Width, src.Height);
            src.Dispose();
            return dst;
        }

        /// <summary>
        /// PictureBox의 Image를 안전하게 교체하고 이전 Bitmap을 Dispose
        /// </summary>
        public static void SwapImage(PictureBox pb, Bitmap newImage)
        {
            if (pb == null || pb.IsDisposed)
            {
                if (newImage != null) newImage.Dispose();
                return;
            }
            Bitmap old = pb.Image as Bitmap;
            pb.Image = newImage;
            if (old != null) old.Dispose();
        }
    }
}

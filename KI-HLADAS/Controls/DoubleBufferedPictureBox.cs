using System.Windows.Forms;

namespace KI_HLADAS.Controls
{
    /// <summary>
    /// WM_ERASEBKGND 차단 + DoubleBuffer 적용 PictureBox.
    /// TopLevel=false 임베디드 폼에서 Image 교체 시 깜빡임 방지.
    /// </summary>
    public class DoubleBufferedPictureBox : PictureBox
    {
        public DoubleBufferedPictureBox()
        {
            this.SetStyle(
                ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.AllPaintingInWmPaint,
                true);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 배경 지우기 차단 → 이미지 교체 시 검정 프레임 방지
        }
    }
}

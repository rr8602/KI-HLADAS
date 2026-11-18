using System.Drawing;
using System.Windows.Forms;

namespace KI_HLADAS
{
    /// <summary>
    /// 전체 라이트 테마 색상 관리
    /// </summary>
    public static class ThemeManager
    {
        // === 배경색 ===
        public static readonly Color FormBackground = Color.FromArgb(245, 245, 248);
        public static readonly Color PanelBackground = Color.White;
        public static readonly Color SideNavBackground = Color.FromArgb(236, 240, 243);
        public static readonly Color HeaderBackground = Color.FromArgb(52, 73, 94);

        // === 텍스트색 ===
        public static readonly Color TextPrimary = Color.FromArgb(33, 37, 41);
        public static readonly Color TextSecondary = Color.FromArgb(108, 117, 125);
        public static readonly Color TextOnDark = Color.White;

        // === 네비게이션 버튼 ===
        public static readonly Color NavNormal = Color.FromArgb(222, 226, 230);
        public static readonly Color NavNormalText = Color.FromArgb(52, 58, 64);
        public static readonly Color NavSelected = Color.FromArgb(13, 110, 253);
        public static readonly Color NavSelectedText = Color.White;
        public static readonly Color NavDisabled = Color.FromArgb(206, 212, 218);
        public static readonly Color NavDisabledText = Color.FromArgb(173, 181, 189);

        // === 상태 색상 (산업용 - 밝은 배경에서도 잘 보이는 색) ===
        public static readonly Color StatusOK = Color.FromArgb(25, 135, 84);
        public static readonly Color StatusNG = Color.FromArgb(220, 53, 69);
        public static readonly Color StatusRunning = Color.FromArgb(13, 110, 253);
        public static readonly Color StatusWarning = Color.FromArgb(255, 193, 7);
        public static readonly Color StatusIdle = Color.FromArgb(108, 117, 125);

        // === 입력 컨트롤 ===
        public static readonly Color InputBackground = Color.White;
        public static readonly Color InputBorder = Color.FromArgb(206, 212, 218);
        public static readonly Color InputText = Color.FromArgb(33, 37, 41);

        // === 버튼 ===
        public static readonly Color BtnStart = Color.FromArgb(25, 135, 84);
        public static readonly Color BtnStop = Color.FromArgb(220, 53, 69);
        public static readonly Color BtnPrimary = Color.FromArgb(13, 110, 253);
        public static readonly Color BtnText = Color.White;

        // === ListView ===
        public static readonly Color ListHeaderBg = Color.FromArgb(52, 73, 94);
        public static readonly Color ListHeaderText = Color.White;
        public static readonly Color ListRowBg = Color.White;
        public static readonly Color ListRowAltBg = Color.FromArgb(248, 249, 250);
        public static readonly Color ListRowText = Color.FromArgb(33, 37, 41);

        // === Worker 라벨 (어두운 배경에 흰 텍스트 - 원거리 가독성) ===
        public static readonly Color WorkerLabelBg = Color.FromArgb(52, 73, 94);
        public static readonly Color WorkerLabelText = Color.White;
        public static readonly Color WorkerAccentBg = Color.FromArgb(41, 128, 185);

/// <summary>
        /// 폼에 라이트 테마 기본 적용
        /// </summary>
        public static void Apply(Form form)
        {
            form.BackColor = FormBackground;
            form.ForeColor = TextPrimary;
        }

        /// <summary>
        /// Panel에 라이트 테마 적용
        /// </summary>
        public static void ApplyPanel(Panel panel)
        {
            panel.BackColor = PanelBackground;
            panel.ForeColor = TextPrimary;
        }

        /// <summary>
        /// ListView 헤더에 테마 색상 적용 (DrawColumnHeader 이벤트에서 사용)
        /// </summary>
        public static void DrawListHeader(DrawListViewColumnHeaderEventArgs e, Font font)
        {
            using (SolidBrush backBrush = new SolidBrush(ListHeaderBg))
            using (SolidBrush textBrush = new SolidBrush(ListHeaderText))
            {
                StringFormat sf = new StringFormat();
                if (e.Header.TextAlign == HorizontalAlignment.Center)
                    sf.Alignment = StringAlignment.Center;
                else if (e.Header.TextAlign == HorizontalAlignment.Right)
                    sf.Alignment = StringAlignment.Far;
                else
                    sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(e.Header.Text, font, textBrush, e.Bounds, sf);
            }
        }

        /// <summary>
        /// ListView 행에 테마 색상 적용 (DrawSubItem 이벤트에서 사용)
        /// </summary>
        public static void DrawListRow(DrawListViewSubItemEventArgs e, bool altRow)
        {
            using (StringFormat sf = new StringFormat())
            {
                sf.LineAlignment = StringAlignment.Center;
                switch (e.Header.TextAlign)
                {
                    case HorizontalAlignment.Center: sf.Alignment = StringAlignment.Center; break;
                    case HorizontalAlignment.Right: sf.Alignment = StringAlignment.Far; break;
                    default: sf.Alignment = StringAlignment.Near; break;
                }

                if (e.Item.Selected)
                {
                    using (SolidBrush bg = new SolidBrush(NavSelected))
                    using (SolidBrush fg = new SolidBrush(Color.White))
                    {
                        e.Graphics.FillRectangle(bg, e.Bounds);
                        e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, fg, e.Bounds, sf);
                    }
                }
                else
                {
                    Color rowBg = altRow ? ListRowAltBg : ListRowBg;
                    using (SolidBrush bg = new SolidBrush(rowBg))
                    using (SolidBrush fg = new SolidBrush(ListRowText))
                    {
                        e.Graphics.FillRectangle(bg, e.Bounds);
                        e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, fg, e.Bounds, sf);
                    }
                }
            }
        }
    }
}

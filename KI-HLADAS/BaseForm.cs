using System;
using System.Windows.Forms;

namespace KI_HLADAS
{
    /// <summary>
    /// 공통 폼 기반 클래스 - 라이트 테마 자동 적용
    /// </summary>
    public class BaseForm : Form
    {
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ThemeManager.Apply(this);
        }
    }
}

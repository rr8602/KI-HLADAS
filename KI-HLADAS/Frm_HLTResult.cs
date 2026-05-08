using System;
using System.Drawing;
using System.Windows.Forms;
namespace KI_HLADAS
{
    /// <summary>
    /// 헤드라이트 검사 결과 화면
    /// HIGH/LOW 좌/우 각 항목(CD, UD, LR) OK/NG 색상 표시 + 오류 목록
    /// </summary>
    public partial class Frm_HLTResult : Form
    {
        private static readonly Color COLOR_OK = Color.FromArgb(50, 205, 50);
        private static readonly Color COLOR_NG = Color.FromArgb(249, 6, 6);

        public Frm_HLTResult()
        {
            InitializeComponent();
            if (!DesignMode)
                LayoutResultTable();
        }

        #region 동적 레이아웃 (부모 크기에 맞게 테이블 확장)

        private void Frm_HLTResult_Resize(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LayoutResultTable();
        }

        private void LayoutResultTable()
        {
            if (lblHighHeader == null) return;

            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;
            if (w < 100 || h < 100) return;

            int pad = 20;
            int tableW = w - pad * 2;
            int colItem = 130;
            int colVal = (tableW - colItem) / 2;

            int xItem = pad;
            int xLeft = pad + colItem;
            int xRight = xLeft + colVal;

            // 높이를 부모에 맞게 비례 배분
            // 구조: sectionH + headerH + rowH*3 + gap + sectionH + headerH + rowH*3 + gap + totalH + gap + infoH
            int sectionH = 42;
            int headerH = 35;
            int gap = 10;
            int totalH = 70;
            int fixedH = sectionH * 2 + headerH * 2 + gap * 4 + totalH;
            int remainH = h - fixedH - pad * 2;
            // 6 data rows + 1 info box = 7 slots
            int rowH = Math.Max(40, remainH / 7);
            int infoH = Math.Max(60, remainH - rowH * 6);

            int y = pad;

            // ===== HIGH 섹션 =====
            lblHighHeader.SetBounds(xItem, y, tableW, sectionH);
            y += sectionH + 1;

            lblHighColItem.SetBounds(xItem, y, colItem, headerH);
            lblHighColLeft.SetBounds(xLeft, y, colVal, headerH);
            lblHighColRight.SetBounds(xRight, y, colVal, headerH);
            y += headerH + 1;

            lblHighItemCD.SetBounds(xItem, y, colItem, rowH);
            lblHighLCD.SetBounds(xLeft, y, colVal, rowH);
            lblHighRCD.SetBounds(xRight, y, colVal, rowH);
            y += rowH + 1;

            lblHighItemUD.SetBounds(xItem, y, colItem, rowH);
            lblHighLUD.SetBounds(xLeft, y, colVal, rowH);
            lblHighRUD.SetBounds(xRight, y, colVal, rowH);
            y += rowH + 1;

            lblHighItemLR.SetBounds(xItem, y, colItem, rowH);
            lblHighLLR.SetBounds(xLeft, y, colVal, rowH);
            lblHighRLR.SetBounds(xRight, y, colVal, rowH);
            y += rowH + gap;

            // ===== LOW 섹션 =====
            lblLowHeader.SetBounds(xItem, y, tableW, sectionH);
            y += sectionH + 1;

            lblLowColItem.SetBounds(xItem, y, colItem, headerH);
            lblLowColLeft.SetBounds(xLeft, y, colVal, headerH);
            lblLowColRight.SetBounds(xRight, y, colVal, headerH);
            y += headerH + 1;

            lblLowItemCD.SetBounds(xItem, y, colItem, rowH);
            lblLowLCD.SetBounds(xLeft, y, colVal, rowH);
            lblLowRCD.SetBounds(xRight, y, colVal, rowH);
            y += rowH + 1;

            lblLowItemUD.SetBounds(xItem, y, colItem, rowH);
            lblLowLUD.SetBounds(xLeft, y, colVal, rowH);
            lblLowRUD.SetBounds(xRight, y, colVal, rowH);
            y += rowH + 1;

            lblLowItemLR.SetBounds(xItem, y, colItem, rowH);
            lblLowLLR.SetBounds(xLeft, y, colVal, rowH);
            lblLowRLR.SetBounds(xRight, y, colVal, rowH);
            y += rowH + gap;

            // ===== 종합 판정 =====
            lblTotalResult.SetBounds(xItem, y, tableW, totalH);
            y += totalH + gap;

            // ===== 오류 목록 (남은 공간 모두 사용) =====
            int infoBottom = h - pad;
            int actualInfoH = Math.Max(60, infoBottom - y);
            lstInfo.SetBounds(xItem, y, tableW, actualInfoH);
        }

        #endregion

        #region 결과 표시

        public void ShowReport(DB_RESULT? highResult, DB_RESULT? lowResult)
        {
            lstInfo.Items.Clear();

            if (highResult.HasValue)
            {
                var h = highResult.Value;
                SetValueLabel(lblHighLCD, h.L_CD, h.L_CD_PAN);
                SetValueLabel(lblHighLUD, h.L_UD, h.L_UD_PAN);
                SetValueLabel(lblHighLLR, h.L_LR, h.L_LR_PAN);
                SetValueLabel(lblHighRCD, h.R_CD, h.R_CD_PAN);
                SetValueLabel(lblHighRUD, h.R_UD, h.R_UD_PAN);
                SetValueLabel(lblHighRLR, h.R_LR, h.R_LR_PAN);
                AddErrorMessages("HIGH", h);
            }

            if (lowResult.HasValue)
            {
                var l = lowResult.Value;
                SetValueLabel(lblLowLCD, l.L_CD, l.L_CD_PAN);
                SetValueLabel(lblLowLUD, l.L_UD, l.L_UD_PAN);
                SetValueLabel(lblLowLLR, l.L_LR, l.L_LR_PAN);
                SetValueLabel(lblLowRCD, l.R_CD, l.R_CD_PAN);
                SetValueLabel(lblLowRUD, l.R_UD, l.R_UD_PAN);
                SetValueLabel(lblLowRLR, l.R_LR, l.R_LR_PAN);
                AddErrorMessages("LOW", l);
            }

            string highPan = highResult.HasValue ? highResult.Value.TOTALPAN : "";
            string lowPan = lowResult.HasValue ? lowResult.Value.TOTALPAN : "";
            bool allOk = (highPan == "OK" && lowPan == "OK");
            bool anyNg = (highPan == "NG" || lowPan == "NG");

            if (allOk)
            {
                lblTotalResult.Text = "종합 판정: OK";
                lblTotalResult.ForeColor = COLOR_OK;
            }
            else if (anyNg)
            {
                lblTotalResult.Text = "종합 판정: NG";
                lblTotalResult.ForeColor = COLOR_NG;
            }
            else
            {
                lblTotalResult.Text = "종합 판정: -";
                lblTotalResult.ForeColor = Color.Gray;
            }
        }

        private void SetValueLabel(Label lbl, string value, string pan)
        {
            lbl.Text = value ?? "";

            if (pan == "NG" || pan == "F")
                lbl.ForeColor = COLOR_NG;
            else if (pan == "OK")
                lbl.ForeColor = COLOR_OK;
            else
                lbl.ForeColor = Color.White;
        }

        private void AddErrorMessages(string beam, DB_RESULT r)
        {
            if (r.L_CD_PAN == "NG")
                lstInfo.Items.Add(string.Format("({0}/좌측) 광도(CD) 부족", beam));
            if (r.R_CD_PAN == "NG")
                lstInfo.Items.Add(string.Format("({0}/우측) 광도(CD) 부족", beam));

            if (r.L_UD_PAN == "NG")
            {
                string dir = (r.L_UD != null && r.L_UD.Contains("상")) ? "상방" : "하방";
                lstInfo.Items.Add(string.Format("({0}/좌측) {1} 편향 초과", beam, dir));
            }
            if (r.R_UD_PAN == "NG")
            {
                string dir = (r.R_UD != null && r.R_UD.Contains("상")) ? "상방" : "하방";
                lstInfo.Items.Add(string.Format("({0}/우측) {1} 편향 초과", beam, dir));
            }

            if (r.L_LR_PAN == "NG")
            {
                string dir = (r.L_LR != null && r.L_LR.Contains("좌")) ? "좌방" : "우방";
                lstInfo.Items.Add(string.Format("({0}/좌측) {1} 편향 초과", beam, dir));
            }
            if (r.R_LR_PAN == "NG")
            {
                string dir = (r.R_LR != null && r.R_LR.Contains("좌")) ? "좌방" : "우방";
                lstInfo.Items.Add(string.Format("({0}/우측) {1} 편향 초과", beam, dir));
            }
        }

        #endregion

    }
}

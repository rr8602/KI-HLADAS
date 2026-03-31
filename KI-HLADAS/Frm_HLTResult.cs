using System;
using System.Drawing;
using System.Windows.Forms;
using KI_HLADAS.HLT.Models;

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

        public event Action OnBackToMain;

        public Frm_HLTResult()
        {
            InitializeComponent();
            if (!DesignMode)
                LayoutResultTable();
        }

        public void HideMainButton()
        {
            btnMain.Visible = false;
        }

        private void btnMain_Click(object sender, EventArgs e)
        {
            if (OnBackToMain != null)
                OnBackToMain();
        }

        #region 동적 레이아웃 (부모 크기에 맞게 테이블 확장)

        private void Frm_HLTResult_Resize(object sender, EventArgs e)
        {
            if (DesignMode) return;
            LayoutResultTable();
        }

        private void LayoutResultTable()
        {
            if (lblHighHeader == null || btnMain == null) return;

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

            // ===== MAIN 버튼 (오른쪽 상단) =====
            int btnW = 120;
            int btnH = 40;
            btnMain.SetBounds(w - pad - btnW, pad, btnW, btnH);
            btnMain.BringToFront();

            // ===== 오류 목록 (남은 공간 모두 사용) =====
            int infoBottom = h - pad;
            int actualInfoH = Math.Max(60, infoBottom - y);
            lstInfo.SetBounds(xItem, y, tableW, actualInfoH);
        }

        #endregion

        #region 결과 표시

        public void ShowReport(HLTInspectionResult highResult, HLTInspectionResult lowResult)
        {
            lstInfo.Items.Clear();

            if (highResult != null)
                highResult.CalcTotalPan();
            if (lowResult != null)
                lowResult.CalcTotalPan();

            if (highResult != null)
            {
                SetValueLabel(lblHighLCD, highResult.L_CD, highResult.L_CD_PAN);
                SetValueLabel(lblHighLUD, highResult.L_UD, highResult.L_UD_PAN);
                SetValueLabel(lblHighLLR, highResult.L_LR, highResult.L_LR_PAN);
                SetValueLabel(lblHighRCD, highResult.R_CD, highResult.R_CD_PAN);
                SetValueLabel(lblHighRUD, highResult.R_UD, highResult.R_UD_PAN);
                SetValueLabel(lblHighRLR, highResult.R_LR, highResult.R_LR_PAN);
                AddErrorMessages("HIGH", highResult);
            }

            if (lowResult != null)
            {
                SetValueLabel(lblLowLCD, lowResult.L_CD, lowResult.L_CD_PAN);
                SetValueLabel(lblLowLUD, lowResult.L_UD, lowResult.L_UD_PAN);
                SetValueLabel(lblLowLLR, lowResult.L_LR, lowResult.L_LR_PAN);
                SetValueLabel(lblLowRCD, lowResult.R_CD, lowResult.R_CD_PAN);
                SetValueLabel(lblLowRUD, lowResult.R_UD, lowResult.R_UD_PAN);
                SetValueLabel(lblLowRLR, lowResult.R_LR, lowResult.R_LR_PAN);
                AddErrorMessages("LOW", lowResult);
            }

            string highPan = highResult != null ? highResult.TOTALPAN : "";
            string lowPan = lowResult != null ? lowResult.TOTALPAN : "";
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

        private void AddErrorMessages(string beam, HLTInspectionResult r)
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

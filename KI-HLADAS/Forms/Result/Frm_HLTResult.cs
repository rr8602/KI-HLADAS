using System;
using System.Drawing;
using System.Windows.Forms;
using KI_HLADAS.Models;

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

        public void ShowReport(HltResult r)
        {
            lstInfo.Items.Clear();
            if (r == null) return;

            SetValueLabel(lblHighLCD, r.HighLCd, r.HighLCdPan);
            SetValueLabel(lblHighLUD, r.HighLUd, r.HighLUdPan);
            SetValueLabel(lblHighLLR, r.HighLLr, r.HighLLrPan);
            SetValueLabel(lblHighRCD, r.HighRCd, r.HighRCdPan);
            SetValueLabel(lblHighRUD, r.HighRUd, r.HighRUdPan);
            SetValueLabel(lblHighRLR, r.HighRLr, r.HighRLrPan);
            AddHighErrors(r);
            SetHeaderLabel(lblHighHeader, "상향등 (HIGH)", r.HighTotalPan, Color.Yellow);

            SetValueLabel(lblLowLCD, r.LowLCd, r.LowLCdPan);
            SetValueLabel(lblLowLUD, r.LowLUd, r.LowLUdPan);
            SetValueLabel(lblLowLLR, r.LowLLr, r.LowLLrPan);
            SetValueLabel(lblLowRCD, r.LowRCd, r.LowRCdPan);
            SetValueLabel(lblLowRUD, r.LowRUd, r.LowRUdPan);
            SetValueLabel(lblLowRLR, r.LowRLr, r.LowRLrPan);
            AddLowErrors(r);
            SetHeaderLabel(lblLowHeader, "하향등 (LOW)", r.LowTotalPan, Color.Cyan);

            ShowTotalPan(r.TotalPan);
        }

        private void SetHeaderLabel(Label lbl, string baseText, string pan, Color defaultColor)
        {
            if (pan == "OK")
            {
                lbl.Text      = baseText + "  ✓  OK";
                lbl.ForeColor = COLOR_OK;
            }
            else if (pan == "NG")
            {
                lbl.Text      = baseText + "  ✗  NG";
                lbl.ForeColor = COLOR_NG;
            }
            else
            {
                lbl.Text      = baseText;
                lbl.ForeColor = defaultColor;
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

        private void ShowTotalPan(string totalPan)
        {
            if (totalPan == "OK")
            { lblTotalResult.Text = "종합 판정: OK"; lblTotalResult.ForeColor = COLOR_OK; }
            else if (totalPan == "NG")
            { lblTotalResult.Text = "종합 판정: NG"; lblTotalResult.ForeColor = COLOR_NG; }
            else
            { lblTotalResult.Text = "종합 판정: -"; lblTotalResult.ForeColor = Color.Gray; }
        }

        private void AddHighErrors(HltResult r)
        {
            AddBeamErrors("HIGH", r.HighLCdPan, r.HighRCdPan,
                r.HighLUdPan, r.HighLUd, r.HighRUdPan, r.HighRUd,
                r.HighLLrPan, r.HighLLr, r.HighRLrPan, r.HighRLr);
        }

        private void AddLowErrors(HltResult r)
        {
            AddBeamErrors("LOW", r.LowLCdPan, r.LowRCdPan,
                r.LowLUdPan, r.LowLUd, r.LowRUdPan, r.LowRUd,
                r.LowLLrPan, r.LowLLr, r.LowRLrPan, r.LowRLr);
        }

        private void AddBeamErrors(string beam,
            string lCdPan, string rCdPan,
            string lUdPan, string lUd, string rUdPan, string rUd,
            string lLrPan, string lLr, string rLrPan, string rLr)
        {
            if (lCdPan == "NG") lstInfo.Items.Add(string.Format("({0}/좌측) 광도(CD) 부족", beam));
            if (rCdPan == "NG") lstInfo.Items.Add(string.Format("({0}/우측) 광도(CD) 부족", beam));

            if (lUdPan == "NG")
                lstInfo.Items.Add(string.Format("({0}/좌측) {1} 편향 초과", beam,
                    (lUd != null && lUd.Contains("상")) ? "상방" : "하방"));
            if (rUdPan == "NG")
                lstInfo.Items.Add(string.Format("({0}/우측) {1} 편향 초과", beam,
                    (rUd != null && rUd.Contains("상")) ? "상방" : "하방"));

            if (lLrPan == "NG")
                lstInfo.Items.Add(string.Format("({0}/좌측) {1} 편향 초과", beam,
                    (lLr != null && lLr.Contains("좌")) ? "좌방" : "우방"));
            if (rLrPan == "NG")
                lstInfo.Items.Add(string.Format("({0}/우측) {1} 편향 초과", beam,
                    (rLr != null && rLr.Contains("좌")) ? "좌방" : "우방"));
        }

        #endregion

    }
}

using System;
using System.Drawing;
using System.Windows.Forms;
using HLT.Framework.Models;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_HLTResult : Form
    {
        public Frm_HLTResult(HLTInspectionResult resultHigh, HLTInspectionResult resultLow)
        {
            InitializeComponent();
            DisplayResults(resultHigh, resultLow);
        }

        private void DisplayResults(HLTInspectionResult high, HLTInspectionResult low)
        {
            bool highOk = high != null && high.TOTALPAN == "OK";
            bool lowOk = low != null && low.TOTALPAN == "OK";
            bool totalOk = highOk && lowOk;

            lblTotalResult.Text = totalOk ? "OK" : "NG";
            lblTotalResult.ForeColor = totalOk ? Color.LightGreen : Color.Red;

            if (high != null)
            {
                lblHighTotal.Text = string.Format("판정: {0}", high.TOTALPAN);
                lblHighTotal.ForeColor = high.TOTALPAN == "OK" ? Color.LightGreen : Color.Red;
                lblHighLCD.Text = string.Format("좌 광도: {0} [{1}]", high.L_CD, high.L_CD_PAN);
                lblHighLUD.Text = string.Format("좌 상하: {0} [{1}]", high.L_UD, high.L_UD_PAN);
                lblHighLLR.Text = string.Format("좌 좌우: {0} [{1}]", high.L_LR, high.L_LR_PAN);
                lblHighRCD.Text = string.Format("우 광도: {0} [{1}]", high.R_CD, high.R_CD_PAN);
                lblHighRUD.Text = string.Format("우 상하: {0} [{1}]", high.R_UD, high.R_UD_PAN);
                lblHighRLR.Text = string.Format("우 좌우: {0} [{1}]", high.R_LR, high.R_LR_PAN);
            }

            if (low != null)
            {
                lblLowTotal.Text = string.Format("판정: {0}", low.TOTALPAN);
                lblLowTotal.ForeColor = low.TOTALPAN == "OK" ? Color.LightGreen : Color.Red;
                lblLowLCD.Text = string.Format("좌 광도: {0} [{1}]", low.L_CD, low.L_CD_PAN);
                lblLowLUD.Text = string.Format("좌 상하: {0} [{1}]", low.L_UD, low.L_UD_PAN);
                lblLowLLR.Text = string.Format("좌 좌우: {0} [{1}]", low.L_LR, low.L_LR_PAN);
                lblLowRCD.Text = string.Format("우 광도: {0} [{1}]", low.R_CD, low.R_CD_PAN);
                lblLowRUD.Text = string.Format("우 상하: {0} [{1}]", low.R_UD, low.R_UD_PAN);
                lblLowRLR.Text = string.Format("우 좌우: {0} [{1}]", low.R_LR, low.R_LR_PAN);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

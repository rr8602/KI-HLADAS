using System;
using System.Drawing;
using System.Windows.Forms;
using HLT.Framework.Controller;
using HLT.Framework.Core;
using HLT.Framework.Data;
using HLT.Framework.Helpers;
using HLT.Framework.Models;
using HLT.Framework.Sequence;
using HLT.Framework.UI;

namespace KI_HLADAS.Sample.Forms
{
    public partial class Frm_TestMain : Form
    {
        private readonly HLTController _controller;
        private readonly TestThread _testThread;
        private readonly HLTDatabase _database;
        private readonly HLTDataManager _dataManager;

        public Frm_TestMain(HLTController controller, TestThread testThread,
            HLTDatabase database, HLTDataManager dataManager)
        {
            InitializeComponent();
            _controller = controller;
            _testThread = testThread;
            _database = database;
            _dataManager = dataManager;

            LoadModelList();
            WireEvents();
        }

        private void LoadModelList()
        {
            cboModel.Items.Clear();
            try
            {
                if (_database != null)
                {
                    var models = _database.GetModelList();
                    foreach (var m in models)
                        cboModel.Items.Add(m);
                }

                if (_dataManager != null)
                {
                    foreach (var m in _dataManager.ModelNames)
                    {
                        if (!cboModel.Items.Contains(m))
                            cboModel.Items.Add(m);
                    }
                }
            }
            catch { }

            if (cboModel.Items.Count == 0)
                cboModel.Items.Add("DEFAULT");

            cboModel.SelectedIndex = 0;
        }

        private void WireEvents()
        {
            _testThread.OnLog += (msg) =>
            {
                System.Diagnostics.Debug.WriteLine("[Test] " + msg);
            };

            _testThread.OnStepStarted += (item, idx, total) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OnStepStarted(item, idx, total)));
                    return;
                }
                OnStepStarted(item, idx, total);
            };

            _testThread.OnCompleted += (ctx) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OnCompleted(ctx)));
                    return;
                }
                OnCompleted(ctx);
            };

            _testThread.OnError += (ex) =>
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(() => OnError(ex)));
                    return;
                }
                OnError(ex);
            };

            _testThread.OnCaptureRequested += (beam, lamp) =>
            {
                // TODO: 실제 카메라에서 캡처 구현
                return null;
            };
        }

        private void OnStepStarted(ExecutionItem item, int idx, int total)
        {
            lblStatus.Text = string.Format("[{0}/{1}] {2}", idx + 1, total, item.DisplayName);
            lblStatus.ForeColor = Color.Yellow;

            Broker.testBroker.Publish(Topics.Test.ProcessMsg,
                string.Format("{0} ({1}/{2})", item.DisplayName, idx + 1, total));
        }

        private void OnCompleted(StepContext ctx)
        {
            lblStatus.Text = "완료";
            lblStatus.ForeColor = Color.LightGreen;
            btnStart.Enabled = true;
            btnStop.Enabled = false;

            DisplayResult(ctx.ResultHigh, ctx.ResultLow);
            AddHistoryItem(ctx);
        }

        private void OnError(Exception ex)
        {
            lblStatus.Text = "오류: " + ex.Message;
            lblStatus.ForeColor = Color.Red;
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        }

        private void DisplayResult(HLTInspectionResult high, HLTInspectionResult low)
        {
            if (high != null)
            {
                lblHighLeftCD.Text = string.Format("CD: {0} [{1}]", high.L_CD, high.L_CD_PAN);
                lblHighLeftUD.Text = string.Format("UD: {0} [{1}]", high.L_UD, high.L_UD_PAN);
                lblHighLeftLR.Text = string.Format("LR: {0} [{1}]", high.L_LR, high.L_LR_PAN);
                lblHighRightCD.Text = string.Format("CD: {0} [{1}]", high.R_CD, high.R_CD_PAN);
                lblHighRightUD.Text = string.Format("UD: {0} [{1}]", high.R_UD, high.R_UD_PAN);
                lblHighRightLR.Text = string.Format("LR: {0} [{1}]", high.R_LR, high.R_LR_PAN);
            }

            if (low != null)
            {
                lblLowLeftCD.Text = string.Format("CD: {0} [{1}]", low.L_CD, low.L_CD_PAN);
                lblLowLeftUD.Text = string.Format("UD: {0} [{1}]", low.L_UD, low.L_UD_PAN);
                lblLowLeftLR.Text = string.Format("LR: {0} [{1}]", low.L_LR, low.L_LR_PAN);
                lblLowRightCD.Text = string.Format("CD: {0} [{1}]", low.R_CD, low.R_CD_PAN);
                lblLowRightUD.Text = string.Format("UD: {0} [{1}]", low.R_UD, low.R_UD_PAN);
                lblLowRightLR.Text = string.Format("LR: {0} [{1}]", low.R_LR, low.R_LR_PAN);
            }

            bool highOk = high != null && high.TOTALPAN == "OK";
            bool lowOk = low != null && low.TOTALPAN == "OK";
            bool totalOk = highOk && lowOk;

            lblTotalResult.Text = totalOk ? "OK" : "NG";
            lblTotalResult.ForeColor = totalOk ? Color.LightGreen : Color.Red;
        }

        private void AddHistoryItem(StepContext ctx)
        {
            string time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            bool highOk = ctx.ResultHigh != null && ctx.ResultHigh.TOTALPAN == "OK";
            bool lowOk = ctx.ResultLow != null && ctx.ResultLow.TOTALPAN == "OK";
            string result = (highOk && lowOk) ? "OK" : "NG";

            var item = new ListViewItem(new string[]
            {
                time, ctx.VIN ?? "", ctx.ModelName ?? "", result
            });

            item.ForeColor = result == "OK" ? Color.LightGreen : Color.Red;
            lvHistory.Items.Insert(0, item);
        }

        private void ClearResult()
        {
            lblHighLeftCD.Text = "CD: ---";
            lblHighLeftUD.Text = "UD: ---";
            lblHighLeftLR.Text = "LR: ---";
            lblHighRightCD.Text = "CD: ---";
            lblHighRightUD.Text = "UD: ---";
            lblHighRightLR.Text = "LR: ---";
            lblLowLeftCD.Text = "CD: ---";
            lblLowLeftUD.Text = "UD: ---";
            lblLowLeftLR.Text = "LR: ---";
            lblLowRightCD.Text = "CD: ---";
            lblLowRightUD.Text = "UD: ---";
            lblLowRightLR.Text = "LR: ---";
            lblTotalResult.Text = "---";
            lblTotalResult.ForeColor = Color.Gray;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string vin = txtVIN.Text.Trim();
            string model = cboModel.SelectedItem != null
                ? cboModel.SelectedItem.ToString() : "DEFAULT";
            string jsno = DateTime.Now.ToString("yyyyMMddHHmmss");

            ClearResult();

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            lblStatus.Text = "검사 시작...";
            lblStatus.ForeColor = Color.Yellow;

            _testThread.Start(jsno, vin, model);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            _testThread.Cancel();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            lblStatus.Text = "중지됨";
            lblStatus.ForeColor = Color.Orange;
        }
    }
}

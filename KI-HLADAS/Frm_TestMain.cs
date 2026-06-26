using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_TestMain : Form
    {
        GlobalClass _GV = GlobalClass.Instance;
        private CancellationTokenSource _ExecRegVehicleCts;
        public Frm_TestMain()
        {
            InitializeComponent();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_CAPTION = 0x00C00000;
                CreateParams cp = base.CreateParams;
                cp.Style &= ~WS_CAPTION;
                return cp;
            }
        }

        private void Frm_TestMain_Load(object sender, EventArgs e)
        {
            InitListView();
            BTN_DATE.Text = DateTime.Now.ToString("yyyy-MM-dd") + " ▼";
            LoadTodayResults();
            LoadModelList();
                
            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.testBroker.Subscribe(Topics.Test.Progress, OnProgress);
            Broker.testBroker.Subscribe(Topics.Test.Reg, OnRegData);

            ThemeManager.Apply(this);
            ThemeManager.ApplyPanel(panelHLT);

            this.Refresh();
        }

        private void listView1_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if (!e.IsSelected) return;
            string vin = e.Item.SubItems[1].Text;
            if (!string.IsNullOrEmpty(vin))
                txtVIN.Text = vin;

            ShowResultDetail(vin);
        }

        private void ShowResultDetail(string vin)
        {
            if (string.IsNullOrEmpty(vin)) return;

            List<DB_DATA> highData = _GV.DBController.GetResultDataFromVin(vin, "HIGH");
            List<DB_DATA> lowData = _GV.DBController.GetResultDataFromVin(vin, "LOW");

            DB_DATA high = (highData != null && highData.Count > 0) ? highData[0] : null;
            DB_DATA low = (lowData != null && lowData.Count > 0) ? lowData[0] : null;

            lblModel.Text = "모델: " + (high != null ? high.Get("MODEL") : (low != null ? low.Get("MODEL") : "-"));

            SetResultLabel(lblHighLeftCD, "CD: ", high, "L_CD", "L_CD_PAN");
            SetResultLabel(lblHighLeftUD, "UD: ", high, "L_UD", "L_UD_PAN");
            SetResultLabel(lblHighLeftLR, "LR: ", high, "L_LR", "L_LR_PAN");
            SetResultLabel(lblHighRightCD, "CD: ", high, "R_CD", "R_CD_PAN");
            SetResultLabel(lblHighRightUD, "UD: ", high, "R_UD", "R_UD_PAN");
            SetResultLabel(lblHighRightLR, "LR: ", high, "R_LR", "R_LR_PAN");

            SetResultLabel(lblLowLeftCD, "CD: ", low, "L_CD", "L_CD_PAN");
            SetResultLabel(lblLowLeftUD, "UD: ", low, "L_UD", "L_UD_PAN");
            SetResultLabel(lblLowLeftLR, "LR: ", low, "L_LR", "L_LR_PAN");
            SetResultLabel(lblLowRightCD, "CD: ", low, "R_CD", "R_CD_PAN");
            SetResultLabel(lblLowRightUD, "UD: ", low, "R_UD", "R_UD_PAN");
            SetResultLabel(lblLowRightLR, "LR: ", low, "R_LR", "R_LR_PAN");

            string highPan = high != null ? (high.Get("TOTALPAN") ?? "-") : "-";
            string lowPan = low != null ? (low.Get("TOTALPAN") ?? "-") : "-";

            lblHighPan.Text = "상향등: " + highPan;
            lblHighPan.ForeColor = highPan == "OK" ? Color.LimeGreen : highPan == "NG" ? Color.Red : Color.Gray;

            lblLowPan.Text = "하향등: " + lowPan;
            lblLowPan.ForeColor = lowPan == "OK" ? Color.LimeGreen : lowPan == "NG" ? Color.Red : Color.Gray;

            bool totalOK = (highPan == "OK" || highPan == "-") && (lowPan == "OK" || lowPan == "-") && (highPan == "OK" || lowPan == "OK");
            lblTotalPan.Text = "종합: " + (totalOK ? "OK" : "NG");
            lblTotalPan.ForeColor = totalOK ? Color.LimeGreen : Color.Red;
        }

        private void SetResultLabel(Label lbl, string prefix, DB_DATA data, string valCol, string panCol)
        {
            if (data == null)
            {
                lbl.Text = prefix + "-";
                lbl.ForeColor = Color.Gray;
                return;
            }
            string val = data.Get(valCol) ?? "-";
            string pan = data.Get(panCol) ?? "";
            lbl.Text = prefix + val + (pan == "OK" ? " ✓" : pan == "NG" ? " ✗" : "");
            lbl.ForeColor = pan == "OK" ? Color.LimeGreen : pan == "NG" ? Color.Red : Color.LightGray;
        }

        #region HLT Start/Stop

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!_GV.PLCRead.Is1XZeroPosition() && !_GV.PLCRead.Is2ZZeroPosition() && !_GV.PLCRead.Is3YZeroPosition() &&
                !_GV.PLCRead.Is4XZeroPosition() && !_GV.PLCRead.Is5ZZeroPosition() &&! _GV.PLCRead.Is6YZeroPosition())
            {
                MessageBox.Show("HLT 홈 확인 필요");
                return;
            }

            string vin = txtVIN.Text.Trim();

            if (string.IsNullOrEmpty(vin))
            {
                txtVIN.Focus();
                lblStatus.Text = "VIN을 입력하세요";
                lblStatus.ForeColor = Color.FromArgb(249, 6, 6);
                return;
            }

            if (_GV.PLCRead != null && _GV.PLCRead.IsEmergencyStop())
            {
                MessageBox.Show("비상정지 상태입니다.\n비상정지를 해제한 후 다시 시작하세요.",
                    "비상정지", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "비상정지를 해제하세요";
                lblStatus.ForeColor = Color.Red;
                return;
            }

            if (_GV.DBController.VinExists(vin))
            {
                MessageBox.Show("이미 검사 완료된 차대번호입니다.\n재검사 시 기존 결과가 덮어쓰기 됩니다.",
                    "재검사 알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            var tt = _GV._testThread;
            if (tt != null)
            {
                string model = cboModel.SelectedItem?.ToString() ?? "";
                if (!tt.CycleStart(model, true, chkADAS.Checked, vin))
                    return;
            }

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            txtVIN.Enabled = false;
            lblStatus.Text = "검사 중...";
            lblStatus.ForeColor = Color.FromArgb(0, 200, 83);
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            var tt = _GV._testThread;
            if (tt != null)
            {
                tt.StopCycle();
            }

            ResetToReady("중지됨");
        }

        private void OnTestStepChanged(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnTestStepChanged), data);
                return;
            }

            string step = data as string;
            if (step == null) return;

            if (step == "STEP_END_CYCLE")
            {
                ResetToReady("완료");
                InsertNewResults();
            }
            else if (step == "STEP_WAIT")
            {
                ResetToReady("완료");
            }
            else if (step == "STEP_EMERGENCY_STOP")
            {
                ResetToReady("비상정지");
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void ResetToReady(string statusText)
        {
            btnStart.Enabled = true;
            btnStop.Enabled = false;
            txtVIN.Enabled = true;
            lblStatus.Text = statusText;
            lblStatus.ForeColor = Color.FromArgb(0, 200, 83);
            txtVIN.Text = "";
            txtVIN.Focus();
        }

        #endregion

        private void OnProgress(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnProgress), data);
                return;
            }

            int[] progress = data as int[];
            if (progress != null && progress.Length >= 2)
            {
                lblStatus.Text = string.Format("검사 진행: {0}/{1} 항목", progress[0], progress[1]);
                lblStatus.ForeColor = ThemeManager.StatusRunning;
            }
        }
        private void OnRegData(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnRegData), data);
                return;
            }



            REG_DATA regData = (REG_DATA)data;
            txtVIN.Text = regData.VIN;


            String strDate = BTN_DATE.Text;


            {
                strDate = BTN_DATE.Text;
                strDate = strDate.Replace(" ", "");
                strDate = strDate.Replace("▼", "");
                LoadResult(strDate);
            }

        }
        #region ListView / Result

        private void InitListView()
        {
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;

            listView1.OwnerDraw = true;
            listView1.DrawColumnHeader += listView1_DrawColumnHeader;
            listView1.DrawItem += listView1_DrawItem;
            listView1.DrawSubItem += listView1_DrawSubItem;

            listView1.Columns.Add("No", 55, HorizontalAlignment.Center);
            listView1.Columns.Add("차대번호", 275, HorizontalAlignment.Center);
            listView1.Columns.Add("모델", 130, HorizontalAlignment.Center);
            listView1.Columns.Add("High", 95, HorizontalAlignment.Center);
            listView1.Columns.Add("Low", 95, HorizontalAlignment.Center);
            listView1.Columns.Add("측정시간", 280, HorizontalAlignment.Center);
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            BTN_DATE.Text = DateTime.Now.ToString("yyyy-MM-dd") + " ▼";
            LoadTodayResults();
        }

        private void BTN_DATE_Click(object sender, EventArgs e)
        {
            Size size = new Size(450, 450);
            CCalendar calendar = new CCalendar(size);

            Form popup = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                ClientSize = size
            };

            Point location = BTN_DATE.PointToScreen(Point.Empty);
            popup.Location = new Point(location.X, location.Y + BTN_DATE.Height);
            popup.Controls.Add(calendar);
            calendar.DateSelected += (s, date) =>
            {
                String strDate = BTN_DATE.Text;
                BTN_DATE.Text = date.ToString("yyyy-MM-dd ▼");

                if (strDate != BTN_DATE.Text)
                {
                    strDate = BTN_DATE.Text;
                    strDate = strDate.Replace(" ", "");
                    strDate = strDate.Replace("▼", "");
                    LoadResult(strDate);
                }

                popup.Close();
            };
            popup.Deactivate += (s2, e2) => popup.Close();
            popup.Show();
        }

        private void LoadModelList()
        {
            cboModel.Items.Clear();
            List<DB_DATA> models = _GV.DBController.GetModelList();

            if (models != null)
            {
                foreach (var m in models)
                {
                    string name = m.Get("MODEL_NAME") ?? "";
                    if (!string.IsNullOrEmpty(name))
                        cboModel.Items.Add(name);
                }
            }

            if (cboModel.Items.Count > 0)
                cboModel.SelectedIndex = 0;
        }

        // 오늘 날짜 검사 이력을 listView1에 로드 (최신순, VIN별 1행)
        public void LoadTodayResults()
        {
            listView1.Items.Clear();

            List<DB_DATA> dbData = _GV.DBController.GetTodayResultsPivot();
            if (dbData == null) dbData = new List<DB_DATA>();

            foreach (DB_DATA result in dbData)
            {
                ListViewItem item = MakeResultItem(result);
                listView1.Items.Add(item);
            }
            RefreshRowNumbers();
            lblCount.Text = "Result : " + dbData.Count;
        }

        // 검사 완료 후 최신 VIN 1행을 listView1 맨 위에 삽입
        private void InsertNewResults()
        {
            List<DB_DATA> latestData = _GV.DBController.GetLatestVinResultPivot();
            if (latestData == null || latestData.Count == 0) return;

            DB_DATA data = latestData[0];
            string vin = data.Get("VIN") ?? "";
            string highResult = data.Get("HIGH_RESULT") ?? "";
            string lowResult = data.Get("LOW_RESULT") ?? "";
            string highDisplay = string.IsNullOrEmpty(highResult) ? "-" : highResult;
            string lowDisplay = string.IsNullOrEmpty(lowResult) ? "-" : lowResult;
            string createDate = data.Get("START_DATE_TIME") ?? "";
            bool highTested = !string.IsNullOrEmpty(highResult);
            bool lowTested = !string.IsNullOrEmpty(lowResult);
            bool overallOK = (!highTested || highResult == "OK") && (!lowTested || lowResult == "OK") && (highTested || lowTested);

            // 같은 VIN 행이 이미 있으면 결과값/시간만 갱신
            foreach (ListViewItem existing in listView1.Items)
            {
                if (existing.SubItems[1].Text == vin)
                {
                    existing.SubItems[3].Text = highDisplay;
                    existing.SubItems[4].Text = lowDisplay;
                    existing.SubItems[5].Text = createDate;
                    existing.Tag = overallOK ? "OK" : "NG";
                    listView1.Invalidate();
                    return;
                }
            }

            // 없으면 새 행 삽입
            ListViewItem item = MakeResultItem(data);
            listView1.Items.Insert(0, item);
            RefreshRowNumbers();
            lblCount.Text = "Result : " + listView1.Items.Count;
        }

        private void RefreshRowNumbers()
        {
            for (int i = 0; i < listView1.Items.Count; i++)
                listView1.Items[i].SubItems[0].Text = (i + 1).ToString();
        }

        private ListViewItem MakeResultItem(DB_DATA result)
        {
            string highResult = result.Get("HIGH_RESULT") ?? "";
            string lowResult = result.Get("LOW_RESULT") ?? "";

            string highDisplay = string.IsNullOrEmpty(highResult) ? "-" : highResult;
            string lowDisplay = string.IsNullOrEmpty(lowResult) ? "-" : lowResult;

            ListViewItem item = new ListViewItem("");  // No — 나중에 채움
            item.SubItems.Add(result.Get("VIN") ?? "");
            item.SubItems.Add(result.Get("MODEL") ?? "");
            item.SubItems.Add(highDisplay);
            item.SubItems.Add(lowDisplay);
            item.SubItems.Add(result.Get("START_DATE_TIME") ?? "");

            // 측정한 빔만 판정 기준으로 삼음 (미측정은 '-')
            bool highTested = !string.IsNullOrEmpty(highResult);
            bool lowTested = !string.IsNullOrEmpty(lowResult);
            bool overallOK = (!highTested || highResult == "OK") && (!lowTested || lowResult == "OK") && (highTested || lowTested);
            item.Tag = overallOK ? "OK" : "NG";
            return item;
        }

        // 날짜 필터 조회 (BTN_DATE 용)
        public void LoadResult(string strDate)
        {
            listView1.Items.Clear();

            List<DB_DATA> dbData = _GV.DBController.GetResultDataPivot(strDate) ?? new List<DB_DATA>();

            foreach (DB_DATA result in dbData)
            {
                ListViewItem item = MakeResultItem(result);
                listView1.Items.Add(item);
            }
            RefreshRowNumbers();
            lblCount.Text = "Result : " + dbData.Count.ToString();
        }

        private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            ThemeManager.DrawListHeader(e, listView1.Font);
        }

        private void listView1_DrawItem(object sender, DrawListViewItemEventArgs e) { }

        private void listView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            bool altRow = (e.ItemIndex % 2 == 1);

            // High(index 3), Low(index 4) 컬럼은 OK/NG 색상 강조
            if (e.ColumnIndex == 3 || e.ColumnIndex == 4)
            {
                string value = e.SubItem.Text;
                Color rowBg = altRow ? ThemeManager.ListRowAltBg : ThemeManager.ListRowBg;
                Color textColor;
                if (value == "OK") textColor = ThemeManager.StatusOK;
                else if (value == "NG") textColor = ThemeManager.StatusNG;
                else textColor = ThemeManager.ListRowText;

                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (SolidBrush bg = new SolidBrush(e.Item.Selected ? ThemeManager.NavSelected : rowBg))
                using (SolidBrush fg = new SolidBrush(e.Item.Selected ? Color.White : textColor))
                {
                    e.Graphics.FillRectangle(bg, e.Bounds);
                    e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, fg, e.Bounds, sf);
                }
                return;
            }

            ThemeManager.DrawListRow(e, altRow);
        }

        private void BTN_RESULT_SAVE_Click(object sender, EventArgs e)
        {
            DB_DATA data;
            _GV.DBController.GetColumnNameData("APP_RESULT", out data);

            data.Set("TEST_NO", _GV.DBController.GetTestNo());
            data.Set("VIN", "V12345");
            data.Set("MODEL", "CAR-001");
            data.Set("TEST_OK", "OK");
            data.Set("START_DATE_TIME", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

            _GV.DBController.InsertResult(data);
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            _GV.m_bNextStep = true;
        }

        private void btnRegisterVehicle_Click(object sender, EventArgs e)
        {
            GWA.CloseRegVehicle();
            TaskExecRegVehicle();
        }
        
        private void TaskExecRegVehicle()
        {
            CancelExecRegVehicleToken();
            _ExecRegVehicleCts = new CancellationTokenSource();
            Task.Run(() => _TaskExecRegVehicleRun(_ExecRegVehicleCts.Token));
        }

        private void CancelExecRegVehicleToken()
        {
            if (_ExecRegVehicleCts != null && !_ExecRegVehicleCts.IsCancellationRequested)
            {
                try { _ExecRegVehicleCts.Cancel(); }
                catch (ObjectDisposedException) { } // 이미 Dispose된 경우 무시
            }
        }

        private void _TaskExecRegVehicleRun(CancellationToken token)
        {
            Thread.Sleep(1000);
            Process.Start("KI-RegVehicle.exe");
            //ProcessStartInfo psi = new ProcessStartInfo();
            //psi.FileName = "KI-RegVehicle.exe";
            //psi.UseShellExecute = true;
            //psi.Verb = "runas"; // 관리자 권한

            //Process.Start(psi);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.testBroker.Unsubscribe(Topics.Test.Progress, OnProgress);
            Broker.testBroker.Unsubscribe(Topics.Test.Reg, OnRegData);
            base.OnFormClosing(e);
        }
    }
}

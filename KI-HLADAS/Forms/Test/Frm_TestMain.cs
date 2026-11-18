using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

using KI_HLADAS.Config;
using KI_HLADAS.HLT;
using KI_HLADAS.Messaging;
using KI_HLADAS.Models;
using KI_HLADAS.PLC;
using KI_HLADAS.Services;
using Microsoft.Extensions.DependencyInjection;

namespace KI_HLADAS
{
    public partial class Frm_TestMain : Form
    {
        private readonly HLTController _hlt;
        private readonly PLCRead _plcRead;
        private readonly PLCSafety _plcSafety;
        private readonly TestThread _testThread;
        private readonly ResultService _resultService;
        private readonly AppConfig _appConfig;
        private bool _isHLTActive = false;
        private bool _equipmentReady = true;
        private int _sortColumn = -1;
        private SortOrder _sortOrder = SortOrder.None;
        private Label _lblLoading;
        private Label _lblAlarmOverlay;

        public Frm_TestMain()
            : this(Program.Services.GetService<HLTController>(),
                   Program.Services.GetService<PLCRead>(),
                   Program.Services.GetService<PLCSafety>(),
                   Program.Services.GetService<TestThread>(),
                   Program.Services.GetService<ResultService>(),
                   Program.Services.GetService<AppConfig>()) { }

        public Frm_TestMain(HLTController hlt, PLCRead plcRead, PLCSafety plcSafety,
            TestThread testThread, ResultService resultService, AppConfig appConfig)
        {
            InitializeComponent();
            _hlt = hlt;
            _plcRead = plcRead;
            _plcSafety = plcSafety;
            _testThread = testThread;
            _resultService = resultService;
            _appConfig = appConfig;
            CreateLoadingLabel();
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
            Broker.testBroker.Subscribe(Topics.LoadingTimeout, OnLoadingTimeout);
            Broker.dsBroker.Subscribe(Topics.DS.EquipmentReady, OnEquipmentReady);
            Broker.noticeBroker.Subscribe(Topics.Notice, OnNoticeForAlarm);

            _equipmentReady = _plcSafety.IsEquipmentReady();
            btnStart.Enabled = _equipmentReady;

            if (_hlt != null)
            {
                _hlt.CameraConnectionChanged += OnCameraConnectionChanged;
                CheckLoadingComplete();
            }

            ThemeManager.Apply(this);
            ThemeManager.ApplyPanel(panelHLT);

            CreateAlarmOverlay();
            this.Refresh();
        }

        private void CreateAlarmOverlay()
        {
            _lblAlarmOverlay = new Label();
            _lblAlarmOverlay.Font = new Font("맑은 고딕", 36F, FontStyle.Bold);
            _lblAlarmOverlay.ForeColor = Color.White;
            _lblAlarmOverlay.BackColor = Color.FromArgb(220, 53, 69);
            _lblAlarmOverlay.TextAlign = ContentAlignment.MiddleCenter;
            _lblAlarmOverlay.Visible = false;
            _lblAlarmOverlay.Bounds = listView1.Bounds;
            this.Controls.Add(_lblAlarmOverlay);
            _lblAlarmOverlay.BringToFront();
        }

        private void CreateLoadingLabel()
        {
            _lblLoading = new Label();
            _lblLoading.Text = "시스템 로딩중...";
            _lblLoading.Font = new Font("맑은 고딕", 48f, FontStyle.Bold);
            _lblLoading.ForeColor = Color.White;
            _lblLoading.BackColor = Color.FromArgb(20, 20, 20);
            _lblLoading.TextAlign = ContentAlignment.MiddleCenter;
            _lblLoading.Dock = DockStyle.Fill;
            this.Controls.Add(_lblLoading);
            _lblLoading.BringToFront();
        }

        private void OnCameraConnectionChanged()
        {
            CheckLoadingComplete();
        }

        private void CheckLoadingComplete()
        {
            if (_hlt == null) return;
            if (_hlt.IsAlignmentCameraConnected
                && _hlt.IsMeasurementCameraConnected)
                HideLoadingLabel();
        }

        private void HideLoadingLabel()
        {
            if (_lblLoading == null || !_lblLoading.Visible) return;
            if (this.InvokeRequired) { this.BeginInvoke(new Action(HideLoadingLabel)); return; }
            _lblLoading.Visible = false;
        }

        private void OnLoadingTimeout(object data)
        {
            HideLoadingLabel();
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

            var r = _resultService.GetLatestByVin(vin);
            if (r == null) return;

            lblModel.Text = "모델: " + (r.Model ?? "-");

            SetResultLabel(lblHighLeftCD, "CD: ", r.HighLCd, r.HighLCdPan);
            SetResultLabel(lblHighLeftUD, "UD: ", r.HighLUd, r.HighLUdPan);
            SetResultLabel(lblHighLeftLR, "LR: ", r.HighLLr, r.HighLLrPan);
            SetResultLabel(lblHighRightCD, "CD: ", r.HighRCd, r.HighRCdPan);
            SetResultLabel(lblHighRightUD, "UD: ", r.HighRUd, r.HighRUdPan);
            SetResultLabel(lblHighRightLR, "LR: ", r.HighRLr, r.HighRLrPan);

            SetResultLabel(lblLowLeftCD, "CD: ", r.LowLCd, r.LowLCdPan);
            SetResultLabel(lblLowLeftUD, "UD: ", r.LowLUd, r.LowLUdPan);
            SetResultLabel(lblLowLeftLR, "LR: ", r.LowLLr, r.LowLLrPan);
            SetResultLabel(lblLowRightCD, "CD: ", r.LowRCd, r.LowRCdPan);
            SetResultLabel(lblLowRightUD, "UD: ", r.LowRUd, r.LowRUdPan);
            SetResultLabel(lblLowRightLR, "LR: ", r.LowRLr, r.LowRLrPan);

            string highPan = r.HighTotalPan ?? "-";
            string lowPan = r.LowTotalPan ?? "-";
            if (string.IsNullOrEmpty(highPan)) highPan = "-";
            if (string.IsNullOrEmpty(lowPan)) lowPan = "-";

            lblHighPan.Text = "상향등: " + highPan;
            lblHighPan.ForeColor = highPan == "OK" ? Color.LimeGreen : highPan == "NG" ? Color.Red : Color.Gray;
            lblLowPan.Text = "하향등: " + lowPan;
            lblLowPan.ForeColor = lowPan == "OK" ? Color.LimeGreen : lowPan == "NG" ? Color.Red : Color.Gray;

            bool totalOK = (highPan == "OK" || highPan == "-") && (lowPan == "OK" || lowPan == "-") && (highPan == "OK" || lowPan == "OK");
            lblTotalPan.Text = "종합: " + (totalOK ? "OK" : "NG");
            lblTotalPan.ForeColor = totalOK ? Color.LimeGreen : Color.Red;
        }

        private void SetResultLabel(Label lbl, string prefix, string val, string pan)
        {
            if (string.IsNullOrEmpty(val)) val = "-";
            if (pan == null) pan = "";
            lbl.Text = prefix + val + (pan == "OK" ? " ✓" : pan == "NG" ? " ✗" : "");
            lbl.ForeColor = pan == "OK" ? Color.LimeGreen : pan == "NG" ? Color.Red : Color.LightGray;
        }

        #region HLT Start/Stop

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (_isHLTActive)
            {
                Broker.testBroker.Publish(Topics.Test.BenchMsg, "SHOW_HLT_VIEW");
                return;
            }

            if (!_plcRead.Is1XZeroPosition() && !_plcRead.Is2ZZeroPosition() && !_plcRead.Is3YZeroPosition() &&
                !_plcRead.Is4XZeroPosition() && !_plcRead.Is5ZZeroPosition() &&! _plcRead.Is6YZeroPosition())
            {
                MessageBox.Show("HLT 홈 확인 필요");
                return;
            }

            string vin = txtVIN.Text.Trim();

            if (string.IsNullOrEmpty(vin))
            {
                txtVIN.Focus();
                return;
            }

            if (_plcRead != null && _plcRead.IsEmergencyStop())
            {
                MessageBox.Show("비상정지 상태입니다.\n비상정지를 해제한 후 다시 시작하세요.",
                    "비상정지", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tt = _testThread;
            if (tt != null)
            {
                string model = cboModel.SelectedItem?.ToString() ?? "";
                if (!tt.CycleStart(model, true, chkADAS.Checked, vin))
                    return;
            }

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            txtVIN.Enabled = false;
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            var tt = _testThread;
            if (tt != null)
            {
                tt.StopCycle();
            }

            ResetToReady();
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

            if (step.StartsWith("STEP_HLT_") && !_isHLTActive)
            {
                _isHLTActive = true;
                btnStart.Text    = "▶ HLT 화면 보기";
                btnStart.Enabled = true;
            }
            else if (step.StartsWith("STEP_ADAS_") && _isHLTActive)
            {
                _isHLTActive     = false;
                btnStart.Text    = "▶  시작";
                btnStart.Enabled = false;
            }

            if (step == "STEP_END_CYCLE")
            {
                ResetToReady();
                InsertNewResults();
            }
            else if (step == "STEP_WAIT")
            {
                ResetToReady();
            }
            else if (step == "STEP_EMERGENCY_STOP")
            {
                ResetToReady();
            }
        }

        private void ResetToReady()
        {
            _isHLTActive     = false;
            btnStart.Text    = "▶  시작";
            btnStart.Enabled = _equipmentReady;
            btnStop.Enabled  = false;
            txtVIN.Enabled = true;
            txtVIN.Text = "";
            txtVIN.Focus();
        }

        private void OnEquipmentReady(object data)
        {
            if (this.InvokeRequired) { this.BeginInvoke(new Action<object>(OnEquipmentReady), data); return; }
            if (!(data is bool ready)) return;
            _equipmentReady = ready;
            if (!_isHLTActive)
                btnStart.Enabled = ready;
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
            }
        }
        private void OnRegData(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnRegData), data);
                return;
            }



            RegData regData = (RegData)data;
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
            listView1.ColumnClick += listView1_ColumnClick;

            listView1.Columns.Add("접수번호", 155, HorizontalAlignment.Center);
            listView1.Columns.Add("차대번호", 230, HorizontalAlignment.Center);
            listView1.Columns.Add("모델", 115, HorizontalAlignment.Center);
            listView1.Columns.Add("High", 75, HorizontalAlignment.Center);
            listView1.Columns.Add("Low", 75, HorizontalAlignment.Center);
            listView1.Columns.Add("측정시간", 270, HorizontalAlignment.Center);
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
            var names = _hlt.ModelService.GetModelNames();
            foreach (var name in names)
            {
                if (!string.IsNullOrEmpty(name) && name != "CALIBRATOR")
                    cboModel.Items.Add(name);
            }

            if (cboModel.Items.Count > 0)
            {
                string last = _appConfig.LAST_MODEL ?? "";
                int idx = string.IsNullOrEmpty(last) ? -1 : cboModel.Items.IndexOf(last);
                cboModel.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        public void LoadTodayResults()
        {
            listView1.Items.Clear();
            var results = _resultService.GetByDateRange(DateTime.Today, DateTime.Today);
            foreach (var r in results)
                listView1.Items.Add(MakeResultItem(r));
            lblCount.Text = "Result : " + results.Count;
        }

        private void InsertNewResults()
        {
            var r = _resultService.GetLatest();
            if (r == null) return;

            string vin = r.Vin ?? "";
            string highPan = string.IsNullOrEmpty(r.HighTotalPan) ? "-" : r.HighTotalPan;
            string lowPan = string.IsNullOrEmpty(r.LowTotalPan) ? "-" : r.LowTotalPan;

            foreach (ListViewItem existing in listView1.Items)
            {
                if (existing.SubItems[1].Text == vin)
                {
                    existing.SubItems[3].Text = highPan;
                    existing.SubItems[4].Text = lowPan;
                    existing.SubItems[5].Text = r.StartDateTime ?? "";
                    existing.Tag = CalcOverall(r);
                    listView1.Invalidate();
                    return;
                }
            }

            listView1.Items.Insert(0, MakeResultItem(r));
            lblCount.Text = "Result : " + listView1.Items.Count;
        }

        private ListViewItem MakeResultItem(HltResult r)
        {
            string highPan = string.IsNullOrEmpty(r.HighTotalPan) ? "-" : r.HighTotalPan;
            string lowPan = string.IsNullOrEmpty(r.LowTotalPan) ? "-" : r.LowTotalPan;

            var item = new ListViewItem(r.TestNo ?? "-");
            item.SubItems.Add(r.Vin ?? "");
            item.SubItems.Add(r.Model ?? "");
            item.SubItems.Add(highPan);
            item.SubItems.Add(lowPan);
            item.SubItems.Add(r.StartDateTime ?? "");
            item.Tag = CalcOverall(r);
            return item;
        }

        private string CalcOverall(HltResult r)
        {
            bool highTested = !string.IsNullOrEmpty(r.HighTotalPan);
            bool lowTested = !string.IsNullOrEmpty(r.LowTotalPan);
            bool ok = (!highTested || r.HighTotalPan == "OK")
                   && (!lowTested || r.LowTotalPan == "OK")
                   && (highTested || lowTested);
            return ok ? "OK" : "NG";
        }

        public void LoadResult(string strDate)
        {
            listView1.Items.Clear();
            DateTime date = DateTime.Parse(strDate);
            var results = _resultService.GetByDateRange(date, date);
            foreach (var r in results)
                listView1.Items.Add(MakeResultItem(r));
            lblCount.Text = "Result : " + results.Count;
        }

        private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            string text = e.Header.Text;
            if (e.ColumnIndex == _sortColumn && _sortOrder != SortOrder.None)
                text += _sortOrder == SortOrder.Ascending ? " ▲" : " ▼";

            using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            using (SolidBrush backBrush = new SolidBrush(ThemeManager.ListHeaderBg))
            using (SolidBrush textBrush = new SolidBrush(ThemeManager.ListHeaderText))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(text, listView1.Font, textBrush, e.Bounds, sf);
            }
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
            var result = new HltResult
            {
                Vin = "V12345",
                Model = "CAR-001",
                TotalPan = "OK",
                StartDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            _resultService.SaveHltResult(result);
        }

        #endregion

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == _sortColumn)
                _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            else
            {
                _sortColumn = e.Column;
                _sortOrder  = SortOrder.Ascending;
            }

            int col = e.Column;
            SortOrder order = _sortOrder;
            var items = listView1.Items.Cast<ListViewItem>().ToList();
            items.Sort((a, b) =>
            {
                string sa = a.SubItems.Count > col ? a.SubItems[col].Text : "";
                string sb = b.SubItems.Count > col ? b.SubItems[col].Text : "";
                int r = string.Compare(sa, sb, StringComparison.OrdinalIgnoreCase);
                return order == SortOrder.Descending ? -r : r;
            });

            listView1.BeginUpdate();
            listView1.Items.Clear();
            listView1.Items.AddRange(items.ToArray());
            listView1.EndUpdate();
        }

        private void OnNoticeForAlarm(object data)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<object>(OnNoticeForAlarm), data);
                return;
            }

            var msg = (NoticeMessage)data;
            if (msg.IsRed)
            {
                string text = msg.Body;
                if (!string.IsNullOrEmpty(msg.Bottom))
                    text += "\n" + msg.Bottom;
                _lblAlarmOverlay.Text = text;
                _lblAlarmOverlay.Visible = true;
                _lblAlarmOverlay.BringToFront();
            }
            else
            {
                _lblAlarmOverlay.Visible = false;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveLastModel();
            if (_hlt != null)
                _hlt.CameraConnectionChanged -= OnCameraConnectionChanged;
            Broker.testBroker.Unsubscribe(Topics.Test.BenchMsg, OnTestStepChanged);
            Broker.testBroker.Unsubscribe(Topics.Test.Progress, OnProgress);
            Broker.testBroker.Unsubscribe(Topics.Test.Reg, OnRegData);
            Broker.testBroker.Unsubscribe(Topics.LoadingTimeout, OnLoadingTimeout);
            Broker.dsBroker.Unsubscribe(Topics.DS.EquipmentReady, OnEquipmentReady);
            Broker.noticeBroker.Unsubscribe(Topics.Notice, OnNoticeForAlarm);
            base.OnFormClosing(e);
        }

        private void SaveLastModel()
        {
            string model = cboModel.SelectedItem?.ToString() ?? "";
            _appConfig.LAST_MODEL = model;
            _appConfig.Save();
        }

        private void btnResend_Click(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
            {
                MessageBox.Show("재전송할 항목을 선택하세요.");
                return;
            }

            string vin = listView1.SelectedItems[0].SubItems[1].Text;
            if (string.IsNullOrEmpty(vin)) return;

            int sentCount = _resultService.ResendToServer(vin);

            if (sentCount > 0)
                GWA.STM(string.Format("[재전송] {0} — {1}건 전송 완료", vin, sentCount));
            else
                MessageBox.Show("전송할 결과가 없습니다.");
        }

        private void btnAdasToggle_Click(object sender, EventArgs e)
        {
            Broker.testBroker.Publish(Topics.ADAS.TogglePosition, null);
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

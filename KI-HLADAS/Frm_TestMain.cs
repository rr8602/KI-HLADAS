using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KI_HLADAS
{
	public partial class Frm_TestMain : Form
	{
        GlobalClass _GV = GlobalClass.Instance;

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

            String strToday = DateTime.Now.ToString("yyyy-MM-dd");
            LoadResult(strToday);

            Broker.testBroker.Subscribe(Topics.Test.BenchMsg, OnTestStepChanged);

            this.Refresh();
        }

        #region HLT Start/Stop

        private void btnStart_Click(object sender, EventArgs e)
        {
            string vin = txtVIN.Text.Trim();
            if (string.IsNullOrEmpty(vin))
            {
                txtVIN.Focus();
                lblStatus.Text = "VIN을 입력하세요";
                lblStatus.ForeColor = Color.FromArgb(249, 6, 6);
                return;
            }

            btnStart.Enabled = false;
            btnStop.Enabled = true;
            txtVIN.Enabled = false;
            lblStatus.Text = "검사 중...";
            lblStatus.ForeColor = Color.FromArgb(0, 200, 83);

            Broker.testBroker.Publish(Topics.Test.StartHLT, vin);

            var tt = _GV._testThread;
            if (tt != null)
            {
                tt.CycleStart("DEFAULT", true, false, vin);
            }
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

            if (step == "STEP_END_CYCLE" || step == "STEP_WAIT")
            {
                ResetToReady("완료");

                String strToday = DateTime.Now.ToString("yyyy-MM-dd");
                LoadResult(strToday);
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

            listView1.Columns.Add("NO", 0, HorizontalAlignment.Center);
            listView1.Columns.Add("VIN", 290, HorizontalAlignment.Center);
            listView1.Columns.Add("Model", 160, HorizontalAlignment.Center);
            listView1.Columns.Add("Result", 160, HorizontalAlignment.Center);
            listView1.Columns.Add("DateTime", 290, HorizontalAlignment.Center);
            listView1.Columns.Add("", 0, HorizontalAlignment.Center);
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

        public void LoadResult(String strDate)
        {
            listView1.Items.Clear();

            List<DB_DATA> dbData = new List<DB_DATA>();
            dbData = _GV.DBController.GetResultData(strDate);

            for (int i = 0; i < dbData.Count; i++)
            {
                DB_DATA result = dbData[i];
                ListViewItem item = new ListViewItem();
                item.Text = result.Get("N_ID");
                item.SubItems.Add(result.Get("VIN"));
                item.SubItems.Add(result.Get("MODEL"));
                item.SubItems.Add(result.Get("RESULT"));
                item.SubItems.Add(result.Get("START_DATE_TIME"));
                item.SubItems.Add("");
                listView1.Items.Add(item);
            }
            lblCount.Text = "Result : " + dbData.Count.ToString();
        }

        private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            StringFormat sf = new StringFormat();
            if (e.Header.TextAlign == HorizontalAlignment.Center)
                sf.Alignment = StringAlignment.Center;
            else if (e.Header.TextAlign == HorizontalAlignment.Right)
                sf.Alignment = StringAlignment.Far;
            else
                sf.Alignment = StringAlignment.Near;

            sf.LineAlignment = StringAlignment.Center;

            using (SolidBrush backBrush = new SolidBrush(Color.Gray))
            using (SolidBrush textBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
                e.Graphics.DrawString(e.Header.Text, listView1.Font, textBrush, e.Bounds, sf);
            }
        }

        private void listView1_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true;
        }

        private void listView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            using (StringFormat sf = new StringFormat())
            {
                HorizontalAlignment align = listView1.Columns[e.ColumnIndex].TextAlign;
                switch (align)
                {
                    case HorizontalAlignment.Center:
                        sf.Alignment = StringAlignment.Center;
                        break;
                    case HorizontalAlignment.Right:
                        sf.Alignment = StringAlignment.Far;
                        break;
                    default:
                        sf.Alignment = StringAlignment.Near;
                        break;
                }
                sf.LineAlignment = StringAlignment.Center;

                if (e.Item.Selected)
                {
                    e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                    e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, SystemBrushes.HighlightText, e.Bounds, sf);
                }
                else
                {
                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);
                    e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, Brushes.Black, e.Bounds, sf);
                }
            }
        }

        private void BTN_RESULT_SAVE_Click(object sender, EventArgs e)
        {
            DB_DATA data;
            _GV.DBController.GetColumnNameData("APP_RESULT", out data);

            data.Set("TEST_NO", _GV.DBController.GetTestNo());
            data.Set("VIN", "V12345");
            data.Set("MODEL", "CAR-001");
            data.Set("TEST_OK", "OK");
            data.Set("CREATE_DATE", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            data.Set("IS_USE", "Y");

            _GV.DBController.InsertResult(data);
        }

        #endregion
    }
}

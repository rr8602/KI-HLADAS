using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.Models;
using KI_HLADAS.Services;

namespace KI_HLADAS
{
    public partial class Frm_Result : Form
    {
        private readonly ResultService _resultService;
        private int _sortColumn = -1;
        private SortOrder _sortOrder = SortOrder.None;
        private List<HltResult> _results = new List<HltResult>();

        public Frm_Result()
            : this(Program.Services.GetService<ResultService>()) { }

        public Frm_Result(ResultService resultService)
        {
            InitializeComponent();
            _resultService = resultService;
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

        private void Frm_Result_Load(object sender, EventArgs e)
        {
            InitListView();
            SetResultList();
        }

        private void InitListView()
        {
            listView1.View = View.Details;
            listView1.GridLines = true;
            listView1.FullRowSelect = true;
            listView1.OwnerDraw = true;
            listView1.DrawColumnHeader += listView1_DrawColumnHeader;
            listView1.DrawSubItem += listView1_DrawSubItem;
            listView1.ColumnClick += listView1_ColumnClick;

            listView1.Columns.Add("No",       50,  HorizontalAlignment.Center);
            listView1.Columns.Add("차대번호", 310, HorizontalAlignment.Center);
            listView1.Columns.Add("모델",     168, HorizontalAlignment.Center);
            listView1.Columns.Add("판정",     135, HorizontalAlignment.Center);
            listView1.Columns.Add("측정시간", 370, HorizontalAlignment.Center);
        }

        private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                string text = e.Header.Text;
                if (e.ColumnIndex == _sortColumn && _sortOrder != SortOrder.None)
                    text += _sortOrder == SortOrder.Ascending ? " ▲" : " ▼";

                using (var backBrush = new SolidBrush(Color.Gray))
                using (var textBrush = new SolidBrush(Color.White))
                using (var borderPen = new Pen(Color.DarkGray, 1))
                {
                    e.Graphics.FillRectangle(backBrush, e.Bounds);
                    e.Graphics.DrawString(text, listView1.Font, textBrush, e.Bounds, sf);
                    e.Graphics.DrawLine(borderPen, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom);
                    e.Graphics.DrawLine(borderPen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
                }
            }
        }

        private void listView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            using (var sf = new StringFormat())
            {
                var align = listView1.Columns[e.ColumnIndex].TextAlign;
                sf.Alignment = align == HorizontalAlignment.Center ? StringAlignment.Center
                             : align == HorizontalAlignment.Right ? StringAlignment.Far
                             : StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                if (e.Item.Selected)
                {
                    e.Graphics.FillRectangle(SystemBrushes.Highlight, e.Bounds);
                    e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, SystemBrushes.HighlightText, e.Bounds, sf);
                }
                else
                {
                    e.Graphics.FillRectangle(Brushes.White, e.Bounds);
                    if (e.ColumnIndex == 3 && (e.SubItem.Text == "OK" || e.SubItem.Text == "NG"))
                    {
                        Color c = e.SubItem.Text == "OK" ? Color.LimeGreen : Color.Red;
                        using (var tb = new SolidBrush(c))
                            e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, tb, e.Bounds, sf);
                    }
                    else
                    {
                        e.Graphics.DrawString(e.SubItem.Text, e.SubItem.Font, Brushes.Black, e.Bounds, sf);
                    }
                }
            }
        }

        #region 결과 목록

        private void SetResultList()
        {
            _results = _resultService.GetByDateRange(dtStart.Value.Date, dtEnd.Value.Date);
            listView1.Items.Clear();

            if (_results.Count == 0) return;

            int no = 1;
            foreach (var r in _results)
            {
                var item = new ListViewItem(no.ToString());
                item.SubItems.Add(r.Vin);
                item.SubItems.Add(r.Model);
                item.SubItems.Add(r.TotalPan);
                item.SubItems.Add(r.StartDateTime);
                item.Tag = r;
                listView1.Items.Add(item);
                no++;
            }
        }

        private void BTN_SEARCH_Click(object sender, EventArgs e)
        {
            SetResultList();
        }

        #endregion

        #region 상세 표시

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            var r = listView1.SelectedItems[0].Tag as HltResult;
            if (r == null) return;

            ClearResultPanel();

            lblVin.Text = r.Vin;
            lblModelName.Text = r.Model;

            SetResultLabel(lblHighLCD, r.HighLCd, r.HighLCdPan);
            SetResultLabel(lblHighLUD, r.HighLUd, r.HighLUdPan);
            SetResultLabel(lblHighLLR, r.HighLLr, r.HighLLrPan);
            SetResultLabel(lblHighRCD, r.HighRCd, r.HighRCdPan);
            SetResultLabel(lblHighRUD, r.HighRUd, r.HighRUdPan);
            SetResultLabel(lblHighRLR, r.HighRLr, r.HighRLrPan);

            SetResultLabel(lblLowLCD, r.LowLCd, r.LowLCdPan);
            SetResultLabel(lblLowLUD, r.LowLUd, r.LowLUdPan);
            SetResultLabel(lblLowLLR, r.LowLLr, r.LowLLrPan);
            SetResultLabel(lblLowRCD, r.LowRCd, r.LowRCdPan);
            SetResultLabel(lblLowRUD, r.LowRUd, r.LowRUdPan);
            SetResultLabel(lblLowRLR, r.LowRLr, r.LowRLrPan);

            ShowTotalPan(r.TotalPan);
        }

        private void ShowTotalPan(string totalPan)
        {
            if (totalPan == "OK")
            { lblTotalResult.Text = "종합 판정: OK"; lblTotalResult.ForeColor = Color.LimeGreen; }
            else if (totalPan == "NG")
            { lblTotalResult.Text = "종합 판정: NG"; lblTotalResult.ForeColor = Color.Red; }
            else
            { lblTotalResult.Text = "종합 판정: -"; lblTotalResult.ForeColor = Color.Gray; }
        }

        private void SetResultLabel(Label lbl, string value, string pan)
        {
            lbl.Text = value ?? "";
            if (pan == "OK") lbl.ForeColor = Color.LimeGreen;
            else if (pan == "NG" || pan == "F") lbl.ForeColor = Color.Red;
            else lbl.ForeColor = Color.White;
        }

        private void ClearResultPanel()
        {
            lblVin.Text = "";
            lblModelName.Text = "";
            Label[] valueLabels = {
                lblHighLCD, lblHighLUD, lblHighLLR,
                lblHighRCD, lblHighRUD, lblHighRLR,
                lblLowLCD, lblLowLUD, lblLowLLR,
                lblLowRCD, lblLowRUD, lblLowRLR
            };
            foreach (var lbl in valueLabels)
            {
                lbl.Text = "";
                lbl.ForeColor = Color.White;
            }
            lblTotalResult.Text = "종합 판정: -";
            lblTotalResult.ForeColor = Color.Gray;
        }

        #endregion

        #region CSV 저장

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            if (_results.Count == 0) return;

            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
            string filePath = Path.Combine(path, "Result_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv");

            var sb = new StringBuilder();
            sb.AppendLine("TEST_NO,VIN,MODEL,TOTAL_PAN,HIGH_TOTAL_PAN,LOW_TOTAL_PAN," +
                "HIGH_L_CD,HIGH_L_UD,HIGH_L_LR,HIGH_R_CD,HIGH_R_UD,HIGH_R_LR," +
                "LOW_L_CD,LOW_L_UD,LOW_L_LR,LOW_R_CD,LOW_R_UD,LOW_R_LR,START_DATE_TIME");

            foreach (var r in _results)
            {
                sb.AppendLine(string.Format("{0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18}",
                    r.TestNo, r.Vin, r.Model, r.TotalPan, r.HighTotalPan, r.LowTotalPan,
                    r.HighLCd, r.HighLUd, r.HighLLr, r.HighRCd, r.HighRUd, r.HighRLr,
                    r.LowLCd, r.LowLUd, r.LowLLr, r.LowRCd, r.LowRUd, r.LowRLr,
                    r.StartDateTime));
            }

            File.WriteAllText(filePath, "\uFEFF" + sb.ToString(), Encoding.UTF8);
        }

        #endregion

        private void dtStart_ValueChanged(object sender, EventArgs e)
        {
            GWA.STM(dtStart.Value.ToString());
        }

        private void SetResultData() { }

        private void listView1_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            if (e.Column == _sortColumn)
                _sortOrder = _sortOrder == SortOrder.Ascending ? SortOrder.Descending : SortOrder.Ascending;
            else
            {
                _sortColumn = e.Column;
                _sortOrder = SortOrder.Ascending;
            }

            int col = e.Column;
            SortOrder order = _sortOrder;
            var items = listView1.Items.Cast<ListViewItem>().ToList();
            items.Sort((a, b) =>
            {
                string sa = a.SubItems.Count > col ? a.SubItems[col].Text : "";
                string sb2 = b.SubItems.Count > col ? b.SubItems[col].Text : "";
                int r = string.Compare(sa, sb2, StringComparison.OrdinalIgnoreCase);
                return order == SortOrder.Descending ? -r : r;
            });

            listView1.BeginUpdate();
            listView1.Items.Clear();
            listView1.Items.AddRange(items.ToArray());
            listView1.EndUpdate();
        }
    }
}

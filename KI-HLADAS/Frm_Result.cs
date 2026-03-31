using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KI_HLADAS
{
    public partial class Frm_Result : Form
    {
        GlobalClass _GV = GlobalClass.Instance;
        public Frm_Result()
        {
            InitializeComponent();
        }
        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_CAPTION = 0x00C00000;
                CreateParams cp = base.CreateParams;
                cp.Style &= ~WS_CAPTION; // WS_CAPTION 비트 제거 → 타이틀바 제거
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
            listView1.DrawItem += listView1_DrawItem;
            listView1.DrawSubItem += listView1_DrawSubItem;


            listView1.Columns.Add("NO", 0, HorizontalAlignment.Center);
            listView1.Columns.Add("VIN", 290, HorizontalAlignment.Center);
            listView1.Columns.Add("Model", 160, HorizontalAlignment.Center);
            listView1.Columns.Add("Result", 160, HorizontalAlignment.Center);
            listView1.Columns.Add("DateTime", 290, HorizontalAlignment.Center);
            listView1.Columns.Add("", 0, HorizontalAlignment.Center);
        }
        private void listView1_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            using (StringFormat sf = new StringFormat())
            {
                if (e.Header.TextAlign == HorizontalAlignment.Center)
                    sf.Alignment = StringAlignment.Center;
                else if (e.Header.TextAlign == HorizontalAlignment.Right)
                    sf.Alignment = StringAlignment.Far;
                else
                    sf.Alignment = StringAlignment.Near;

                sf.LineAlignment = StringAlignment.Center;

                using (SolidBrush backBrush = new SolidBrush(Color.Gray))   // 배경
                using (SolidBrush textBrush = new SolidBrush(Color.White))  // 텍스트
                using (Pen borderPen = new Pen(Color.DarkGray, 1))          // 👈 테두리 색
                {
                    // 배경
                    e.Graphics.FillRectangle(backBrush, e.Bounds);

                    // 텍스트
                    e.Graphics.DrawString(e.Header.Text, listView1.Font, textBrush, e.Bounds, sf);

                    // ✅ 오른쪽 구분선
                    e.Graphics.DrawLine(borderPen,
                        e.Bounds.Right - 1, e.Bounds.Top,
                        e.Bounds.Right - 1, e.Bounds.Bottom);

                    // ✅ 아래쪽 구분선
                    e.Graphics.DrawLine(borderPen,
                        e.Bounds.Left, e.Bounds.Bottom - 1,
                        e.Bounds.Right, e.Bounds.Bottom - 1);
                }
            }
        }
        private void listView1_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true; // 기본 항목은 자동 처리
        }

        private void listView1_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            //e.DrawDefault = true; // 서브아이템도 자동 처리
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

                // 배경색 (선택된 행은 다르게 표시 가능)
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

        private void SetResultList()
        {





            List<DB_DATA> dbList = new List<DB_DATA>();
            dbList = _GV.DBController.GetResultData(dtStart.Value.Date, dtEnd.Value.Date);

            if (dbList == null || dbList.Count == 0)
            {
                return;
            }

            listView1.Items.Clear();
            

            foreach (var data in dbList)
            {
                ListViewItem item = new ListViewItem(data.Get("N_ID"));

                item.SubItems.Add(data.Get("VIN"));
                item.SubItems.Add(data.Get("MODEL"));
                item.SubItems.Add(data.Get("TOTALPAN"));
                item.SubItems.Add(data.Get("START_DATE_TIME"));

                listView1.Items.Add(item);
            }


        }
        private void SetResultData()
        {

        }

        private void BTN_SEARCH_Click(object sender, EventArgs e)
        {
            SetResultList();

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            ListViewItem item = listView1.SelectedItems[0];

            string N_ID = item.Text;                  // 첫 번째 컬럼
            String VIN = item.SubItems[1].Text;

            {
                List<DB_DATA> dbList = _GV.DBController.GetResultDataFromVin(VIN, "HIGH");

                if (dbList == null || dbList.Count == 0) return;

                DB_DATA data = dbList[0];
                lblVin.Text = data.Get("VIN");
                lblModelName.Text = data.Get("MODEL");
                lblHighLCD.Text = data.Get("L_CD");
                lblHighLUD.Text = data.Get("L_UD");
                lblHighLLR.Text = data.Get("L_LR");

                lblHighRCD.Text = data.Get("R_CD");
                lblHighRUD.Text = data.Get("R_UD");
                lblHighRLR.Text = data.Get("R_LR");

                lblTotalResult.Text = data.Get("TOTALPAN");

            }
            {
                List<DB_DATA> dbList = _GV.DBController.GetResultDataFromVin(VIN, "LOW");

                if (dbList == null || dbList.Count == 0) return;

                DB_DATA data = dbList[0];
                lblVin.Text = data.Get("VIN");
                lblModelName.Text = data.Get("MODEL");
                lblLowLCD.Text = data.Get("L_CD");
                lblLowLUD.Text = data.Get("L_UD");
                lblLowLLR.Text = data.Get("L_LR");

                lblLowRCD.Text = data.Get("R_CD");
                lblLowRUD.Text = data.Get("R_UD");
                lblLowRLR.Text = data.Get("R_LR");

                lblTotalResult.Text = data.Get("TOTALPAN");

            }


        }

        private void dtStart_ValueChanged(object sender, EventArgs e)
        {
            GWA.STM(dtStart.Value.ToString());
        }

        private void BTN_SAVE_Click(object sender, EventArgs e)
        {
            //List내용을 csv로 저장
            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }



            string filePath = Path.Combine(path,"Result_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv"  );



            List<string> vinList = new List<string>();

            foreach (ListViewItem item in listView1.Items)
            {
                // VIN 컬럼이 예: 1번째 서브아이템 (0: 첫 컬럼)
                vinList.Add(item.SubItems[1].Text);
            }

            if (vinList.Count == 0) return;

            List<DB_DATA> allList = new List<DB_DATA>();

            for(int i = 0; i < vinList.Count; i++)
            {
                String v = vinList[i].ToString();

                {
                    List<DB_DATA> dbList = _GV.DBController.GetResultDataFromVin(v, "HIGH");
                    if (dbList == null || dbList.Count == 0)
                    {

                    }
                    else
                    {
                        allList.Add(dbList[0]);
                    }

                }
                {
                    List<DB_DATA> dbList = _GV.DBController.GetResultDataFromVin(v, "LOW");
                    if (dbList == null || dbList.Count == 0)
                    {

                    }
                    else
                    {
                        allList.Add(dbList[0]);
                    }

                }
            }

            if(allList.Count == 0)   return;


            //allList를 저장한다.
            StringBuilder sb = new StringBuilder();

            {
                List<String> colList = new List<String>();
                DB_DATA dbData = allList[0];
                for (int i = 0; i < dbData.ColCount; i++)
                {
                    colList.Add(dbData.ColName[i]);
                }


                sb.AppendLine(string.Join(",", colList));

            }


            for (int i = 0; i < allList.Count; i++)
            {
                List<String> colValList = new List<String>();
                DB_DATA dbData = allList[i];
                for (int n = 0; n < dbData.ColCount; n++)
                {
                    colValList.Add(dbData.ColValue[n]);
                }
                sb.AppendLine(string.Join(",", colValList));

            }

            File.WriteAllText(filePath, "\uFEFF" + sb.ToString(), Encoding.UTF8);
        }
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KI_HLADAS
{
    public partial class Frm_Result : Form
    {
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
            listView1.Items.Clear();

        }
        private void SetResultData()
        {

        }
    }
}
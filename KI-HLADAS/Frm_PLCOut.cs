using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
    public partial class Frm_PLCOut : Form
    {
        TableLayoutPanel table = new TableLayoutPanel();

        GlobalClass _GV = GlobalClass.Instance;

        public Frm_PLCOut()
        {
            InitializeComponent();
        }

        private void Frm_PLCOut_Load(object sender, EventArgs e)
        {
            SetLable();
        }


        private void SetLable()
        {
            table.Size = new Size(1700, 560); // 
            table.Location = new Point(2, 2); // 원하는 위치 지정

            table.Margin = new Padding(0);
            table.Padding = new Padding(0);
            table.RowCount = 16;
            table.ColumnCount = 9 + 8;
            //table.Dock = DockStyle.Fill;
            table.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            table.BackColor = Color.LightGray;
            for (int i = 0; i < 1; i++)
            {
                for (int j = 0; j < table.ColumnCount; j++)
                {
                    Label lbl = new Label();
                    lbl.Margin = new Padding(0);
                    if (j == 0) lbl.Text = "Address";
                    if (j == 1) lbl.Text = "0";
                    if (j == 2) lbl.Text = "1";
                    if (j == 3) lbl.Text = "2";
                    if (j == 4) lbl.Text = "3";
                    if (j == 5) lbl.Text = "4";
                    if (j == 6) lbl.Text = "5";
                    if (j == 7) lbl.Text = "6";
                    if (j == 8) lbl.Text = "7";

                    if (j == 9) lbl.Text = "8";
                    if (j == 10) lbl.Text = "9";
                    if (j == 11) lbl.Text = "10";
                    if (j == 12) lbl.Text = "11";
                    if (j == 13) lbl.Text = "12";
                    if (j == 14) lbl.Text = "13";
                    if (j == 15) lbl.Text = "14";
                    if (j == 16) lbl.Text = "15";


                    lbl.BorderStyle = BorderStyle.FixedSingle;

                    lbl.Size = new Size(99, 34);  // 강제 크기 지정
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Arial", 10, FontStyle.Bold);
                    lbl.BackColor = Color.LightGray;

                    // Tag 속성에 좌표 또는 데이터를 저장
                    lbl.Tag = new Point(i, j); // 또는 (i * cols + j) 등 원하는 값
                    table.Controls.Add(lbl, j, i);  // (column, row)
                }
            }
            for (int i = 1; i < table.RowCount; i++)
            {
                for (int j = 0; j < table.ColumnCount; j++)
                {

                    Label lbl = new Label();
                    lbl.Margin = new Padding(0);
                    lbl.BorderStyle = BorderStyle.FixedSingle;

                    lbl.AutoSize = false;
                    lbl.Size = new Size(99, 34);  // 강제 크기 지정
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;



                    SetLableDesc(lbl, i, j);
                    // Tag 속성에 좌표 또는 데이터를 저장
                    lbl.Tag = new Point(i, j); // 또는 (i * cols + j) 등 원하는 값

                    lbl.Click += Label_Click;

                    table.Controls.Add(lbl, j, i);  // (column, row)
                }
            }




            this.Controls.Add(table);

        }
        private void SetLableDesc(Label lbl, int row, int col)
        {
            String strAddress = "";
            String strDesc = "";
            if (row == 1) strAddress = "MW500";
            if (row == 2) strAddress = "MW501";
            if (row == 3) strAddress = "MW502";
            if (row == 4) strAddress = "MW503";
            if (row == 5) strAddress = "MW504";
            if (row == 6) strAddress = "MW505";
            if (row == 7) strAddress = "MW506";
            if (row == 8) strAddress = "MW507";
            if (row == 9) strAddress = "MW508";
            if (row == 10) strAddress = "MW509";
            if (row == 11) strAddress = "MW510";
            if (row == 12) strAddress = "MW511";
            if (row == 13) strAddress = "MW512";
            if (row == 14) strAddress = "MW513";
            if (row == 15) strAddress = "MW514";

            if (col == 0)
            {
                lbl.Text = strAddress;
                lbl.BackColor = Color.LightGray;
                lbl.Font = new Font("Arial", 10, FontStyle.Bold);
            }
            else
            {
                strDesc = GetDesc(row, col);
                lbl.Text = strDesc;
                lbl.BackColor = Color.White;
                lbl.Font = new Font("Arial", 9, FontStyle.Regular);
            }
        }

        private String GetDesc(int row, int col)
        {


            if (row <= 0) return "";

            row = row - 1;
            col = col - 1;

            //MW500
            if (row == 0 && col == 0) return "PC WATCH DOG 1SEC";
            if (row == 0 && col == 1) return "PC ERROR";
            if (row == 0 && col == 2) return "PC>PLC 알람리셋";
            if (row == 0 && col == 3) return "PC>PLC 부져리셋";
            if (row == 0 && col == 4) return "";
            if (row == 0 && col == 5) return "";
            if (row == 0 && col == 6) return "";
            if (row == 0 && col == 7) return "";
            if (row == 0 && col == 8) return "";
            if (row == 0 && col == 9) return "";
            if (row == 0 && col == 10) return "";
            if (row == 0 && col == 11) return "";
            if (row == 0 && col == 12) return "";
            if (row == 0 && col == 13) return "";
            if (row == 0 && col == 14) return "";
            if (row == 0 && col == 15) return "";


            //MW501
            if (row == 1 && col == 0) return "";
            if (row == 1 && col == 1) return "";
            if (row == 1 && col == 2) return "";
            if (row == 1 && col == 3) return "";
            if (row == 1 && col == 4) return "";
            if (row == 1 && col == 5) return "";
            if (row == 1 && col == 6) return "";
            if (row == 1 && col == 7) return "";
            if (row == 1 && col == 8) return "";
            if (row == 1 && col == 9) return "";
            if (row == 1 && col == 10) return "";
            if (row == 1 && col == 11) return "";
            if (row == 1 && col == 12) return "";
            if (row == 1 && col == 13) return "";
            if (row == 1 && col == 14) return "";
            if (row == 1 && col == 15) return "";


            //MW502
            if (row == 2 && col == 0) return "전체 STOP";
            if (row == 2 && col == 1) return "자동모드 HLT 전체 축 기동";
            if (row == 2 && col == 2) return "자동모드 ADAS 전체 축 기동";
            if (row == 2 && col == 3) return "자동모드 HLT X 축 기동";
            if (row == 2 && col == 4) return "자동모드 HLT Z 축 기동";
            if (row == 2 && col == 5) return "자동모드 HLT Y 축 기동";
            if (row == 2 && col == 6) return "자동모드 ADAS X 축 기동";
            if (row == 2 && col == 7) return "자동모드 ADAS Z 축 기동";
            if (row == 2 && col == 8) return "자동모드 ADAS Y 축 기동";
            if (row == 2 && col == 9) return "";
            if (row == 2 && col == 10) return "";
            if (row == 2 && col == 11) return "";
            if (row == 2 && col == 12) return "";
            if (row == 2 && col == 13) return "";
            if (row == 2 && col == 14) return "";
            if (row == 2 && col == 15) return "";


            //MW503
            if (row == 3 && col == 0) return "";
            if (row == 3 && col == 1) return "";
            if (row == 3 && col == 2) return "";
            if (row == 3 && col == 3) return "";
            if (row == 3 && col == 4) return "";
            if (row == 3 && col == 5) return "";
            if (row == 3 && col == 6) return "";
            if (row == 3 && col == 7) return "";
            if (row == 3 && col == 8) return "";
            if (row == 3 && col == 9) return "";
            if (row == 3 && col == 10) return "";
            if (row == 3 && col == 11) return "";
            if (row == 3 && col == 12) return "";
            if (row == 3 && col == 13) return "";
            if (row == 3 && col == 14) return "";
            if (row == 3 && col == 15) return "";


            //MW504
            if (row == 4 && col == 0) return "1번 서보 X축 수동모드 JOG + 기동";
            if (row == 4 && col == 1) return "1번 서보 X축 수동모드 JOG - 기동";
            if (row == 4 && col == 2) return "1번 서보 X축 수동모드 서보 원점 설정 지령";
            if (row == 4 && col == 3) return "1번 서보 X축 수동모드 위치운전 지령";
            if (row == 4 && col == 4) return "";
            if (row == 4 && col == 5) return "";
            if (row == 4 && col == 6) return "";
            if (row == 4 && col == 7) return "";
            if (row == 4 && col == 8) return "";
            if (row == 4 && col == 9) return "";
            if (row == 4 && col == 10) return "";
            if (row == 4 && col == 11) return "";
            if (row == 4 && col == 12) return "";
            if (row == 4 && col == 13) return "";
            if (row == 4 && col == 14) return "";
            if (row == 4 && col == 15) return "";


            //MW505
            if (row == 5 && col == 0) return "";
            if (row == 5 && col == 1) return "";
            if (row == 5 && col == 2) return "";
            if (row == 5 && col == 3) return "";
            if (row == 5 && col == 4) return "";
            if (row == 5 && col == 5) return "";
            if (row == 5 && col == 6) return "";
            if (row == 5 && col == 7) return "";
            if (row == 5 && col == 8) return "";
            if (row == 5 && col == 9) return "";
            if (row == 5 && col == 10) return "";
            if (row == 5 && col == 11) return "";
            if (row == 5 && col == 12) return "";
            if (row == 5 && col == 13) return "";
            if (row == 5 && col == 14) return "";
            if (row == 5 && col == 15) return "";


            //MW506
            if (row == 6 && col == 0) return "2번 서보 Z축 수동모드 JOG + 기동";
            if (row == 6 && col == 1) return "2번 서보 Z축 수동모드 JOG - 기동";
            if (row == 6 && col == 2) return "2번 서보 Z축 수동모드 서보 원점 설정 지령";
            if (row == 6 && col == 3) return "2번 서보 Z축 수동모드 위치운전 지령";
            if (row == 6 && col == 4) return "";
            if (row == 6 && col == 5) return "";
            if (row == 6 && col == 6) return "";
            if (row == 6 && col == 7) return "";
            if (row == 6 && col == 8) return "";
            if (row == 6 && col == 9) return "";
            if (row == 6 && col == 10) return "";
            if (row == 6 && col == 11) return "";
            if (row == 6 && col == 12) return "";
            if (row == 6 && col == 13) return "";
            if (row == 6 && col == 14) return "";
            if (row == 6 && col == 15) return "";


            //MW507
            if (row == 7 && col == 0) return "";
            if (row == 7 && col == 1) return "";
            if (row == 7 && col == 2) return "";
            if (row == 7 && col == 3) return "";
            if (row == 7 && col == 4) return "";
            if (row == 7 && col == 5) return "";
            if (row == 7 && col == 6) return "";
            if (row == 7 && col == 7) return "";
            if (row == 7 && col == 8) return "";
            if (row == 7 && col == 9) return "";
            if (row == 7 && col == 10) return "";
            if (row == 7 && col == 11) return "";
            if (row == 7 && col == 12) return "";
            if (row == 7 && col == 13) return "";
            if (row == 7 && col == 14) return "";
            if (row == 7 && col == 15) return "";


            //MW508
            if (row == 8 && col == 0) return "3번 서보 Y축 수동모드 JOG + 기동";
            if (row == 8 && col == 1) return "3번 서보 Y축 수동모드 JOG - 기동";
            if (row == 8 && col == 2) return "3번 서보 Y축 수동모드 서보 원점 설정 지령";
            if (row == 8 && col == 3) return "3번 서보 Y축 수동모드 위치운전 지령";
            if (row == 8 && col == 4) return "";
            if (row == 8 && col == 5) return "";
            if (row == 8 && col == 6) return "";
            if (row == 8 && col == 7) return "";
            if (row == 8 && col == 8) return "";
            if (row == 8 && col == 9) return "";
            if (row == 8 && col == 10) return "";
            if (row == 8 && col == 11) return "";
            if (row == 8 && col == 12) return "";
            if (row == 8 && col == 13) return "";
            if (row == 8 && col == 14) return "";
            if (row == 8 && col == 15) return "";


            //MW509
            if (row == 9 && col == 0) return "";
            if (row == 9 && col == 1) return "";
            if (row == 9 && col == 2) return "";
            if (row == 9 && col == 3) return "";
            if (row == 9 && col == 4) return "";
            if (row == 9 && col == 5) return "";
            if (row == 9 && col == 6) return "";
            if (row == 9 && col == 7) return "";
            if (row == 9 && col == 8) return "";
            if (row == 9 && col == 9) return "";
            if (row == 9 && col == 10) return "";
            if (row == 9 && col == 11) return "";
            if (row == 9 && col == 12) return "";
            if (row == 9 && col == 13) return "";
            if (row == 9 && col == 14) return "";
            if (row == 9 && col == 15) return "";


            //MW510
            if (row == 10 && col == 0) return "4번 서보 X축 수동모드 JOG + 기동";
            if (row == 10 && col == 1) return "4번 서보 X축 수동모드 JOG - 기동";
            if (row == 10 && col == 2) return "4번 서보 X축 수동모드 서보 원점 설정 지령";
            if (row == 10 && col == 3) return "4번 서보 X축 수동모드 위치운전 지령";
            if (row == 10 && col == 4) return "";
            if (row == 10 && col == 5) return "";
            if (row == 10 && col == 6) return "";
            if (row == 10 && col == 7) return "";
            if (row == 10 && col == 8) return "";
            if (row == 10 && col == 9) return "";
            if (row == 10 && col == 10) return "";
            if (row == 10 && col == 11) return "";
            if (row == 10 && col == 12) return "";
            if (row == 10 && col == 13) return "";
            if (row == 10 && col == 14) return "";
            if (row == 10 && col == 15) return "";


            //MW511
            if (row == 11 && col == 0) return "";
            if (row == 11 && col == 1) return "";
            if (row == 11 && col == 2) return "";
            if (row == 11 && col == 3) return "";
            if (row == 11 && col == 4) return "";
            if (row == 11 && col == 5) return "";
            if (row == 11 && col == 6) return "";
            if (row == 11 && col == 7) return "";
            if (row == 11 && col == 8) return "";
            if (row == 11 && col == 9) return "";
            if (row == 11 && col == 10) return "";
            if (row == 11 && col == 11) return "";
            if (row == 11 && col == 12) return "";
            if (row == 11 && col == 13) return "";
            if (row == 11 && col == 14) return "";
            if (row == 11 && col == 15) return "";


            //MW512
            if (row == 12 && col == 0) return "5번 서보 Z축 수동모드 JOG + 기동";
            if (row == 12 && col == 1) return "5번 서보 Z축 수동모드 JOG - 기동";
            if (row == 12 && col == 2) return "5번 서보 Z축 수동모드 서보 원점 설정 지령";
            if (row == 12 && col == 3) return "5번 서보 Z축 수동모드 위치운전 지령";
            if (row == 12 && col == 4) return "";
            if (row == 12 && col == 5) return "";
            if (row == 12 && col == 6) return "";
            if (row == 12 && col == 7) return "";
            if (row == 12 && col == 8) return "";
            if (row == 12 && col == 9) return "";
            if (row == 12 && col == 10) return "";
            if (row == 12 && col == 11) return "";
            if (row == 12 && col == 12) return "";
            if (row == 12 && col == 13) return "";
            if (row == 12 && col == 14) return "";
            if (row == 12 && col == 15) return "";


            //MW513
            if (row == 13 && col == 0) return "";
            if (row == 13 && col == 1) return "";
            if (row == 13 && col == 2) return "";
            if (row == 13 && col == 3) return "";
            if (row == 13 && col == 4) return "";
            if (row == 13 && col == 5) return "";
            if (row == 13 && col == 6) return "";
            if (row == 13 && col == 7) return "";
            if (row == 13 && col == 8) return "";
            if (row == 13 && col == 9) return "";
            if (row == 13 && col == 10) return "";
            if (row == 13 && col == 11) return "";
            if (row == 13 && col == 12) return "";
            if (row == 13 && col == 13) return "";
            if (row == 13 && col == 14) return "";
            if (row == 13 && col == 15) return "";


            //MW514
            if (row == 14 && col == 0) return "6번 서보 Y축 수동모드 JOG + 기동";
            if (row == 14 && col == 1) return "6번 서보 Y축 수동모드 JOG - 기동";
            if (row == 14 && col == 2) return "6번 서보 Y축 수동모드 서보 원점 설정 지령";
            if (row == 14 && col == 3) return "6번 서보 Y축 수동모드 위치운전 지령";
            if (row == 14 && col == 4) return "";
            if (row == 14 && col == 5) return "";
            if (row == 14 && col == 6) return "";
            if (row == 14 && col == 7) return "";
            if (row == 14 && col == 8) return "";
            if (row == 14 && col == 9) return "";
            if (row == 14 && col == 10) return "";
            if (row == 14 && col == 11) return "";
            if (row == 14 && col == 12) return "";
            if (row == 14 && col == 13) return "";
            if (row == 14 && col == 14) return "";
            if (row == 14 && col == 15) return "";


            //MW515
            if (row == 15 && col == 0) return "";
            if (row == 15 && col == 1) return "";
            if (row == 15 && col == 2) return "";
            if (row == 15 && col == 3) return "";
            if (row == 15 && col == 4) return "";
            if (row == 15 && col == 5) return "";
            if (row == 15 && col == 6) return "";
            if (row == 15 && col == 7) return "";
            if (row == 15 && col == 8) return "";
            if (row == 15 && col == 9) return "";
            if (row == 15 && col == 10) return "";
            if (row == 15 && col == 11) return "";
            if (row == 15 && col == 12) return "";
            if (row == 15 && col == 13) return "";
            if (row == 15 && col == 14) return "";
            if (row == 15 && col == 15) return "";



            return "";
        }

        private void Label_Click(object sender, EventArgs e)
        {
            Label lbl = sender as Label;

            if (lbl != null && lbl.Tag is Point pos)
            {
                Point posTemp = (Point)lbl.Tag;

                if (posTemp.Y == 0) return;
                int row = pos.X;
                int col = pos.Y;


                GWA.STM("COL" + col.ToString() + " ROW" + row.ToString());
                int bit = col - 1;
                int dataPos = -1;

                if (row == 1) dataPos = 0;
                if (row == 2) dataPos = 10;
                if (row == 3) dataPos = 11;
                if (row == 4) dataPos = 20;
                if (row == 5) dataPos = 60;
                if (row == 6) dataPos = 90;
                if (row == 7) dataPos = 100;
                if (row == 8) dataPos = 120;
                if (row == 9) dataPos = 140;
                if (row == 10) dataPos = 160;
                if (row == 11) dataPos = 180;
                if (row == 12) dataPos = 181;
                if (row == 13) dataPos = 190;
                if (row == 14) dataPos = 220;
                if (row == 15) dataPos = 221;

                string value = lbl.Text;
                if (lbl.BackColor == Color.White)
                {
                    if (dataPos != -1)
                    {
                        //_GV.plcWrite.SetBit(dataPos, bit, true);
                        //_GV.plcWrite.WritePLCData(dataPos);
                    }
                }
                else
                {

                    if (dataPos != -1)
                    {
                        //_GV.plcWrite.SetBit(dataPos, bit, false);
                        //_GV.plcWrite.WritePLCData(dataPos);
                    }
                }
            }
        }
    }
}
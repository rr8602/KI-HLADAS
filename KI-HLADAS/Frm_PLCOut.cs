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
using static KI_HLADAS.Topics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KI_HLADAS
{
    public partial class Frm_PLCOut : Form
    {
        TableLayoutPanel table = new TableLayoutPanel();
        bool _bChange = false;  
        GlobalClass _GV = GlobalClass.Instance;
        private CancellationTokenSource _cts;
        public Frm_PLCOut()
        {
            InitializeComponent();
        }

        private void Frm_PLCOut_Load(object sender, EventArgs e)
        {
            SetLable();
            RefreshData();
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
            if (row == 0 && col == 4) return "가감속 사용";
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
            if (row == 2 && col == 0) return "-";
            if (row == 2 && col == 1) return "-";
            if (row == 2 && col == 2) return "HLT 이동시작";
            if (row == 2 && col == 3) return "ADAS 이동시작";
            if (row == 2 && col == 4) return "HLT END";
            if (row == 2 && col == 5) return "ADAS END";
            if (row == 2 && col == 6) return "";
            if (row == 2 && col == 7) return "";
            if (row == 2 && col == 8) return "수동모드 HLT 전체 축 기동";
            if (row == 2 && col == 9) return "수동모드 ADAS 전체 축 기동";
            if (row == 2 && col == 10) return "수동모드 HLT X 축 기동";
            if (row == 2 && col == 11) return "수동모드 HLT Z 축 기동";
            if (row == 2 && col == 12) return "수동모드 HLT Y 축 기동";
            if (row == 2 && col == 13) return "수동모드 ADAS X 축 기동";
            if (row == 2 && col == 14) return "수동모드 ADAS Z 축 기동";
            if (row == 2 && col == 15) return "수동모드 ADAS Y 축 기동";


            //MW503
            if (row == 3 && col == 0) return "센터링 전체 확장";
            if (row == 3 && col == 1) return "센터링 전체 복귀";
            if (row == 3 && col == 2) return "전륜_전 확장";
            if (row == 3 && col == 3) return "전륜_전 복귀";
            if (row == 3 && col == 4) return "전륜_후 확장";
            if (row == 3 && col == 5) return "전륜_후 복귀";
            if (row == 3 && col == 6) return "후륜 확장";
            if (row == 3 && col == 7) return "후륜 복귀";
            if (row == 3 && col == 8) return "이퀄라이저 풀림";
            if (row == 3 && col == 9) return "이퀄라이저 잠김";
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

                if (row == 1) dataPos = 500;
                if (row == 2) dataPos = 501;
                if (row == 3) dataPos = 502;
                if (row == 4) dataPos = 503;
                if (row == 5) dataPos = 504;
                if (row == 6) dataPos = 505;
                if (row == 7) dataPos = 506;
                if (row == 8) dataPos = 507;
                if (row == 9) dataPos = 508;
                if (row == 10) dataPos = 509;
                if (row == 11) dataPos = 510;
                if (row == 12) dataPos = 511;
                if (row == 13) dataPos = 512;
                if (row == 14) dataPos = 513;
                if (row == 15) dataPos = 514;

                string value = lbl.Text;
                if (lbl.BackColor == Color.White)
                {
                    if (dataPos != -1)
                    {
                        short val = _GV.PLCRead.SetBit(dataPos, bit, true);
                        _GV.PLCRead.Write(dataPos, val);

                        GWA.STM("WRITE VAL T : POS : " + dataPos.ToString() + " VAL : " + val.ToString());
                    }
                }
                else
                {

                    if (dataPos != -1)
                    {
                        short val = _GV.PLCRead.SetBit(dataPos, bit, false);
                        _GV.PLCRead.Write(dataPos, val);
                        GWA.STM("WRITE VAL T : POS : " + dataPos.ToString() + " VAL : " + val.ToString());
                    }
                }
                RefreshData();
            }
        }



        private void CancelPollingToken()
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                try { _cts.Cancel(); }
                catch (ObjectDisposedException) { } // 이미 Dispose된 경우 무시
            }
        }
        private void RefreshData()
        {
            CancelPollingToken();
            _cts = new CancellationTokenSource();
            Task.Run(() => RefreshDataTask(_cts.Token));
        }
        private void RefreshDataTask(CancellationToken token)
        {
            Thread.Sleep(1000);
            //while (!token.IsCancellationRequested)
            {
                try
                {



                    //var dataPos = 500;
                    
                    //if (_bChange)
                    //{
                    //    if (dataPos != -1)
                    //    {
                    //        short val = _GV.PLCRead.SetBit(dataPos, 0, true);
                    //        _GV.PLCRead.Write(dataPos, val);

                    //        //GWA.STM("WRITE VAL T : POS : " + dataPos.ToString() + " VAL : " + val.ToString());
                    //        _bChange = false;
                    //    }
                    //}
                    //else
                    //{

                    //    if (dataPos != -1)
                    //    {
                    //        short val = _GV.PLCRead.SetBit(dataPos, 0, false);
                    //        _GV.PLCRead.Write(dataPos, val);
                    //        //GWA.STM("WRITE VAL T : POS : " + dataPos.ToString() + " VAL : " + val.ToString());
                    //        _bChange = true;
                    //    }
                    //}


                    ShowStatus();




                }
                catch (Exception ex)
                {
                    GWA.STM("ShowStatus Error: " + ex.Message);
                }
                
            }
        }
        private void ShowStatus()
        {
            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(ShowStatus)); // UI 스레드에서 다시 실행
                }
                catch (ObjectDisposedException) { }
                return;
            }
            //GWA.STM("SHOW PLC");

            if (_GV.PLCRead == null) return;
            short[] shData = _GV.PLCRead.GetBuffer();

           

            SetLabelColor(1, shData[500]);
            SetLabelColor(2, shData[501]);
            SetLabelColor(3, shData[502]);
            SetLabelColor(4, shData[503]);
            SetLabelColor(5, shData[504]);

            SetLabelColor(6, shData[505]);
            SetLabelColor(7, shData[506]);
            SetLabelColor(8, shData[507]);
            SetLabelColor(9, shData[508]);
            SetLabelColor(10, shData[509]);
            SetLabelColor(11, shData[510]);
            SetLabelColor(12, shData[511]);

            SetLabelColor(13, shData[512]);
            SetLabelColor(14, shData[513]);
            SetLabelColor(15, shData[514]);

            edit1XPos.Text = _GV.PLCRead.Get1XPosOut().ToString();
            edit1XSpeed.Text = _GV.PLCRead.Get1XSpeedOut().ToString();

            edit2ZPos.Text = _GV.PLCRead.Get2ZPosOut().ToString();
            edit2ZSpeed.Text = _GV.PLCRead.Get2ZSpeedOut().ToString();

            edit3YPos.Text = _GV.PLCRead.Get3YPosOut().ToString();
            edit3YSpeed.Text = _GV.PLCRead.Get3YSpeedOut().ToString();


            edit4XPos.Text = _GV.PLCRead.Get4XPosOut().ToString();
            edit4XSpeed.Text = _GV.PLCRead.Get4XSpeedOut().ToString();

            edit5ZPos.Text = _GV.PLCRead.Get5ZPosOut().ToString();
            edit5ZSpeed.Text = _GV.PLCRead.Get5ZSpeedOut().ToString();

            edit6YPos.Text = _GV.PLCRead.Get6YPosOut().ToString();
            edit6YSpeed.Text = _GV.PLCRead.Get6YSpeedOut().ToString();
        }

        private void SetLabelColor(int row, short shData)
        {
            if (table.InvokeRequired)
            {
                table.Invoke(new Action(() => SetLabelColor(row, shData)));
                return;
            }

            Control ctrl2 = table.GetControlFromPosition(0, row);
            if (ctrl2 is Label lbl2)
            {
                String temp = lbl2.Text;
                if (temp.IndexOf(":") == -1)
                {
                    lbl2.Text = lbl2.Text + ":" + shData.ToString();
                }
                else
                {
                    temp = temp.Substring(0, temp.IndexOf(":"));
                    lbl2.Text = temp + ":" + shData.ToString();
                }

                //lbl2.Text = shData.ToString();
            }
            for (int i = 1; i < 9 + 8; i++)
            {
                Control ctrl = table.GetControlFromPosition(i, row);

                bool bOn = GetBit(shData, i - 1);

                if (ctrl is Label lbl)
                {
                    if (bOn) lbl.BackColor = Color.LightGreen;
                    else lbl.BackColor = Color.White;
                }

            }

        }

        private void SetLabelColor(int row, int col, bool bOn)
        {
            Control ctrl = table.GetControlFromPosition(col, row);


            if (ctrl is Label lbl)
            {
                if (bOn) lbl.BackColor = Color.LightGreen;
                else lbl.BackColor = Color.White;
            }
        }

        public bool GetBit(short shData, int nBitPos)
        {
            if (nBitPos < 0 || nBitPos > 15)
                return false;


            return (shData & (1 << nBitPos)) != 0;
        }

        private void BTN_1XPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit1XPos.Text, out nPos)  )
            {
                //_GV.PLCRead.Write(260*2, (short)nPos);
                
                _GV.PLCRead.SetPosition(AxleType.HLT_LR, (short)nPos);
            }
            edit1XPos.Text = "";
            RefreshData();
        }

        private void BTN_1XSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit1XSpeed.Text, out nSpeed))
            {
                //_GV.PLCRead.Write(261 * 2, (short)nSpeed);
                _GV.PLCRead.SetSpeed(AxleType.HLT_LR, (short)nSpeed);
            }
            edit1XSpeed.Text = "";
            RefreshData();
        }

        private void BTN_2ZPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit2ZPos.Text, out nPos))

            {
                _GV.PLCRead.SetPosition(AxleType.HLT_UD, (short)nPos);
                //_GV.PLCRead.Write(262 * 2, (short)nPos);
            }
            edit2ZPos.Text = "";
            RefreshData();
        }

        private void BTN_2ZSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit2ZSpeed.Text, out nSpeed))
            {
                _GV.PLCRead.SetSpeed(AxleType.HLT_UD, (short)nSpeed);
                //_GV.PLCRead.Write(263 * 2, (short)nSpeed);
            }
            edit2ZSpeed.Text = "";
            RefreshData();
        }

        private void BTN_3YPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit3YPos.Text, out nPos))

            {
                _GV.PLCRead.SetPosition(AxleType.HLT_FR, (short)nPos);
                //_GV.PLCRead.Write(264 * 2, (short)nPos);
            }
            edit3YPos.Text = "";
            RefreshData();
        }

        private void BTN_3YSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit3YSpeed.Text, out nSpeed))

            {
                _GV.PLCRead.SetSpeed(AxleType.HLT_FR, (short)nSpeed);
                //_GV.PLCRead.Write(265 * 2, (short)nSpeed);
            }
            edit3YSpeed.Text = "";
            RefreshData();
        }


        private void BTN_4XPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit4XPos.Text, out nPos))

            {
                _GV.PLCRead.SetPosition(AxleType.ADAS_LR, (short)nPos);
                //_GV.PLCRead.Write(266 * 2, (short)nPos);
            }
            edit4XPos.Text = "";
            RefreshData();
        }

        private void BTN_4XSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit4XSpeed.Text, out nSpeed))

            {
                _GV.PLCRead.SetSpeed(AxleType.ADAS_LR, (short)nSpeed);
                //_GV.PLCRead.Write(267 * 2, (short)nSpeed);
            }
            edit4XSpeed.Text = "";
            RefreshData();
        }

        private void BTN_5ZPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit5ZPos.Text, out nPos))

            {
                _GV.PLCRead.SetPosition(AxleType.ADAS_FR, (short)nPos);
                //_GV.PLCRead.Write(268 * 2, (short)nPos);
            }
            edit5ZPos.Text = "";
            RefreshData();

        }

        private void BTN_5ZSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit5ZSpeed.Text, out nSpeed))

            {
                _GV.PLCRead.SetSpeed(AxleType.ADAS_FR, (short)nSpeed);
                //_GV.PLCRead.Write(269 * 2, (short)nSpeed);
            }
            edit5ZSpeed.Text = "";
            RefreshData();
        }

        private void BTN_6YPos_Click(object sender, EventArgs e)
        {
            int nPos = 0;
            if (int.TryParse(edit6YPos.Text, out nPos))

            {
                _GV.PLCRead.SetPosition(AxleType.ADAS_UD, (short)nPos);
                //_GV.PLCRead.Write(270 * 2, (short)nPos);
            }
            edit6YPos.Text = "";
            RefreshData();

        }

        private void BTN_6YSpeed_Click(object sender, EventArgs e)
        {
            int nSpeed = 0;
            if (int.TryParse(edit6YSpeed.Text, out nSpeed))

            {
                _GV.PLCRead.SetSpeed(AxleType.ADAS_UD, (short)nSpeed);
                
                //_GV.PLCRead.Write(271 * 2, (short)nSpeed);
            }
            edit6YSpeed.Text = "";
            RefreshData();
        }

        private void BTN_TEST_Click(object sender, EventArgs e)
        {

            
            List<DB_DATA> dbData = _GV.DBController.GetModelData("AAA");
            if (dbData == null || dbData.Count == 0) return;

            DB_DATA data = dbData[0];

            if (short.TryParse(data.Get("MODEL_HIGH_HOR_DISTANCE"), out short distX))
            {
                
            }
            if (short.TryParse(data.Get("MODEL_HIGH_VER_DISTANCE"), out short distZ))
            {

            }
            if (short.TryParse(data.Get("MODEL_HIGH_DEP_DISTANCE"), out short distY))
            {

            }

            distX = (short)(_GV.iniSetting.HLT_CENTER + (distX / 2));
            distZ = (short)(distZ - _GV.iniSetting.HLT_STD_HEIGHT);


            _GV.PLCRead.SetPosition(AxleType.HLT_LR, distX);
            _GV.PLCRead.SetPosition(AxleType.HLT_FR, distZ);
            _GV.PLCRead.SetPosition(AxleType.HLT_UD, distY);

            _GV.PLCRead.SetSpeed(AxleType.HLT_LR, 150);
            _GV.PLCRead.SetSpeed(AxleType.HLT_FR, 400);
            _GV.PLCRead.SetSpeed(AxleType.HLT_UD, 400);


            //_GV.PLCRead.SetSpeed(1, 10);
            //_GV.PLCRead.SetSpeed(2, 50);
            //_GV.PLCRead.SetSpeed(3, 100);


            RefreshData();
            //_GV.PLCRead.SetAutoHLTStart(true);
            Thread.Sleep(100);
            //_GV.PLCRead.SetAutoHLTStart(false);

            //bool b = _GV.PLCRead.IsOutBuzzerReset();
            //_GV.PLCRead.SetBuzzerReset(!b);
            //RefreshData();
        }

        private void BTN_1X_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualHLTAxleXMove(true);
            RefreshData();
        }

        private void BTN_2Z_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualHLTAxleZMove(true);
            RefreshData();
        }

        private void BTN3Y_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualHLTAxleYMove(true);
            RefreshData();
        }

        private void BTN_HLT_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualHLTStart(true);
            RefreshData();
        }
        private void MOVE_OFF_CLICK(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualHLTStart(false);
            RefreshData();
        }

        private void BTN_4X_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualADASAxleXMove(true);
            RefreshData();
        }

        private void BTN_5Z_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualADASAxleZMove(true);
            RefreshData();
        }

        private void BTN_6Y_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualADASAxleYMove(true);
            RefreshData();
        }

        private void BTN_ADAS_MOVE_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetManualADASStart(true);
            RefreshData();
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //_GV.PLCRead.SetSpeed(1, 150);
            //_GV.PLCRead.SetSpeed(2, 400);
            //_GV.PLCRead.SetSpeed(3, 400);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _GV.PLCRead.SetPosition(AxleType.HLT_LR, 0);
            //_GV.PLCRead.SetPosition(AxleType.HLT_FR, _GV.PLCRead.Get2ZPos());
            //_GV.PLCRead.SetPosition(AxleType.HLT_UD, _GV.PLCRead.Get3YPos());

            
            //_GV.PLCRead.SetSpeed(1, 150);
            //_GV.PLCRead.SetSpeed(2, 400);
            //_GV.PLCRead.SetSpeed(3, 400);
        }

        private void btn_1X_ACC_Click(object sender, EventArgs e)
        {

        }
        private void btn_1X_DEC_Click(object sender, EventArgs e)
        {

        }

        private void btn_2Z_ACC_Click(object sender, EventArgs e)
        {

        }

        private void btn_2Z_DEC_Click(object sender, EventArgs e)
        {

        }

        private void btn_3Y_ACC_Click(object sender, EventArgs e)
        {

        }

        private void btn_3Y_DEC_Click(object sender, EventArgs e)
        {

        }

       
    }
}
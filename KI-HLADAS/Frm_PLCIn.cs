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

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KI_HLADAS
{
    public partial class Frm_PLCIn : Form
    {
        TableLayoutPanel table = new TableLayoutPanel();
        GlobalClass _GV = GlobalClass.Instance;
        private CancellationTokenSource _cts;
        public Frm_PLCIn()
        {
            InitializeComponent();
        }

        private void Frm_PLCIn_Load(object sender, EventArgs e)
        {
            SetLable();
            RefreshData();
        }

        private void SetLable()
        {
            table.Size = new Size(1700, 560 + 140); // 
            table.Location = new Point(2, 2); // 원하는 위치 지정

            table.Margin = new Padding(0);
            table.Padding = new Padding(0);
            table.RowCount = 22;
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

                    lbl.Size = new Size(80, 34);  // 강제 크기 지정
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
                    table.Controls.Add(lbl, j, i);  // (column, row)
                }
            }




            this.Controls.Add(table);

        }
        private void SetLableDesc(Label lbl, int row, int col)
        {
            String strAddress = "";
            String strDesc = "";
            if (row == 1) strAddress = "MW2";
            if (row == 2) strAddress = "MW3";
            if (row == 3) strAddress = "MW4";
            if (row == 4) strAddress = "MW5";
            if (row == 5) strAddress = "MW6";
            if (row == 6) strAddress = "MW7";
            if (row == 7) strAddress = "MW8";
            if (row == 8) strAddress = "MW9";
            if (row == 9) strAddress = "MW10";
            if (row == 10) strAddress = "MW11";
            if (row == 11) strAddress = "MW12";
            if (row == 12) strAddress = "MW13";
            if (row == 13) strAddress = "MW100";
            if (row == 14) strAddress = "MW102";
            if (row == 15) strAddress = "MW104";
            if (row == 16) strAddress = "MW106";
            if (row == 17) strAddress = "MW108";
            if (row == 18) strAddress = "MW110";
            if (row == 19) strAddress = "MW112";
            if (row == 20) strAddress = "MW114";
            if (row == 21) strAddress = "MW115";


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

            //MW02
            if (row == 0 && col == 0) return "자동모드 SS";
            if (row == 0 && col == 1) return "예비";
            if (row == 0 && col == 2) return "운전 준비 PBL";
            if (row == 0 && col == 3) return "운전 정지 PB";
            if (row == 0 && col == 4) return "이상 해제 PB";
            if (row == 0 && col == 5) return "비상 정지";
            if (row == 0 && col == 6) return "램프 테스트 PB";
            if (row == 0 && col == 7) return "부저 정지 PB";
            if (row == 0 && col == 8) return "";
            if (row == 0 && col == 9) return "";
            if (row == 0 && col == 10) return "HLT 수동 모드 SS";
            if (row == 0 && col == 11) return "ADAS 수동 모드 SS";
            if (row == 0 && col == 12) return "수동모터 속도 고속 SS";
            if (row == 0 && col == 13) return "";
            if (row == 0 && col == 14) return "";
            if (row == 0 && col == 15) return "";


            //MW03
            if (row == 1 && col == 0) return "수동 좌 SPB";
            if (row == 1 && col == 1) return "수동 우 SPB";
            if (row == 1 && col == 2) return "수동 상승 SPB";
            if (row == 1 && col == 3) return "수동 하강 SPB";
            if (row == 1 && col == 4) return "수동 전진 SPB";
            if (row == 1 && col == 5) return "수동 후진 SPB";
            if (row == 1 && col == 6) return "HLT 홈포지션";
            if (row == 1 && col == 7) return "ADAS 홈포지션";
            if (row == 1 && col == 8) return "전륜 전 센터링 수동모드 SS";
            if (row == 1 && col == 9) return "전륜 후 센터링 수동모드 SS";
            if (row == 1 && col == 10) return "센터링 바 복귀 SPB";
            if (row == 1 && col == 11) return "센터링 바 확장 SPB";
            if (row == 1 && col == 12) return "이퀄라이저 잠김 SPB";
            if (row == 1 && col == 13) return "이퀄라이저 풀림 SPB";
            if (row == 1 && col == 14) return "";
            if (row == 1 && col == 15) return "";


            //MW04
            if (row == 2 && col == 0) return "차량 감지 PHS";
            if (row == 2 && col == 1) return "장애물 감지 PHS";
            if (row == 2 && col == 2) return "HLT 좌/우 SERVO ALARM";
            if (row == 2 && col == 3) return "HLT 상/하 SERVO ALARM";
            if (row == 2 && col == 4) return "HLT 전/후 SERVO ALARM";
            if (row == 2 && col == 5) return "ADAS 좌/우 SERVO ALARM";
            if (row == 2 && col == 6) return "ADAS 전/후 SERVO ALARM";
            if (row == 2 && col == 7) return "ADAS 상/하 SERVO ALARM";
            if (row == 2 && col == 8) return "HLT 좌/우 SERVO READY";
            if (row == 2 && col == 9) return "HLT 상/하 SERVO READY";
            if (row == 2 && col == 10) return "HLT 전/후 SERVO READY";
            if (row == 2 && col == 11) return "ADAS 좌/우 SERVO READY";
            if (row == 2 && col == 12) return "ADAS 전/후 SERVO READY";
            if (row == 2 && col == 13) return "ADAS 상/하 SERVO READY";
            if (row == 2 && col == 14) return "예비";
            if (row == 2 && col == 15) return "공기압 부족";


            //MW05
            if (row == 3 && col == 0) return "HLT 좌/우 원점 L/S";
            if (row == 3 && col == 1) return "HLT 좌/우 MIN L/S";
            if (row == 3 && col == 2) return "HLT 좌/우 MAX L/S";
            if (row == 3 && col == 3) return "";
            if (row == 3 && col == 4) return "HLT 상/하 원점 L/S";
            if (row == 3 && col == 5) return "HLT 상/하 MIN L/S";
            if (row == 3 && col == 6) return "HLT 상/하 MAX L/S";
            if (row == 3 && col == 7) return "";
            if (row == 3 && col == 8) return "HLT 전/후 원점 L/S";
            if (row == 3 && col == 9) return "HLT 전/후 MIN L/S";
            if (row == 3 && col == 10) return "HLT 전/후 MAX L/S";
            if (row == 3 && col == 11) return "";
            if (row == 3 && col == 12) return "";
            if (row == 3 && col == 13) return "";
            if (row == 3 && col == 14) return "";
            if (row == 3 && col == 15) return "";

            //MW06
            if (row == 4 && col == 0) return "ADAS 좌/우 원점 L/S";
            if (row == 4 && col == 1) return "ADAS 좌/우 MIN L/S";
            if (row == 4 && col == 2) return "ADAS 좌/우 MAX L/S";
            if (row == 4 && col == 3) return "";
            if (row == 4 && col == 4) return "ADAS 전/후 원점 L/S";
            if (row == 4 && col == 5) return "ADAS 전/후 MIN L/S";
            if (row == 4 && col == 6) return "ADAS 전/후 MAX L/S";
            if (row == 4 && col == 7) return "";
            if (row == 4 && col == 8) return "ADAS 상/하 원점 L/S";
            if (row == 4 && col == 9) return "ADAS 상/하 MIN L/S";
            if (row == 4 && col == 10) return "ADAS 상/하 MAX L/S";
            if (row == 4 && col == 11) return "";
            if (row == 4 && col == 12) return "";
            if (row == 4 && col == 13) return "";
            if (row == 4 && col == 14) return "후륜우 EQ 잠김 L/S";
            if (row == 4 && col == 15) return "후륜우 EQ 풀림 L/S";


            //MW07
            if (row == 5 && col == 0) return "전륜_전-좌 센터링 원위치 L/S";
            if (row == 5 && col == 1) return "전륜_전-우 센터링 원위치 L/S";
            if (row == 5 && col == 2) return "전륜_후-좌 센터링 원위치 L/S";
            if (row == 5 && col == 3) return "전륜_후-우 센터링 원위치 L/S";
            if (row == 5 && col == 4) return "후륜-좌 센터링 원위치 L/S";
            if (row == 5 && col == 5) return "후륜-우 센터링 원위치 L/S";
            if (row == 5 && col == 6) return "전륜_전좌 EQ 잠김 L/S";
            if (row == 5 && col == 7) return "전륜_전좌 EQ 풀림 L/S";
            if (row == 5 && col == 8) return "전륜_후좌 EQ 잠김 L/S";
            if (row == 5 && col == 9) return "전륜_후좌 EQ 풀림 L/S";
            if (row == 5 && col == 10) return "후륜좌 EQ 잠김 L/S";
            if (row == 5 && col == 11) return "후륜좌 EQ 풀림 L/S";
            if (row == 5 && col == 12) return "전륜_전우 EQ 잠김 L/S";
            if (row == 5 && col == 13) return "전륜_전우 EQ 풀림 L/S";
            if (row == 5 && col == 14) return "전륜_후우 EQ 잠김 L/S";
            if (row == 5 && col == 15) return "전륜_후우 EQ 풀림 L/S";


            //MW08
            if (row == 6 && col == 0) return "PLC RUN LP";
            if (row == 6 && col == 1) return "운전 준비 LP";
            if (row == 6 && col == 2) return "자동 모드 LP";
            if (row == 6 && col == 3) return "";
            if (row == 6 && col == 4) return "공기압 부족 LP";
            if (row == 6 && col == 5) return "비상정지 LP";
            if (row == 6 && col == 6) return "HLT 수동 모드 LP";
            if (row == 6 && col == 7) return "HLT 좌측 최대 LP";
            if (row == 6 && col == 8) return "HLT 상승 최대 LP";
            if (row == 6 && col == 9) return "HLT 전진 최대 LP";
            if (row == 6 && col == 10) return "HLT 좌/우 서보 알람 LP";
            if (row == 6 && col == 11) return "HLT 전/후 서보 알람 LP";
            if (row == 6 && col == 12) return "HLT 홈포지션 LP";
            if (row == 6 && col == 13) return "HLT 우측 최대 LP";
            if (row == 6 && col == 14) return "HLT 하강 최대 LP";
            if (row == 6 && col == 15) return "HLT 후진 최대 LP";


            //MW09
            if (row == 7 && col == 0) return "HLT 상/하 서보 알람 LP";
            if (row == 7 && col == 1) return "";
            if (row == 7 && col == 2) return "ADAS 수동 모드 LP";
            if (row == 7 && col == 3) return "ADAS 좌측 최대 LP";
            if (row == 7 && col == 4) return "ADAS 전진 최대 LP";
            if (row == 7 && col == 5) return "ADAS 상승 최대 LP";
            if (row == 7 && col == 6) return "ADAS 좌/우 서보 알람 LP";
            if (row == 7 && col == 7) return "ADAS 상/하 서보 알람 LP";
            if (row == 7 && col == 8) return "ADAS 홈포지션 LP";
            if (row == 7 && col == 9) return "ADAS 우측 최대 LP";
            if (row == 7 && col == 10) return "ADAS 후진 최대 LP";
            if (row == 7 && col == 11) return "ADAS 하강 최대 LP";
            if (row == 7 && col == 12) return "ADAS 전/후 서보 알람 LP";
            if (row == 7 && col == 13) return "";
            if (row == 7 && col == 14) return "전륜_전 센터링 바 원위치 LP";
            if (row == 7 && col == 15) return "전륜_전 센터링 바 확장 LP";


            //MW10
            if (row == 8 && col == 0) return "전륜_후 센터링 바 원위치 LP";
            if (row == 8 && col == 1) return "전륜_후 센터링 바 확장 LP";
            if (row == 8 && col == 2) return "후륜 센터링 바 원위치 LP";
            if (row == 8 && col == 3) return "후륜 센터링 바 확장 LP";
            if (row == 8 && col == 4) return "전륜_전 이퀄라이저 잠김 LP";
            if (row == 8 && col == 5) return "전륜_전 이퀄라이저 풀림 LP";
            if (row == 8 && col == 6) return "전륜_후 이퀄라이저 잠김 LP";
            if (row == 8 && col == 7) return "전륜_후 이퀄라이저 풀림 LP";
            if (row == 8 && col == 8) return "후륜 이퀄라이저 잠김 LP";
            if (row == 8 && col == 9) return "후륜 이퀄라이저 풀림 LP";
            if (row == 8 && col == 10) return "";
            if (row == 8 && col == 11) return "";
            if (row == 8 && col == 12) return "";
            if (row == 8 && col == 13) return "";
            if (row == 8 && col == 14) return "";
            if (row == 8 && col == 15) return "";


            //MW11
            if (row == 9 && col == 0) return "제어반 경광등 - 녹 (자동)";
            if (row == 9 && col == 1) return "제어반 경광등 - 황 (수동)";
            if (row == 9 && col == 2) return "제어반 경광등 - 적 (에러)";
            if (row == 9 && col == 3) return "제어반 경광등 - 멜로디1 (예비)";
            if (row == 9 && col == 4) return "제어반 경광등 - 멜로디2 (서보 에러)";
            if (row == 9 && col == 5) return "제어반 경광등 - 멜로디3 (비상정지)";
            if (row == 9 && col == 6) return "제어반 경광등 - 멜로디4 (예비)";
            if (row == 9 && col == 7) return "제어반 경광등 - 멜로디5 (예비)";
            if (row == 9 && col == 8) return "HLT 본체 경광등 - 황 (이동중)";
            if (row == 9 && col == 9) return "HLT 본체 경광등 - 멜로디 (이동중)";
            if (row == 9 && col == 10) return "";
            if (row == 9 && col == 11) return "";
            if (row == 9 && col == 12) return "ADAS 본체 경광등 - 황 (이동중)";
            if (row == 9 && col == 13) return "ADAS 본체 경광등 - 멜로디 (이동중)";
            if (row == 9 && col == 14) return "";
            if (row == 9 && col == 15) return "";


            //MW12
            if (row == 10 && col == 0) return "HLT 좌/우 브레이크 OFF";
            if (row == 10 && col == 1) return "HLT 상/하 브레이크 OFF";
            if (row == 10 && col == 2) return "HLT 전/후 브레이크 OFF";
            if (row == 10 && col == 3) return "ADAS 좌/우 브레이크 OFF";
            if (row == 10 && col == 4) return "ADAS 전/후 브레이크 OFF";
            if (row == 10 && col == 5) return "ADAS 상/하 브레이크 OFF";
            if (row == 10 && col == 6) return "";
            if (row == 10 && col == 7) return "";
            if (row == 10 && col == 8) return "";
            if (row == 10 && col == 9) return "";
            if (row == 10 && col == 10) return "";
            if (row == 10 && col == 11) return "";
            if (row == 10 && col == 12) return "전륜_전 센터링 확장 SOL";
            if (row == 10 && col == 13) return "전륜_전 센터링 원위치 SOL";
            if (row == 10 && col == 14) return "전륜_전좌 EQ 잠김 SOL";
            if (row == 10 && col == 15) return "전륜_전 EQ 풀림 SOL";

            //MW13
            if (row == 11 && col == 0) return "전륜_후 센터링 확장 SOL";
            if (row == 11 && col == 1) return "전륜_후좌 센터링 원위치 SOL";
            if (row == 11 && col == 2) return "전륜_후좌 EQ 잠김 SOL";
            if (row == 11 && col == 3) return "전륜_후좌 EQ 풀림 SOL";
            if (row == 11 && col == 4) return "전륜_전우 EQ 잠김 SOL";
            if (row == 11 && col == 5) return "전륜_전우 EQ 풀림 SOL";
            if (row == 11 && col == 6) return "전륜_후우 EQ 잠김 SOL";
            if (row == 11 && col == 7) return "전륜_후우 EQ 풀림 SOL";
            if (row == 11 && col == 8) return "후륜 센터링 확장 SOL";
            if (row == 11 && col == 9) return "후륜 센터링 원위치 SOL";
            if (row == 11 && col == 10) return "후륜좌 EQ 풀림 SOL";
            if (row == 11 && col == 11) return "후륜좌 EQ 잠김 SOL";
            if (row == 11 && col == 12) return "후륜우 EQ 잠김 SOL";
            if (row == 11 && col == 13) return "후륜우 EQ 풀림 SOL";
            if (row == 11 && col == 14) return "";
            if (row == 11 && col == 15) return "";

            //MW100
            if (row == 12 && col == 0) return "1축_X축 Ready";
            if (row == 12 && col == 1) return "1축_X축 운전중";
            if (row == 12 && col == 2) return "1축_X축 원점세팅 안됨";
            if (row == 12 && col == 3) return "1축_X축 서보 에러";
            if (row == 12 && col == 4) return "1축_X축 위치 인포지션";
            if (row == 12 && col == 5) return "1축_X축 상한 리밋트 센서";
            if (row == 12 && col == 6) return "1축_X축 하한 리밋트 센서";
            if (row == 12 && col == 7) return "1축_X축 기계적원점";
            if (row == 12 && col == 8) return "1축_X축 0포지션위치";
            if (row == 12 && col == 9) return "1축_X축 End";
            if (row == 12 && col == 10) return "";
            if (row == 12 && col == 11) return "";
            if (row == 12 && col == 12) return "";
            if (row == 12 && col == 13) return "";
            if (row == 12 && col == 14) return "";
            if (row == 12 && col == 15) return "";

            //MW102
            if (row == 13 && col == 0) return "2축_Z축 Ready";
            if (row == 13 && col == 1) return "2축_Z축 운전중";
            if (row == 13 && col == 2) return "2축_Z축 원점세팅 안됨";
            if (row == 13 && col == 3) return "2축_Z축 서보 에러";
            if (row == 13 && col == 4) return "2축_Z축 위치 인포지션";
            if (row == 13 && col == 5) return "2축_Z축 상한 리밋트 센서";
            if (row == 13 && col == 6) return "2축_Z축 하한 리밋트 센서";
            if (row == 13 && col == 7) return "2축_Z축 기계적원점";
            if (row == 13 && col == 8) return "2축_Z축 0포지션위치";
            if (row == 13 && col == 9) return "2축_Z축 End";
            if (row == 13 && col == 10) return "";
            if (row == 13 && col == 11) return "";
            if (row == 13 && col == 12) return "";
            if (row == 13 && col == 13) return "";
            if (row == 13 && col == 14) return "";
            if (row == 13 && col == 15) return "";

            //MW104
            if (row == 14 && col == 0) return "3축_Y축 Ready";
            if (row == 14 && col == 1) return "3축_Y축 운전중";
            if (row == 14 && col == 2) return "3축_Y축 원점세팅 안됨";
            if (row == 14 && col == 3) return "3축_Y축 서보 에러";
            if (row == 14 && col == 4) return "3축_Y축 위치 인포지션";
            if (row == 14 && col == 5) return "3축_Y축 상한 리밋트 센서";
            if (row == 14 && col == 6) return "3축_Y축 하한 리밋트 센서";
            if (row == 14 && col == 7) return "3축_Y축 기계적원점";
            if (row == 14 && col == 8) return "3축_Y축 0포지션위치";
            if (row == 14 && col == 9) return "3축_Y축 End";
            if (row == 14 && col == 10) return "";
            if (row == 14 && col == 11) return "";
            if (row == 14 && col == 12) return "";
            if (row == 14 && col == 13) return "";
            if (row == 14 && col == 14) return "";
            if (row == 14 && col == 15) return "";

            //MW106
            if (row == 15 && col == 0) return "4축_X축 Ready";
            if (row == 15 && col == 1) return "4축_X축 운전중";
            if (row == 15 && col == 2) return "4축_X축 원점세팅 안됨";
            if (row == 15 && col == 3) return "4축_X축 서보 에러";
            if (row == 15 && col == 4) return "4축_X축 위치 인포지션";
            if (row == 15 && col == 5) return "4축_X축 상한 리밋트 센서";
            if (row == 15 && col == 6) return "4축_X축 하한 리밋트 센서";
            if (row == 15 && col == 7) return "4축_X축 기계적원점";
            if (row == 15 && col == 8) return "4축_X축 0포지션위치";
            if (row == 15 && col == 9) return "4축_X축 End";
            if (row == 15 && col == 10) return "";
            if (row == 15 && col == 11) return "";
            if (row == 15 && col == 12) return "";
            if (row == 15 && col == 13) return "";
            if (row == 15 && col == 14) return "";
            if (row == 15 && col == 15) return "";

            //MW108
            if (row == 16 && col == 0) return "5축_Z축 Ready";
            if (row == 16 && col == 1) return "5축_Z축 운전중";
            if (row == 16 && col == 2) return "5축_Z축 원점세팅 안됨";
            if (row == 16 && col == 3) return "5축_Z축 서보 에러";
            if (row == 16 && col == 4) return "5축_Z축 위치 인포지션";
            if (row == 16 && col == 5) return "5축_Z축 상한 리밋트 센서";
            if (row == 16 && col == 6) return "5축_Z축 하한 리밋트 센서";
            if (row == 16 && col == 7) return "5축_Z축 기계적원점";
            if (row == 16 && col == 8) return "5축_Z축 0포지션위치";
            if (row == 16 && col == 9) return "5축_Z축 End";
            if (row == 16 && col == 10) return "";
            if (row == 16 && col == 11) return "";
            if (row == 16 && col == 12) return "";
            if (row == 16 && col == 13) return "";
            if (row == 16 && col == 14) return "";
            if (row == 16 && col == 15) return "";

            //MW110
            if (row == 17 && col == 0) return "6축_Y축 Ready";
            if (row == 17 && col == 1) return "6축_Y축 운전중";
            if (row == 17 && col == 2) return "6축_Y축 원점세팅 안됨";
            if (row == 17 && col == 3) return "6축_Y축 서보 에러";
            if (row == 17 && col == 4) return "6축_Y축 위치 인포지션";
            if (row == 17 && col == 5) return "6축_Y축 상한 리밋트 센서";
            if (row == 17 && col == 6) return "6축_Y축 하한 리밋트 센서";
            if (row == 17 && col == 7) return "6축_Y축 기계적원점";
            if (row == 17 && col == 8) return "6축_Y축 0포지션위치";
            if (row == 17 && col == 9) return "6축_Y축 End";
            if (row == 17 && col == 10) return "";
            if (row == 17 && col == 11) return "";
            if (row == 17 && col == 12) return "";
            if (row == 17 && col == 13) return "";
            if (row == 17 && col == 14) return "";
            if (row == 17 && col == 15) return "";

            //MW112
            if (row == 18 && col == 0) return "HLT 서보 기동 완료";
            if (row == 18 && col == 1) return "ADAS 서보 기동 완료";
            if (row == 18 && col == 2) return "HLT X 위치 도착";
            if (row == 18 && col == 3) return "HLT Z 위치 도착";
            if (row == 18 && col == 4) return "HLT Y 위치 도착";
            if (row == 18 && col == 5) return "ADAS X 위치 도착";
            if (row == 18 && col == 6) return "ADAS Z 위치 도착";
            if (row == 18 && col == 7) return "ADAS Y 위치 도착";
            if (row == 18 && col == 8) return "";
            if (row == 18 && col == 9) return "";
            if (row == 18 && col == 10) return "";
            if (row == 18 && col == 11) return "";
            if (row == 18 && col == 12) return "";
            if (row == 18 && col == 13) return "";
            if (row == 18 && col == 14) return "";
            if (row == 18 && col == 15) return "";

            //MW114
            if (row == 19 && col == 0) return "비상 스위치 눌림 알람";
            if (row == 19 && col == 1) return "서보 1축 에러 알람";
            if (row == 19 && col == 2) return "서보 2축 에러 알람";
            if (row == 19 && col == 3) return "서보 3축 에러 알람";
            if (row == 19 && col == 4) return "서보 4축 에러 알람";
            if (row == 19 && col == 5) return "서보 5축 에러 알람";
            if (row == 19 && col == 6) return "서보 6축 에러 알람";
            if (row == 19 && col == 7) return "서보 1축 부하 제한 알람";
            if (row == 19 && col == 8) return "서보 2축 부하 제한 알람";
            if (row == 19 && col == 9) return "서보 3축 부하 제한 알람";
            if (row == 19 && col == 10) return "서보 4축 부하 제한 알람";
            if (row == 19 && col == 11) return "서보 5축 부하 제한 알람";
            if (row == 19 && col == 12) return "서보 6축 부하 제한 알람";
            if (row == 19 && col == 13) return "서보 1축 간섭위치 알람";
            if (row == 19 && col == 14) return "서보 2축 간섭위치 알람";
            if (row == 19 && col == 15) return "서보 3축 간섭위치 알람";

            //MW115
            if (row == 20 && col == 0) return "서보 4축 간섭위치 알람";
            if (row == 20 && col == 1) return "서보 5축 간섭위치 알람";
            if (row == 20 && col == 2) return "서보 6축 간섭위치 알람";
            if (row == 20 && col == 3) return "진입 장애물 감지 알람";
            if (row == 20 && col == 4) return "퇴출 장애물 감지 알람";
            if (row == 20 && col == 5) return "";
            if (row == 20 && col == 6) return "";
            if (row == 20 && col == 7) return "";
            if (row == 20 && col == 8) return "";
            if (row == 20 && col == 9) return "";
            if (row == 20 && col == 10) return "";
            if (row == 20 && col == 11) return "";
            if (row == 20 && col == 12) return "";
            if (row == 20 && col == 13) return "";
            if (row == 20 && col == 14) return "";
            if (row == 20 && col == 15) return "";

            return "";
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
            while (!token.IsCancellationRequested)
            {
                try
                {
                    ShowStatus();
                }
                catch (Exception ex)
                {
                    GWA.STM("ShowStatus Error: " + ex.Message);
                }
                Thread.Sleep(100);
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



            SetLabelColor(1, shData[2]);
            SetLabelColor(2, shData[3]);
            SetLabelColor(3, shData[4]);
            SetLabelColor(4, shData[5]);
            SetLabelColor(5, shData[6]);

            SetLabelColor(6, shData[7]);
            SetLabelColor(7, shData[8]);
            SetLabelColor(8, shData[9]);
            SetLabelColor(9, shData[10]);
            SetLabelColor(10, shData[11]);
            SetLabelColor(11, shData[12]);
            SetLabelColor(12, shData[13]);

            SetLabelColor(13, shData[100]);
            SetLabelColor(14, shData[102]);
            SetLabelColor(15, shData[104]);
            SetLabelColor(16, shData[106]);
            SetLabelColor(17, shData[108]);
            SetLabelColor(18, shData[110]);
            SetLabelColor(19, shData[112]);
            SetLabelColor(20, shData[114]);
            SetLabelColor(21, shData[115]);

            textBox1.Text = _GV.PLCRead.Get1XPos().ToString();
            textBox2.Text = _GV.PLCRead.Get1XSpeed().ToString();
            textBox3.Text = _GV.PLCRead.Get1XTorque().ToString();
            textBox4.Text = _GV.PLCRead.Get1XErrorCode().ToString();
            textBox5.Text = _GV.PLCRead.Get1XCommonErr().ToString();

            textBox6.Text = _GV.PLCRead.Get2ZPos().ToString();
            textBox7.Text = _GV.PLCRead.Get2ZSpeed().ToString();
            textBox8.Text = _GV.PLCRead.Get2ZTorque().ToString();
            textBox9.Text = _GV.PLCRead.Get2ZErrorCode().ToString();
            textBox10.Text = _GV.PLCRead.Get2ZCommonErr().ToString();

            textBox11.Text = _GV.PLCRead.Get3YPos().ToString();
            textBox12.Text = _GV.PLCRead.Get3YSpeed().ToString();
            textBox13.Text = _GV.PLCRead.Get3YTorque().ToString();
            textBox14.Text = _GV.PLCRead.Get3YErrorCode().ToString();
            textBox15.Text = _GV.PLCRead.Get3YCommonErr().ToString();


            textBox16.Text = _GV.PLCRead.Get4XPos().ToString();
            textBox17.Text = _GV.PLCRead.Get4XSpeed().ToString();
            textBox18.Text = _GV.PLCRead.Get4XTorque().ToString();
            textBox19.Text = _GV.PLCRead.Get4XErrorCode().ToString();
            textBox20.Text = _GV.PLCRead.Get4XCommonErr().ToString();

            textBox21.Text = _GV.PLCRead.Get5ZPos().ToString();
            textBox22.Text = _GV.PLCRead.Get5ZSpeed().ToString();
            textBox23.Text = _GV.PLCRead.Get5ZTorque().ToString();
            textBox24.Text = _GV.PLCRead.Get5ZErrorCode().ToString();
            textBox25.Text = _GV.PLCRead.Get5ZCommonErr().ToString();

            textBox26.Text = _GV.PLCRead.Get6YPos().ToString();
            textBox27.Text = _GV.PLCRead.Get6YSpeed().ToString();
            textBox28.Text = _GV.PLCRead.Get6YTorque().ToString();
            textBox29.Text = _GV.PLCRead.Get6YErrorCode().ToString();
            textBox30.Text = _GV.PLCRead.Get6YCommonErr().ToString();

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
                if(temp.IndexOf(":") == -1)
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

                bool bOn = GetBit(shData, i-1 );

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

        private void BTN_TEST_Click(object sender, EventArgs e)
        {
            if(_GV.PLCRead.IsADASManualLP())
            {
                GWA.STM("IsADASManualLP TRUE");
            }
            else
            {
                GWA.STM("IsADASManualLP FALSE");
            }
        }
    }
}
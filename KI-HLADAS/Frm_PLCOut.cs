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
			table.Location = new Point(10, 10); // 원하는 위치 지정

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
			if (row == 1) strAddress = "Address : 0";
			if (row == 2) strAddress = "Address : 10";
			if (row == 3) strAddress = "Address : 11";
			if (row == 4) strAddress = "Address : 20";
			if (row == 5) strAddress = "Address : 60";
			if (row == 6) strAddress = "Address : 90";
			if (row == 7) strAddress = "Address : 100";
			if (row == 8) strAddress = "Address : 120";
			if (row == 9) strAddress = "Address : 140";
			if (row == 10) strAddress = "Address : 160";
			if (row == 11) strAddress = "Address : 180";
			if (row == 12) strAddress = "Address : 181";
			if (row == 13) strAddress = "Address : 190";
			if (row == 14) strAddress = "Address : 220";
			if (row == 15) strAddress = "Address : 221";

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

			if (row == 0 && col == 0) return "Home Position";
			if (row == 0 && col == 1) return "Ready Position";
			if (row == 0 && col == 2) return "Enter Position";
			if (row == 0 && col == 3) return "Test Position";
			if (row == 0 && col == 4) return "Exit Position";
			if (row == 0 && col == 5) return "Re-Start Position";
			if (row == 0 && col == 6) return "Bypass Start";


			if (row == 1 && col == 0) return "Priter Fault";
			if (row == 1 && col == 1) return "Barcode Fault";
			if (row == 1 && col == 2) return "Traceability PC Fault";
			if (row == 1 && col == 3) return "VEP Fault";
			if (row == 1 && col == 5) return "Health";

			if (row == 2 && col == 0) return "Test Result";
			if (row == 2 && col == 1) return "Test Failed";

			if (row == 3 && col == 0) return "BarCode OK";


			if (row == 4 && col == 0) return "PANNE INSTALLATION";
			if (row == 4 && col == 1) return "ABANDON CYCLE";
			if (row == 4 && col == 2) return "DEFAUT COM PEV";
			if (row == 4 && col == 3) return "VITESSE PALIER DE CHAUFFE NC";
			if (row == 4 && col == 4) return "VITESSE PALIER OBD NC";
			if (row == 4 && col == 5) return "FONCTION REGUL / LIMIT DE VITESSE";
			if (row == 4 && col == 6) return "COUPLER PONT AR (COUPLEUR 4X4)";



			if (row == 5 && col == 0) return "Motor Run";
			if (row == 5 && col == 1) return "Sync Mode";
			if (row == 5 && col == 2) return "Speed Mode";
			if (row == 5 && col == 3) return "Load Mode";
			if (row == 5 && col == 4) return "Test Front Wheel Drive";
			if (row == 5 && col == 5) return "Test Rear Wheel Drive";
			if (row == 5 && col == 6) return "Test All Wheel Drive";


			if (row == 6 && col == 0) return "FL Motor Run";
			if (row == 6 && col == 1) return "FL Motor Stop";
			if (row == 6 && col == 2) return "";
			if (row == 6 && col == 3) return "FL Sync Mode";
			if (row == 6 && col == 4) return "FL Speed Mode";
			if (row == 6 && col == 5) return "FL Load Mode";



			if (row == 7 && col == 0) return "FR Motor Run";
			if (row == 7 && col == 1) return "FR Motor Stop";
			if (row == 7 && col == 2) return "";
			if (row == 7 && col == 3) return "FR Sync Mode";
			if (row == 7 && col == 4) return "FR Speed Mode";
			if (row == 7 && col == 5) return "FR Load Mode";


			if (row == 8 && col == 0) return "RL Motor Run";
			if (row == 8 && col == 1) return "RL Motor Stop";
			if (row == 8 && col == 2) return "";
			if (row == 8 && col == 3) return "RL Sync Mode";
			if (row == 8 && col == 4) return "RL Speed Mode";
			if (row == 8 && col == 5) return "RL Load Mode";


			if (row == 9 && col == 0) return "RR Motor Run";
			if (row == 9 && col == 1) return "RR Motor Stop";
			if (row == 9 && col == 2) return "";
			if (row == 9 && col == 3) return "RR Sync Mode";
			if (row == 9 && col == 4) return "RR Speed Mode";
			if (row == 9 && col == 5) return "RR Load Mode";






			if (row == 10 && col == 0) return "Entrance Door Open";
			if (row == 10 && col == 1) return "Entrance Door Close";
			if (row == 10 && col == 2) return "Exit Door Open";
			if (row == 10 && col == 3) return "Exit Door Close";


			if (row == 11 && col == 0) return "Entrance Traffic Green";
			if (row == 11 && col == 1) return "Entrance Traffic Red";
			if (row == 11 && col == 2) return "Exit Traffic Green";
			if (row == 11 && col == 3) return "Exit Traffic Red";

			if (row == 12 && col == 0) return "Wheelbase Moving";
			if (row == 12 && col == 1) return "Wheelbase Home Position";
			if (row == 12 && col == 2) return "Wheelbase In Position";

			if (row == 13 && col == 0) return "Lift Up";
			if (row == 13 && col == 1) return "Lift Down";

			if (row == 14 && col == 0) return "Safety Up";
			if (row == 14 && col == 1) return "Safety Down";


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

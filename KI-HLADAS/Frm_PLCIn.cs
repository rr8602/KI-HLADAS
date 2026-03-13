using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KI_HLADAS
{
	public partial class Frm_PLCIn : Form
	{
		TableLayoutPanel table = new TableLayoutPanel();
		GlobalClass _GV = GlobalClass.Instance;
		public Frm_PLCIn()
		{
			InitializeComponent();
		}

		private void Frm_PLCIn_Load(object sender, EventArgs e)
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
			if (row == 1) strAddress = "100";
			if (row == 2) strAddress = "101";
			if (row == 3) strAddress = "102";
			if (row == 4) strAddress = "103";
			if (row == 5) strAddress = "104";
			if (row == 6) strAddress = "105";
			if (row == 7) strAddress = "106";
			if (row == 8) strAddress = "107";
			if (row == 9) strAddress = "108";
			if (row == 10) strAddress = "109";
			if (row == 11) strAddress = "110";
			if (row == 12) strAddress = "111";
			if (row == 13) strAddress = "112";
			if (row == 14) strAddress = "113";
			if (row == 15) strAddress = "114";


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



			if (row == 1 && col == 0) return "PEV Degraded Mode";
			if (row == 1 && col == 1) return "Printer Degraded Mode";
			if (row == 1 && col == 2) return "Barcode Degraded Mode";


			if (row == 2 && col == 0) return "Start Cycle";
			if (row == 2 && col == 1) return "ByPass Cycle";
			if (row == 2 && col == 2) return "Restart Cycle";
			if (row == 2 && col == 3) return "Re-Print Cycle";
			if (row == 2 && col == 4) return "Safety Stop";
			if (row == 2 && col == 5) return "Ventilation On";
			if (row == 2 && col == 6) return "Cycle Stop";

			if (row == 3 && col == 4) return "Auto Mode";
			if (row == 3 && col == 5) return "Manual Mode";
			if (row == 3 && col == 6) return "Calibration Mode";
			if (row == 3 && col == 7) return "Emergency";


			if (row == 4 && col == 0) return "Barcod Cancel";

			if (row == 5 && col == 0) return "Acknowlege 1";
			if (row == 5 && col == 1) return "Acknowlege 2";
			if (row == 5 && col == 2) return "Acknowlege 3";
			if (row == 5 && col == 3) return "Acknowlege 4";
			if (row == 5 && col == 4) return "Acknowlege 5";
			if (row == 5 && col == 5) return "Acknowlege 6";
			if (row == 5 && col == 6) return "Acknowlege 7";





			if (row == 6 && col == 0) return "Motor Ready";
			if (row == 6 && col == 1) return "Motor Fault";
			if (row == 6 && col == 2) return "Motor Run";
			if (row == 6 && col == 3) return "Motor in Standstill";
			if (row == 6 && col == 4) return "Rear Sync Mode";
			if (row == 6 && col == 5) return "Rear Speed Mode";
			if (row == 6 && col == 6) return "Rear Load Mode";
			if (row == 6 && col == 7) return "Front Sync Mode";

			if (row == 7 && col == 0) return "Front Speed Mode";
			if (row == 7 && col == 1) return "Front Load Mode";


			if (row == 8 && col == 0) return "FL Motor Ready";
			if (row == 8 && col == 1) return "FL Motor Fault";
			if (row == 8 && col == 2) return "FL Motor Run";
			if (row == 8 && col == 3) return "FL Motor in Standstill";
			if (row == 8 && col == 4) return "FL Sync Mode";
			if (row == 8 && col == 5) return "FL Speed Mode";
			if (row == 8 && col == 6) return "FL Load Mode";

			if (row == 9 && col == 0) return "FR Motor Ready";
			if (row == 9 && col == 1) return "FR Motor Fault";
			if (row == 9 && col == 2) return "FR Motor Run";
			if (row == 9 && col == 3) return "FR Motor in Standstill";
			if (row == 9 && col == 4) return "FR Sync Mode";
			if (row == 9 && col == 5) return "FR Speed Mode";
			if (row == 9 && col == 6) return "FR Load Mode";


			if (row == 10 && col == 0) return "RL Motor Ready";
			if (row == 10 && col == 1) return "RL Motor Fault";
			if (row == 10 && col == 2) return "RL Motor Run";
			if (row == 10 && col == 3) return "RL Motor in Standstill";
			if (row == 10 && col == 4) return "RL Sync Mode";
			if (row == 10 && col == 5) return "RL Speed Mode";
			if (row == 10 && col == 6) return "RL Load Mode";


			if (row == 11 && col == 0) return "RR Motor Ready";
			if (row == 11 && col == 1) return "RR Motor Fault";
			if (row == 11 && col == 2) return "RR Motor Run";
			if (row == 11 && col == 3) return "RR Motor in Standstill";
			if (row == 11 && col == 4) return "RR Sync Mode";
			if (row == 11 && col == 5) return "RR Speed Mode";
			if (row == 11 && col == 6) return "RR Load Mode";

			if (row == 12 && col == 0) return "Entrance Door Open";
			if (row == 12 && col == 1) return "Entrance Door Close";
			if (row == 12 && col == 2) return "Exit Door Open";
			if (row == 12 && col == 3) return "Exit Door Close";
			if (row == 12 && col == 4) return "Exit Cabin Door Sensor";
			if (row == 12 && col == 5) return "Front Detection";
			if (row == 12 && col == 6) return "Rear Detection";

			if (row == 13 && col == 0) return "Entrance Traffic Green";
			if (row == 13 && col == 1) return "Entrance Traffic Red";
			if (row == 13 && col == 2) return "Exit Traffic Green";
			if (row == 13 && col == 3) return "Exit Traffic Red";

			if (row == 14 && col == 0) return "Wheelbase Moving";
			if (row == 14 && col == 1) return "Wheelbase Home Position";
			if (row == 14 && col == 2) return "Wheelbase In Position";

			if (row == 15 && col == 0) return "Lift Up";
			if (row == 15 && col == 1) return "Lift Down";

			if (row == 16 && col == 0) return "Safety Up";
			if (row == 16 && col == 1) return "Safety Down";


			return "";
		}

	}
}

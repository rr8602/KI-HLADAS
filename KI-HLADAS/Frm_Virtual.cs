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
	public partial class Frm_Virtual : Form
	{
		GlobalClass _GV = GlobalClass.Instance;
		public Frm_Virtual()
		{
			InitializeComponent();
		}
		private void Frm_Virtual_Load(object sender, EventArgs e)
		{
			editXPos.Text = "200";
            editYPos.Text = "200";
        }
		private void BTN_HOME_POSITION_Click(object sender, EventArgs e)
		{
			bool bCheck = BTN_HOME_POSITION.GetCheck();
			_GV.virtualData.bHomePosition = bCheck;
		}

		private void BTN_WHEELBASE_OK_Click(object sender, EventArgs e)
		{
			bool bCheck = BTN_WHEELBASE_OK.GetCheck();
			_GV.virtualData.bWheelBaseMoveEnd = bCheck;
		}

        private void BTN_SET_POSITION_Click(object sender, EventArgs e)
        {
			HLT_MSG msg = new HLT_MSG();
			msg.Command = "Position";
			msg.XPos = editXPos.Text;
			msg.YPos = editYPos.Text;

			Broker.HLTBroker.Publish(Topics.HLT.Msg, msg);
        }
    }
}

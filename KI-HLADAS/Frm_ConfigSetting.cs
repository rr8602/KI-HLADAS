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
    public partial class Frm_ConfigSetting : Form
    {
        GlobalClass _GV = GlobalClass.Instance;

        public Frm_ConfigSetting()
        {
            InitializeComponent();
        }
        private void Frm_ConfigSetting_Load(object sender, EventArgs e)
        {
            LoadSetting();
        }

        private void LoadSetting()
        {
            
            editPLCIP.Text = _GV.iniSetting.PLC_IP;
            editPLCPort.Text = _GV.iniSetting.PLC_PORT.ToString();
            editServerIP.Text = _GV.iniSetting.SERVER_IP;
            editServerPort.Text = _GV.iniSetting.SERVER_PORT.ToString();
            editSecJudge.Text = _GV.iniSetting.OK_TIME.ToString();
            editSecDisplay.Text = _GV.iniSetting.DISPLAY_TIME.ToString();
            
            comMeasureDirection.SelectedIndex = (int)_GV.iniSetting.MEASURE_DIRECTION;
            comMeasureOrder.SelectedIndex = (int)_GV.iniSetting.MEASURE_ORDER;
            
            comMeasureUnit.SelectedIndex = (int)_GV.iniSetting.MEASURE_UNIT;
            editMeasureALIGN_RANGE.Text = _GV.iniSetting.ALIGN_RANGE.ToString();
            editDistanceVehicleCenter.Text = _GV.iniSetting.HLT_CENTER.ToString();
            editDistanceSTDHeight.Text = _GV.iniSetting.HLT_STD_HEIGHT.ToString();
            editDistanceSTDHeight_ADAS.Text = _GV.iniSetting.ADAS_STD_HEIGHT.ToString();

            editDistanceLRMaxLimit.Text = _GV.iniSetting.HLT_LR_MAX.ToString();
            editDistanceUDMaxLimit.Text = _GV.iniSetting.HLT_UD_MAX.ToString();
            editDistanceFRMaxLimit.Text = _GV.iniSetting.HLT_FR_MAX.ToString();

            editDistanceFRMaxLimit_ADAS.Text = _GV.iniSetting.ADAS_FR_MAX.ToString();
            editDistanceLRMaxLimit_ADAS.Text = _GV.iniSetting.ADAS_LR_MAX.ToString();
            editDistanceUDMaxLimit_ADAS.Text = _GV.iniSetting.ADAS_UD_MAX.ToString();


        }
        private void BTN_CAM_SAVE_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show(
                "저장 하시겠습니까?",
                "확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                
            }
            else
            {
                return;
            }

            // [CONFIG]
            _GV.iniSetting.PLC_IP = editPLCIP.Text;
            _GV.iniSetting.PLC_PORT = int.TryParse(editPLCPort.Text, out var port) ? port : 0;
            _GV.iniSetting.SERVER_IP = editServerIP.Text;
            _GV.iniSetting.SERVER_PORT = int.TryParse(editServerPort.Text, out var sPort) ? sPort : 50001;

            _GV.iniSetting.OK_TIME = int.TryParse(editSecJudge.Text, out var ok) ? ok : 0;
            _GV.iniSetting.DISPLAY_TIME = int.TryParse(editSecDisplay.Text, out var disp) ? disp : 0;

            _GV.iniSetting.MEASURE_DIRECTION = (IniSetting.MeasureDirection)comMeasureDirection.SelectedIndex;
            _GV.iniSetting.MEASURE_ORDER = (IniSetting.MeasureOrder)comMeasureOrder.SelectedIndex;
            _GV.iniSetting.MEASURE_UNIT = (IniSetting.MeasureUnit)comMeasureUnit.SelectedIndex;

            _GV.iniSetting.ALIGN_RANGE = int.TryParse(editMeasureALIGN_RANGE.Text, out var align) ? align : 0;

            // [DIST]
            _GV.iniSetting.HLT_CENTER = int.TryParse(editDistanceVehicleCenter.Text, out var center) ? center : 0;
            _GV.iniSetting.HLT_STD_HEIGHT = int.TryParse(editDistanceSTDHeight.Text, out var std) ? std : 0;
            _GV.iniSetting.ADAS_STD_HEIGHT = int.TryParse(editDistanceSTDHeight_ADAS.Text, out var std1) ? std1 : 0;

            // [LIMIT]
            _GV.iniSetting.HLT_LR_MAX = int.TryParse(editDistanceLRMaxLimit.Text, out var lr) ? lr : 0;
            _GV.iniSetting.HLT_UD_MAX = int.TryParse(editDistanceUDMaxLimit.Text, out var ud) ? ud : 0;
            _GV.iniSetting.HLT_FR_MAX = int.TryParse(editDistanceFRMaxLimit.Text, out var fr) ? fr : 0;

            _GV.iniSetting.ADAS_LR_MAX = int.TryParse(editDistanceLRMaxLimit_ADAS.Text, out var adas_lr) ? adas_lr : 0;
            _GV.iniSetting.ADAS_UD_MAX = int.TryParse(editDistanceUDMaxLimit_ADAS.Text, out var adas_ud) ? adas_ud : 0;
            _GV.iniSetting.ADAS_FR_MAX = int.TryParse(editDistanceFRMaxLimit_ADAS.Text, out var adas_fr) ? adas_fr : 0;

            // 저장
            _GV.iniSetting.Save();

            MessageBox.Show("설정이 저장되었습니다.");
        }

        private void Frm_ConfigSetting_VisibleChanged(object sender, EventArgs e)
        {
            LoadSetting();
        }
    }
}

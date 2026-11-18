using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using KI_HLADAS.Config;

namespace KI_HLADAS
{
    public partial class Frm_ConfigSetting : Form
    {
        private readonly AppConfig _appConfig;

        public Frm_ConfigSetting()
            : this(Program.Services.GetService<AppConfig>()) { }

        public Frm_ConfigSetting(AppConfig appConfig)
        {
            InitializeComponent();
            _appConfig = appConfig;
        }
        private void Frm_ConfigSetting_Load(object sender, EventArgs e)
        {
            LoadSetting();
        }

        private void LoadSetting()
        {
            
            editPLCIP.Text = _appConfig.PLC_IP;
            editPLCPort.Text = _appConfig.PLC_PORT.ToString();
            editServerIP.Text = _appConfig.SERVER_IP;
            editServerPort.Text = _appConfig.SERVER_PORT.ToString();
            editSecJudge.Text = _appConfig.OK_TIME.ToString();
            editSecDisplay.Text = _appConfig.DISPLAY_TIME.ToString();

            comMeasureUnit.SelectedIndex = (int)_appConfig.MEASURE_UNIT;
            editMeasureALIGN_RANGE.Text = _appConfig.ALIGN_RANGE.ToString();
            chkLaserEnabled.Checked = _appConfig.LASER_ENABLED;
            editHomeInterval.Text = _appConfig.HOME_INTERVAL.ToString();
            editDistanceVehicleCenter.Text = _appConfig.HLT_CENTER.ToString();
            editDistanceSTDHeight.Text = _appConfig.HLT_STD_HEIGHT.ToString();
            editDistanceSTDHeight_ADAS.Text = _appConfig.ADAS_STD_HEIGHT.ToString();

            editDistanceLRMaxLimit.Text = _appConfig.HLT_LR_MAX.ToString();
            editDistanceUDMaxLimit.Text = _appConfig.HLT_UD_MAX.ToString();
            editDistanceFRMaxLimit.Text = _appConfig.HLT_FR_MAX.ToString();

            editDistanceFRMaxLimit_ADAS.Text = _appConfig.ADAS_FR_MAX.ToString();
            editDistanceLRMaxLimit_ADAS.Text = _appConfig.ADAS_LR_MAX.ToString();
            editDistanceUDMaxLimit_ADAS.Text = _appConfig.ADAS_UD_MAX.ToString();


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
            _appConfig.PLC_IP = editPLCIP.Text;
            _appConfig.PLC_PORT = int.TryParse(editPLCPort.Text, out var port) ? port : 0;
            _appConfig.SERVER_IP = editServerIP.Text;
            _appConfig.SERVER_PORT = int.TryParse(editServerPort.Text, out var sPort) ? sPort : 50001;

            _appConfig.OK_TIME = int.TryParse(editSecJudge.Text, out var ok) ? ok : 0;
            _appConfig.DISPLAY_TIME = int.TryParse(editSecDisplay.Text, out var disp) ? disp : 0;

            _appConfig.MEASURE_UNIT = (AppConfig.MeasureUnit)comMeasureUnit.SelectedIndex;
            _appConfig.ALIGN_RANGE = int.TryParse(editMeasureALIGN_RANGE.Text, out var align) ? align : 0;
            _appConfig.LASER_ENABLED = chkLaserEnabled.Checked;
            _appConfig.HOME_INTERVAL = int.TryParse(editHomeInterval.Text, out var home) ? home : 0;

            // [DIST]
            _appConfig.HLT_CENTER = int.TryParse(editDistanceVehicleCenter.Text, out var center) ? center : 0;
            _appConfig.HLT_STD_HEIGHT = int.TryParse(editDistanceSTDHeight.Text, out var std) ? std : 0;
            _appConfig.ADAS_STD_HEIGHT = int.TryParse(editDistanceSTDHeight_ADAS.Text, out var std1) ? std1 : 0;

            // [LIMIT]
            _appConfig.HLT_LR_MAX = int.TryParse(editDistanceLRMaxLimit.Text, out var lr) ? lr : 0;
            _appConfig.HLT_UD_MAX = int.TryParse(editDistanceUDMaxLimit.Text, out var ud) ? ud : 0;
            _appConfig.HLT_FR_MAX = int.TryParse(editDistanceFRMaxLimit.Text, out var fr) ? fr : 0;

            _appConfig.ADAS_LR_MAX = int.TryParse(editDistanceLRMaxLimit_ADAS.Text, out var adas_lr) ? adas_lr : 0;
            _appConfig.ADAS_UD_MAX = int.TryParse(editDistanceUDMaxLimit_ADAS.Text, out var adas_ud) ? adas_ud : 0;
            _appConfig.ADAS_FR_MAX = int.TryParse(editDistanceFRMaxLimit_ADAS.Text, out var adas_fr) ? adas_fr : 0;

            // 저장
            _appConfig.Save();

            MessageBox.Show("설정이 저장되었습니다.");
        }

        private void Frm_ConfigSetting_VisibleChanged(object sender, EventArgs e)
        {
            LoadSetting();
        }
    }
}

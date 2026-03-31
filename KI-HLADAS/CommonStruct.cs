using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{

    public struct DB_RESULT
    {
        public String N_ID;
        public String TEST_NO;
        public String VIN;
        public String BARCODE;
        public String MODEL;
        public String TEST_OK;
        public String START_DATE_TIME;
        public String FINISH_DATE_TIME;
        public String CREATE_DATE;
        public String IS_USE;
        public String BEAM_TYPE;
        public String TYPE;
        public String L_CD;
        public String L_UD;
        public String L_LR;
        public String R_CD;
        public String R_UD;
        public String R_LR;
        public String L_CD_PAN;
        public String L_UD_PAN;
        public String L_LR_PAN;
        public String R_CD_PAN;
        public String R_UD_PAN;
        public String R_LR_PAN;
        public String TOTALPAN;
        public String HEIGHT_L;
        public String HEIGHT_R;
        public String SEND;
        public String TEST_DATE;
    }
    public struct ST_SETTING
    {
        public String N_ID;
        public String PLC_IP;
        public String PLC_PORT;
        public String SEC_JUDGE;
        public String SEC_DISPLAY;
        public String MEASURE_DIRECTION;
        public String MEASURE_ORDER;
        public String MEASURE_UNIT;
        public String MEASURE_OK_SCOPE;
        public String DISTANCE_VEHICLE_CENTER;
        public String DISTANCE_STD_HEIGHT;
        public String DISTANCE_LR_MAX_LIMIT;
        public String DISTANCE_UD_MAX_LIMIT;
        public String AUTO_HOME_COUNT;
        public String CREATE_DATE;
        public String IS_USE;
    }
    public struct ST_MODEL
    {
        public String N_ID;
        public String MODEL_NAME;
        public String MODEL_HANDLE_POS;
        public String MODEL_ALIGN_METHOD;
        public String MODEL_MEASURE_TYPE;
        public String MODEL_HIGH_HOR_DISTANCE;
        public String MODEL_HIGH_VER_DISTANCE;
        public String MODEL_HIGH_DEP_DISTANCE;
        public String MODEL_LOW_HOR_DISTANCE;
        public String MODEL_LOW_VER_DISTANCE;
        public String MODEL_LOW_DEP_DISTANCE;
        public String STD_LOW_CD_HIGH;
        public String STD_LOW_CD_LOW;
        public String STD_LOW_LEFT_LAMP_HIGH_LIMIT;
        public String STD_LOW_LEFT_LAMP_LOW_LIMIT;
        public String STD_LOW_LEFT_LAMP_LEFT_LIMIT;
        public String STD_LOW_LEFT_LAMP_RIGHT_LIMIT;
        public String STD_LOW_RIGHT_LAMP_HIGH_LIMIT;
        public String STD_LOW_RIGHT_LAMP_LOW_LIMIT;
        public String STD_LOW_RIGHT_LAMP_LEFT_LIMIT;
        public String STD_LOW_RIGHT_LAMP_RIGHT_LIMIT;
        public String STD_HIGH_CD_HIGH;
        public String STD_HIGH_CD_LOW;
        public String STD_HIGH_LEFT_LAMP_HIGH_LIMIT;
        public String STD_HIGH_LEFT_LAMP_LOW_LIMIT;
        public String STD_HIGH_LEFT_LAMP_LEFT_LIMIT;
        public String STD_HIGH_LEFT_LAMP_RIGHT_LIMIT;
        public String STD_HIGH_RIGHT_LAMP_HIGH_LIMIT;
        public String STD_HIGH_RIGHT_LAMP_LOW_LIMIT;
        public String STD_HIGH_RIGHT_LAMP_LEFT_LIMIT;
        public String STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT;
        public String ADAS_HOR_DISTANCE;
        public String ADAS_VER_DISTANCE;
        public String ADAS_DEP_DISTANCE;
        public String ADM_ALG_HOT_POINT;
        public String ADM_ALG_CUT_OFF;
        public String ADM_OFFSET_LX;
        public String ADM_OFFSET_RX;
        public String ADM_OFFSET_LY;
        public String ADM_OFFSET_RY;
        public String ADM_ALIGN_EXPOSURE_L;
        public String ADM_ALIGN_EXPOSURE_R;
        public String ADM_ALIGN_MARGIN_X;
        public String ADM_ALIGN_MARGIN_Y;
        public String ADM_ALIGN_ALG_L;
        public String ADM_ALIGN_ALG_R;
        public String CREATE_DATE;
        public String IS_USE;

    }
    public struct MEASURE_DATA
	{
		public String strTime;
		public double FL;
		public double FR;
		public double RL;
		public double RR;
	}





	public struct NOTICE_MSG
	{
		public String Top;
		public String Body;
		public String Bottom;
		public bool bRed;
		public bool bShow;
	}
    public class HLT_RESULT_MSG
    {
        public bool Show;
        public KI_HLADAS.HLT.Models.HLTInspectionResult HighResult;
        public KI_HLADAS.HLT.Models.HLTInspectionResult LowResult;
    }

    public struct HLT_MSG
    {
        public String Command;    // "Position", "Status", "Judgment", "BeamType"
        public String XPos;
        public String YPos;
        public String Status;     // "OK", "NG"
        public String BeamType;   // "High", "Low"
        public String Candela;    // 광도값
        public String HAngle;     // 수평 각도
        public String VAngle;     // 수직 각도
    }




}

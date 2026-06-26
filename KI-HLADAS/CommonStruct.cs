using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace KI_HLADAS
{
    public struct REG_DATA
    {
        public String VIN;
        public String MODEL;
    }
    public struct DB_RESULT
    {
        public String N_ID;
        public String TEST_NO;
        public String VIN;
        public String MODEL;
        public String TEST_OK;
        public String START_DATE_TIME;
        public String FINISH_DATE_TIME;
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

        // 에이밍 전 데이터
        public String L_CD_BEFORE;
        public String L_UD_BEFORE;
        public String L_LR_BEFORE;
        public String R_CD_BEFORE;
        public String R_UD_BEFORE;
        public String R_LR_BEFORE;
    }

    public enum HeadlampSide
    {
        Left = 0,
        Right = 1
    }

    public enum HandlePos
    {
        Left = 0,
        Right = 1
    }

    public enum AlignMethod
    {
        Hori = 0,
        Veti = 1,
        All = 2
    }

    public enum LampPosition
    {
        Left = 0,   // 좌측 램프
        Right = 1   // 우측 램프
    }

    public enum CutoffAlgorithm
    {
        /// Hot Point + 고정 오프셋 방식
        None = 0,

        /// Cutoff Line 엣지 검출 → 교점 계산
        Edge = 1,

        /// 안개등용 - 1st Line에서 Hot Point X좌표의 Y값 계산
        Fog = 2,

        /// 복합 방식 - 자동 오프셋 계산 + Fog 방식
        Combined = 3
    }

    public enum  MeasureType
    {
        OnlyHigh = 0,
        OnlyHow = 1,
        HighAndLow = 2
    }

    public struct ST_MODEL
    {
        // 메타
        public String N_ID;
        public String MODEL_NAME;
        public HandlePos MODEL_HANDLE_POS;
        public AlignMethod MODEL_ALIGN_METHOD;
        public MeasureType MODEL_MEASURE_TYPE;

        // HLT 서보 좌표 (모델별)
        public int MODEL_HIGH_HOR_DISTANCE;
        public int MODEL_HIGH_VER_DISTANCE;
        public int MODEL_HIGH_DEP_DISTANCE;
        public int MODEL_LOW_HOR_DISTANCE;
        public int MODEL_LOW_VER_DISTANCE;
        public int MODEL_LOW_DEP_DISTANCE;

        // 판정 기준 (STD)
        public int STD_LOW_CD_HIGH;
        public int STD_LOW_CD_LOW;
        public int STD_LOW_LEFT_LAMP_HIGH_LIMIT;
        public int STD_LOW_LEFT_LAMP_LOW_LIMIT;
        public int STD_LOW_LEFT_LAMP_LEFT_LIMIT;
        public int STD_LOW_LEFT_LAMP_RIGHT_LIMIT;
        public int STD_LOW_RIGHT_LAMP_HIGH_LIMIT;
        public int STD_LOW_RIGHT_LAMP_LOW_LIMIT;
        public int STD_LOW_RIGHT_LAMP_LEFT_LIMIT;
        public int STD_LOW_RIGHT_LAMP_RIGHT_LIMIT;
        public int STD_HIGH_CD_HIGH;
        public int STD_HIGH_CD_LOW;
        public int STD_HIGH_LEFT_LAMP_HIGH_LIMIT;
        public int STD_HIGH_LEFT_LAMP_LOW_LIMIT;
        public int STD_HIGH_LEFT_LAMP_LEFT_LIMIT;
        public int STD_HIGH_LEFT_LAMP_RIGHT_LIMIT;
        public int STD_HIGH_RIGHT_LAMP_HIGH_LIMIT;
        public int STD_HIGH_RIGHT_LAMP_LOW_LIMIT;
        public int STD_HIGH_RIGHT_LAMP_LEFT_LIMIT;
        public int STD_HIGH_RIGHT_LAMP_RIGHT_LIMIT;

        // ADAS 서보 좌표
        public int AEBS_HOR_DISTANCE;
        public int AEBS_VER_DISTANCE;
        public int AEBS_NEAR_DISTANCE;
        public int AEBS_FAR_DISTANCE;
        public int LDWS_HOR_DISTANCE;
        public int LDWS_DEP_DISTANCE;

        // 알고리즘 파라미터 (ADM)
        public int    ADM_ALG_HOT_POINT;
        public int    ADM_ALG_CUT_OFF;
        public int    ADM_OFFSET_LX;
        public int    ADM_OFFSET_RX;
        public int    ADM_OFFSET_LY;
        public int    ADM_OFFSET_RY;
        public double ADM_ALIGN_EXPOSURE_L;
        public double ADM_ALIGN_EXPOSURE_R;
        public int    ADM_ALIGN_MARGIN_X;
        public int    ADM_ALIGN_MARGIN_Y;
        public String ADM_ALIGN_ALG_L;
        public String ADM_ALIGN_ALG_R;
        public int    ADM_HP_FILTER_CNT;
        public int    ADM_HP_THRESHOLD;
        public int    ADM_CL_FILTER_CNT;
        public int    ADM_CL_THRESHOLD;
        public int    ADM_CUTOFF_TYPE;
        public double ADM_EXPOSURE;
        public int    ADM_RANSAC_TRY;
        public double ADM_RANSAC_TOL;
        public int    ADM_ROI_X;
        public int    ADM_ROI_Y;
        public int    ADM_ROI_W;
        public int    ADM_ROI_H;

        // Vehicle Data (ADAS)
        public String VD_LEFT_WHEEL;
        public String VD_RIGHT_WHEEL;
        public String VD_DIST_HEAD;
        public String VD_LATERAL;
        public String VD_COUNTRY_CODE;

        // 관리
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
        public bool bHLTHome;
        public bool bADASHome;
    }

    public class HLT_RESULT_MSG
    {
        public bool Show;
        public DB_RESULT? HighResult;
        public DB_RESULT? LowResult;
    }

    public struct HLT_MSG
    {
        public String Command;    // "Position", "Status", "Judgment", "BeamType"
        public String XPosCM;       // MeasurementPoint.X
        public String YPosCM;       // MeasurementPoint.Y
        public String Status;     // "OK", "NG"
        public String BeamType;   // "High", "Low"
        public String Candela;    // 광도값
        public String HAngle;     // 수평 각도
        public String VAngle;     // 수직 각도
        public String HotValue;   // Hot Point 알고리즘 결과값
        public String PointAfterOffsetX;       // HotPoint.X
        public String PointAfterOffsetY;       // HotPoint.Y
        public String PointBeforeOffsetX;       // HotPoint.X
        public String PointBeforeOffsetY;       // HotPoint.Y

        public String CrossPtX;   // Cutoff 교차점 X
        public String CrossPtY;   // Cutoff 교차점 Y
    }
}

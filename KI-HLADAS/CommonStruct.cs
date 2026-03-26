using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{

	public struct DB_RESULT
	{
		public String strNo;
		public String strTestNo;
		public String strBarcode;
		public String strPJI;
		public String strVin;
		public String strModelCode;
		public String strModelName;
		public String strWheelBase;
		public String strGenbancName;
		public String strTestStep;
		public String strCheckSpeed;
		public String strMaxSpeed;
		public String strIsOK;
		public String strComment;
		public String strErr;
		public String strIsUse;
		public String strTestTime;
		public String strStartTime;
		public String strEndTime;
		public String strCreateDate;
	}
	public struct DB_CONFIG
	{
		public String strNo;
		public String PLCIP;
		public String PLCPort;
		public String VEPIP;
		public String VEPPort;
		public String BarcodeIP;
		public String PrintIP;
		public String TachometerIP;
		public String OtherIP;
		public String WBHome;
		public String WBMin;
		public String WBMax;
		public String SpeedTolerance;
		public String TorqueTolerance;
		public String Lang;
		public String PEVEnable;
		public String PrinterEnable;
		public String IsUse;
		public String strCreateDate;

	}
	public struct MODEL_DATA
	{
		public String strNo;
		public String strModelName;
		public String Position;
		public String Wheelbase;
		public String Comment;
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


using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using KI_HLADAS.HLT;

namespace KI_HLADAS
{


	static class Constants
	{
		public const double RollerD = 477.5;        //Roller D
		public const double MotorRate = 1.111;        //MotorRPM Rate

		public const int FL = 1;
		public const int FR = 2;
		public const int RL = 3;
		public const int RR = 4;

		public const int SubViewWidth = 1850 - 100;
		public const int SubViewHeight = 950 - 40;

		public const int WorkerViewWidth = 1920;
		public const int WorkerViewHeight = 1040;

		public const int WM_COPYDATA = 0x4A;
		public const int WM_USER = 0x0400;
		public const int COPY_MSG_DATA = WM_USER + 101;



		public const int RESTART_THREAD = WM_USER + 3001;
		public const int FRONT_SPEED = WM_USER + 3010;
		public const int REAR_SPEED = WM_USER + 3011;


		public const int FINISHI_MESSAGE = WM_USER + 3040;

        public const int TEST_START = WM_USER + 9000;
        public const int TEST_STOP = WM_USER + 9001;

		public const int SHOW_WINDOW = WM_USER + 9900;
		public const int HIDE_WINDOW = WM_USER + 9901;



		////////////////////////////// INTERFACE CMD ////////////////////////////////////////////////
		/// STEP에 사용되는 상수
		public const int STEP_WAIT = 0;


		public const int STEP_SCAN_BARCODE = 140;
		public const int STEP_MOVE_WHEELBASE = 150;
		public const int STEP_READY_POSITION = 160;
		public const int STEP_CAR_IN = 170;
		public const int STEP_ENTER_POSITION = 180;

		public const int STEP_PUSH_START = 200;
		public const int STEP_TEST_POSITION = 205;
		public const int STEP_CHECK_VEP_START = 210;

		public const int STEP_SEND_PJI = 230;
		public const int STEP_CHECK_READY = 240;

		public const int STEP_GENBANC = 300;


		public const int STEP_TEST_FINISH = 420;
		public const int STEP_EXIT_POSITION = 430;
		public const int STEP_RE_TEST = 440;
		public const int STEP_BY_PASS = 480;
		public const int STEP_CAR_OUT = 490;

		public const int STEP_TEST_CLEAN_UP = 900;

		public const int STEP_TIME_OUT = 999;
		public const int STEP_ERROR = 1000;

		public const int STEP_EXIT = 1999;
		public const int STEP_CYCLE_STOP = 2000;
		public const int STEP_MANUAL_MODE = 3000;
		public const int STEP_EMERGENCY = 4000;

		public const int STEP_SAFETY = 7000;


		//NOTICE Form에서 사용 되는 상수
		public const int NOTICE_TOP = 1000;
		public const int NOTICE_BODY = 1001;
		public const int NOTICE_BOTTOM = 1002;

	}

	public static class Hwnd
	{
		public static IntPtr mainHwnd = new IntPtr();
		public static IntPtr noticeHwnd = new IntPtr();
		public static IntPtr workerHwnd = new IntPtr();

		
	}

	
	public partial class GlobalClass
	{
		// private static 필드로 Lazy<T> 사용
		private static readonly Lazy<GlobalClass> _instance = new Lazy<GlobalClass>(() => new GlobalClass());

		// public static property로 인스턴스 접근
		public static GlobalClass Instance => _instance.Value;

        public VirtualData virtualData = new VirtualData();
		public FileLog gLog = new FileLog();

		public PLCRead	PLCRead = new PLCRead();

		public DBController DBController = new DBController();

		public HLTController HLTController = new HLTController();


		bool _bTestThreadRun = false;

		public bool IsTestThreadRun() {  return _bTestThreadRun; }
		public void SetTestThreadRun(bool bRun) { _bTestThreadRun=bRun; }





		/////////////////////////////////////////////////////////////////////////////////////

		private GlobalClass() 
		{

		}

		public void WriteLog(String strLog)
		{
			gLog.WriteLog(strLog);
			GWA.STM(strLog);
		}
		public void Create()
		{
			gLog.SetName("PGM");
			//PLCRead.Create("192.168.10.119");

			// HLT 초기화 (캘리브레이션, 모델파라미터, 판정기준 로드)
			HLTController.Initialize();
        }


		public void ReleaseAll()
		{
			if (HLTController != null)
			{
				HLTController.Dispose();
				HLTController = null;
			}
		}

	}
}

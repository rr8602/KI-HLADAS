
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

        public const int STEP_START_CYCLE = 100;
        public const int STEP_CENTERING_RUN = 101;
        public const int STEP_CENTERING_CHECK = 102;

        // ADAS 동작 시에만 확인
        public const int STEP_OBD_CONNECT = 103;
        public const int STEP_OBD_CONNECT_CHECK = 104;

        // HLT 동작
        public const int STEP_HLT_MOVE = 200;
        public const int STEP_HLT_MOVE_CHECK = 201;
        public const int STEP_HLT_MOVE_ALIGN = 202;
        public const int STEP_HLT_MOVE_ALIGN_CHECK = 203;

        public const int STEP_HLT_MEASURE = 210;
        public const int STEP_HLT_MEASURE_CHECK = 211;
        public const int STEP_HLT_CHECK_NEXT_TEST = 212;

        public const int STEP_HLT_FINISH = 213;
        public const int STEP_HLT_SAVE_DATA = 214;

        public const int STEP_HLT_HOME_MOVE = 215;
        public const int STEP_HLT_HOME_MOVE_CHECK = 216;

        //카메라 레이더 동시에 스레드 동작
        public const int STEP_ADAS_START_CYCLE = 300;
        public const int STEP_ADAS_THREAD_RUN = 301;
        public const int STEP_ADAS_WAIT_END_EOL = 302;

        public const int STEP_END_CYCLE = 900;

        public const int STEP_OBD_DISCONNECT = 901;
        public const int STEP_OBD_DISCONNECT_CHECK = 902;

        public const int STEP_CENTERING_BACK = 903;
        public const int STEP_CENTERING_BACK_CHECK = 904;

        public const int STEP_EXIT_CAR_CHECK = 905;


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

        public PLCRead PLCRead = new PLCRead();
        public DBController DBController = new DBController();
        public HLTController HLTController = new HLTController();
        public TestThread _testThread;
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

			// TestThread 생성 및 시작
			_testThread = new TestThread(this);
			_testThread.StartThread();
        }


		public void ReleaseAll()
		{
			if (_testThread != null)
			{
				_testThread.StopThread();
				_testThread = null;
			}

			if (HLTController != null)
			{
				HLTController.Dispose();
				HLTController = null;
			}
		}

	}
}


using KI_HLADAS.HLT;
using KI_HLADAS.HLT.ImageProcessing;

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
        public const int STEP_ENTER_CAR_CHECK = 101;
        public const int STEP_CENTERING_RUN = 102;
        public const int STEP_CENTERING_CHECK = 103;

        // ADAS 동작 시에만 확인
        public const int STEP_OBD_CONNECT = 104;
        public const int STEP_OBD_CONNECT_CHECK = 105;

        // HLT 동작
        public const int STEP_HLT_MOVE = 200;
        public const int STEP_HLT_MOVE_CHECK = 201;
        public const int STEP_HLT_MOVE_ALIGN = 202;
        public const int STEP_HLT_MOVE_ALIGN_MOVE = 203;
        public const int STEP_HLT_MOVE_ALIGN_MOVE_CHECK = 204;
        public const int STEP_HLT_MOVE_ALIGN_CHECK = 205;

        public const int STEP_HLT_MEASURE = 210;
        public const int STEP_HLT_MEASURE_CHECK = 211;
        public const int STEP_HLT_CHECK_NEXT_TEST = 212;

        public const int STEP_HLT_FINISH = 213;
        public const int STEP_SAVE_DATA = 214;

        public const int STEP_HLT_HOME_MOVE = 215;
        public const int STEP_HLT_HOME_MOVE_CHECK = 216;

        //카메라 레이더 동시에 스레드 동작
        public const int STEP_ADAS_START_CYCLE = 300;
        public const int STEP_ADAS_THREAD_RUN = 301;
        public const int STEP_ADAS_WAIT_END_EOL = 302;
        public const int STEP_ADAS_MOVE_CHECK = 303;
        public const int STEP_ADAS_HOME_MOVE = 304;
        public const int STEP_ADAS_HOME_MOVE_CHECK = 305;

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

    public enum AxleType
    {
        HLT_LR = 1,
        HLT_FR = 2,
        HLT_UD = 3,
        ADAS_LR = 4,
        ADAS_FR = 5,
        ADAS_UD = 6
    }

    public static class Hwnd
	{
		public static IntPtr mainHwnd = new IntPtr();
		public static IntPtr noticeHwnd = new IntPtr();
		public static IntPtr workerHwnd = new IntPtr();
		
	}

	public partial class GlobalClass
	{
        public string ALIGN_CAMERA_SN = "4108582524";   // ID:2 정대용
        public string MEASURE_CAMERA_SN = "4108582525"; // ID:1 측정용

        // private static 필드로 Lazy<T> 사용
        private static readonly Lazy<GlobalClass> _instance = new Lazy<GlobalClass>(() => new GlobalClass());

        // public static property로 인스턴스 접근
        public static GlobalClass Instance => _instance.Value;

        public VirtualData virtualData = new VirtualData();
        public FileLog gLog = new FileLog();

        public PLCRead PLCRead;
        public DBController DBController = new DBController();
        public HLTController HLTController = new HLTController();
        public TestThread _testThread;
        private HLT.HLTMessagePublisher _messagePublisher;
        bool _bTestThreadRun = false;
		public IniSetting iniSetting;
        public bool m_bNextStep = false;
       // public ST_MODEL _CurrentModel = new ST_MODEL();

        public int _originalOffsetLX, _originalOffsetLY, _originalOffsetRX, _originalOffsetRY;

        public bool _bAlignStart = false;       // 정대 화면 캡처
        public bool _bMeasureStart = false;     // 측정 화면 캡처
        public bool _vStart = false; // Frm_CameraViewer 화면 캡처

        public Point _lastCutoffVal = new Point();
        public ClientSocket _clientSocket = new ClientSocket();
        private GlobalClass() { }

		public void WriteLog(String strLog)
		{
			gLog.WriteLog(strLog);
			GWA.STM(strLog);
		}

		public void Create()
		{
			gLog.SetName("PGM");
            PLCRead = new PLCRead(this);

            PLCRead.Create("192.168.1.2");

            // HLT 초기화 (캘리브레이션, 모델파라미터, 판정기준 로드)
            HLTController.Initialize();

            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            iniSetting = new IniSetting(Path.Combine(dataDir, "setting.ini"));
			iniSetting.Load();

            //_clientSocket.ConnectServer(iniSetting.SERVER_IP, iniSetting.SERVER_PORT);

			// TestThread 생성 및 시작
			_testThread = new TestThread(this);
			_testThread.StartThread();

			_messagePublisher = new HLT.HLTMessagePublisher(HLTController);
        }

		public void ReleaseAll()
		{
			if (_messagePublisher != null)
			{
				_messagePublisher.Unsubscribe();
				_messagePublisher = null;
			}

			if (_testThread != null)
			{
				_testThread.StopThread();
				_testThread = null;
			}

			if (PLCRead != null)
			{
				PLCRead.Stop();
				PLCRead = null;
			}

			if (HLTController != null)
			{
				HLTController.Dispose();
				HLTController = null;
			}
        }
	}
}

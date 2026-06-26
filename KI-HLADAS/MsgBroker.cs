using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KI_HLADAS
{

    public static class Topics
    {
        public const string Notice = "Notice";

        public static class Test
        {
            public const string Reg = "Test.Reg";
            public const string BenchMsg = "Test.Msg";         // TestThread → 각 Form (STEP 상태)
            public const string ProcessMsg = "Test.ProcessMsg"; // TestThread → Frm_HLTView, Frm_Worker (프로세스 메시지)
            public const string ModelMsg = "Test.ModelMsg";
            public const string DirMsg = "Test.DirMsg";
            public const string StartHLT = "Test.StartHLT";    // Frm_TestMain → Frm_MainFrame (검사 시작)
            public const string Progress = "Test.Progress";

            // 미사용 — 추후 확장 시 사용 예정
            // public const string Step = "Test.Step";
            // public const string TestNo = "Test.TestNo";
            // public const string Barcode = "Test.Barcode";
            // public const string ErrorMsg = "Test.ErrorMsg";
            // public const string Progress = "Test.Progress";
        }
        public static class HLT
        {
            public const string Msg = "HLT.Message";
            public const string Result = "HLT.Result";
            public const string ClearOverlay = "HLT.ClearOverlay";
            public const string AlignTabActive = "HLT.AlignTabActive";
            public const string CameraMirrorFrame = "HLT.CameraMirrorFrame";
            public const string CandelaValue = "HLT.CandelaValue";
        }

        // ADAS 모듈 연동 후 발행자 추가 예정
        public static class ADAS
        {
            public const string Camera = "ADAS.Camera";
            public const string Radar = "ADAS.Radar";
        }

        // PLC/바코드/보드 연동 시 사용 예정
        public static class DS
        {
            public const string PLC = "DS.PLC";
            public const string Barcode = "DS.Barcode";
            public const string Board = "DS.Board";
            public const string Connect = "DS.Connect";
            public const string NotConnect = "DS.NotConnect";
            public const string Run = "DS.Run";
        }


    }
    public static class Broker
    {
        public static MsgBroker HLTBroker = new MsgBroker();
        public static MsgBroker testBroker = new MsgBroker();
        public static MsgBroker noticeBroker = new MsgBroker();
        public static MsgBroker dsBroker = new MsgBroker();

        public static void NoticeShow(String strTop = "", String strBody = "", String strBottom = "", bool bRed = false,
            bool bHLTHome = false, bool bADASHome = false)
        {
            NOTICE_MSG msg = new NOTICE_MSG();
            msg.Top = strTop;
            msg.Body = strBody;
            msg.Bottom = strBottom;
            msg.bRed = bRed;
            msg.bShow = true;
            msg.bHLTHome = bHLTHome;
            msg.bADASHome = bADASHome;
            Broker.noticeBroker.Publish(Topics.Notice, msg);
        }
        public static void NoticeHide(String strTop = "", String strBody = "", String strBottom = "", bool bRed = false)
        {
            //GWA.SendMessage(Hwnd.noticeHwnd, Constants.HIDE_WINDOW, 0, 0);
            NOTICE_MSG msg = new NOTICE_MSG();
            msg.Top = strTop;
            msg.Body = strBody;
            msg.Bottom = strBottom;
            msg.bRed = bRed;
            msg.bShow = false;
            Broker.noticeBroker.Publish(Topics.Notice, msg);

        }


    }



    public class MsgBroker
    {

        private readonly object _lock = new object();

        private readonly Dictionary<string, List<Action<object>>> subscribers
            = new Dictionary<string, List<Action<object>>>();

        public void Subscribe(string topic, Action<object> handler)
        {
            lock (_lock) // 딕셔너리 수정 시 데이터 보호
            {
                if (!subscribers.ContainsKey(topic))
                    subscribers[topic] = new List<Action<object>>();

                subscribers[topic].Add(handler);
            }
        }

        public void Unsubscribe(string topic, Action<object> handler)
        {
            lock (_lock)
            {
                if (subscribers.ContainsKey(topic))
                    subscribers[topic].Remove(handler);
            }
        }

        // 기존의 동기 방식 (호출자가 끝날 때까지 기다림)
        public void Publish(string topic, object data)
        {
            List<Action<object>> handlersCopy;

            lock (_lock)
            {
                if (!subscribers.ContainsKey(topic)) return;
                // 리스트를 복사하여 lock 범위를 최소화 (실행 중에 구독/해지 가능하게 함)
                handlersCopy = subscribers[topic].ToList();
            }

            foreach (var handler in handlersCopy)
            {
                try { handler(data); }
                catch (Exception ex) { Console.WriteLine($"Error in {topic}: {ex.Message}"); }
            }
        }



    }
}

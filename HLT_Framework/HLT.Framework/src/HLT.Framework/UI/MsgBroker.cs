using System;
using System.Collections.Generic;
using System.Linq;

namespace HLT.Framework.UI
{
    /// <summary>MsgBroker 토픽명 상수 모음</summary>
    public static class Topics
    {
        public const string Notice = "Notice";

        public static class Test
        {
            public const string Reg = "Test.Reg";
            public const string BenchMsg = "Test.Msg";
            public const string ProcessMsg = "Test.ProcessMsg";
            public const string ModelMsg = "Test.ModelMsg";
            public const string DirMsg = "Test.DirMsg";
            public const string StartHLT = "Test.StartHLT";
            public const string Progress = "Test.Progress";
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

        public static class ADAS
        {
            public const string Camera = "ADAS.Camera";
            public const string Radar = "ADAS.Radar";
        }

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

    /// <summary>전역 MsgBroker 인스턴스 및 Notice 표시 헬퍼</summary>
    public static class Broker
    {
        public static MsgBroker HLTBroker = new MsgBroker();
        public static MsgBroker testBroker = new MsgBroker();
        public static MsgBroker noticeBroker = new MsgBroker();
        public static MsgBroker dsBroker = new MsgBroker();

        /// <summary>Notice 팝업 표시</summary>
        public static void NoticeShow(string strTop = "", string strBody = "", string strBottom = "", bool bRed = false,
            bool bHLTHome = false, bool bADASHome = false)
        {
            var msg = new NoticeMessage
            {
                Top = strTop,
                Body = strBody,
                Bottom = strBottom,
                IsRed = bRed,
                IsShow = true,
                IsHLTHome = bHLTHome,
                IsADASHome = bADASHome
            };
            noticeBroker.Publish(Topics.Notice, msg);
        }

        /// <summary>Notice 팝업 숨김</summary>
        public static void NoticeHide(string strTop = "", string strBody = "", string strBottom = "", bool bRed = false)
        {
            var msg = new NoticeMessage
            {
                Top = strTop,
                Body = strBody,
                Bottom = strBottom,
                IsRed = bRed,
                IsShow = false
            };
            noticeBroker.Publish(Topics.Notice, msg);
        }
    }

    /// <summary>토픽 기반 Pub/Sub 메시지 브로커</summary>
    public class MsgBroker
    {
        private readonly object _lock = new object();

        private readonly Dictionary<string, List<Action<object>>> subscribers
            = new Dictionary<string, List<Action<object>>>();

        /// <summary>토픽 구독 등록</summary>
        public void Subscribe(string topic, Action<object> handler)
        {
            lock (_lock)
            {
                if (!subscribers.ContainsKey(topic))
                    subscribers[topic] = new List<Action<object>>();

                subscribers[topic].Add(handler);
            }
        }

        /// <summary>토픽 구독 해제</summary>
        public void Unsubscribe(string topic, Action<object> handler)
        {
            lock (_lock)
            {
                if (subscribers.ContainsKey(topic))
                    subscribers[topic].Remove(handler);
            }
        }

        /// <summary>토픽에 데이터 발행 — 등록된 모든 핸들러 호출</summary>
        public void Publish(string topic, object data)
        {
            List<Action<object>> handlersCopy;

            lock (_lock)
            {
                if (!subscribers.ContainsKey(topic)) return;
                handlersCopy = subscribers[topic].ToList();
            }

            foreach (var handler in handlersCopy)
            {
                try { handler(data); }
                catch (Exception ex) { Console.WriteLine($"Error in {topic}: {ex.Message}"); }
            }
        }
    }

    public struct NoticeMessage
    {
        public string Top;
        public string Body;
        public string Bottom;
        public bool IsRed;
        public bool IsShow;
        public bool IsHLTHome;
        public bool IsADASHome;
    }
}

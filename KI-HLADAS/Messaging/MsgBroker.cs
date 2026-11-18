using System;
using System.Collections.Generic;
using System.Linq;

namespace KI_HLADAS.Messaging
{
    public static class Broker
    {
        public static MsgBroker HLTBroker = new MsgBroker();
        public static MsgBroker testBroker = new MsgBroker();
        public static MsgBroker noticeBroker = new MsgBroker();
        public static MsgBroker dsBroker = new MsgBroker();

        public static void NoticeShow(string strTop = "", string strBody = "", string strBottom = "", bool bRed = false)
        {
            var msg = new NoticeMessage
            {
                Top = strTop,
                Body = strBody,
                Bottom = strBottom,
                IsRed = bRed,
                Show = true
            };
            Broker.noticeBroker.Publish(Topics.Notice, msg);
        }

        public static void NoticeHide(string strTop = "", string strBody = "", string strBottom = "", bool bRed = false)
        {
            var msg = new NoticeMessage
            {
                Top = strTop,
                Body = strBody,
                Bottom = strBottom,
                IsRed = bRed,
                Show = false
            };
            Broker.noticeBroker.Publish(Topics.Notice, msg);
        }
    }

    public class MsgBroker
    {
        private readonly object _lock = new object();

        private readonly Dictionary<string, List<Action<object>>> _subscribers
            = new Dictionary<string, List<Action<object>>>();

        public void Subscribe(string topic, Action<object> handler)
        {
            lock (_lock)
            {
                if (!_subscribers.ContainsKey(topic))
                    _subscribers[topic] = new List<Action<object>>();

                _subscribers[topic].Add(handler);
            }
        }

        public void Unsubscribe(string topic, Action<object> handler)
        {
            lock (_lock)
            {
                if (_subscribers.ContainsKey(topic))
                    _subscribers[topic].Remove(handler);
            }
        }

        public void Publish(string topic, object data)
        {
            List<Action<object>> handlersCopy;

            lock (_lock)
            {
                if (!_subscribers.ContainsKey(topic)) return;
                handlersCopy = _subscribers[topic].ToList();
            }

            foreach (var handler in handlersCopy)
            {
                try { handler(data); }
                catch (Exception ex) { Console.WriteLine($"Error in {topic}: {ex.Message}"); }
            }
        }
    }
}

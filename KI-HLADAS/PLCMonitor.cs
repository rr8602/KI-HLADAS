using System;
using System.Threading;

namespace KI_HLADAS
{
    public class PLCMonitor
    {
        private GlobalClass _GV;
        private Timer _timer;
        private bool _watchdogToggle = false;

        public PLCMonitor(GlobalClass gc)
        {
            _GV = gc;
        }

        public void Start()
        {
            _timer = new Timer(OnTick, null, 0, 1000);
        }

        public void Stop()
        {
            if (_timer != null)
            {
                _timer.Dispose();
                _timer = null;
            }
        }

        private void OnTick(object state)
        {
            try
            {
                // 워치독 토글 (1초 주기)
                _watchdogToggle = !_watchdogToggle;
                _GV.PLCRead.SetWatchDoc(_watchdogToggle);

                // 비상정지
                bool emergency = _GV.PLCRead.IsEmergencyStop();
                if (emergency && _GV._testThread != null)
                    _GV._testThread.StopCycle();

                // 홈포지션
                bool hltHome = _GV.PLCRead.IsHLTHomePositionLP();
                bool adasHome = _GV.PLCRead.IsADASHomePositionLP();

                string top = emergency ? "비상정지: 감지" : "비상정지: 정상";

                Broker.NoticeShow(top, "", "", emergency, hltHome, adasHome);
            }
            catch (Exception ex)
            {
                _GV.WriteLog("[PLCMonitor] Error: " + ex.Message);
            }
        }
    }
}

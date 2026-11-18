using System;
using System.Collections.Generic;
using System.Threading;

using KI_HLADAS.Messaging;

namespace KI_HLADAS
{
    public class PLCSafety
    {
        private readonly PLCRead _plcRead;
        private readonly Func<TestThread> _getTestThread;

        private readonly AlarmCheckItem[] _commonAlarmItems;
        private readonly AlarmCheckItem[] _equipmentAlarmItems;
        private readonly AlarmCheckItem[] _hltAlarmItems;
        private readonly AlarmCheckItem[] _adasAlarmItems;

        private Timer _monitorTimer;
        private string _lastMonitorAlarmKey = "__init__";
        private bool _lastEquipmentReady = true;

        public PLCSafety(PLCRead plcRead, Func<TestThread> getTestThread)
        {
            _plcRead = plcRead;
            _getTestThread = getTestThread;

            _commonAlarmItems = BuildCommonAlarmItems(plcRead);
            _equipmentAlarmItems = BuildEquipmentAlarmItems(plcRead);
            _hltAlarmItems = BuildHLTAlarmItems(plcRead);
            _adasAlarmItems = BuildADASAlarmItems(plcRead);
        }

        public void Start()
        {
            if (_monitorTimer != null) return;
            _monitorTimer = new Timer(OnMonitorTick, null, 500, 500);
        }

        public void Stop()
        {
            _monitorTimer?.Dispose();
            _monitorTimer = null;
        }

        private void OnMonitorTick(object state)
        {
            if (_plcRead == null) return;
            CheckEmergencyStop();
            CheckAlarms();
            CheckHomeWaiting();
            CheckEquipmentReady();
        }

        private bool _lastEmergency = false;

        private void CheckEmergencyStop()
        {
            bool emergency = _plcRead.IsEmergencyStop();
            if (emergency && !_lastEmergency)
            {
                _lastEmergency = true;
                _getTestThread()?.EmergencyStop();
            }
            else if (!emergency && _lastEmergency)
            {
                _lastEmergency = false;
                // 비상 해제 후 서보 위치 재확인
                _plcRead.FlushAndTrigger(502, 2);
                _plcRead.FlushAndTrigger(502, 3);
            }
        }

        private bool _lastHardwareAlarm = false;

        private void CheckAlarms()
        {
            if (_lastEmergency) return;
            if (!_plcRead.IsConnected) return;

            // 하드웨어 알람 (서보에러, 부하, 간섭, 리밋 등) → ForceStop + 원점 복귀
            var hwAlarm = FindAlarm(_equipmentAlarmItems)
                       ?? FindAlarm(_hltAlarmItems)
                       ?? FindAlarm(_adasAlarmItems);

            // 운영 알람 (자동모드, 운전준비) → 메시지만
            var opAlarm = FindAlarm(_commonAlarmItems);

            var alarm = hwAlarm ?? opAlarm;

            if (alarm != null)
            {
                if (alarm.Value.Message == _lastMonitorAlarmKey) return;
                _lastMonitorAlarmKey = alarm.Value.Message;

                if (hwAlarm != null && !_lastHardwareAlarm)
                {
                    _lastHardwareAlarm = true;
                    _getTestThread()?.ForceStop();
                }

                Broker.NoticeShow("알람", alarm.Value.Message, alarm.Value.Recovery, true);
                Broker.testBroker.Publish(Topics.Test.ProcessMsg, "⚠ " + alarm.Value.Message);
            }
            else if (_lastMonitorAlarmKey != null)
            {
                bool wasHw = _lastHardwareAlarm;
                if (_lastHardwareAlarm)
                    _lastHardwareAlarm = false;
                _lastMonitorAlarmKey = null;

                if (wasHw)
                {
                    _waitingForHome = true;
                    Broker.NoticeShow("", "대기", "홈 포지션으로 이동하세요", false);
                    Broker.testBroker.Publish(Topics.Test.ProcessMsg, "홈 포지션으로 이동하세요");
                }
                else
                {
                    Broker.NoticeHide("", "대기");
                    Broker.testBroker.Publish(Topics.Test.ProcessMsg, "대기");
                }
            }
        }

        private bool _waitingForHome = false;

        private void CheckHomeWaiting()
        {
            if (!_waitingForHome) return;
            if (!IsServoHome()) return;

            _waitingForHome = false;
            Broker.NoticeHide("", "대기");
            Broker.testBroker.Publish(Topics.Test.ProcessMsg, "대기");
        }

        private bool IsServoHome()
        {
            var plc = _plcRead;
            return plc.Is1XZeroPosition()
                && plc.Is2ZZeroPosition()
                && plc.Is3YZeroPosition()
                && plc.Is4XZeroPosition()
                && plc.Is5ZZeroPosition()
                && plc.Is6YZeroPosition();
        }

        private void CheckEquipmentReady()
        {
            bool ready = IsEquipmentReady();
            if (ready != _lastEquipmentReady)
            {
                _lastEquipmentReady = ready;
                Broker.dsBroker.Publish(Topics.DS.EquipmentReady, ready);
            }
        }

        public bool IsEquipmentReady()
        {
            if (_plcRead == null) return false;

            return true;
        }

        #region 검사용 체크 (반환값으로 판정)

        public AlarmResult CheckCycleStart()
        {
            var plc = _plcRead;

            if (plc.IsEmergencyStopLP())
                return AlarmResult.Fail("비상정지 상태", "비상정지를 해제하세요");
            if (!plc.IsAutoModeLP())
                return AlarmResult.Fail("자동모드 아님", "자동모드로 전환하세요");
            if (!plc.IsOperateReadyLP())
                return AlarmResult.Fail("운전준비 안됨", "운전준비 버튼을 누르세요");
            if (plc.IsLowAirPressureLP())
                return AlarmResult.Fail("공기압 부족", "공기압을 확인하세요");
            if (!IsEquipmentReady())
                return AlarmResult.Fail("홈포지션 아님", "홈 이동을 실행하세요");
            if (!IsCenteringBarHome())
                return AlarmResult.Fail("센터링 바 미원위치", "센터링 바 원위치를 확인하세요");
            if (!IsEqualizerLocked())
                return AlarmResult.Fail("이퀄라이저 미잠금", "이퀄라이저 잠금 상태를 확인하세요");

            return AlarmResult.OK;
        }

        private bool IsCenteringBarHome()
        {
            var plc = _plcRead;
            return plc.IsFrontFrontCenteringBarZeroLP()
                && plc.IsFrontRearCenteringBarZeroLP()
                && plc.IsRearCenteringBarZeroLP();
        }

        private bool IsEqualizerLocked()
        {
            var plc = _plcRead;
            return plc.IsFrontFrontEQLockLP()
                && plc.IsFrontRearEQLockLP()
                && plc.IsRearEQLockLP();
        }

        public bool IsCenteringAndEqualizerHome()
        {
            return IsCenteringBarHome() && IsEqualizerLocked();
        }

        public AlarmResult CheckHLTServoAlarm()
        {
            return FindAlarmResult(_commonAlarmItems)
                ?? FindAlarmResult(_equipmentAlarmItems)
                ?? FindAlarmResult(_hltAlarmItems)
                ?? AlarmResult.OK;
        }

        public AlarmResult CheckADASServoAlarm()
        {
            return FindAlarmResult(_commonAlarmItems)
                ?? FindAlarmResult(_equipmentAlarmItems)
                ?? FindAlarmResult(_adasAlarmItems)
                ?? AlarmResult.OK;
        }
        
        #endregion

        #region 내부 유틸

        private AlarmCheckItem? FindAlarm(AlarmCheckItem[] items)
        {
            foreach (var item in items)
                if (item.Check()) return item;
            return null;
        }

        private AlarmResult FindAlarmResult(AlarmCheckItem[] items)
        {
            foreach (var item in items)
                if (item.Check()) return AlarmResult.Fail(item.Message, item.Recovery);
            return null;
        }

        #endregion

        #region 알람 항목 빌드

        private struct AlarmCheckItem
        {
            public Func<bool> Check;
            public string Message;
            public string Recovery;
        }

        private AlarmCheckItem[] BuildCommonAlarmItems(PLCRead plc)
        {
            return new[]
            {
                new AlarmCheckItem { Check = () => !plc.IsAutoModeLP(),     Message = "자동모드 아님",    Recovery = "자동모드로 전환하세요" },
                new AlarmCheckItem { Check = () => !plc.IsOperateReadyLP(), Message = "운전준비 안됨",    Recovery = "운전준비 버튼을 누르세요" },
            };
        }

        private AlarmCheckItem[] BuildEquipmentAlarmItems(PLCRead plc)
        {
            return new AlarmCheckItem[0];
        }

        private AlarmCheckItem[] BuildHLTAlarmItems(PLCRead plc)
        {
            return new[]
            {
                new AlarmCheckItem { Check = plc.IsServo1ErrorAlarm,        Message = "HLT 좌우축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo2ErrorAlarm,        Message = "HLT 상하축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo3ErrorAlarm,        Message = "HLT 전후축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo1LoadLimitAlarm,    Message = "HLT 좌우축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo2LoadLimitAlarm,    Message = "HLT 상하축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo3LoadLimitAlarm,    Message = "HLT 전후축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo1InterferenceAlarm, Message = "HLT 좌우축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo2InterferenceAlarm, Message = "HLT 상하축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo3InterferenceAlarm, Message = "HLT 전후축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is1XHighLimit, Message = "HLT 좌우축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is1XLowLimit,  Message = "HLT 좌우축 하한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is2ZHighLimit, Message = "HLT 상하축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is2ZLowLimit,  Message = "HLT 상하축 하한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is3YHighLimit, Message = "HLT 전후축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is3YLowLimit,  Message = "HLT 전후축 하한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsLowAirPressure, Message = "공기압 부족", Recovery = "공기압을 확인하세요" },
            };
        }

        private AlarmCheckItem[] BuildADASAlarmItems(PLCRead plc)
        {
            return new[]
            {
                new AlarmCheckItem { Check = plc.IsServo4ErrorAlarm,        Message = "ADAS 좌우축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo5ErrorAlarm,        Message = "ADAS 상하축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo6ErrorAlarm,        Message = "ADAS 전후축 서보 에러",  Recovery = "서보 드라이버를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo4LoadLimitAlarm,    Message = "ADAS 좌우축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo5LoadLimitAlarm,    Message = "ADAS 상하축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo6LoadLimitAlarm,    Message = "ADAS 전후축 부하 제한",  Recovery = "축 부하 상태를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo4InterferenceAlarm, Message = "ADAS 좌우축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo5InterferenceAlarm, Message = "ADAS 상하축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.IsServo6InterferenceAlarm, Message = "ADAS 전후축 간섭 위치",  Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is4XHighLimit, Message = "ADAS 좌우축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is4XLowLimit,  Message = "ADAS 좌우축 하한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is5ZHighLimit, Message = "ADAS 상하축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is5ZLowLimit,  Message = "ADAS 상하축 하한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is6YHighLimit, Message = "ADAS 전후축 상한 리밋", Recovery = "축 위치를 확인하세요" },
                new AlarmCheckItem { Check = plc.Is6YLowLimit,  Message = "ADAS 전후축 하한 리밋", Recovery = "축 위치를 확인하세요" },
            };
        }

        #endregion
    }

    public class AlarmResult
    {
        public bool HasAlarm { get; private set; }
        public string Message { get; private set; }
        public string Recovery { get; private set; }

        public static readonly AlarmResult OK = new AlarmResult { HasAlarm = false };

        public static AlarmResult Fail(string message, string recovery)
        {
            return new AlarmResult { HasAlarm = true, Message = message, Recovery = recovery };
        }
    }
}

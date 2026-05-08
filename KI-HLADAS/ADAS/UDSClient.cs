using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KI_HLADAS
{
    public enum EcuType
    {
        Camera,
        Radar
    }

    public class UDSClient
    {
        #region Fields & Properties

        private IntPtr hObject = IntPtr.Zero;
        private bool _disposed = false;
        private Timer _heartbeatTimer;

        private Thread _comThread;
        private BlockingCollection<Action> _comQueue = new BlockingCollection<Action>();

        private icsSpyMessage[] stMessages = new icsSpyMessage[20000];

        private FileLog _log;

        // UI 로그 콜백 (MainWindow에서 설정)
        public Action<string> OnLog { get; set; }
        // Step 진행 상태 콜백 (작업자 UI 표시용)
        public Action<string> OnStepProgress { get; set; }

        // Camera CAN IDs (29-bit extended, J1939) - Security Access 문서 기준
        private const uint CameraTesterID = 0x18DAE8F0; // 0x18DA2AF1;  // 0x18DAE8F0;
        private const uint CameraEcuID = 0x18DAF0E8; // 0x18DAF12A;  // 0x18DAF0E8;

        // Radar CAN IDs (29-bit extended, J1939) - Y526316 문서 Page 2 기준
        private const uint RadarTesterID = 0x18DA2AF0;  // ECU=0x2A, Tester=0xF0
        private const uint RadarEcuID = 0x18DAF02A;     // Response: ECU→Tester

        private const int MaxFrameSize = 8;
        private byte sequenceNumber = 0x21;

        // 현재 통신 대상 ECU 타입
        // UI에서 버튼 클릭 시 명시적으로 설정됨 (예: _client.CurrentEcuType = EcuType.Radar)
        private EcuType _currentEcuType = EcuType.Camera;
        public EcuType CurrentEcuType
        {
            get => _currentEcuType;
            set => _currentEcuType = value;
        }

        #endregion

        #region Constructor & Dispose

        public UDSClient()
        {
            _log = new FileLog();
            _log.SetName("ADAS");
            OnLog = (msg) => _log.WriteLog(msg);

            // COM 전용 STA 스레드 시작
            _comThread = new Thread(ComThreadLoop);
            _comThread.SetApartmentState(ApartmentState.STA);
            _comThread.IsBackground = true;
            _comThread.Start();

            // COM 스레드에서 장치 열기
            RunOnComThread(() => OpenDevice());

            _heartbeatTimer = new Timer(_ => SendHeartbeat(), null, Timeout.Infinite, Timeout.Infinite);
        }

        // COM 스레드 루프
        private void ComThreadLoop()
        {
            foreach (var action in _comQueue.GetConsumingEnumerable())
            {
                try { action(); }
                catch { }
            }
        }

        // COM 스레드에서 작업 실행 (동기)
        private void RunOnComThread(Action action)
        {
            if (Thread.CurrentThread == _comThread)
            {
                action();
                return;
            }

            var tcs = new TaskCompletionSource<bool>();

            _comQueue.Add(() =>
            {
                try
                {
                    action();
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            try
            {
                tcs.Task.Wait();
            }
            catch (AggregateException ae)
            {
                throw ae.InnerException ?? ae;
            }
        }

        // COM 스레드에서 작업 실행 (반환값 있음)
        private T RunOnComThread<T>(Func<T> func)
        {
            if (Thread.CurrentThread == _comThread)
            {
                return func();
            }

            var tcs = new TaskCompletionSource<T>();

            _comQueue.Add(() =>
            {
                try
                {
                    tcs.SetResult(func());
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });

            try
            {
                return tcs.Task.Result;
            }
            catch (AggregateException ae)
            {
                // 원본 예외를 던짐
                throw ae.InnerException ?? ae;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public virtual void Dispose(bool disposing)
        {
            if (_disposed) return;
            _disposed = true;

            if (disposing)
            {
                // 1. 타이머 중지
                if (_heartbeatTimer != null)
                {
                    _heartbeatTimer.Dispose();
                    _heartbeatTimer = null;
                }

                // 2. COM 스레드에서 장치 닫기
                if (hObject != IntPtr.Zero && _comQueue != null && !_comQueue.IsAddingCompleted)
                {
                    try
                    {
                        RunOnComThread(() =>
                        {
                            if (hObject != IntPtr.Zero)
                            {
                                int errors = 0;
                                icsNeoDll.icsneoClosePort(hObject, ref errors);
                                icsNeoDll.icsneoFreeObject(hObject);
                                hObject = IntPtr.Zero;
                            }
                        });
                    }
                    catch { }
                }

                // 3. COM 스레드 큐 종료
                if (_comQueue != null && !_comQueue.IsAddingCompleted)
                {
                    _comQueue.CompleteAdding();
                }

                // 4. COM 스레드가 종료될 때까지 대기
                if (_comThread != null && _comThread.IsAlive)
                {
                    _comThread.Join(1000);  // 최대 1초 대기
                }

                // 5. 큐 해제
                _comQueue?.Dispose();
                _comQueue = null;
            }
        }

        ~UDSClient()
        {
            Dispose(false);
        }

        #endregion

        #region Device & Communication Core

        // CSnet1과 완전히 동일한 OpenDevice
        public void OpenDevice()
        {
            // 기존 핸들이 있으면 먼저 정리
            if (hObject != IntPtr.Zero)
            {
                try
                {
                    int errors = 0;
                    icsNeoDll.icsneoClosePort(hObject, ref errors);
                    icsNeoDll.icsneoFreeObject(hObject);
                }
                catch { }
                hObject = IntPtr.Zero;
            }

            NeoDeviceEx[] ndNeoToOpenEx = new NeoDeviceEx[16];
            NeoDevice ndNeoToOpen;
            OptionsNeoEx neoDeviceOption = new OptionsNeoEx();
            int iNumberOfDevices = 15;

            // CSnet1: byte[255] 배열에 0~254 값 채우기
            byte[] bNetwork = new byte[255];
            for (int i = 0; i < 255; i++)
                bNetwork[i] = (byte)i;

            // CSnet1: icsneoFindDevices 사용
            int iResult = icsNeoDll.icsneoFindDevices(ref ndNeoToOpenEx[0], ref iNumberOfDevices, 0, 0, ref neoDeviceOption, 0);
            if (iResult == 0 || iNumberOfDevices < 1)
            {
                throw new Exception("No neoVI device found");
            }

            ndNeoToOpen = ndNeoToOpenEx[0].neoDevice;

            // CSnet1: configRead=1, syncToPC=0
            iResult = icsNeoDll.icsneoOpenNeoDevice(ref ndNeoToOpen, ref hObject, ref bNetwork[0], 1, 0);
            if (iResult == 0)
            {
                throw new Exception("Failed to open neoVI device");
            }
        }

        // 현재 ECU 타입에 따른 Tester CAN ID 반환
        private uint GetTesterID()
        {
            return _currentEcuType == EcuType.Camera ? CameraTesterID : RadarTesterID;
        }

        // 현재 ECU 타입에 따른 ECU Response CAN ID 반환
        private uint GetEcuID()
        {
            return _currentEcuType == EcuType.Camera ? CameraEcuID : RadarEcuID;
        }

        public byte[] SendUDSCommand(byte[] command, bool expectResponse = true)
        {
            return RunOnComThread(() => SendUDSCommandInternal(command, expectResponse));
        }

        private byte[] SendUDSCommandInternal(byte[] command, bool expectResponse)
        {
            uint testerID = GetTesterID();
            bool isExtended = true;  // 29-bit extended ID

            icsSpyMessage stMessagesTx = new icsSpyMessage();

            if (isExtended)
                stMessagesTx.StatusBitField = (int)eDATA_STATUS_BITFIELD_1.SPY_STATUS_XTD_FRAME;
            else
                stMessagesTx.StatusBitField = 0;

            stMessagesTx.ArbIDOrHeader = (int)testerID;

            if (command.Length <= 7)
            {
                // Single Frame
                byte[] frame = new byte[MaxFrameSize];
                frame[0] = (byte)command.Length;
                Array.Copy(command, 0, frame, 1, command.Length);

                SetMessageData(ref stMessagesTx, frame);
                icsNeoDll.icsneoTxMessages(hObject, ref stMessagesTx, (int)eNETWORK_ID.NETID_HSCAN, 1);
                _log.WriteLog(string.Format("[TX] 0x{0:X8} [{1}]", testerID, BitConverter.ToString(frame)));
                OnLog?.Invoke($"TX >> 0x{testerID:X8} | {BitConverter.ToString(frame)}");
            }
            else
            {
                // First Frame
                byte[] ff = new byte[MaxFrameSize];
                ff[0] = (byte)(0x10 | ((command.Length >> 8) & 0x0F));
                ff[1] = (byte)(command.Length & 0xFF);
                Array.Copy(command, 0, ff, 2, 6);

                SetMessageData(ref stMessagesTx, ff);
                icsNeoDll.icsneoTxMessages(hObject, ref stMessagesTx, (int)eNETWORK_ID.NETID_HSCAN, 1);
                _log.WriteLog(string.Format("[TX] 0x{0:X8} [{1}]", testerID, BitConverter.ToString(ff)));
                OnLog?.Invoke($"TX >> 0x{testerID:X8} | {BitConverter.ToString(ff)}");

                // Flow Control 대기
                byte[] fc = ReadOneFrame(2000);
                if (fc == null || fc.Length == 0 || fc[0] != 0x30)
                    throw new Exception("Flow Control not received");

                // Consecutive Frames
                int offset = 6;
                sequenceNumber = 0x21;

                while (offset < command.Length)
                {
                    byte[] cf = new byte[MaxFrameSize];
                    cf[0] = sequenceNumber++;
                    int len = Math.Min(7, command.Length - offset);
                    Array.Copy(command, offset, cf, 1, len);

                    SetMessageData(ref stMessagesTx, cf);
                    icsNeoDll.icsneoTxMessages(hObject, ref stMessagesTx, (int)eNETWORK_ID.NETID_HSCAN, 1);
                    _log.WriteLog(string.Format("[TX] 0x{0:X8} [{1}]", testerID, BitConverter.ToString(cf)));
                    OnLog?.Invoke($"TX >> 0x{testerID:X8} | {BitConverter.ToString(cf)}");
                    offset += len;
                    if (sequenceNumber > 0x2F) sequenceNumber = 0x20;
                    Thread.Sleep(50);
                }
            }

            if (!expectResponse) return null;

            return ReceiveUDSResponse(command[0]);
        }

        /// CAN 프레임 1개 수신 (raw 8바이트). FC 대기, UDS 첫 응답 수신 등에 공통 사용.
        public byte[] ReadOneFrame(int timeoutMs = 2000)
        {
            uint expectedEcuID = GetEcuID();
            DateTime startTime = DateTime.Now;

            while ((DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
            {
                int waitResult = icsNeoDll.icsneoWaitForRxMessagesWithTimeOut(hObject, 100);
                if (waitResult == 0) continue;

                int lNumberOfMessages = 0;
                int lNumberOfErrors = 0;

                int lResult = icsNeoDll.icsneoGetMessages(hObject, ref stMessages[0], ref lNumberOfMessages, ref lNumberOfErrors);
                if (lResult == 0 || lNumberOfMessages == 0)
                    continue;

                for (int i = 0; i < lNumberOfMessages; i++)
                {
                    uint receivedID = (uint)stMessages[i].ArbIDOrHeader;

                    if ((stMessages[i].StatusBitField & (int)eDATA_STATUS_BITFIELD_1.SPY_STATUS_TX_MSG) != 0)
                        continue;

                    if (receivedID != expectedEcuID)
                        continue;

                    byte[] rxData = GetMessageData(ref stMessages[i]);

                    _log.WriteLog(string.Format("[RX] 0x{0:X8} [{1}]", receivedID, BitConverter.ToString(rxData)));
                    OnLog?.Invoke($"RX << 0x{receivedID:X8} | {BitConverter.ToString(rxData)}");
                    return rxData;
                }
            }

            return null;
        }

        // UDS 응답 수신 (Multi-frame 지원) - PCI/SID 제외, 순수 데이터만 반환
        public byte[] ReceiveUDSResponse(byte originalSid)
        {
            const int MAX_PENDING_RETRIES = 50;  // 0x78 최대 대기 횟수 (50 × 5초 = 250초)

            for (int pendingCount = 0; pendingCount <= MAX_PENDING_RETRIES; pendingCount++)
            {
                byte[] first = ReadOneFrame(5000);
                if (first == null || first.Length == 0)
                    throw new Exception("No response received (timeout)");

                // NRC 0x78 (Response Pending) 처리 — ECU가 "처리 중이니 기다려"
                int dataLen = first[0] & 0x0F;
                if (dataLen >= 3 && first[1] == 0x7F && first[3] == 0x78)
                {
                    OnLog?.Invoke($"[NRC 0x78] Response Pending (retry {pendingCount + 1}/{MAX_PENDING_RETRIES})");
                    continue;  // 다시 응답 대기
                }

                return ParseUDSFrame(first, originalSid);
            }

            throw new Exception("ECU Response Pending timeout (too many 0x78 retries)");
        }

        private byte[] ParseUDSFrame(byte[] first, byte originalSid)
        {
            if ((first[0] & 0xF0) == 0x10)  // First Frame (Multi-frame)
            {
                int respLen = ((first[0] & 0x0F) << 8) | first[1];
                List<byte> fullResp = new List<byte>(first.Skip(2).Take(6));  // FF에서 데이터 6바이트

                // Flow Control 전송 (Raw 프레임으로 직접 전송)
                byte[] fc = { 0x30, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
                SendRawFrame(fc);

                // 멀티프레임 일괄 수신 (버퍼 손실 방지)
                uint expectedEcuID = GetEcuID();
                DateTime startTime = DateTime.Now;
                int timeoutMs = 5000;

                while (fullResp.Count < respLen && (DateTime.Now - startTime).TotalMilliseconds < timeoutMs)
                {
                    int waitResult = icsNeoDll.icsneoWaitForRxMessagesWithTimeOut(hObject, 100);
                    if (waitResult == 0) continue;

                    int lNumberOfMessages = 0;
                    int lNumberOfErrors = 0;
                    icsNeoDll.icsneoGetMessages(hObject, ref stMessages[0], ref lNumberOfMessages, ref lNumberOfErrors);

                    // 버퍼의 모든 CF를 한 번에 처리
                    for (int i = 0; i < lNumberOfMessages && fullResp.Count < respLen; i++)
                    {
                        if ((stMessages[i].StatusBitField & (int)eDATA_STATUS_BITFIELD_1.SPY_STATUS_TX_MSG) != 0)
                            continue;
                        if ((uint)stMessages[i].ArbIDOrHeader != expectedEcuID)
                            continue;

                        byte pci = stMessages[i].Data1;
                        if ((pci & 0xF0) == 0x20)  // Consecutive Frame
                        {
                            int remaining = respLen - fullResp.Count;
                            int bytesToTake = Math.Min(7, remaining);
                            byte[] cfData = GetMessageData(ref stMessages[i]);
                            fullResp.AddRange(cfData.Skip(1).Take(bytesToTake));
                        }
                    }
                }

                if (fullResp.Count < respLen)
                    throw new Exception($"Multi-frame incomplete: {fullResp.Count}/{respLen} bytes");

                byte[] response = fullResp.ToArray();
                byte responseSid = response[0];

                if (responseSid == 0x7F)
                {
                    string nrcMsg = $"[NRC] Negative Response: SID=0x{response[1]:X2}, NRC=0x{response[2]:X2} ({GetNrcDescription(response[2])})";
                    OnLog?.Invoke(nrcMsg);
                    throw new Exception(nrcMsg);
                }

                if (responseSid != (originalSid + 0x40))
                    throw new Exception($"Invalid Positive Response SID (expected {originalSid + 0x40:X2})");

                return response.Skip(1).ToArray();
            }
            else  // Single Frame
            {
                int dataLen = first[0] & 0x0F;
                byte responseSid = first[1];

                if (responseSid == 0x7F)
                {
                    string nrcMsg = $"[NRC] Negative Response: SID=0x{first[2]:X2}, NRC=0x{first[3]:X2} ({GetNrcDescription(first[3])})";
                    OnLog?.Invoke(nrcMsg);
                    throw new Exception(nrcMsg);
                }

                if (responseSid != (originalSid + 0x40))
                    throw new Exception($"Invalid Positive Response SID (expected {originalSid + 0x40:X2}, got {responseSid:X2})");

                return first.Skip(2).Take(dataLen - 1).ToArray();
            }
        }

        // NRC 코드 설명
        private string GetNrcDescription(byte nrc)
        {
            switch (nrc)
            {
                case 0x10: return "generalReject";
                case 0x11: return "serviceNotSupported";
                case 0x12: return "subFunctionNotSupported";
                case 0x13: return "incorrectMessageLengthOrInvalidFormat";
                case 0x14: return "responseTooLong";
                case 0x21: return "busyRepeatRequest";
                case 0x22: return "conditionsNotCorrect";
                case 0x24: return "requestSequenceError";
                case 0x25: return "noResponseFromSubnetComponent";
                case 0x26: return "failurePreventsExecutionOfRequestedAction";
                case 0x31: return "requestOutOfRange";
                case 0x33: return "securityAccessDenied";
                case 0x35: return "invalidKey";
                case 0x36: return "exceededNumberOfAttempts";
                case 0x37: return "requiredTimeDelayNotExpired";
                case 0x70: return "uploadDownloadNotAccepted";
                case 0x71: return "transferDataSuspended";
                case 0x72: return "generalProgrammingFailure";
                case 0x73: return "wrongBlockSequenceCounter";
                case 0x78: return "requestCorrectlyReceivedResponsePending";
                case 0x7E: return "subFunctionNotSupportedInActiveSession";
                case 0x7F: return "serviceNotSupportedInActiveSession";
                default: return $"Unknown (0x{nrc:X2})";
            }
        }

        // Raw CAN 프레임 전송 (Flow Control 등 UDS 프레이밍 없이 직접 전송)
        private void SendRawFrame(byte[] data)
        {
            uint testerID = GetTesterID();

            icsSpyMessage stMessagesTx = new icsSpyMessage();
            stMessagesTx.StatusBitField = (int)eDATA_STATUS_BITFIELD_1.SPY_STATUS_XTD_FRAME;
            stMessagesTx.ArbIDOrHeader = (int)testerID;
            SetMessageData(ref stMessagesTx, data);

            icsNeoDll.icsneoTxMessages(hObject, ref stMessagesTx, (int)eNETWORK_ID.NETID_HSCAN, 1);
            _log.WriteLog(string.Format("[TX] 0x{0:X8} [{1}]", testerID, BitConverter.ToString(data)));
            OnLog?.Invoke($"TX >> 0x{testerID:X8} | {BitConverter.ToString(data)}");
        }

        public void SetMessageData(ref icsSpyMessage msg, byte[] data)
        {
            msg.NumberBytesData = (byte)data.Length;
            if (data.Length > 0) msg.Data1 = data[0];
            if (data.Length > 1) msg.Data2 = data[1];
            if (data.Length > 2) msg.Data3 = data[2];
            if (data.Length > 3) msg.Data4 = data[3];
            if (data.Length > 4) msg.Data5 = data[4];
            if (data.Length > 5) msg.Data6 = data[5];
            if (data.Length > 6) msg.Data7 = data[6];
            if (data.Length > 7) msg.Data8 = data[7];
        }

        public byte[] GetMessageData(ref icsSpyMessage msg)
        {
            return new byte[]
            {
                msg.Data1, msg.Data2, msg.Data3, msg.Data4,
                msg.Data5, msg.Data6, msg.Data7, msg.Data8
            };
        }

        #endregion

        #region Common UDS Services (Camera & Radar 공통)

        // Extended Session 진입 (0x10 0x03)
        public void EnterExtendedSession()
        {
            SendUDSCommand(new byte[] { 0x10, 0x03 });
        }

        // DTC Check (0x19 0x02)
        public byte[] CheckDTC()
        {
            byte[] dtcCmd = { 0x19, 0x02, 0xFF };
            return SendUDSCommand(dtcCmd);
        }

        // Clear DTC (0x14)
        public void ClearDTC()
        {
            SendUDSCommand(new byte[] { 0x14, 0xFF, 0xFF, 0xFF });
        }

        // ECU Reset (0x11 0x01)
        public void EcuReset()
        {
            SendUDSCommand(new byte[] { 0x11, 0x01 });
        }

        // Heartbeat (0x3E 0x80) - Tester Present
        public void SendHeartbeat()
        {
            byte[] hb = { 0x3E, 0x80 };  // SuppressPosRspMsgIndicationBit
            SendUDSCommand(hb, false);
        }

        // Heartbeat 타이머 시작/중지
        public void StartHeartbeat(int intervalMs = 5000)
        {
            _heartbeatTimer?.Change(0, intervalMs);
        }

        public void StopHeartbeat()
        {
            _heartbeatTimer?.Change(Timeout.Infinite, Timeout.Infinite);
        }

        #endregion

        #region Camera ECU Methods (Y417067 문서 기준)
        // ============================================================================
        // Camera ECU: PAEB & LDWS
        // - CAN ID: 0x7E0 (Tester) / 0x7E8 (ECU) - 11-bit standard
        // - Security Access: Routine Control ($31)에 필요, DID Read/Write에는 불필요
        // - Security 알고리즘: 업체에 별도 의뢰 필요 (현재 미구현)
        // ============================================================================

        // Security Access (Camera용)
        // 알고리즘 (문서 6.3 Key calculation formula):
        //   KEY = (((SEED >> 16) | (SEED << 16)) % 0xC503U)
        // 상위/하위 16비트 swap 후 0xC503으로 modulo
        public void CameraSecurityAccess()
        {
            byte[] seedReq = { 0x27, 0x01 };
            byte[] seedResp = SendUDSCommand(seedReq);

            if (seedResp.Length < 5 || seedResp[0] != 0x01)
                throw new Exception($"Security Seed request failed: {BitConverter.ToString(seedResp)}");

            uint seed = BitConverter.ToUInt32(seedResp, 1);

            // Camera 알고리즘: KEY = (((SEED >> 16) | (SEED << 16)) % 0xC503U)
            uint swapped = (seed >> 16) | (seed << 16);
            uint key = swapped % 0xC503U;

            byte[] keyBytes = BitConverter.GetBytes(key);
            byte[] keyReq = new byte[] { 0x27, 0x02 }.Concat(keyBytes).ToArray();
            byte[] keyResp = SendUDSCommand(keyReq);

            if (keyResp.Length < 1 || keyResp[0] != 0x02)
                throw new Exception($"Security Key failed: {BitConverter.ToString(keyResp)}");
        }

        // DTC 체크 - 캘리브레이션 전 필수 DTC 확인 (0xA9060C, 0xA9060E가 없어야 함)
        public bool CameraCheckCalibrationDTC()
        {
            byte[] response = CheckDTC();

            if (response.Length < 1)
                return true;

            int dtcCount = (response.Length - 1) / 4;

            for (int i = 0; i < dtcCount; i++)
            {
                int offset = 1 + (i * 4);
                uint dtc = (uint)((response[offset] << 16) | (response[offset + 1] << 8) | response[offset + 2]);

                if (dtc == 0xA9060C || dtc == 0xA9060E)
                    return false;
            }

            return true;
        }

        // Target Calibration ($FE01) - Security Access 필요
        // mode: 0x00=Close, 0x01=Far
        private void CameraTargetCalibration(byte mode)
        {
            SendUDSCommand(new byte[] { 0x31, 0x01, 0xFE, 0x01, mode });  // Start
            SendUDSCommand(new byte[] { 0x31, 0x03, 0xFE, 0x01, mode });  // Result
            SendUDSCommand(new byte[] { 0x31, 0x02, 0xFE, 0x01, mode });  // Stop
        }

        public void CameraCloseTargetCalibration() => CameraTargetCalibration(0x00);
        public void CameraFarTargetCalibration() => CameraTargetCalibration(0x01);

        // Read Calibration Result ($FD11) - Security Access 불필요
        public byte[] CameraReadCalibrationResult()
        {
            return SendUDSCommand(new byte[] { 0x22, 0xFD, 0x11 });
        }

        // Vehicle Data Write ($FD10) - Security Access 불필요
        public void CameraVehicleDataWrite(byte[] vehicleData)
        {
            if (vehicleData.Length != 14)
                throw new ArgumentException("Vehicle data must be 14 bytes (DID $FD10 spec)");

            byte[] header = new byte[] { 0x2E, 0xFD, 0x10 };
            byte[] writeCmd = header.Concat(vehicleData).ToArray();
            SendUDSCommand(writeCmd);
        }

        // Camera Static Calibration (EOL) 전체 시퀀스
        public void CameraStaticCalibrationEOL(byte[] vehicleData)
        {
            if (vehicleData == null || vehicleData.Length != 14)
                throw new ArgumentException("Vehicle data must be 14 bytes");

            // Step 1
            _log.WriteLog("[STEP] " +"Step 1: Extended Session + Vehicle Data Write + Clear DTC");
            OnStepProgress?.Invoke("[Camera 1/8] 차량 데이터 전송 중...");
            EnterExtendedSession();
            CameraVehicleDataWrite(vehicleData);
            ClearDTC();

            // Step 2
            _log.WriteLog("[STEP] " +"Step 2: ECU Reset");
            OnStepProgress?.Invoke("[Camera 2/8] ECU 리셋 중...");
            EcuReset();
            Thread.Sleep(2000);

            // Step 3
            _log.WriteLog("[STEP] " +"Step 3: DTC Check (Blocking DTC)");
            OnStepProgress?.Invoke("[Camera 3/8] DTC 확인 중...");
            EnterExtendedSession();
            if (!CameraCheckCalibrationDTC())
                throw new Exception("[Camera] Calibration blocking DTC detected (0xA9060C or 0xA9060E)");

            // Step 4
            _log.WriteLog("[STEP] " +"Step 4: Security Access + Close Target Calibration");
            OnStepProgress?.Invoke("[Camera 4/8] 보안 인증 + 캘리브레이션 준비...");
            CameraSecurityAccess();
            CameraCloseTargetCalibration();

            // Step 5
            _log.WriteLog("[STEP] " +"Step 5: Far Target Calibration");
            OnStepProgress?.Invoke("[Camera 5/8] 캘리브레이션 실행 중...");
            CameraFarTargetCalibration();

            // Step 6
            _log.WriteLog("[STEP] " +"Step 6: ECU Reset");
            OnStepProgress?.Invoke("[Camera 6/8] ECU 리셋 중...");
            EcuReset();
            Thread.Sleep(2000);

            // Step 7
            _log.WriteLog("[STEP] " +"Step 7: Read Calibration Result ($FD11)");
            OnStepProgress?.Invoke("[Camera 7/8] 캘리브레이션 결과 확인 중...");
            EnterExtendedSession();
            byte[] calibResult = CameraReadCalibrationResult();
            if (calibResult.Length >= 11 && calibResult[10] != 0xAA)
                throw new Exception($"[Camera] SPTAC calibration verification failed: Status=0x{calibResult[10]:X2}");

            // Step 8
            _log.WriteLog("[STEP] " +"Step 8: Clear DTC + Final DTC Check");
            OnStepProgress?.Invoke("[Camera 8/8] 최종 DTC 확인 중...");
            ClearDTC();
            Thread.Sleep(10000);
            CheckDTC();
        }

        #endregion

        #region Radar ECU Methods (Y526316 문서 기준)
        // ============================================================================
        // Radar ECU: FLR26
        // - CAN ID: 0x18DA2AF0 (Tester) / 0x18DAF02A (ECU) - 29-bit extended (J1939)
        // - Security Access: Routine Control ($31)에는 불필요, DID Write ($2E)에만 필요
        // - Security 알고리즘: (seed * 9835) + 6558 (Y526316 문서에 명시)
        // ============================================================================

        // Radar EOL Alignment ($FFA0) - Security Access 불필요
        public bool RadarEOLAlignment()
        {
            SendUDSCommand(new byte[] { 0x31, 0x01, 0xFF, 0xA0 });  // Start
            byte[] result = SendUDSCommand(new byte[] { 0x31, 0x03, 0xFF, 0xA0 });  // Result
            bool success = result.Length >= 4 && result[3] == 0x00;
            SendUDSCommand(new byte[] { 0x31, 0x02, 0xFF, 0xA0 });  // Stop
            return success;
        }

        // Radar Alignment Data 읽기 ($FEA7)
        public byte[] RadarReadAlignmentData()
        {
            return SendUDSCommand(new byte[] { 0x22, 0xFE, 0xA7 });
        }

        // Radar 전체 EOL 테스트 시퀀스
        public void RadarEOLTest()
        {
            // Step 1
            _log.WriteLog("[STEP] " +"Step 1: Extended Session");
            OnStepProgress?.Invoke("[Radar 1/8] 세션 연결 중...");
            EnterExtendedSession();

            // Step 2
            _log.WriteLog("[STEP] " +"Step 2: DTC Check");
            OnStepProgress?.Invoke("[Radar 2/8] DTC 확인 중...");
            CheckDTC();

            // Step 3
            _log.WriteLog("[STEP] " +"Step 3: EOL Alignment ($FFA0)");
            OnStepProgress?.Invoke("[Radar 3/8] 정렬 검사 실행 중...");
            bool alignOK = RadarEOLAlignment();
            if (!alignOK)
                throw new Exception("[Radar] EOL Alignment failed (result != 0x00)");

            // Step 4
            _log.WriteLog("[STEP] " +"Step 4: ECU Reset");
            OnStepProgress?.Invoke("[Radar 4/8] ECU 리셋 중...");
            EcuReset();
            Thread.Sleep(2000);

            // Step 5
            _log.WriteLog("[STEP] " +"Step 5: Extended Session (Re-enter)");
            OnStepProgress?.Invoke("[Radar 5/8] 세션 재연결 중...");
            EnterExtendedSession();

            // Step 6
            _log.WriteLog("[STEP] " +"Step 6: Read Alignment Data ($FEA7)");
            OnStepProgress?.Invoke("[Radar 6/8] 정렬 데이터 확인 중...");
            RadarReadAlignmentData();

            // Step 7
            _log.WriteLog("[STEP] " +"Step 7: Clear DTC");
            OnStepProgress?.Invoke("[Radar 7/8] DTC 초기화 중...");
            ClearDTC();

            // Step 8
            _log.WriteLog("[STEP] " +"Step 8: Final DTC Check");
            OnStepProgress?.Invoke("[Radar 8/8] 최종 DTC 확인 중...");
            CheckDTC();
        }

        #endregion
    }
}

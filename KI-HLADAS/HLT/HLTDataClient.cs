using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace KI_HLADAS.HLT
{
    /// <summary>
    /// HLT 검사 결과를 데이터 서버로 전송하는 TCP 클라이언트.
    /// 프로토콜: &lt;WHO/SVR&gt; → &lt;CON/HLT&gt; → &lt;RST/HLT/LOW|HIGH/...&gt;
    /// </summary>
    public class HLTDataClient : IDisposable
    {
        #region 상수 / 설정

        private const string SERVER_IP = "192.168.10.119";
        private const int SERVER_PORT = 50001;
        private const string APP_ID = "HLT";
        private const int CONNECT_TIMEOUT_MS = 5000;
        private const int RESPONSE_TIMEOUT_MS = 5000;

        #endregion

        #region 필드

        private TcpClient _tcp;
        private NetworkStream _stream;
        private readonly PacketParser _parser = new PacketParser();
        private readonly object _sendLock = new object();
        private bool _connected = false;
        private bool _disposed = false;

        #endregion

        #region 이벤트

        public event Action<string> OnLog;
        public event Action<bool> OnConnectionChanged;

        #endregion

        #region 속성

        public bool IsConnected => _connected && _tcp != null && _tcp.Connected;

        #endregion

        #region 연결 / 해제

        /// <summary>
        /// 서버 연결 + HLT 클라이언트 등록
        /// </summary>
        public bool Connect()
        {
            try
            {
                if (IsConnected) return true;

                Disconnect();

                Log("서버 연결 시도: {0}:{1}", SERVER_IP, SERVER_PORT);

                _tcp = new TcpClient();
                var result = _tcp.BeginConnect(SERVER_IP, SERVER_PORT, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(CONNECT_TIMEOUT_MS);
                if (!success)
                {
                    Log("서버 연결 타임아웃");
                    Disconnect();
                    return false;
                }
                _tcp.EndConnect(result);
                _stream = _tcp.GetStream();

                // 1단계: 서버 확인
                SendRaw("<WHO/SVR>");
                Log("전송: <WHO/SVR>");

                // 2단계: HLT 클라이언트 등록
                SendRaw("<CON/" + APP_ID + ">");
                Log("전송: <CON/{0}>", APP_ID);

                // 3단계: CON_OK 응답 대기
                string response = WaitForResponse(RESPONSE_TIMEOUT_MS);
                if (response == null)
                {
                    Log("CON 응답 타임아웃");
                    Disconnect();
                    return false;
                }

                if (response == "CON_OK")
                {
                    _connected = true;
                    Log("서버 연결 성공");
                    OnConnectionChanged?.Invoke(true);
                    return true;
                }
                else
                {
                    Log("서버 연결 실패 응답: {0}", response);
                    Disconnect();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Log("서버 연결 오류: {0}", ex.Message);
                Disconnect();
                return false;
            }
        }

        public void Disconnect()
        {
            bool wasConnected = _connected;
            _connected = false;

            try { _stream?.Close(); } catch { }
            try { _tcp?.Close(); } catch { }

            _stream = null;
            _tcp = null;

            if (wasConnected)
            {
                Log("서버 연결 해제");
                OnConnectionChanged?.Invoke(false);
            }
        }

        #endregion

        #region 결과 전송

        /// <summary>
        /// LOW(하향등) 검사 결과 전송
        /// </summary>
        public SendResult SendLowResult(HLTResultData data)
        {
            return SendResult("LOW", data);
        }

        /// <summary>
        /// HIGH(상향등) 검사 결과 전송
        /// </summary>
        public SendResult SendHighResult(HLTResultData data)
        {
            return SendResult("HIGH", data);
        }

        private SendResult SendResult(string beamType, HLTResultData d)
        {
            if (!IsConnected)
                return new SendResult(false, "서버 미연결");

            try
            {
                // 패킷 조립: <RST/HLT/LOW or HIGH/TEST_NO/VIN/MODEL/TYPE/
                //   L_CD_VAL/L_CD_RESULT/L_UD_VAL/L_UD_RESULT/L_LR_VAL/L_LR_RESULT/
                //   R_CD_VAL/R_CD_RESULT/R_UD_VAL/R_UD_RESULT/R_LR_VAL/R_LR_RESULT/
                //   L_RESULT/R_RESULT/TOTAL_RESULT/L_HEIGHT/R_HEIGHT/TEST_DATE>
                string packet = string.Format("<RST/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}/{10}/{11}/{12}/{13}/{14}/{15}/{16}/{17}/{18}/{19}/{20}/{21}/{22}>",
                    APP_ID,             // HLT
                    beamType,           // LOW or HIGH
                    d.TestNo,           // T0001
                    d.VIN,              // VIN-1234
                    d.Kind,             // 4
                    d.Type,             // 하향
                    d.LeftCdVal,        // 47800
                    d.LeftCdResult,     // OK
                    d.LeftUdVal,        // 하19.4
                    d.LeftUdResult,     // OK
                    d.LeftLrVal,        // 좌30.7
                    d.LeftLrResult,     // OK
                    d.RightCdVal,       // 48200
                    d.RightCdResult,    // OK
                    d.RightUdVal,       // 하19.4
                    d.RightUdResult,    // OK
                    d.RightLrVal,       // 좌30.7
                    d.RightLrResult,    // OK
                    d.LeftResult,       // OK
                    d.RightResult,      // OK
                    d.TotalResult,      // OK
                    d.LeftHeight,       // 453
                    d.RightHeight,      // 111
                    d.TestDate          // 2026-03-13 15:17:12
                );

                // 필드 수 검증 (RST + HLT + beamType + 22개 데이터 = 25개)
                string inner = packet.Substring(1, packet.Length - 2); // <...> 제거
                int fieldCount = inner.Split('/').Length;
                if (fieldCount != 25)
                {
                    Log("패킷 필드 수 오류: {0}개 (기대: 25)", fieldCount);
                    return new SendResult(false, "패킷 필드 수 오류");
                }

                SendRaw(packet);
                Log("전송 ({0}): {1}", beamType, packet);

                string response = WaitForResponse(RESPONSE_TIMEOUT_MS);
                if (response == null)
                    return new SendResult(false, "응답 타임아웃");

                switch (response)
                {
                    case "RST_OK":
                        Log("{0} 결과 저장 성공", beamType);
                        return new SendResult(true, "RST_OK");
                    case "RST_NOK_SAVE_FAIL":
                        Log("{0} 결과 저장 실패 (서버)", beamType);
                        return new SendResult(false, "RST_NOK_SAVE_FAIL");
                    case "RST_NOK_DATA_COUNT":
                        Log("{0} 데이터 개수 오류 (서버)", beamType);
                        return new SendResult(false, "RST_NOK_DATA_COUNT");
                    default:
                        Log("{0} 알 수 없는 응답: {1}", beamType, response);
                        return new SendResult(false, response);
                }
            }
            catch (Exception ex)
            {
                Log("전송 오류 ({0}): {1}", beamType, ex.Message);
                _connected = false;
                return new SendResult(false, ex.Message);
            }
        }

        #endregion

        #region 저수준 송수신

        private void SendRaw(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            lock (_sendLock)
            {
                _stream.Write(bytes, 0, bytes.Length);
                _stream.Flush();
            }
        }

        private string WaitForResponse(int timeoutMs)
        {
            byte[] buffer = new byte[1024];
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);

            while (DateTime.UtcNow < deadline)
            {
                if (_stream.DataAvailable)
                {
                    int len = _stream.Read(buffer, 0, buffer.Length);
                    if (len > 0)
                    {
                        _parser.Write(buffer, len);
                        if (_parser.TryReadPacket(out string packet))
                            return packet;
                    }
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
            return null;
        }

        #endregion

        #region IDisposable

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Disconnect();
            }
        }

        #endregion

        #region 로그

        private void Log(string format, params object[] args)
        {
            string msg = string.Format(format, args);
            System.Diagnostics.Debug.WriteLine("[HLTDataClient] " + msg);
            OnLog?.Invoke(msg);
        }

        #endregion
    }

    #region 데이터 모델

    /// <summary>
    /// HLT 검사 결과 데이터 (LOW / HIGH 공통)
    /// </summary>
    public class HLTResultData
    {
        public string TestNo { get; set; }          // T0001
        public string VIN { get; set; }             // VIN-1234

        public string Kind { get; set; }            // 4 (등화 종류)
        public string Type { get; set; }            // 하향 / 상향

        // 좌측
        public string LeftCdVal { get; set; }       // 47800 (광도)
        public string LeftCdResult { get; set; }    // OK / NG
        public string LeftUdVal { get; set; }       // 하19.4 (상하 편향)
        public string LeftUdResult { get; set; }    // OK / NG
        public string LeftLrVal { get; set; }       // 좌30.7 (좌우 편향)
        public string LeftLrResult { get; set; }    // OK / NG

        // 우측
        public string RightCdVal { get; set; }      // 48200
        public string RightCdResult { get; set; }   // OK / NG
        public string RightUdVal { get; set; }      // 하19.4
        public string RightUdResult { get; set; }   // OK / NG
        public string RightLrVal { get; set; }      // 좌30.7
        public string RightLrResult { get; set; }   // OK / NG

        // 종합
        public string LeftResult { get; set; }      // OK / NG (좌측 종합)
        public string RightResult { get; set; }     // OK / NG (우측 종합)
        public string TotalResult { get; set; }     // OK / NG (전체 종합)

        // 높이
        public string LeftHeight { get; set; }      // 453
        public string RightHeight { get; set; }     // 111

        // 시험 시간
        public string TestDate { get; set; }        // 2026-03-13 15:17:12
    }

    /// <summary>
    /// 전송 결과
    /// </summary>
    public class SendResult
    {
        public bool Success { get; }
        public string Message { get; }

        public SendResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }

    #endregion
}

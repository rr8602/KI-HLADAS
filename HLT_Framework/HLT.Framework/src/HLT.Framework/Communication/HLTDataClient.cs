using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using HLT.Framework.Core;
using HLT.Framework.Models;

namespace HLT.Framework.Communication
{
    /// <summary>TCP 소켓 기반 검사 결과 전송 클라이언트</summary>
    public class HLTDataClient : IResultPublisher, IDisposable
    {
        private const string APP_ID = "HLT";
        private const int CONNECT_TIMEOUT_MS = 5000;
        private const int RESPONSE_TIMEOUT_MS = 5000;

        private TcpClient _tcp;
        private NetworkStream _stream;
        private readonly PacketParser _parser = new PacketParser();
        private readonly object _sendLock = new object();
        private bool _connected = false;
        private bool _disposed = false;

        public event Action<string> OnLog;
        public event Action<bool> OnConnectionChanged;

        public bool IsConnected { get { return _connected && _tcp != null && _tcp.Connected; } }

        #region IResultPublisher

        /// <summary>서버 연결 — WHO/CON 핸드셰이크 포함</summary>
        public bool Connect(string ip, int port)
        {
            try
            {
                if (IsConnected) return true;

                Disconnect();

                Log("서버 연결 시도: {0}:{1}", ip, port);

                _tcp = new TcpClient();
                var result = _tcp.BeginConnect(ip, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(CONNECT_TIMEOUT_MS);
                if (!success)
                {
                    Log("서버 연결 타임아웃");
                    Disconnect();
                    return false;
                }
                _tcp.EndConnect(result);
                _stream = _tcp.GetStream();

                SendRaw("<WHO/SVR>");
                SendRaw("<CON/" + APP_ID + ">");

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
                    if (OnConnectionChanged != null) OnConnectionChanged(true);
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

        /// <summary>서버 연결 종료 및 리소스 정리</summary>
        public void Disconnect()
        {
            bool wasConnected = _connected;
            _connected = false;

            try { if (_stream != null) _stream.Close(); } catch { }
            try { if (_tcp != null) _tcp.Close(); } catch { }

            _stream = null;
            _tcp = null;

            if (wasConnected)
            {
                Log("서버 연결 해제");
                if (OnConnectionChanged != null) OnConnectionChanged(false);
            }
        }

        /// <summary>검사 결과 패킷 전송 후 RST_OK 응답 대기</summary>
        public bool SendResult(HLTInspectionResult result, BeamType beamType)
        {
            if (!IsConnected)
                return false;

            try
            {
                string beam = (beamType == BeamType.HighBeam) ? "HIGH" : "LOW";

                string packet = string.Format("<RST/{0}/{1}/{2}/{3}/{4}/{5}/{6}/{7}/{8}/{9}/{10}/{11}/{12}/{13}/{14}/{15}/{16}/{17}/{18}/{19}/{20}/{21}/{22}>",
                    APP_ID, beam,
                    result.JSNO ?? "", result.C_NO ?? "", result.KIND ?? "", beam,
                    result.L_CD ?? "", result.L_CD_PAN ?? "",
                    result.L_UD ?? "", result.L_UD_PAN ?? "",
                    result.L_LR ?? "", result.L_LR_PAN ?? "",
                    result.R_CD ?? "", result.R_CD_PAN ?? "",
                    result.R_UD ?? "", result.R_UD_PAN ?? "",
                    result.R_LR ?? "", result.R_LR_PAN ?? "",
                    "", "",
                    result.TOTALPAN ?? "",
                    "0", "0");

                SendRaw(packet);
                Log("전송 ({0}): {1}", beam, packet);

                string response = WaitForResponse(RESPONSE_TIMEOUT_MS);
                if (response == "RST_OK")
                {
                    Log("{0} 결과 저장 성공", beam);
                    return true;
                }

                Log("{0} 결과 전송 실패: {1}", beam, response ?? "타임아웃");
                return false;
            }
            catch (Exception ex)
            {
                Log("전송 오류: {0}", ex.Message);
                _connected = false;
                return false;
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
                        string packet;
                        if (_parser.TryReadPacket(out packet))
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

        private void Log(string format, params object[] args)
        {
            string msg = string.Format(format, args);
            System.Diagnostics.Debug.WriteLine("[HLTDataClient] " + msg);
            if (OnLog != null) OnLog(msg);
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                Disconnect();
            }
        }
    }

    /// <summary>&lt;TAG/...&gt; 형식 패킷 파서</summary>
    public class PacketParser
    {
        private readonly StringBuilder _buffer = new StringBuilder();

        /// <summary>수신 바이트를 내부 버퍼에 추가</summary>
        public void Write(byte[] data, int length)
        {
            _buffer.Append(Encoding.UTF8.GetString(data, 0, length));
        }

        /// <summary>버퍼에서 완성된 패킷 하나 추출 시도</summary>
        public bool TryReadPacket(out string packet)
        {
            packet = null;
            string text = _buffer.ToString();

            int start = text.IndexOf('<');
            int end = text.IndexOf('>');

            if (start >= 0 && end > start)
            {
                packet = text.Substring(start + 1, end - start - 1);
                _buffer.Remove(0, end + 1);
                return true;
            }

            return false;
        }
    }
}

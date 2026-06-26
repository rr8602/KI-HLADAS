using HLT.Framework.Models;

namespace HLT.Framework.Core
{
    /// <summary>검사 결과 외부 전송 인터페이스</summary>
    public interface IResultPublisher
    {
        bool IsConnected { get; }
        /// <summary>결과 수신 서버에 연결</summary>
        bool Connect(string ip, int port);
        void Disconnect();
        /// <summary>검사 결과 전송</summary>
        bool SendResult(HLTInspectionResult result, BeamType beamType);
    }
}

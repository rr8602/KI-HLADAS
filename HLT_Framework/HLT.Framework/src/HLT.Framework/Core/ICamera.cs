using System;

namespace HLT.Framework.Core
{
    /// <summary>카메라 제어 인터페이스</summary>
    public interface ICamera : IDisposable
    {
        /// <summary>카메라 연결</summary>
        bool Open(int cameraIndex);
        /// <summary>카메라 연결 해제</summary>
        void Close();
        /// <summary>카메라 연결 상태</summary>
        bool IsConnected { get; }
        /// <summary>현재 프레임 취득 중인지 여부</summary>
        bool IsAcquiring { get; }
        int ImageWidth { get; }
        int ImageHeight { get; }
        /// <summary>흑백 모드 여부</summary>
        bool IsMonoMode { get; }
        /// <summary>연속 프레임 취득 시작</summary>
        bool StartAcquisition();
        /// <summary>연속 프레임 취득 정지</summary>
        bool StopAcquisition();

        int Gain { get; set; }
        int BlackLevel { get; set; }
        /// <summary>노출 시간 (ms)</summary>
        double Exposure { get; set; }
        int Gamma { get; set; }

        /// <summary>프레임 수신 이벤트 — byte[], width, height, isMono</summary>
        event Action<byte[], int, int, bool> OnFrameReceived;
    }
}

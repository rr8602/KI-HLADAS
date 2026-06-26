using System;

namespace HLT.Framework.Core
{
    /// <summary>
    /// PLC 통신 추상화 인터페이스
    /// 각 사업장의 PLC(지멘스/미츠비시/LS 등)에 맞게 구현
    /// </summary>
    public interface IPLC : IDisposable
    {
        /// <summary>PLC 연결</summary>
        bool Connect(string address, int port);
        void Disconnect();
        bool IsConnected { get; }

        // 기본 읽기/쓰기
        /// <summary>비트 디바이스 읽기</summary>
        bool ReadBit(string address);
        /// <summary>워드 디바이스 읽기 (16bit)</summary>
        short ReadWord(string address);
        /// <summary>더블워드 디바이스 읽기 (32bit)</summary>
        int ReadDoubleWord(string address);
        /// <summary>비트 디바이스 쓰기</summary>
        void WriteBit(string address, bool value);
        /// <summary>워드 디바이스 쓰기 (16bit)</summary>
        void WriteWord(string address, short value);
        /// <summary>더블워드 디바이스 쓰기 (32bit)</summary>
        void WriteDoubleWord(string address, int value);

        // 서보 상태 조회
        /// <summary>해당 축 서보 레디 상태</summary>
        bool IsServoReady(int axisIndex);
        /// <summary>해당 축 위치 결정 완료 여부</summary>
        bool IsServoInPosition(int axisIndex);
        /// <summary>해당 축 서보 에러 여부</summary>
        bool IsServoError(int axisIndex);

        // 서보 이동 명령
        /// <summary>단일 축 서보 이동</summary>
        void MoveServo(int axisIndex, int position, int speed);
        /// <summary>전체 축 동시 이동</summary>
        void MoveAllServo(int[] positions, int[] speeds);
        /// <summary>전체 축 정지</summary>
        void StopAllServo();

        // 시스템 상태
        /// <summary>자동 운전 모드 여부</summary>
        bool IsAutoMode();
        /// <summary>비상정지 상태 여부</summary>
        bool IsEmergencyStop();

        // 값 변경 이벤트
        /// <summary>PLC 값 변경 이벤트 — address, newValue</summary>
        event Action<string, object> ValueChanged;
    }
}

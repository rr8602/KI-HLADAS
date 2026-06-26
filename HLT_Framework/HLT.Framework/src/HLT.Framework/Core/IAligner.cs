using System.Drawing;
using HLT.Framework.Models;

namespace HLT.Framework.Core
{
    /// <summary>헤드램프 정렬(얼라인) 처리 인터페이스</summary>
    public interface IAligner
    {
        /// <summary>분석할 이미지 설정</summary>
        void SetImage(Bitmap image);
        /// <summary>정렬 실행 후 결과 반환</summary>
        AlignmentResult Align();
        /// <summary>내부 상태 초기화</summary>
        void Reset();
    }
}

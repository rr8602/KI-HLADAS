using System.Drawing;
using HLT.Framework.Models;

namespace HLT.Framework.Core
{
    /// <summary>빔 이미지 분석 인터페이스 — HotPoint/CutoffLine 검출</summary>
    public interface IAnalyzer
    {
        /// <summary>분석할 이미지 설정</summary>
        void SetImage(Bitmap image);
        /// <summary>분석에 사용할 모델 파라미터 설정</summary>
        void SetModelParameter(ModelParameter param);
        /// <summary>하향등 분석 — CutoffLine + HotPoint 검출</summary>
        AnalysisResult AnalyzeLowBeam(LampPosition position, CutoffAlgorithm? algorithm = null);
        /// <summary>상향등 분석 — HotPoint 검출</summary>
        AnalysisResult AnalyzeHighBeam(LampPosition position);
        /// <summary>내부 상태 초기화</summary>
        void Reset();
    }
}

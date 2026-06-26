using System.Collections.Generic;
using HLT.Framework.Models;

namespace HLT.Framework.Core
{
    /// <summary>검사 결과 및 모델 데이터 저장소 인터페이스</summary>
    public interface IDataStore
    {
        /// <summary>검사 결과 저장</summary>
        void SaveResult(HLTInspectionResult result, BeamType beamType);
        /// <summary>접수번호로 검사 결과 조회</summary>
        HLTInspectionResult LoadResult(string jsno, BeamType beamType);
        /// <summary>등록된 차종 목록 조회</summary>
        List<string> GetModelList();
        /// <summary>차종별 모델 파라미터 로드</summary>
        ModelParameter LoadModelParameter(string modelName);
        /// <summary>차종별 판정 기준 로드</summary>
        StandardData LoadStandardData(string modelName);
        /// <summary>모델 파라미터 저장</summary>
        void SaveModelParameter(ModelParameter param);
        /// <summary>판정 기준 저장</summary>
        void SaveStandardData(StandardData std);
    }
}

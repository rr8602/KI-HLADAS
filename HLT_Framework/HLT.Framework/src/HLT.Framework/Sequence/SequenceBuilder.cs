using System;
using System.Collections.Generic;
using HLT.Framework.Core;

namespace HLT.Framework.Sequence
{
    /// <summary>Fluent API로 검사 시퀀스를 구성하는 빌더</summary>
    public class SequenceBuilder
    {
        private List<InspectionStep> _steps = new List<InspectionStep>();
        private LampPosition[] _sideOrder = { LampPosition.Left, LampPosition.Right };
        private string _name = "HLT Inspection";

        /// <summary>시퀀스 이름 설정</summary>
        public SequenceBuilder SetName(string name)
        {
            _name = name;
            return this;
        }

        /// <summary>좌/우 램프 검사 순서 지정</summary>
        public SequenceBuilder SetSideOrder(params LampPosition[] order)
        {
            _sideOrder = order;
            return this;
        }

        /// <summary>정대 단계 추가</summary>
        public SequenceBuilder AddAlign(string name = "정대", int timeoutSec = 60)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Align,
                TimeoutSeconds = timeoutSec,
                PassCondition = ctx => ctx.LastAlignment != null && ctx.LastAlignment.IsValid
            });
            return this;
        }

        /// <summary>측정 단계 추가 (High/Low 지정)</summary>
        public SequenceBuilder AddMeasure(string name, BeamType beam, int timeoutSec = 60)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Measure,
                Beam = beam,
                TimeoutSeconds = timeoutSec
            });
            return this;
        }

        /// <summary>조건부 측정 단계 — condition이 true일 때만 실행</summary>
        public SequenceBuilder AddMeasureIf(string name, BeamType beam,
            Func<StepContext, bool> condition)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Measure,
                Beam = beam,
                Condition = condition
            });
            return this;
        }

        /// <summary>지정 시간 대기 단계 추가</summary>
        public SequenceBuilder AddWait(string name, int timeoutSec)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Wait,
                TimeoutSeconds = timeoutSec
            });
            return this;
        }

        /// <summary>장비 이동 단계 추가 (PLC 제어 등)</summary>
        public SequenceBuilder AddMove(string name, Action<StepContext> moveAction, int timeoutSec = 30)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Move,
                CustomAction = moveAction,
                TimeoutSeconds = timeoutSec
            });
            return this;
        }

        /// <summary>사용자 정의 액션 단계 추가</summary>
        public SequenceBuilder AddCustom(string name, Action<StepContext> action)
        {
            _steps.Add(new InspectionStep
            {
                Name = name,
                Type = StepType.Custom,
                CustomAction = action
            });
            return this;
        }

        /// <summary>등록된 단계들로 InspectionSequence 생성</summary>
        public InspectionSequence Build()
        {
            return new InspectionSequence(_name, _steps, _sideOrder);
        }
    }
}

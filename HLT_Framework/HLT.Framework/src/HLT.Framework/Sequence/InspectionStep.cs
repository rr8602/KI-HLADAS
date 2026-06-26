using System;
using HLT.Framework.Core;

namespace HLT.Framework.Sequence
{
    public enum StepType
    {
        Align,
        Measure,
        Move,
        Wait,
        Custom
    }

    /// <summary>검사 시퀀스의 개별 단계 정의</summary>
    public class InspectionStep
    {
        public string Name { get; set; }
        public StepType Type { get; set; }
        public BeamType? Beam { get; set; }
        public LampPosition? Lamp { get; set; }
        public Func<StepContext, bool> Condition { get; set; }
        public Action<StepContext> CustomAction { get; set; }
        public int TimeoutSeconds { get; set; } = 60;
        public Func<StepContext, bool> PassCondition { get; set; }
    }
}

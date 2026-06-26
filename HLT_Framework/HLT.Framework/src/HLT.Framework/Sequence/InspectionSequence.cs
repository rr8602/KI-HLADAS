using System.Collections.Generic;
using HLT.Framework.Core;

namespace HLT.Framework.Sequence
{
    /// <summary>검사 단계 목록 + 좌/우 실행 플랜을 보유하는 시퀀스</summary>
    public class InspectionSequence
    {
        public string Name { get; }
        public IReadOnlyList<InspectionStep> Steps { get; }
        public LampPosition[] SideOrder { get; }
        public IReadOnlyList<ExecutionItem> ExecutionPlan { get; }

        public InspectionSequence(string name, List<InspectionStep> steps,
            LampPosition[] sideOrder)
        {
            Name = name;
            Steps = steps.AsReadOnly();
            SideOrder = sideOrder;
            ExecutionPlan = BuildExecutionPlan(steps, sideOrder);
        }

        private IReadOnlyList<ExecutionItem> BuildExecutionPlan(
            List<InspectionStep> steps, LampPosition[] sides)
        {
            var plan = new List<ExecutionItem>();
            for (int s = 0; s < sides.Length; s++)
            {
                for (int i = 0; i < steps.Count; i++)
                {
                    plan.Add(new ExecutionItem
                    {
                        Step = steps[i],
                        Lamp = sides[s],
                        SideIndex = s,
                        DisplayName = string.Format("{0} ({1})",
                            steps[i].Name,
                            sides[s] == LampPosition.Left ? "좌" : "우")
                    });
                }
            }
            return plan.AsReadOnly();
        }
    }

    /// <summary>실행 플랜의 개별 항목 — 단계 + 램프 위치 조합</summary>
    public class ExecutionItem
    {
        public InspectionStep Step { get; set; }
        public LampPosition Lamp { get; set; }
        public int SideIndex { get; set; }
        public string DisplayName { get; set; }
    }
}

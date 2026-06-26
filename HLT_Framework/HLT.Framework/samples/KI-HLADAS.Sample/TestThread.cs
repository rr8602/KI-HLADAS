using System;
using System.Drawing;
using HLT.Framework.Controller;
using HLT.Framework.Core;
using HLT.Framework.Models;
using HLT.Framework.Sequence;
using HLT.Framework.UI;

namespace KI_HLADAS.Sample
{
    public class TestThread
    {
        private readonly HLTController _controller;
        private InspectionRunner _runner;
        private InspectionSequence _sequence;

        private bool _leftFirst = true;
        private bool _highFirst = true;
        private MeasureType _measureType = MeasureType.HighAndLow;

        public event Action<string> OnLog;
        public event Action<ExecutionItem, int, int> OnStepStarted;
        public event Action<StepContext> OnCompleted;
        public event Action<Exception> OnError;
        public event Func<BeamType, LampPosition, Bitmap> OnCaptureRequested;

        public bool IsRunning { get { return _runner != null && _runner.IsRunning; } }
        public StepContext LastContext { get { return _runner != null ? _runner.Context : null; } }

        public TestThread(HLTController controller)
        {
            _controller = controller;
        }

        public void SetPriority(bool leftFirst, bool highFirst)
        {
            _leftFirst = leftFirst;
            _highFirst = highFirst;
        }

        public void SetMeasureType(MeasureType type)
        {
            _measureType = type;
        }

        public void Start(string jsno, string vin, string modelName)
        {
            if (IsRunning)
            {
                Log("이미 실행 중");
                return;
            }

            _controller.LoadModel(modelName);

            _sequence = BuildSequence();
            _runner = new InspectionRunner(_controller);

            _runner.OnLog += Log;
            _runner.OnStepStarted += (item, idx, total) =>
            {
                Broker.testBroker.Publish(Topics.Test.ProcessMsg, item.DisplayName);
                if (OnStepStarted != null) OnStepStarted(item, idx, total);
            };
            _runner.OnSequenceCompleted += (ctx) =>
            {
                Broker.testBroker.Publish(Topics.Test.ProcessMsg, "검사 완료");
                if (OnCompleted != null) OnCompleted(ctx);
            };
            _runner.OnError += (ex) =>
            {
                Broker.testBroker.Publish(Topics.Test.ProcessMsg, "오류: " + ex.Message);
                if (OnError != null) OnError(ex);
            };
            _runner.OnCaptureRequested += (beam, lamp) =>
            {
                if (OnCaptureRequested != null)
                    return OnCaptureRequested(beam, lamp);
                return null;
            };

            Broker.testBroker.Publish(Topics.Test.StartHLT, modelName);
            _runner.RunAsync(_sequence, jsno, vin, modelName);
        }

        public void Cancel()
        {
            if (_runner != null)
                _runner.Cancel();
        }

        private InspectionSequence BuildSequence()
        {
            var builder = new SequenceBuilder();
            builder.SetName("HLT 자동검사");

            LampPosition first = _leftFirst ? LampPosition.Left : LampPosition.Right;
            LampPosition second = _leftFirst ? LampPosition.Right : LampPosition.Left;
            builder.SetSideOrder(new[] { first, second });

            // 상향등/하향등은 물리적 위치가 다르므로 각각 정대+측정
            switch (_measureType)
            {
                case MeasureType.OnlyHigh:
                    builder.AddAlign("상향등 정대");
                    builder.AddMeasure("상향등 측정", BeamType.HighBeam);
                    break;

                case MeasureType.OnlyLow:
                    builder.AddAlign("하향등 정대");
                    builder.AddMeasure("하향등 측정", BeamType.LowBeam);
                    break;

                case MeasureType.HighAndLow:
                default:
                    if (_highFirst)
                    {
                        builder.AddAlign("상향등 정대");
                        builder.AddMeasure("상향등 측정", BeamType.HighBeam);
                        builder.AddAlign("하향등 정대");
                        builder.AddMeasure("하향등 측정", BeamType.LowBeam);
                    }
                    else
                    {
                        builder.AddAlign("하향등 정대");
                        builder.AddMeasure("하향등 측정", BeamType.LowBeam);
                        builder.AddAlign("상향등 정대");
                        builder.AddMeasure("상향등 측정", BeamType.HighBeam);
                    }
                    break;
            }

            return builder.Build();
        }

        private void Log(string msg)
        {
            System.Diagnostics.Debug.WriteLine("[TestThread] " + msg);
            if (OnLog != null) OnLog(msg);
        }
    }
}

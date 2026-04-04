using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Mechanism
{
    public interface IMechanismCasing
    {
        public void Encase(IBaseMechanism mechanism, IMechanismIterationContext context);
    }
    public class DefaultMechanismCasing : IMechanismCasing
    {
        public void Encase(IBaseMechanism mechanism, IMechanismIterationContext context)
        {
            mechanism.Execute(context, this);
        }

        public static readonly DefaultMechanismCasing Instance = new();
    }



    public class MeasureMechanismCasing : IMechanismCasing
    {
        public Stopwatch Stopwatch = Stopwatch.StartNew();
        public class MechanismMeasure
        {
            public IBaseMechanism ReferenceMechanism;
            public TimeSpan TotalTime = TimeSpan.Zero;
            public TimeSpan CurrentTime = TimeSpan.Zero;
            public long IterationCounts = 0;
            public string MechanismName;
            public string MechanismTypeName;

            public const int Frames = 120;
            public const long FramesN = Frames * (Frames + 1);
            public const long FramesN2 = FramesN / 2;

            public TimeSpan[] Measures = new TimeSpan[Frames];

            public TimeSpan TotalMean = TimeSpan.Zero;
            public TimeSpan SlidingMean = TimeSpan.Zero;

            public void Update(TimeSpan currentTime)
            {
                CurrentTime = currentTime;
                Measures[IterationCounts % Frames] = currentTime;
                TotalTime += currentTime;
                IterationCounts += 1;
                TotalMean = TotalTime / IterationCounts;
                long sum = 0;
                for (int i = 0; i < Frames; i++)
                {
                    var pos = (IterationCounts + Frames - i) % Frames;
                    sum += Measures[pos].Ticks * (Frames - i);
                }

                SlidingMean = TimeSpan.FromTicks(sum / FramesN2);
            }

            public MechanismMeasure(IBaseMechanism baseMechanism)
            {
                ReferenceMechanism = baseMechanism;
                MechanismTypeName = baseMechanism.GetType().Name;
                MechanismName = baseMechanism is IHaveCustomName haveCustomName
                    ? haveCustomName.Name
                    : "";
            }

            public override string ToString()
                => $"{SlidingMean.TotalMilliseconds:00.000000} | {MechanismTypeName} {MechanismName}";
        }
        public IEnumerable<MechanismMeasure> Measures => MechanismToMeasure.Values;
        public Dictionary<IBaseMechanism, MechanismMeasure> MechanismToMeasure { get; } = [];
        public void Encase(IBaseMechanism mechanism, IMechanismIterationContext context)
        {
            if (!MechanismToMeasure.TryGetValue(mechanism, out MechanismMeasure? measure)) {
                measure = new MechanismMeasure(mechanism);
                MechanismToMeasure.Add(mechanism, measure);
            }

            var start = Stopwatch.Elapsed;

            mechanism.Execute(context, this);

            var end = Stopwatch.Elapsed;

            measure.Update(end - start);
        }
    }
}

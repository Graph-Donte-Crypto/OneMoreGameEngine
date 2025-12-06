using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Other
{
    public static class Time
    {
        public static readonly TimeSpan Multiplex = TimeSpan.FromSeconds(1d / 60d);
        public static float ToMultiplexer(this TimeSpan timeSpan)
            => (float)(timeSpan.TotalMilliseconds / Multiplex.TotalMilliseconds);
        public static float ToRevertMultiplexer(this TimeSpan timeSpan)
            => (float)(Multiplex.TotalMilliseconds / timeSpan.TotalMilliseconds);
        public static float ElapsedFramesCount(this IMechanismIterationContext context)
            => context.StepTime.ToMultiplexer();
    }
}

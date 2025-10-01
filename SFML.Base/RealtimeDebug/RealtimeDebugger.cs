using SFML.Graphics;

namespace SFML.Base.RealtimeDebug
{

    public class RealtimeDebugger : IRealtimeDebuggerControl
    {
        public RealtimeDebugger(Action<IRealtimeDebuggerControl, InputEventKeeper> debuggerStep)
        {
            DebuggerStep = debuggerStep;
        }


        public AutoResetEvent ARE = new(false);
        private bool isDebugging = false;
        public bool IsDebugging
        {
            get => isDebugging;
            set
            {
                if (!value && isDebugging)
                {
                    isDebugging = false;
                    ReleaseAllPoints();
                }
                else
                {
                    isDebugging = value;
                }
            }
        }
        public List<RealtimeDebugDraw> DebugPoints { get; set; } = [];
        public Action<IRealtimeDebuggerControl, InputEventKeeper> DebuggerStep { get; }

        public int lockCount = 0;

        public void ReleaseAllPoints()
        {
            while (lockCount > 0)
                ARE.Set();
        }
        public void Next()
        {
            ARE.Set();
        }
        public void Draw(RenderTarget target)
        {
            var points = DebugPoints.ToArray();
            foreach (var point in points)
                point.Action(target);
        }
        public IDisposable Draw(Action<RenderTarget> action) => new RealtimeDebugDraw(this, action);
        public void Point()
        {
            if (!IsDebugging)
                return;

            Interlocked.Increment(ref lockCount);
            try
            {
                ARE.WaitOne();
            }
            finally
            {
                Interlocked.Decrement(ref lockCount);
            }
        }

        public void Step(InputEventKeeper input)
        {
            DebuggerStep(this, input);
        }

    }
}

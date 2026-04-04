using SFML.Graphics;

namespace SFML.Base.RealtimeDebug
{

    public class RealtimeDebugger : IRealtimeDebuggerControl
    {
        public required Action<IRealtimeDebuggerControl, InputEventKeeper> DebuggerStep { get; init; }

        public AutoResetEvent ActionARE = new(false);

        public bool IsStepDebugging { get; set; }

        //public AutoResetEvent DrawARE = new(false);
        private bool isDebugging = false;
        public bool IsDebugging
        {
            get => isDebugging;
            set
            {
                if (!value && isDebugging)
                {
                    isDebugging = false;
                    //ReleaseAllDrawPoints();
                    ReleaseAllPoints();
                    IsStepDebugging = false;
                }
                else
                {
                    isDebugging = value;
                }
            }
        }
        public List<RealtimeDebugDraw> DebugPoints { get; set; } = [];
        /*
        public bool isInDrawCycle = false;
        public bool IsInDrawCycle
        {
            get => isInDrawCycle;
            set
            {
                if (!value && isInDrawCycle)
                {
                    isInDrawCycle = false;
                    ReleaseAllDrawPoints();
                }
                else
                {
                    isInDrawCycle = value;
                }
            }
        }
        */

        public int lockCount = 0;
        public int drawLockCount = 0;
        /*
        public void ReleaseAllDrawPoints()
        {
            while (drawLockCount > 0)
                DrawARE.Set();
        }
        */
        public void ReleaseAllPoints()
        {
            while (lockCount > 0)
                ActionARE.Set();
        }

        public void ReleaseDebugPoints()
        {
            DebugPoints = [];
        }

        public void NextPoint()
        {
            ActionARE.Set();
        }

        public void NextFrame()
        {
            IsDebugging = true;
            IsStepDebugging = true;
        }
        public void Draw(RenderTarget target)
        {
            List<RealtimeDebugDraw> points;
            lock (DebugPoints)
            {
                points = new List<RealtimeDebugDraw>(DebugPoints.Count);
                for (int i = 0; i < DebugPoints.Count; i++)
                    points.Add(DebugPoints[i]);
            }
            foreach (var point in points)
                point?.Action(target);
        }
        public IDisposable Draw(Action<RenderTarget> action) => new RealtimeDebugDraw(this, action);
        public void Point()
        {
            if (!IsDebugging)
                return;

            /*
            if (isInDrawCycle)
            {
                Interlocked.Increment(ref drawLockCount);
                try
                {
                    DrawARE.WaitOne();
                }
                finally
                {
                    Interlocked.Decrement(ref drawLockCount);
                }
            }
            */

            Interlocked.Increment(ref lockCount);
            try
            {
                ActionARE.WaitOne();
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

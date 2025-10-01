using SFML.Graphics;

namespace SFML.Base.RealtimeDebug
{
    public class NoRealtimeDebugger : IRealtimeDebuggerControl
    {
        public bool IsDebugging { get; set; }

        public class EmptyDisposable : IDisposable
        {
            public static readonly EmptyDisposable Instance = new();
            public void Dispose() {}
        }
        public IDisposable Draw(Action<RenderTarget> _) => EmptyDisposable.Instance;
        public void Point() { }

        public void Step(InputEventKeeper _) { }
        public void Next() { }

        public void Draw(RenderTarget _) { }

        public static readonly NoRealtimeDebugger Instance = new();
    }
}

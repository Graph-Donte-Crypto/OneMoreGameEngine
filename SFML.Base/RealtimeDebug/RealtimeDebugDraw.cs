using SFML.Graphics;

namespace SFML.Base.RealtimeDebug
{
    public class RealtimeDebugDraw : IDisposable
    {
        public RealtimeDebugDraw(RealtimeDebugger debugger, Action<RenderTarget> action)
        {
            Debugger = debugger;
            Action = action;
            debugger.DebugPoints.Add(this);
        }

        public RealtimeDebugger Debugger { get; }
        public Action<RenderTarget> Action { get; }

        public void Dispose()
        {
            Debugger.DebugPoints.Remove(this);
        }
    }
}

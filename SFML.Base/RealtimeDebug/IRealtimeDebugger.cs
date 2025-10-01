using SFML.Graphics;

namespace SFML.Base.RealtimeDebug
{
    public interface IRealtimeDebugger
    {
        void Point();
        public bool IsDebugging { get; set; }
        IDisposable Draw(Action<RenderTarget> action);
    }

    public interface IRealtimeDebuggerControl : IRealtimeDebugger
    {
        public void Step(InputEventKeeper input);
        public void Next();
        public void Draw(RenderTarget target);
    }

    public static class IRealtimeDebuggerExt
    {
        public static void PointWhen(this IRealtimeDebugger debugger, Func<bool> func)
        {
            if (debugger.IsDebugging)
                return;

            if (func())
                debugger.Point();
        }
    }
}

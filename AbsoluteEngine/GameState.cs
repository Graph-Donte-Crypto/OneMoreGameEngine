using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Event.V1;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Base.Transforms;
using SFML.Graphics;
using System.Runtime.CompilerServices;

namespace AbsoluteEngine.Presets
{
    public class Renderer
    {
        public required RenderTarget Target { get; init; }
        public required RenderStates RenderStates { get; set; }
    }

    public class GameState
    {
        public ResourceManager ResourceManager { get; init; } = new();
        public required Renderer? Renderer { get; set; }
        public EventManager EventManager { get; init; } = new();
        public EntityManager EntityManager { get; init; } = new();
        public MousePosition Mouse { get; init; } = new();
        public InputEventKeeper Input { get; init; } = new();
        public ActionManager ActionManager { get; init; } = new();
        public IRealtimeDebuggerControl Debugger { get; init; } = NoRealtimeDebugger.Instance;
    }
}

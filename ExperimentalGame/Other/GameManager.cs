using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using SFML.Base;
using SFML.Graphics;
using SFML.Window;
using System.Diagnostics;

namespace ExperimentalGame.Other
{
    public class GameManager
    {
        public GameManager(
            GameState gameState,
            VideoMode defaultWindowsMode,
            IMechanismContainer actions,
            IMechanismContainer drawers,
            IMechanismCasing? casing = null
        )
        {
            MechanismCasing = casing ?? DefaultMechanismCasing.Instance;
            GameState = gameState;
            ActionMechanismContainer = actions;
            DrawMechanismContainer = drawers;
            RenderWindow = CreateRenderWindow(defaultWindowsMode, RealInputEventKeeper);
            gameState.Renderer = new Renderer
            {
                Target = RenderWindow,
                RenderStates = RenderStates.Default
            };
        }
        public InputEventKeeper RealInputEventKeeper { get; set; } = new();
        public IMechanismCasing MechanismCasing { get; set; }
        public RenderWindow RenderWindow { get; set; }
        public GameState GameState { get; }
        public IMechanismContainer ActionMechanismContainer { get; set; }
        public IMechanismContainer DrawMechanismContainer { get; set; }

        public void Main()
        {
            var mechanismContext = new MechanismIterationContext
            {
                EntityManager = GameState.EntityManager,
                EntityView = GameState.EntityManager,
                EventManager = GameState.EventManager,
                EventView = GameState.EventManager,
                //Action = GameState.ActionManager,
            };
            RenderWindow.Closed += (sender, args) =>
            {
                RenderWindow.Close();
            };

            object criticalLock = new();
            object actonPartLocker = new();
            void actionPart()
            {
                lock (actonPartLocker)
                {
                    RealInputEventKeeper.CopyTo(GameState.Input);
                    GameState.Mouse.Update(RenderWindow);
                    GameState.EventManager.Iteration();
                    lock (criticalLock)
                    {
                        GameState.EntityManager.Iteration();
                    }
                    MechanismCasing.Encase(ActionMechanismContainer, mechanismContext);
                    //ActionMechanismContainer.Execute(mechanismContext, MechanismCasing);
                    //GameState.EventManager.Iteration(GameState.EntityManager, GameState.EntityManager);
                    GameState.Input.Flush();
                }
            }

            AutoResetEvent debuggerAre = new(false);

            var actionPartForDebug = Task.Run(() =>
            {
                while (RenderWindow.IsOpen)
                {
                    debuggerAre.WaitOne();
                    actionPart();
                }
            });


            while (RenderWindow.IsOpen)
            {
                RealInputEventKeeper.Flush();
                RenderWindow.DispatchEvents();
                RenderWindow.Clear();

                mechanismContext.UpdateTime();

                GameState.Debugger.Step(RealInputEventKeeper);

                if (!GameState.Debugger.IsDebugging)
                    actionPart();
                else
                    debuggerAre.Set();

                lock (criticalLock)
                {
                    //GameState.Debugger.IsInDrawCycle = true;
                    DrawMechanismContainer.Execute(mechanismContext, MechanismCasing);
                    //GameState.Debugger.IsInDrawCycle = false;
                }
                if (GameState.Debugger.IsDebugging)
                    GameState.Debugger.Draw(RenderWindow);
                RenderWindow.Display();
            }
        }

        static RenderWindow CreateRenderWindow(
           VideoMode videoMode,
           InputEventKeeper input
        )
        {
            var window = new RenderWindow(
                videoMode,
                "ExperimentalGame",
                Styles.Titlebar | Styles.Close
            );

            window.KeyPressed += (_, @event) => input.Add(@event, true);
            window.KeyReleased += (_, @event) => input.Add(@event, false);
            window.MouseButtonPressed += (_, @event) => input.Add(@event, true);
            window.MouseButtonReleased += (_, @event) => input.Add(@event, false);
            return window;
        }
    }
}

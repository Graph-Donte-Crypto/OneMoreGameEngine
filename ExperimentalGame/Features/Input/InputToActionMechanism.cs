using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Actions;
using ExperimentalGame.Other;
using SFML.Base;
using SFML.Window;

namespace ExperimentalGame.Features.Input
{
    public class InputToActionMechanism(
        Func<InputEventKeeper> inputEventKeeper,
        Func<MousePosition> mousePosition
    ) : IMechanism
    {
        private readonly Func<InputEventKeeper> InputEventKeeper = inputEventKeeper;
        private readonly Func<MousePosition> MousePosition = mousePosition;

        public void Iterate(IMechanismIterationContext context)
        {
            //GenMath.Min(TimeSpan.Zero, TimeSpan.Zero, TimeSpan.Zero);
            var input = InputEventKeeper();
            var mouse = MousePosition();
            foreach (var entityId in context.Should<HasInputControlComponent>())
            {
                if (input.KeyPressing[Mouse.Button.Left])
                    context.AddEvent(new TargetEvent { 
                        InGamePosition = mouse.InWorld, 
                        SourceEntityId = entityId,
                    }, [entityId]);
            }
        }
    }
}

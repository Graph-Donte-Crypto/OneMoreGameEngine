using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Other;
using SFML.Base;
using SFML.Base.Math;
using SFML.System;
using SFML.Window;

namespace ExperimentalGame.Features.Input
{
    public class InputToVelocityMechanism(Func<InputEventKeeper> inputEventKeeper) : IMechanism
    {
        public Func<InputEventKeeper> InputEventKeeper { get; } = inputEventKeeper;

        public void Iterate(IMechanismIterationContext context)
        {
            var input = InputEventKeeper();
            foreach (var (entity, _) in context.Query<HasInputControlComponent>())
            {
                if (entity.TryGetComponent<VelocityComponent>(out var vel))
                {
                    var speed = 7f;
                    var delta = new Vector2f(0, 0);
                    if (input.KeyPressing[Keyboard.Key.W])
                        delta += (0, -1);
                    if (input.KeyPressing[Keyboard.Key.A])
                        delta += (-1, 0);
                    if (input.KeyPressing[Keyboard.Key.S])
                        delta += (0, 1);
                    if (input.KeyPressing[Keyboard.Key.D])
                        delta += (1, 0);
                    delta = delta.Normalize();

                    vel.Velocity = delta * speed * context.ElapsedFramesCount();
                }
            }
        }
    }
}

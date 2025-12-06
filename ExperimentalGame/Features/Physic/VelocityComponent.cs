using AbsoluteEngine.Core.Entity;
using SFML.System;

namespace ExperimentalGame.Features.Physic
{
    public class VelocityComponent(Vector2f Velocity) : IEntityComponent<VelocityComponent>
    {
        public Vector2f Velocity { get; set; } = Velocity;
    }
}

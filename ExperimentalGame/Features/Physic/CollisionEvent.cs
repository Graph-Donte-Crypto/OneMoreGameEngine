using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Event.V2;
using SFML.System;

namespace ExperimentalGame.Features.Physic
{
    public class CollisionEvent : IEvent<CollisionEvent>
    {
        public required EntityId EntityIdLeft;
        public required EntityId EntityIdRight;
        public required Vector2f CollisionPoint;
        public required float CollisionParam;
    }
}

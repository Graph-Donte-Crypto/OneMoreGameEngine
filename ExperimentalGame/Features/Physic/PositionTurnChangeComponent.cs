using AbsoluteEngine.Core.Entity;
using SFML.System;

namespace ExperimentalGame.Features.Physic
{
    public class PositionTurnChangeComponent(Vector2f Change) : IEntityComponent<PositionTurnChangeComponent>
    {
        public Vector2f Change { get; set; } = Change;
    }
}

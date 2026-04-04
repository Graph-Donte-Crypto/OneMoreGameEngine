using AbsoluteEngine.Core.Entity;
using SFML.System;

namespace ExperimentalGame.Features.Physic
{
    /// <summary>
    /// Center of Body
    /// </summary>
    /// <param name="Position"></param>
    public class PositionComponent(Vector2f Position) : IEntityComponent<PositionComponent>
    {
        public Vector2f Position = Position;
    }
}

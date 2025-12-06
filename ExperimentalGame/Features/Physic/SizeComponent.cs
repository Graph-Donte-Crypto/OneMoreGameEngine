using AbsoluteEngine.Core.Entity;
using ExperimentalGame.Other;
using SFML.System;

namespace ExperimentalGame.Features.Physic
{
    public class SizeComponent(Vector2f Size) : IEntityComponent<SizeComponent>
    {
        public Vector2f Size = Size;
    }
}

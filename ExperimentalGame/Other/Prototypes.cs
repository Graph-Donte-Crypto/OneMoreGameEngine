using AbsoluteEngine.Core.Entity;
using ExperimentalGame.Features.Physic;
using SFML.System;

namespace ExperimentalGame.Other
{
    public static class Prototypes
    {
        public class Physic : IEntityPrototyper
        {
            public required Vector2f Size;
            public required Vector2f Pos;
            public Vector2f? Velocity = null;
            public void Apply(EntityMutRef entity)
            {
                entity
                    .AddOrReplaceComponent(new SizeComponent(Size))
                    .AddOrReplaceComponent(new PositionComponent(Pos))
                    .AddOrReplaceComponent(new PositionTurnChangeComponent(new(0, 0)))
                    .AddOrReplaceComponent(new VelocityComponent(Velocity ?? new(0, 0)));
            }
        }
    }
}

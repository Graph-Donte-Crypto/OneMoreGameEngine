using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Other;

namespace ExperimentalGame.Features.Physic
{
    public class VelocityToTurnChangeMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, vel, delta) in context.Query<VelocityComponent, PositionTurnChangeComponent>())
            {
                delta.Change += vel.Velocity * context.StepTime.ToMultiplexer();
            }
        }
    }
}

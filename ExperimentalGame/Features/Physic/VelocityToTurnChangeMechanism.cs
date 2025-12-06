using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.Physic
{
    public class VelocityToTurnChangeMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, vel, delta) in context.View.Query<VelocityComponent, PositionTurnChangeComponent>())
            {
                delta.Change += vel.Velocity;
            }
        }
    }
}

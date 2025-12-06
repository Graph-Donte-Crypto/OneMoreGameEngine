using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Other;
using SFML.Base;

namespace ExperimentalGame.Features.Physic
{
    public class VelocityFrictionMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, _, vel) in context.View.Query<VelocityFrictionComponent, VelocityComponent>())
            {
                if (vel.Velocity.Mag() < 0.01)
                    vel.Velocity = (0, 0);
                else
                    vel.Velocity *= MathF.Pow(0.95f, context.ElapsedFramesCount());
            }
        }
    }
}

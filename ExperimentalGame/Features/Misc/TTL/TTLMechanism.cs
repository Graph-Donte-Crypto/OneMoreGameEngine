using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;

namespace ExperimentalGame.Features.Misc.TTL
{
    public class TTLMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (entity, ttl) in context.Query<TTLComponent>())
            {
                if (ttl.TTL > context.StepTime)
                    ttl.TTL -= context.StepTime;
                else
                    context.RemoveEntity(entity.EntityId);
            }
        }
    }
}

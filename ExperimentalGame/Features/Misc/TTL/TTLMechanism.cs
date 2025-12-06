using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;

namespace ExperimentalGame.Features.Misc.TTL
{
    public class TTLMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (entity, ttl) in context.View.Query<TTLComponent>())
            {
                if (ttl.TTL > context.StepTime)
                    ttl.TTL -= context.StepTime;
                else
                    context.Manager.RemoveEntity(entity.EntityId);
            }
        }
    }
}

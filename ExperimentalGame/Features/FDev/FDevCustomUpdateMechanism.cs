using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.FDev
{
    public class FDevCustomUpdateMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (entity, customUpdate) in context.View.Query<FDevCustomUpdateComponent>())
            {
                customUpdate.Update(entity, context);
            }
        }
    }
}

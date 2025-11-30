using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;

namespace ExperimentalGame.Features.FDev
{
    public class FDevCustomUpdateComponent : IEntityComponent<FDevCustomUpdateComponent>
    {
        public required Action<EntityRef, IMechanismIterationContext> Update { get; set; }
    }
}

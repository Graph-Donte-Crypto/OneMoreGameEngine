using EventEngine.Entity;
using EventEngine.Mechanism;

namespace ExperimentalGame.Features.FDev
{
    public class FDevCustomUpdateComponent : IEntityComponent<FDevCustomUpdateComponent>
    {
        public required Action<EntityRef, IMechanismIterationContext> Update { get; set; }
    }
}

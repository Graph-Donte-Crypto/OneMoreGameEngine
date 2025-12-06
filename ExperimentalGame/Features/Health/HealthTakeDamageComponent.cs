using AbsoluteEngine.Core.Entity;

namespace ExperimentalGame.Features.Health
{
    public class HealthTakeDamageComponent : IEntityComponent<HealthTakeDamageComponent>
    {
        public required int FlatResist;
    }
}

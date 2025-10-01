using EventEngine.Entity;

namespace ExperimentalGame.Features.Health
{
    public class HealthApplyDamageComponent : IEntityComponent<HealthApplyDamageComponent>
    {
        public required int ApplyHealthDamage;
    }
}

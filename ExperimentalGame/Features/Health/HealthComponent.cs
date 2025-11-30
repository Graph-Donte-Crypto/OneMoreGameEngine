using AbsoluteEngine.Entity;
using ExperimentalGame.Features.Draw;
using SFML.Base.Transforms;

namespace ExperimentalGame.Features.Health
{
    public class HealthComponent(int health, int maxHealth, TimeSpan time) : IEntityComponent<HealthComponent>
    {
        public void SetValue(int health, TimeSpan time)
        {
            Health = Health.New(health);
            Time = time;
        }

        public static readonly ITransform HealthAnimationTransform = Transforms.From(Transforms.Linear);
        public static readonly TimeSpan AnimationTime = TimeSpan.FromSeconds(0.3);
        public TimeSpan Time { get; private set; } = time;
        public Val2<int> Health { get; private set; } = health;
        public int MaxHealth = maxHealth;
    }
}

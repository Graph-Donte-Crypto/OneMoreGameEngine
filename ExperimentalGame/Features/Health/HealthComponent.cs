using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Presets.Animation;
using AbsoluteEngine.Presets.Animation.Impls;
using ExperimentalGame.Features.Draw;
using SFML.Base.Transforms;
using SFML.Window;

namespace ExperimentalGame.Features.Health
{
    public class HealthComponent(int health, int maxHealth, TimeSpan time) 
        : IEntityComponent<HealthComponent>
    {
        public static readonly ITransform HealthAnimationTransform = Transforms.From(Transforms.Linear);
        public static readonly TimeSpan AnimationTime = TimeSpan.FromSeconds(0.3);
        public AnimatedValueContainer<int, IntAnimationImpl> Health { get; private set; } = new(health, time);
        public int MaxHealth = maxHealth;
        public int Animated(TimeSpan currentTime)
            => Health.Animated(currentTime, HealthAnimationTransform, AnimationTime);
    }
}

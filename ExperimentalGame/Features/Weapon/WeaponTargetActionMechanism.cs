using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Actions;
using ExperimentalGame.Features.Misc.TTL;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Other;
using SFML.Base;

namespace ExperimentalGame.Features.Weapon
{
    public class WeaponTargetActionMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (entity, weapon, pos, group) in context.View.Should<HasActionQueueComponent>().Query<WeaponControlComponent, PositionComponent, GroupComponent>())
            {
                foreach (var action in context.Action.GetEntityActions<TargetAction>(entity.EntityId))
                {
                    if (weapon.TryDoAttack())
                    {
                        var velocity = 30f;
                        var dir = (action.InGamePosition - pos.Position).Normalize() * velocity;
                        context.Manager.AddEntity()
                            .PrototypeWith(new Prototypes.Physic
                            {
                                Pos = pos.Position + dir / 3,
                                Size = (4, 5),
                                Velocity = dir,
                            })
                            .AddOrReplaceComponent(new IsProjectileComponent())
                            .AddOrReplaceComponent(new GroupComponent { GroupName = group.GroupName })
                            .AddOrReplaceComponent(new TTLComponent { TTL = TimeSpan.FromSeconds(2) });
                    }
                }
            }
        }
    }
}

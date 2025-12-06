using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.AI;
using ExperimentalGame.Features.Draw;
using ExperimentalGame.Features.FDev;
using ExperimentalGame.Features.Health;
using ExperimentalGame.Features.Input;
using ExperimentalGame.Features.Weapon;
using ExperimentalGame.Other;
using SFML.System;

namespace ExperimentalGame
{
    public static class SpawnSupport
    {
        public static EntityMutRef Player(IEntityManager manager)
        {
            return manager.AddEntity()
                .PrototypeWith(new Prototypes.Physic
                {
                    Pos = (100, 0),
                    Size = (20, 20)
                })
                .AddOrReplaceComponent(new HasInputControlComponent())
                //.AddOrReplaceComponent(new ActionQueueComponent())
                .AddOrReplaceComponent(new HasActionQueueComponent())
                .AddOrReplaceComponent(new HasAITargetComponent())
                .AddOrReplaceComponent(new ViewTargetComponent(10))
                .AddOrReplaceComponent(new GroupComponent { GroupName = GroupComponent.Players })
                .AddOrReplaceComponent(new WeaponControlComponent
                {
                    RoundsPerMinute = 600
                });
        }

        public static EntityMutRef Custom(IEntityManager manager, Action<EntityRef, IMechanismIterationContext> update)
        {
            return manager.AddEntity()
                .AddOrReplaceComponent(new FDevCustomUpdateComponent
                {
                    Update = update
                });
        }

        public static EntityMutRef Enemy(IEntityManager manager, Vector2f pos, TimeSpan time = default)
        {
            return manager.AddEntity()
                    .PrototypeWith(new Prototypes.Physic
                    {
                        Pos = pos,
                        Size = (25, 25)
                    })
                    .AddOrReplaceComponent(new HealthComponent(100, 100, time))
                    .AddOrReplaceComponent(new HasAIControlComponent())
                    .AddOrReplaceComponent(new HasActionQueueComponent())
                    .AddOrReplaceComponent(new IsDiesOnProjectileHitComponent())
                    .AddOrReplaceComponent(new AnimatedSimpleComponent(TimeSpan.FromSeconds(1)))
                    .AddOrReplaceComponent(new GroupComponent { GroupName = GroupComponent.DefaultEnemy })
                    .AddOrReplaceComponent(new WeaponControlComponent
                    {
                        RoundsPerMinute = 200
                    });
        }
    
    }
}

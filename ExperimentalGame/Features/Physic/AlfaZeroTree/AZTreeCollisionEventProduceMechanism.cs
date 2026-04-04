using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base;
using SFML.Base.Math;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Physic.AlfaZeroTree
{
    public class AZTreeCollisionEventProduceMechanism(
        Func<AZTreeStorage> AZTree, 
        Func<DebugInformation?> DebugInformation
    ) : IMechanism
    {
        public Func<AZTreeStorage> AZTree { get; } = AZTree;
        public Func<DebugInformation?> DebugInformation { get; } = DebugInformation;

        public void Iterate(IMechanismIterationContext context)
        {
            var tree = AZTree();
            if (tree is null)
                return;

            HashSet<EntityId> processed = [];
            var debug = DebugInformation();
            var AABBResultsCount = debug?.Counter<int>(nameof(debug.AABBResultsCount));
            var DirectCollisionChecksCount = debug?.Counter<int>(nameof(debug.DirectCollisionChecksCount));
            var CollisionsCount = debug?.Counter<int>(nameof(debug.CollisionsCount));
            
            foreach (var (entity, pos, size) in context.Query<PositionComponent, SizeComponent>()) {
                processed.Add(entity.EntityId);
                var aabb = new AABB(pos.Position - size.Size / 2, pos.Position + size.Size / 2);
                var bounding = aabb;
                var delta = new Vector2f();
                if (entity.TryGetComponent<PositionTurnChangeComponent>(out var turnChange))
                {
                    var changed = aabb + turnChange.Change;
                    delta = turnChange.Change;
                    bounding = AABB.From(aabb, changed);
                }
                var collisionEntity = new CollisionEntity
                {
                    Delta = delta,
                    Size = aabb.Size(),
                    LU = aabb.LU,
                };
                
                foreach (var otherEntity in tree.AZTree.Query(bounding))
                {
                    if (AABBResultsCount is not null)
                        AABBResultsCount.Value += 1;

                    if (processed.Contains(otherEntity))
                        continue;

                    if (!context.TryGetEntityComponent<PositionComponent, SizeComponent>(otherEntity, out var otherPos, out var otherSize))
                        continue;

                    var otherDelta = new Vector2f();
                    if (context.TryGetEntityComponent<PositionTurnChangeComponent>(otherEntity, out var otherTurnChange))
                        otherDelta = otherTurnChange.Change;
                    var otherCollisionEntity = new CollisionEntity
                    {
                        Delta = otherDelta,
                        LU = otherPos.Position - otherSize.Size / 2,
                        Size = otherSize.Size
                    };
                    if (DirectCollisionChecksCount is not null)
                        DirectCollisionChecksCount.Value += 1;

                    if (Collision.IsCollision(collisionEntity, otherCollisionEntity, out var point, out var param))
                    {
                        if (CollisionsCount is not null)
                            CollisionsCount.Value += 1;

                        var e = new CollisionEvent
                        {
                            CollisionParam = param,
                            CollisionPoint = point,
                            EntityIdLeft = entity.EntityId,
                            EntityIdRight = otherEntity
                        };
                        _ = context.AddEvent(e, [entity.EntityId, otherEntity]);
                    }
                }
            }
        }
    }
}

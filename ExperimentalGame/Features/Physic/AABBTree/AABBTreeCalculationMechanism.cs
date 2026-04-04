using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base.Math;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Physic.AABBTree
{
    public class AABBTreeCalculationMechanism(
        Func<AABBTreeStorage?> AABBTree,
        Func<DebugInformation?> DebugInfo
    ) : IMechanism
    {
        public Func<AABBTreeStorage?> AABBTree { get; } = AABBTree;
        public Func<DebugInformation?> DebugInfo { get; } = DebugInfo;

        public void Iterate(IMechanismIterationContext context)
        {
            var tree = AABBTree();
            if (tree is null)
                return;
            var debugInfo = DebugInfo();
            foreach (var (entity, pos, size) in context.Query<PositionComponent, SizeComponent>())
            {
                if (debugInfo is not null)
                    debugInfo.PhysicEntityCount += 1;

                var aabb = new AABB(pos.Position - size.Size / 2, pos.Position + size.Size / 2);
                if (entity.TryGetComponent<PositionTurnChangeComponent>(out var turnChange))
                {
                    var changed = aabb + turnChange.Change;
                    var aabb2 = AABB.From(aabb, changed);
                    tree.AABBTree.Add(entity.EntityId, aabb2);
                }
                else
                {
                    tree.AABBTree.Add(entity.EntityId, aabb);
                }
            }
        }
    }
}

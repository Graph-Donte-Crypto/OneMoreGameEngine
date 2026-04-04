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

namespace ExperimentalGame.Features.Physic.AlfaZeroTree
{
    public class AZTreeCalculationMechanism(
        Func<AZTreeStorage?> AZTree,
        Func<DebugInformation?> DebugInfo
    ) : IMechanism
    {
        public Func<AZTreeStorage?> AZTree { get; } = AZTree;
        public Func<DebugInformation?> DebugInfo { get; } = DebugInfo;

        public void Iterate(IMechanismIterationContext context)
        {
            var tree = AZTree();
            if (tree is null)
                return;
            tree.AZTree = new(tree.AZTree.RootNode.Bounding);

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
                    tree.AZTree.Add(entity.EntityId, aabb2);
                }
                else
                {
                    tree.AZTree.Add(entity.EntityId, aabb);
                }
            }
        }
    }
}

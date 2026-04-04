using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.Physic.AABBTree
{
    public class AABBTreeClearMechanism(Func<AABBTreeStorage?> AABBTree) : IMechanism
    {
        public Func<AABBTreeStorage?> AABBTree { get; } = AABBTree;

        public void Iterate(IMechanismIterationContext context)
        {
            var tree = AABBTree();
            if (tree is null)
                return;

            tree.AABBTree.Reset();
        }
    }
}

using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.Physic.AlfaZeroTree
{
    public class AZTreeBuildMechanism(Func<AZTreeStorage?> AZTree) : IMechanism
    {
        public Func<AZTreeStorage?> AZTree { get; } = AZTree;

        public void Iterate(IMechanismIterationContext context)
        {
            var tree = AZTree();
            if (tree is null)
                return;

            tree.AZTree.Build();
        }
    }
}

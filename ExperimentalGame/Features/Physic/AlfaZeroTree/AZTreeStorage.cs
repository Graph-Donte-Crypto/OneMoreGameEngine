using AbsoluteEngine.Core.Entity;
using SFML.Base.Math;

namespace ExperimentalGame.Features.Physic.AlfaZeroTree
{
    public class AZTreeStorage
    {
        public AZTree<EntityId> AZTree { get; set; } = new();
    }
}

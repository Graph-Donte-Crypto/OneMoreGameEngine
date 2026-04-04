using AbsoluteEngine.Core.Entity;
using SFML.Base.Math;

namespace ExperimentalGame.Features.Physic.AABBTree
{
    public class AABBTreeStorage
    {
        public AABBTree<EntityId> AABBTree { get; set; } = new();
    }
}

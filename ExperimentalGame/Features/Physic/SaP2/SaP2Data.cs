using AbsoluteEngine.Core.Entity;
using SFML.Base;
using SFML.Base.Math;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public class SaP2Data
    {
        public List<SaP2Item> Items { get; set; } = [];
        public Dictionary<EntityId, (CollisionEntity collisionEntity, AABB bounding)> EntityData { get; set; } = [];
    }
}

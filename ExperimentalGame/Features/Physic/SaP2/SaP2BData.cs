using AbsoluteEngine.Core.Entity;
using SFML.Base;
using SFML.Base.Math;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public class SaP2BData
    {
        public List<SaP2BItem> XItems { get; set; } = [];
        public List<SaP2BItem> YItems { get; set; } = [];
        public Dictionary<EntityId, (CollisionEntity collisionEntity, AABB bounding)> EntityData { get; set; } = [];
    }
}

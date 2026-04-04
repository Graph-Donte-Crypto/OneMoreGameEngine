using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base.Math;
using SFML.Base.RealtimeDebug;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public class SaP2CollideMechanism(
        Func<SaP2Data?> SaP2Data,
        Func<DebugInformation?> DebugInformation,
        Func<IRealtimeDebugger?> Debugger
    ) : IMechanism
    {
        public Func<SaP2Data?> SaP2Data { get; } = SaP2Data;
        public Func<DebugInformation?> DebugInformation { get; } = DebugInformation;
        public Func<IRealtimeDebugger?> Debugger { get; } = Debugger;

        public void Iterate(IMechanismIterationContext context)
        {
            var data = SaP2Data();
            if (data is null)
                return;
            var debug = DebugInformation();
            var debugger = Debugger();

            var sap2TotalItems = debug?.Counter("SaP2 Total Items", 0);
            var sap2PotentialCollisions = debug?.Counter("SaP2 Potential Collisions", 0);
            var sap2Collisions = debug?.Counter("SaP2 Collisions", 0);

            //debugger?.Point();

            HashSet<EntityId> byX = [];
            HashSet<EntityId> byY = [];
            HashSet<EntityId> both = [];

            if (sap2TotalItems is not null)
                sap2TotalItems.Value = data.Items.Count;

            foreach (var item in data.Items)
            {
                var (set, antiset) = item.IsX ? (byX, byY) : (byY, byX);
                var entityId = item.EntityId;
                if (item.IsEnd)
                {
                    if (set.Remove(entityId))
                        both.Remove(entityId);
                    continue;
                }

                set.Add(entityId);
                if (!antiset.Contains(entityId))
                    continue;

                var ci1 = data.EntityData[entityId].collisionEntity;
                foreach (var otherEntityId in both)
                {
                    if (sap2PotentialCollisions is not null)
                        sap2PotentialCollisions.Value += 1;

                    var ci2 = data.EntityData[otherEntityId].collisionEntity;
                    if (Collision.IsCollision(ci1, ci2, out var collisionPoint, out var collisionParam))
                    {
                        if (sap2Collisions is not null)
                            sap2Collisions.Value += 1;

                        context.AddEvent(new CollisionEvent
                        {
                            CollisionParam = collisionParam,
                            CollisionPoint = collisionPoint,
                            EntityIdLeft = entityId,
                            EntityIdRight = otherEntityId
                        }, [entityId, otherEntityId]);
                    }
                }

                both.Add(entityId);

            }
        }
    }
}

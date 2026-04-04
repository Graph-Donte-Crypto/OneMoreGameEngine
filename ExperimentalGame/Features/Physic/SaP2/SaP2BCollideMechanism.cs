using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base.Math;
using SFML.Base.RealtimeDebug;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public struct SaP2BCollideSupport
    {
        public required List<SaP2BItem> Items;
        public required HashSet<(EntityId, EntityId)> PotentialPairs;
        public HashSet<EntityId> CurrentSelection = [];

        public SaP2BCollideSupport() {}

        public int Index = 0;

        public static (EntityId, EntityId) make(EntityId left, EntityId right)
                => left.CompareTo(right) > 0
                    ? (right, left)
                    : (left, right);

        public readonly bool IsFinished => Index >= Items.Count;
        public readonly bool IsProcessing => Index < Items.Count;
        public void Iterate(int count)
        {
            for (int i = 0; i < count && Index < Items.Count; i++)
            {
                var item = Items[Index];
                Index += 1;

                var entityId = item.EntityId;
                if (item.IsEnd)
                {
                    _ = CurrentSelection.Remove(entityId);
                    continue;
                }

                foreach (var otherId in CurrentSelection)
                {
                    PotentialPairs.Add(make(entityId, otherId));
                }

                CurrentSelection.Add(entityId);
            }
        }
    }
    public class SaP2BCollideMechanism(
        Func<SaP2BData?> SaP2Data,
        Func<DebugInformation?> DebugInformation,
        Func<IRealtimeDebugger?> Debugger
    ) : IMechanism
    {
        public Func<SaP2BData?> SaP2Data { get; } = SaP2Data;
        public Func<DebugInformation?> DebugInformation { get; } = DebugInformation;
        public Func<IRealtimeDebugger?> Debugger { get; } = Debugger;

        public void Iterate(IMechanismIterationContext context)
        {
            var data = SaP2Data();
            if (data is null)
                return;
            var debug = DebugInformation();
            var debugger = Debugger();

            var sap2TotalItems = debug?.Counter("SaP2B Total Items", 0);
            var sap2PotentialCollisions = debug?.Counter("SaP2B Potential Collisions", 0);
            var sap2Collisions = debug?.Counter("SaP2B Collisions", 0);
            var sap2XSet = debug?.Counter("SaP2B X Set Size", 0);
            var sap2YSet = debug?.Counter("SaP2B Y Set Size", 0);

            if (sap2TotalItems is not null)
                sap2TotalItems.Value = data.XItems.Count * 2;

            
            var byX = new SaP2BCollideSupport
            {
                Items = data.XItems,
                PotentialPairs = []
            };
            var byY = new SaP2BCollideSupport
            {
                Items = data.YItems,
                PotentialPairs = []
            };

            const int iterateCount = 4;

            while (byX.IsProcessing && byY.IsProcessing)
            {
                if (byX.PotentialPairs.Count < byY.PotentialPairs.Count)
                    byX.Iterate(iterateCount);
                else
                    byY.Iterate(iterateCount);
            }

            var potentialSet = (byX.IsFinished, byY.IsFinished) switch
            {
                (true, true) => byX.PotentialPairs.Count < byY.PotentialPairs.Count
                    ? byX.PotentialPairs
                    : byY.PotentialPairs,
                (true, false) => byY.PotentialPairs,
                (false, true) => byX.PotentialPairs,
                (false, false) => throw new Exception("Fatal Exception: byX and byY both unfinished")
            };

            if (sap2XSet is not null)
                sap2XSet.Value = byX.PotentialPairs.Count;
            if (sap2YSet is not null)
                sap2YSet.Value = byY.PotentialPairs.Count;


            if (sap2PotentialCollisions is not null)
                sap2PotentialCollisions.Value = potentialSet.Count;

            foreach (var (leftId, rightId) in potentialSet)
            {
                var ci1 = data.EntityData[leftId].collisionEntity;
                var ci2 = data.EntityData[rightId].collisionEntity;
                if (Collision.IsCollision(ci1, ci2, out var collisionPoint, out var collisionParam))
                {
                    if (sap2Collisions is not null)
                        sap2Collisions.Value += 1;

                    context.AddEvent(new CollisionEvent
                    {
                        CollisionParam = collisionParam,
                        CollisionPoint = collisionPoint,
                        EntityIdLeft = leftId,
                        EntityIdRight = rightId
                    }, [leftId, rightId]);
                }
            }
        }
    }
}

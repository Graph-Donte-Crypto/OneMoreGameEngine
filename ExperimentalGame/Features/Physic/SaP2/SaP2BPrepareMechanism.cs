using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base;
using SFML.Base.Math;
using SFML.Base.RealtimeDebug;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public class SaP2BPrepareMechanism(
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
            data.EntityData.Clear();

            var debugger = Debugger();

            var sap2Remove = debug?.Counter<int>("SaP2B Remove Entity");
            var sap2Add = debug?.Counter<int>("SaP2B Add Entity");

            foreach (var (entity, pos, size) in context.Query<PositionComponent, SizeComponent>())
            {
                var aabb = AABB.FromCenterAndSize(pos.Position, size.Size);
                CollisionEntity collisionEntity = new()
                {
                    LU = aabb.LU,
                    Size = size.Size
                };
                if (entity.TryGetComponent<PositionTurnChangeComponent>(out var turnChange))
                {
                    var aabb2 = aabb + turnChange.Change;
                    collisionEntity.Delta = turnChange.Change;
                    aabb = AABB.From(aabb, aabb2);
                }

                data.EntityData.Add(entity.EntityId, (collisionEntity, aabb));
            }

            HashSet<EntityId> knownEntity = [];

            void workWithItems(List<SaP2BItem> items, Func<Vector2f, float> coord)
            {
                foreach (var item in items)
                {
                    if (data.EntityData.TryGetValue(item.EntityId, out var entityData))
                    {
                        var source = item.IsEnd
                            ? entityData.bounding.RD
                            : entityData.bounding.LU;
                        item.Value = coord(source);

                        knownEntity.Add(item.EntityId);
                    }
                    else
                    {
                        if (sap2Remove is not null)
                            sap2Remove.Value += 1;

                        item.EntityId = EntityId.Invalid;
                    }
                }
                items.RemoveAll(x => x.EntityId == EntityId.Invalid);
            }

            workWithItems(data.XItems, static (vec) => vec.X);
            workWithItems(data.YItems, static (vec) => vec.Y);

            foreach (var (key, value) in data.EntityData)
            {
                if (knownEntity.Contains(key))
                    continue;

                if (sap2Add is not null)
                    sap2Add.Value += 1;

                data.XItems.AddRange([
                    new SaP2BItem {Value = value.bounding.LU.X, IsEnd = false, EntityId = key},
                    new SaP2BItem {Value = value.bounding.RD.X, IsEnd = true, EntityId = key},
                ]);

                data.YItems.AddRange([
                    new SaP2BItem {Value = value.bounding.LU.Y, IsEnd = false, EntityId = key},
                    new SaP2BItem {Value = value.bounding.RD.Y, IsEnd = true, EntityId = key},
                ]);
            }

            data.XItems.Sort((x, y) => x.Value.CompareTo(y.Value));
            data.YItems.Sort((x, y) => x.Value.CompareTo(y.Value));
        }
    }
}

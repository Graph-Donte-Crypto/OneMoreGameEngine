using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Draw;
using SFML.Base;
using SFML.Base.Math;
using SFML.Base.RealtimeDebug;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Physic.SaP2
{
    /// <summary>
    /// Sweep and prune 2D
    /// </summary>
    public class SaP2PrepareMechanism(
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
            data.EntityData.Clear();

            var debugger = Debugger();

            var sap2Remove = debug?.Counter<int>("SaP2 Remove Entity");
            var sap2Add = debug?.Counter<int>("SaP2 Add Entity");

            debugger?.Point();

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
            foreach (var item in data.Items)
            {
                if (data.EntityData.TryGetValue(item.EntityId, out var entityData))
                {
                    var source = item.IsEnd
                        ? entityData.bounding.RD
                        : entityData.bounding.LU;
                    item.Value = item.IsX
                        ? source.X
                        : source.Y;

                    knownEntity.Add(item.EntityId);
                }
                else
                {
                    if (sap2Remove is not null)
                        sap2Remove.Value += 1;

                    item.EntityId = EntityId.Invalid;
                }
            }
            data.Items.RemoveAll(x => x.EntityId == EntityId.Invalid);

            foreach (var (key, value) in data.EntityData)
            {
                if (knownEntity.Contains(key))
                    continue;

                if (sap2Add is not null)
                    sap2Add.Value += 1;

                data.Items.AddRange([
                    new SaP2Item {Value = value.bounding.LU.X, IsEnd = false, IsX = true, EntityId = key},
                    new SaP2Item {Value = value.bounding.LU.Y, IsEnd = false, IsX = false, EntityId = key},
                    new SaP2Item {Value = value.bounding.RD.X, IsEnd = true, IsX = true, EntityId = key},
                    new SaP2Item {Value = value.bounding.RD.Y, IsEnd = true, IsX = false, EntityId = key},
                ]);
            }

            data.Items.Sort((x, y) => x.Value.CompareTo(y.Value));
        }
    }
}

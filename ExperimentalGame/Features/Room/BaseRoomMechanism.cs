using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.Physic;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Room
{
    public class BaseRoomMechanism : IMechanism
    {
        public BaseRoomMechanism(Func<ILogger?> logger) {
            Logger = logger;
        }

        public Func<ILogger?> Logger { get; }

        public void Iterate(IMechanismIterationContext context)
        {
            ILogger? logger = Logger();

            var rooms = context.Query<BaseRoomComponent>().ToDictionary(x => x.entity.EntityId, x => x.c1);

            foreach (var (entityRef, roomBound, pos, size) in context.Query<RoomBoundedComponent, PositionComponent, SizeComponent>()) { 
                
                if (!rooms.TryGetValue(roomBound.BoundedRoomId, out var room))
                {
                    logger?.Log(LogType.Error, $"No room with id: {roomBound.BoundedRoomId}. Cause by: {entityRef.EntityId}. Delete reference");
                    context.Manager.RemoveEntityComponent<RoomBoundedComponent>(entityRef.EntityId);
                    continue;
                }

                var roomLU = room.Position;
                var roomRD = room.Position + room.Size;

                var entLU = pos.Position;
                var entRD = pos.Position + size.Size;

                if (entLU.X < roomLU.X)
                    pos.Position.X = roomLU.X;
                else if (roomRD.X < entRD.X)
                    pos.Position.X = roomRD.X;

                if (entLU.Y < roomLU.Y)
                    pos.Position.Y = roomLU.Y;
                else if (roomRD.Y < entRD.Y)
                    pos.Position.Y = roomRD.Y;
            }
        }
    }
}

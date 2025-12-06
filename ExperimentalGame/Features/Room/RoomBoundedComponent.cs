using AbsoluteEngine.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Room
{
    public class RoomBoundedComponent(EntityId entityId) : IEntityComponent<BaseRoomComponent>
    {
        public EntityId BoundedRoomId { get; } = entityId;
    }
}

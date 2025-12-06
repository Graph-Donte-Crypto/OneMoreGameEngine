using AbsoluteEngine.Core.Entity;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Room
{

    [Flags]
    public enum DoorArrangementEnum
    {
        None = 0,
        Left = 1, 
        Top = 2,
        Right = 4,
        Bottom = 8,
        All = Left | Top | Right | Bottom,
    }

    /// <summary>
    /// Size and doors
    /// </summary>
    public class BaseRoomComponent(Vector2f Position, Vector2f Size, DoorArrangementEnum doorArrangementEnum) : IEntityComponent<BaseRoomComponent>
    {
        public Vector2f Position = Position;
        public Vector2f Size = Size;
        public DoorArrangementEnum DoorArrangement = doorArrangementEnum;
    }
}

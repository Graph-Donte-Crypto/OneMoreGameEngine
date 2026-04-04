using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Event.V2;
using SFML.System;

namespace ExperimentalGame.Actions
{
    public class TargetEvent : IEvent<TargetEvent>
    {
        public required EntityId SourceEntityId { get; set; }
        public required Vector2f InGamePosition { get; set; }
    }
}

using AbsoluteEngine.Core.Action;
using SFML.System;

namespace ExperimentalGame.Actions
{
    public class TargetAction : IAction<TargetAction>
    {
        public Vector2f InGamePosition { get; set; }
    }
}

using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Actions;
using ExperimentalGame.Features.Physic;

namespace ExperimentalGame.Features.AI
{
    public class AIInputToActionMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            var pos = context.Should<HasAITargetComponent>().QueryComponent<PositionComponent>().ToArray();

            foreach (var entityId in context.Should<HasAIControlComponent>())
            {
                foreach (var targetPos in pos)
                {
                    context.AddEvent(new TargetEvent
                    {
                        InGamePosition = targetPos.Position,
                        SourceEntityId = entityId,
                    }, [entityId]);
                }
            }
        }
    }
}

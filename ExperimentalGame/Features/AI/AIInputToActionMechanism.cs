using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;
using ExperimentalGame.Actions;
using ExperimentalGame.Components;
using ExperimentalGame.Features.Physic;

namespace ExperimentalGame.Features.AI
{
    public class AIInputToActionMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            var pos = context.Should<HasAITargetComponent>().Query<PositionComponent>().Select(x => x.c1).ToArray();

            foreach (var entityId in context.Should<HasAIControlComponent, HasActionQueueComponent>().Query().ToArray())
            {
                foreach (var targetPos in pos)
                {
                    context.AddEntityAction(entityId, new TargetAction { InGamePosition = targetPos.Position });
                }
            }
        }
    }
}

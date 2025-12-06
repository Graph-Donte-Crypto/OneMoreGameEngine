using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.Physic
{
    public class PositionTurnChangeMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, turnChange, pos) in context.View.Query<PositionTurnChangeComponent, PositionComponent>())
            {
                pos.Position += turnChange.Change;
                turnChange.Change = (0, 0);
            }

        }
    }
}

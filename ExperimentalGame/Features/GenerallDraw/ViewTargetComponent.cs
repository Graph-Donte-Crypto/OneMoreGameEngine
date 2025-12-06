using AbsoluteEngine.Core.Entity;

namespace ExperimentalGame.Features.Draw
{
    public class ViewTargetComponent(float weight) : IEntityComponent<ViewTargetComponent>
    {
        public float Weight = weight;
    }
}

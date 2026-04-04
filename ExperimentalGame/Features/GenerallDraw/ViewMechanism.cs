using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.Physic;
using SFML.System;
using System.Text;

namespace ExperimentalGame.Features.Draw
{
    public class ViewMechanism(Func<Renderer?> renderer) : IMechanism
    {
        private readonly Func<Renderer?> Renderer = renderer;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = Renderer();
            if (renderer is null)
                return;

            float totalWeight = 0;
            Vector2f vector = (0, 0);
            foreach (var (_, viewTarget, pos) in context.Query<ViewTargetComponent, PositionComponent>())
            {
                totalWeight += viewTarget.Weight;
                vector += pos.Position * viewTarget.Weight;
            }
            if (totalWeight > 0)
            {
                vector /= totalWeight;
                var view = renderer.Target.GetView();
                view.Center = view.Center + (vector - view.Center) / 8;
                renderer.Target.SetView(view);
            }
        }
    }
}

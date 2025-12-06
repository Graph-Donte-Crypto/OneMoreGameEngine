using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.Physic;
using SFML.Graphics;
using SFML.System;
using System.Text;

namespace ExperimentalGame.Features.Draw
{
    public class DrawDebugInformationMechanism(
        Func<Renderer?> renderer,
        Func<MeasureMechanismCasing> measureExecutor,
        Func<Font> defaultFont
    ) : IMechanism
    {
        private readonly Func<Renderer?> Renderer = renderer;
        private readonly Func<MeasureMechanismCasing> MeasureExecutor = measureExecutor;
        private readonly Func<Font> DefaultFont = defaultFont;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = Renderer();
            if (renderer is not null)
            {
                var executor = MeasureExecutor();
                var font = DefaultFont();
                var str = string.Join(Environment.NewLine, executor.Measures.OrderByDescending(x => x.SlidingMean).Select(x => x.ToString()));
                
                var obj = new Text(str, font, 14)
                {
                    Position = renderer.Target.MapPixelToCoords(new Vector2i (0, 0)),
                };
                renderer.Target.Draw(obj);
            }
        }
    }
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
            foreach (var (_, viewTarget, pos) in context.View.Query<ViewTargetComponent, PositionComponent>())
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

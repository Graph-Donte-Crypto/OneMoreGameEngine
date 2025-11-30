using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;
using ExperimentalGame.Features.Draw;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Other;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;
using SFML.System;

namespace ExperimentalGame.Features.Health
{
    public class HealthDisplayMechanism(
        Func<Renderer?> renderer,
        Func<IRealtimeDebugger?> debugger) : IMechanism
    {
        public Func<Renderer?> Renderer = renderer;
        private readonly Func<IRealtimeDebugger?> Debugger = debugger;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = Renderer();
            var debugger = Debugger();
            if (renderer is null)
                return;

            foreach (var (_, health, pos, size) in context.Query<HealthComponent, PositionComponent, SizeComponent>())
            {
                if (health.Health <= 0)
                    continue;

                var p10h = size.Size.Y * 0.1f;
                var p20h = p10h * 2;

                var halfSize = size.Size / 2f;

                var lu = new Vector2f(pos.Position.X, pos.Position.Y - p10h - p20h) - halfSize;
                var rd = new Vector2f(pos.Position.X + size.Size.X, pos.Position.Y - p10h) - halfSize;

                using var d0 = debugger?.Draw(target =>
                {
                    var vertices = DrawHelper.GetRectangeVerticesForLineStrip(lu, rd, Color.Magenta);
                    target.Draw(vertices, PrimitiveType.LineStrip);

                    var v2 = DrawHelper.GetRectangeVerticesForLineStrip(pos.Position, pos.Position + size.Size, Color.Cyan);
                    target.Draw(v2, PrimitiveType.LineStrip);
                });

                var vertices = DrawHelper.GetRectangeVerticesForLineStrip(lu, rd, Color.White);
                renderer.Target.Draw(vertices, PrimitiveType.LineStrip);

                debugger?.Point();

                var pHealth = AnimationLogic.Animate(health.Health.OldValue, health.Health.Value, HealthComponent.HealthAnimationTransform, AnimationLogic.Step(health.Time, HealthComponent.AnimationTime, context.CurrentTime));
                var perc = (float)pHealth / health.MaxHealth;
                rd = new Vector2f(pos.Position.X + size.Size.X * perc, pos.Position.Y - p10h) - halfSize;

                var color = DrawHelper.FromTo(Color.Red, Color.Green, pHealth);

                vertices = DrawHelper.GetRectangeVertices(lu, rd, color);
                renderer.Target.Draw(vertices, PrimitiveType.TriangleFan);
            }
        }
    }
}

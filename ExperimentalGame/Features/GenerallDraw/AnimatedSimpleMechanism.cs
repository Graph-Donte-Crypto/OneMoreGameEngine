using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Other;
using SFML.Graphics;
using SFML.System;
using SFML.Base.Transforms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Draw
{

    public class Renderer   
    {
        public required RenderTarget Target { get; init; }
        public required RenderStates RenderStates { get; set; }
    }

    public static class Val2
    {
        public static Val2<T> From<T>(T x) => new(x, x);
    }
    public record struct Val2<T>(T OldValue, T Value)
    {
        public static implicit operator Val2<T>(T x) => Val2.From(x);
        public static implicit operator T(Val2<T> x) => x.Value;
        public Val2<T> New(T x) => new() { Value = x, OldValue = Value};
    }
    public class AnimatedSimpleComponent(TimeSpan duration, ITransform? transform = null) : IEntityComponent<AnimatedSimpleComponent>
    {
        public Val2<Vector2f> Pos;
        public Val2<Vector2f> Size;
        public TimeSpan TimeStart = TimeSpan.Zero;
        public TimeSpan Duration = duration;
        public ITransform Transform = transform ?? Transforms.From(Transforms.Linear);
    }

    public readonly record struct Vector2F(Vector2f V)
        : IAnimatable<Vector2F>
    {
        public static Vector2F operator +(Vector2F left, Vector2F right)
            => left.V + right.V;

        public static Vector2F operator -(Vector2F left, Vector2F right)
            => left.V - right.V;

        public static Vector2F operator *(Vector2F left, double right)
            => left.V * (float)right;

        public static implicit operator Vector2F(Vector2f vec) => new(vec);
    }
    public class AnimatedSimpleSupportMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, pos, size, anim) in context.Query<PositionComponent, SizeComponent, AnimatedSimpleComponent>())
            {
                if (anim.Pos.Value != pos.Position || anim.Size.Value != size.Size)
                {
                    var step = AnimationLogic.Step(anim.TimeStart, anim.Duration, context.CurrentTime);

                    anim.Pos = new(AnimationLogic.Animate(anim.Pos, anim.Pos, anim.Transform, step), pos.Position);
                    anim.Size = new(AnimationLogic.Animate(anim.Size, anim.Size, anim.Transform, step), size.Size);

                    anim.TimeStart = context.CurrentTime;
                }
            }
        }
    }

    public class AnimatedSimpleMechanism(Func<Renderer?> renderTarget) : IMechanism
    {
        public Func<Renderer?> renderer = renderTarget;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = this.renderer();
            if (renderer is null)
                return;

            foreach (var (_, anim) in context.Query<AnimatedSimpleComponent>())
            {
                var step = AnimationLogic.Step(anim.TimeStart, anim.Duration, context.CurrentTime);

                var pos = AnimationLogic.Animate(anim.Pos, anim.Pos, anim.Transform, step);
                var size = AnimationLogic.Animate(anim.Size, anim.Size, anim.Transform, step);

                var rd = (pos + size / 2);
                var lu = (pos - size / 2);
                Vertex[] vertices = [
                    new Vertex {Color = Color.Yellow, Position = lu},
                        new Vertex {Color = Color.Yellow, Position = new SFML.System.Vector2f(rd.X, lu.Y)},
                        new Vertex {Color = Color.Yellow, Position = rd},
                        new Vertex {Color = Color.Yellow, Position = new SFML.System.Vector2f(lu.X, rd.Y)},
                        new Vertex {Color = Color.Yellow, Position = lu}
                ];

                //var temp = new RenderTexture(800, 600);
                renderer.Target.Draw(vertices, PrimitiveType.LineStrip, renderer.RenderStates);
            }
        }
    }
}

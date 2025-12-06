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
using AbsoluteEngine.Presets.Animation;
using AbsoluteEngine.Presets;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;

namespace ExperimentalGame.Features.Draw
{

    
    public class AnimatedSimpleComponent(TimeSpan duration, ITransform? transform = null) : IEntityComponent<AnimatedSimpleComponent>
    {
        public PNValue<Vector2f> Pos;
        public PNValue<Vector2f> Size;
        public TimeSpan TimeStart = TimeSpan.Zero;
        public TimeSpan Duration = duration;
        public ITransform Transform = transform ?? Transforms.From(Transforms.Linear);
    }

    
    public class AnimatedSimpleSupportMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, pos, size, anim) in context.Query<PositionComponent, SizeComponent, AnimatedSimpleComponent>())
            {
                if (anim.Pos.Next != pos.Position || anim.Size.Next != size.Size)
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

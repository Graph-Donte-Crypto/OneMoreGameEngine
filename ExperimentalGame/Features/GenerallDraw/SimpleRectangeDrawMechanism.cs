using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.Physic;
using SFML.Base;
using SFML.Graphics;

namespace ExperimentalGame.Features.Draw
{
    public class SimpleRectangeDrawMechanism(Func<Renderer?> renderer) : IMechanism
    {
        private readonly Func<Renderer?> Renderer = renderer;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = Renderer();
            if (renderer is null)
                return;

            foreach (var (entity, pos, size) in context.View.Query<PositionComponent, SizeComponent>())
            {
                var rd = (pos.Position + size.Size / 2);
                var lu = (pos.Position - size.Size / 2);

                //Vertex[] vertices = [
                //    new Vertex {Color = Color.White, Position = lu},
                //        new Vertex {Color = Color.White, Position = new SFML.System.Vector2f(rd.X, lu.Y)},
                //        new Vertex {Color = Color.White, Position = rd},
                //        new Vertex {Color = Color.White, Position = new SFML.System.Vector2f(lu.X, rd.Y)},
                //        new Vertex {Color = Color.White, Position = lu}
                //];

                Vertex[] vertices = DrawHelper.GetRectangeVerticesForLineStrip(lu, rd, Color.White);

                //var temp = new RenderTexture(800, 600);
                renderer.Target.Draw(vertices, PrimitiveType.LineStrip, renderer.RenderStates);

                //temp.Display();
                //var sprite = new Sprite(temp.Texture);

                //target.Draw(sprite);
            }
        }
    }
}

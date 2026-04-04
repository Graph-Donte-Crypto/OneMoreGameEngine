using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;
using ExperimentalGame.Features.Physic.AABBTree;
using ExperimentalGame.Features.Physic.AlfaZeroTree;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;

namespace ExperimentalGame.Features.Draw
{
    public class AZTreeDrawMechanism(
        Func<AZTreeStorage?> AZTree,
        Func<IRealtimeDebugger?> Debugger
    ) : IMechanism
    {
        //public Func<Renderer?> Renderer { get; } = Renderer;
        public Func<AZTreeStorage?> AZTree { get; } = AZTree;
        public Func<IRealtimeDebugger?> Debugger { get; } = Debugger;

        public void Iterate(IMechanismIterationContext context)
        {
            /*
            var renderer = Renderer();
            if (renderer is null)
                return;
            */
            var tree = AZTree();
            if (tree is null)
                return;

            var debugger = Debugger();
            List<IDisposable> toDelete = [];
            foreach (var node in tree.AZTree.RootNode.AllChilds())
            {
                var aabb = node.Bounding;
                Vertex[] vertices = DrawHelper.GetRectangeVerticesForLineStrip(aabb.LU, aabb.RD, Color.Green);

                //var temp = new RenderTexture(800, 600);
                var a = debugger?.Draw((target) =>
                {
                    target.Draw(vertices, PrimitiveType.LineStrip);
                });
                if (a is not null)
                    toDelete.Add(a);
                
                //debugger?.Point();

                a = debugger?.Draw((target) =>
                {
                    var center = aabb.Center();

                    foreach (var value in node.Values)
                    {
                        Vertex[] vertices = DrawHelper.GetRectangeVerticesForLineStrip(value.AABB.LU, value.AABB.RD, C.ColorRG02);
                        target.Draw(vertices, PrimitiveType.LineStrip);
                        if (!context.TryGetEntityComponent<PositionComponent>(value.Value, out var pos))
                            continue;
                        target.Draw([new Vertex(pos.Position, C.ColorRB08), new Vertex(center, C.ColorGB08)], PrimitiveType.Lines);
                    }
                });
                if (a is not null)
                    toDelete.Add(a);

                //renderer.Target.;

                //debugger?.Point();
            }

            debugger?.Point();

            toDelete.ForEach(x => x.Dispose());
        }
    }
}

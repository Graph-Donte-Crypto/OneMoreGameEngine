using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Features.Physic;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;
using SFML.System;
using System.Diagnostics.CodeAnalysis;

namespace ExperimentalGame.Features.Weapon
{
    
         
    public class DiesOnProjectileHitMechanism(Func<IRealtimeDebugger?> debugger) : IMechanism
    {
        public Func<IRealtimeDebugger?> Debugger { get; } = debugger;

        public bool IsCollision(PositionComponent pos1, SizeComponent size1, PositionComponent pos2, SizeComponent size2)
        {
            var debugger = Debugger();

            var leftUp = pos2.Position - (size1.Size / 2) - (size2.Size / 2);
            var rightDown = pos2.Position + (size1.Size / 2) + size2.Size / 2;
            var point = pos1.Position;

            var clu = leftUp;
            var crd = rightDown;

            using var d1 = debugger?.Draw(target =>
            {
                var (lu, rd) = DrawHelper.GetRectangePoints(pos1.Position, size1.Size);
                var c1 = DrawHelper.GetRectangeVerticesForLineStrip(lu, rd, C.ColorGB02);
                target.Draw(c1, PrimitiveType.LineStrip);
            });
            debugger?.Point();

            using var d2 = debugger?.Draw(target =>
            {
                var (lu, rd) = DrawHelper.GetRectangePoints(pos2.Position, size2.Size);
                var c2 = DrawHelper.GetRectangeVerticesForLineStrip(lu, rd, C.ColorRB02);
                target.Draw(c2, PrimitiveType.LineStrip);
            });
            debugger?.Point();

            using var d3 = debugger?.Draw(target => { 
                var c3 = DrawHelper.GetRectangeVerticesForLineStrip(clu, crd, C.ColorRG02);
                target.Draw(c3, PrimitiveType.LineStrip);
            });
            debugger?.Point();

            using var d4 = debugger?.Draw(target => {
                var c4 = DrawHelper.GetRectangeVertices(point + (2, 2), point - (2, 2), C.ColorGB06);
                target.Draw(c4, PrimitiveType.TriangleStrip);
            });
            debugger?.Point();

            return point.X > clu.X && point.Y > clu.Y && point.X < crd.X && point.Y < crd.Y;
        }
        public void Iterate(IMechanismIterationContext context)
        {
            var projectiles = context.Should<IsProjectileComponent>()
                .Query<PositionComponent, SizeComponent, GroupComponent>().Select(x => (x.entity, pos: x.c1, size: x.c2, group: x.c3))
                .ToList();
            int a = 0;
            foreach (var (entity, pos, size, group) in context.Should<IsDiesOnProjectileHitComponent>().Query<PositionComponent, SizeComponent, GroupComponent>())
            {
                foreach (var projectile in projectiles) {
                    a++;
                    if (group.GroupName != projectile.group.GroupName && IsCollision(pos, size, projectile.pos, projectile.size))
                    {
                        context.RemoveEntity(entity.EntityId);
                        context.RemoveEntity(projectile.entity.EntityId);
                        projectiles.Remove(projectile);
                        break;
                    }
                }
            }
            int b = a;

        }

    }

}
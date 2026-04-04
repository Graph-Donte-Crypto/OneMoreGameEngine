using SFML.System;
using System.Diagnostics.CodeAnalysis;

namespace SFML.Base.Math
{
    public static class Collision
    {
        public static (float nearestParam, float farthestParam)? IntersectLineEQWithAABB(LineEQ el, AABB c)
        {
            float minx = float.MinValue, miny = float.MinValue, maxx = float.MaxValue, maxy = float.MaxValue;
            if (el.Vector.X > 0)
            {
                minx = (c.LU.X - el.Point.X) / el.Vector.X;
                maxx = (c.RD.X - el.Point.X) / el.Vector.X;
            }
            else if (el.Vector.X < 0)
            {
                maxx = (c.LU.X - el.Point.X) / el.Vector.X;
                minx = (c.RD.X - el.Point.X) / el.Vector.X;
            }
            else if (el.Point.X < c.LU.X || c.RD.X < el.Point.X)
                return null;

            if (el.Vector.Y > 0)
            {
                miny = (c.LU.Y - el.Point.Y) / el.Vector.Y;
                maxy = (c.RD.Y - el.Point.Y) / el.Vector.Y;
            }
            else if(el.Vector.Y < 0)
            {
                maxy = (c.LU.Y - el.Point.Y) / el.Vector.Y;
                miny = (c.RD.Y - el.Point.Y) / el.Vector.Y;
            }
            else if (c.LU.Y > el.Point.Y || c.RD.Y < el.Point.Y)
                return null;

            float min = MathF.Max(minx, miny);
            float max = MathF.Min(maxx, maxy);

            if (min > max)
                return null;
            else
                return (min, max);
        }

        public static bool IsCollision(CollisionEntity a, CollisionEntity b, out Vector2f collisionPoint, out float pointParam)
        {
            var eq = LineEQ.FromPoints(a.LU, a.LU + a.Delta - b.Delta);
            var aabb = new AABB(b.LU - a.Size, b.LU + b.Size);
            var intersect = IntersectLineEQWithAABB(eq, aabb);
            
            if (intersect == null)
            {
                collisionPoint = default;
                pointParam = default;
                return false;
            }
            else
            {
                collisionPoint = eq.PointOnParam(intersect.Value.nearestParam);
                pointParam = intersect.Value.nearestParam;
                return true;
            }
        }
    }
}

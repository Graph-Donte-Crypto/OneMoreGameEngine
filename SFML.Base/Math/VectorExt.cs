using SFML.Graphics;
using SFML.System;
using System.Runtime.CompilerServices;

namespace SFML.Base.Math
{
    public static class VectorExt
    {
        public static bool MoreThan(this Vector2f a, Vector2f b) => a.X > b.X && a.Y > b.Y;
        public static bool LessThan(this Vector2f a, Vector2f b) => a.X < b.X && a.Y < b.Y;
        public static float Dot(this Vector2f v, Vector2f o) => v.X * o.X + v.Y * o.Y;
        public static float SqrMag(this Vector2f v) => v.Dot(v);
        public static float Mag(this Vector2f v) => MathF.Sqrt(v.SqrMag());
        public static Vector2f Normalize(this Vector2f v)
        {
            var mag = v.Mag();
            if (mag > float.Epsilon)
                return (v.X / mag, v.Y / mag);
            else
                return (0, 0);
        }

        public static Vertex AsVertex(this Vector2f v, Color color) => new(v, color); 

        public static Vector2f Rotate(this Vector2f f, float angle)
        {
            var rad = angle * MathF.PI / 180;
            var (sin, cos) = MathF.SinCos(rad);
            return new Vector2f(
                f.X * cos - f.Y * sin,
                f.X * sin + f.Y * cos
            );
        }
    }
}

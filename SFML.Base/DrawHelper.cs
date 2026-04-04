using SFML.Base.Math;
using SFML.Base.RealtimeDebug;
using SFML.Graphics;
using SFML.System;
using System.Numerics;
using System.Reflection;
using System.Security.Cryptography;

namespace SFML.Base
{
    public struct CollisionEntity
    {
        public Vector2f LU;
        public Vector2f Size;
        public Vector2f Delta;
    }
    public static class DrawHelper
    {

        public static (Vector2f ru, Vector2f ld) GetRectangeOtherPoints(Vector2f lu, Vector2f rd)
        {
            return (new Vector2f(rd.X, lu.Y), new Vector2f(lu.X, rd.Y));
        }

        public static (Vector2f lu, Vector2f rd) GetRectangePoints(Vector2f pos, Vector2f size)
        {
            var half = size / 2;
            return (pos - half, pos + half);
        }

        public static Vertex[] GetRectangeVerticesForLineStrip(Vector2f lu, Vector2f rd, Color color)
        {
            var (ru, ld) = GetRectangeOtherPoints(lu, rd);
            return [
                lu.AsVertex(color),
                ru.AsVertex(color),
                rd.AsVertex(color),
                ld.AsVertex(color),
                lu.AsVertex(color)
            ];
        }

        public static Vertex[] GetRectangeVertices(Vector2f lu, Vector2f rd, Color color)
        {
            var (ru, ld) = GetRectangeOtherPoints(lu, rd);
            return [
                lu.AsVertex(color),
                ru.AsVertex(color),
                rd.AsVertex(color),
                ld.AsVertex(color)
            ];
        }

        public static Vector2f FromTo(Vector2f from, Vector2f to, float p)
            => from + (to - from) * p;
        public static Color FromTo(Color from, Color to, float p)
            => new Color((byte)FromTo(from.R, to.R, p), (byte)FromTo(from.G, to.G, p), (byte)FromTo(from.B, to.B, p), (byte)FromTo(from.A, to.A, p));

        public static int FromTo(int from, int to, float p)
            => from + (int)( (to - from) * p);
    }
}

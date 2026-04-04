using SFML.System;

namespace SFML.Base.Math
{
    public record struct LineEQ(Vector2f Point, Vector2f Vector)
    {
        public readonly override string ToString() => $"{Point} + X * {Vector}";
        public static LineEQ FromPoints(Vector2f a, Vector2f b) => new(a, (b - a).Normalize());
        public readonly Vector2f PointOnParam(float t) => Point + t * Vector;
        public readonly Vector2f Project(Vector2f point) => PointOnParam(Vector.Dot(point - Point));
        public readonly Vector2f Opposite(Vector2f point) => Project(point) * 2 - point;
    }
}

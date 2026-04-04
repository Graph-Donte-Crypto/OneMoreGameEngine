using SFML.System;
using System.Threading.Channels;

namespace SFML.Base.Math
{
    public record struct AABB(Vector2f LU, Vector2f RD) 
        //: IAdditionOperators<AABB, Vector2f, AABB>
        //, ISubtractionOperators<AABB, Vector2f, AABB>
        //, IMultiplyOperators<AABB, float, AABB>
    {

        public readonly Vector2f LD() => new(LU.X, RD.Y);
        public readonly Vector2f RU() => new(RD.X, LU.Y);

        public static AABB From(AABB a, AABB b)
        {
            return new AABB(
                new Vector2f(MathF.Min(a.LU.X, b.LU.X), MathF.Min(a.LU.Y, b.LU.Y)),
                new Vector2f(MathF.Max(a.RD.X, b.RD.X), MathF.Max(a.RD.Y, b.RD.Y))
            );
        }
        public static AABB FromPoints(Vector2f v1, Vector2f v2)
        {
            var (x1, x2) = v1.X < v2.X 
                ? (v1.X, v2.X) 
                : (v2.X, v1.X);
            var (y1, y2) = v1.Y < v2.Y
                ? (v1.Y, v2.Y)
                : (v2.Y, v1.Y);
            return new AABB(
                new Vector2f(x1, y1),
                new Vector2f(x2, y2)
            );
        }
        public static AABB FromCenterAndSize(Vector2f center, Vector2f size)
        {
            var half = size / 2;
            return new AABB(center - half, center + half);
        }
        public override readonly string ToString() => $"LU: {LU}; RD: {RD}";
        public readonly Vector2f Center() => (LU + RD) / 2;
        public readonly Vector2f Size() => LU - RD;
        public readonly bool IsIn(Vector2f point) => LU.LessThan(point) && point.LessThan(RD);
        public readonly bool IsIn(AABB aabb) => IsIn(this, aabb);
        public static bool IsIn(AABB small, AABB big)
            => big.LU.LessThan(small.LU) && small.RD.LessThan(big.RD);
        public readonly bool Overlaps(AABB aabb) => Overlaps(this, aabb);
        public static bool Overlaps(AABB aabb1, AABB aabb2)
        {
            return new AABB(aabb2.LU - aabb1.Size(), aabb2.RD).IsIn(aabb1.LU);
        }
        public static AABB operator +(AABB left, Vector2f right) => new(left.LU + right, left.RD + right);
        public static AABB operator -(AABB left, Vector2f right) => new(left.LU - right, left.RD - right);
        public static AABB operator *(AABB left, float right) => new(left.LU * right, left.RD * right);
    }
}

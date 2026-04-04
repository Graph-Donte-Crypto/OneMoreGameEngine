using SFML.System;

namespace SFML.Base.Math
{
    public readonly struct HyperplaneEQ(Vector2f Ort, float C)
    {
        public static HyperplaneEQ FromPointAndOrt(Vector2f point, Vector2f ort) => new(ort, -point.Dot(ort));
        public readonly float ValueIn(Vector2f point) => C + point.Dot(Ort);
        public readonly Vector2f Project(Vector2f point) => point - Ort * (ValueIn(point) / Ort.SqrMag());
    }
}

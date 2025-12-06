using SFML.System;

namespace AbsoluteEngine.Presets.Animation.Impls
{
    public class Vector2fAnimationImpl : ITypeAnimationImpl<Vector2f, Vector2fAnimationImpl>
    {
        public static Vector2f Add(Vector2f left, Vector2f right) => left + right;
        public static Vector2f Mul(Vector2f left, double value) => left * (float)value;
        public static Vector2f Sub(Vector2f left, Vector2f right) => left - right;
    }
}

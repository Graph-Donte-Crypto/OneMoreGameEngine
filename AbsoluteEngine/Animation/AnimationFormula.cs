using AbsoluteEngine.Presets.Animation.Impls;
using SFML.Base.Transforms;
using SFML.System;
using System.Numerics;

namespace AbsoluteEngine.Presets.Animation
{
    public delegate T AnimationFormula<T>(T start, T end, ITransform transform, double step);
    public static class AnimationFormula
    {
        public static AnimationFormula<T> Default<T>() where T
                : ISubtractionOperators<T, T, T>
                , IMultiplyOperators<T, double, T>
                , IAdditionOperators<T, T, T>
            => ITypeAnimationImpl<T, DefaultAnimationImpl<T>>.Formula;

        public static AnimationFormula<int> Int => ITypeAnimationImpl<int, IntAnimationImpl>.Formula;
        public static AnimationFormula<Vector2f> Vector2f => ITypeAnimationImpl<Vector2f, Vector2fAnimationImpl>.Formula;
        public static AnimationFormula<T> From<T>(Func<T, T, T> sub, Func<T, double, T> mult, Func<T, T, T> add)
            => (start, end, transform, step) => add(start, mult(sub(end, start), transform.Apply(step)));
    }
}

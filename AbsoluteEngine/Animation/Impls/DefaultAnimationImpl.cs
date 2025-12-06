using System.Numerics;

namespace AbsoluteEngine.Presets.Animation.Impls
{
    public class DefaultAnimationImpl<T> : ITypeAnimationImpl<T, DefaultAnimationImpl<T>>
        where T
                : ISubtractionOperators<T, T, T>
                , IMultiplyOperators<T, double, T>
                , IAdditionOperators<T, T, T>
    {
        public static T Add(T left, T right) => left + right;
        public static T Mul(T left, double value) => left * value;
        public static T Sub(T left, T right) => left - right;
    }
}

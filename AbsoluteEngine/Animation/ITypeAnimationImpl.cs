using SFML.Base.Transforms;
using SFML.Graphics;

namespace AbsoluteEngine.Presets.Animation
{
    public interface ITypeAnimationImpl<T, TSelf>
        where TSelf : ITypeAnimationImpl<T, TSelf>
    {
        abstract static T Add(T left, T right);
        abstract static T Mul(T left, double value);
        abstract static T Sub(T left, T right);

        static readonly AnimationFormula<T> Formula = static (start, end, transform, step) 
                => TSelf.Add(start, TSelf.Mul(TSelf.Sub(end, start), transform.Apply(step)));
    }
}

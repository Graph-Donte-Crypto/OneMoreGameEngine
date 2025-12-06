using SFML.Base.Transforms;
using SFML.System;
using System.Numerics;

namespace AbsoluteEngine.Presets.Animation
{
    public static class AnimationLogic
    {
        public static double Step(TimeSpan beginTime, TimeSpan duration, TimeSpan currentTime)
        {
            return (currentTime - beginTime) / duration;
        }
        public static T Animate<T>(T start, T end, ITransform transform, TimeSpan beginTime, TimeSpan duration, TimeSpan currentTime)
            where T
                : ISubtractionOperators<T, T, T>
                , IMultiplyOperators<T, double, T>
                , IAdditionOperators<T, T, T>
        {
            var step = Step(beginTime, duration, currentTime);
            return Animate(start, end, transform, step);
        }

        public static int Animate(int start, int end, ITransform transform, double step)
            => Animate(start, end, transform, step, AnimationFormula.Int);

        public static Vector2f Animate(Vector2f start, Vector2f end, ITransform transform, double step)
            => Animate(start, end, transform, step, AnimationFormula.Vector2f);
        public static T Animate<T>(T start, T end, ITransform transform, double step)
            where T
                : ISubtractionOperators<T, T, T>
                , IMultiplyOperators<T, double, T>
                , IAdditionOperators<T, T, T>
            => Animate(start, end, transform, step, AnimationFormula.Default<T>());

        public static T Animate<T>(T start, T end, ITransform transform, double step, AnimationFormula<T> formula)
        {
            return step switch
            {
                >= 1 => end,
                <= 0 => start,
                _ => formula(start, end, transform, step)
            };
        }

        
    }
}

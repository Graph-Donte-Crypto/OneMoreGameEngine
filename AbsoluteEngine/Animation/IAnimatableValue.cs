using SFML.Base.Transforms;
using SFML.System;
using System.Numerics;

namespace AbsoluteEngine.Presets.Animation
{

    public interface IAnimatedValue<T, TImpl>
        where TImpl : ITypeAnimationImpl<T, TImpl>
    {
        public T Real();
        public T Animated(TimeSpan currentTime);
        public void Set(T val, TimeSpan timeSpan);
    }

    public struct AnimatedValueContainer<T, TImpl>(T value, TimeSpan time)
         where TImpl : ITypeAnimationImpl<T, TImpl>
    {
        public TimeSpan Time = time;
        public PNValue<T> Values = value;
        public readonly T Real() => Values.Next;

        public readonly T Animated(TimeSpan currentTime, ITransform transform, TimeSpan animationTime)
            => AnimationLogic.Animate(
                Values.Prev,
                Values.Next,
                transform,
                AnimationLogic.Step(Time, animationTime, currentTime),
                ITypeAnimationImpl<T, TImpl>.Formula
            );

        public void Set(T val, TimeSpan time)
        {
            Values = Values.WithNext(val);
            Time = time;
        }
    }

    public struct AnimatedValue<T, TImpl> : IAnimatedValue<T, TImpl>
         where TImpl : ITypeAnimationImpl<T, TImpl>
    {
        public required ITransform AnimationTransform;
        public required TimeSpan AnimationTime;
        public required AnimatedValueContainer<T, TImpl> ValueContainer;
        public readonly T Real() => ValueContainer.Real();
        public readonly T Animated(TimeSpan currentTime) => ValueContainer.Animated(currentTime, AnimationTransform, AnimationTime);
        public void Set(T val, TimeSpan time) => ValueContainer.Set(val, time);
    }
}

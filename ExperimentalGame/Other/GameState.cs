using AbsoluteEngine.Entity;
using AbsoluteEngine.Event.V1;
using ExperimentalGame.Features.Draw;
using SFML.Base;
using SFML.Base.RealtimeDebug;
using SFML.Base.Transforms;
using SFML.Graphics;
using SFML.System;
using System.Numerics;
using System.Runtime.CompilerServices;
using static ExperimentalGame.Other.AnimationLogic;

namespace ExperimentalGame.Other
{



    public interface IAnimatable<T>
        : IAdditionOperators<T, T, T>
        , IMultiplyOperators<T, double, T>
        , ISubtractionOperators<T, T, T>
        where T : struct, IAnimatable<T>
    {

    }

    public static class AnimationLogic
    {
        public static double Step(TimeSpan beginTime, TimeSpan duration, TimeSpan currentTime)
        {
            return ((currentTime - beginTime) / duration);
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

        public static int Animate(int start, int end, ITransform transform, double step) {
            return Animate(start, end, transform, step, AnimationFormula.Int);
        }

        public static Vector2f Animate(Vector2f start, Vector2f end, ITransform transform, double step)
            => Animate(new Vector2F(start), new Vector2F(end), transform, step).V;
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

    public delegate T AnimationFormula<T>(T start, T end, ITransform transform, double step);

    public static class AnimationFormula
    {
        public static AnimationFormula<T> Default<T>() where T
                : ISubtractionOperators<T, T, T>
                , IMultiplyOperators<T, double, T>
                , IAdditionOperators<T, T, T>
            => static (start, end, transform, step) => start + (end - start) * transform.Apply(step);

        public static readonly AnimationFormula<int> Int = static (start, end, transform, step) => start + (int)((end - start) * transform.Apply(step));
        public static AnimationFormula<T> From<T>(Func<T, T, T> sub, Func<T, double, T> mult, Func<T, T, T> add)
            => (start, end, transform, step) => add(start, mult(sub(end, start), transform.Apply(step)));
    }
    public class GameState
    {
        public ResourceManager ResourceManager { get; init; } = new();
        public required Renderer? Renderer { get; set; }
        public EventManager EventManager { get; init; } = new();
        public EntityManager EntityManager { get; init; } = new();
        public MousePosition Mouse { get; init; } = new();
        public InputEventKeeper Input { get; init; } = new();
        public ActionManager ActionManager { get; init; } = new();
        public IRealtimeDebuggerControl Debugger { get; init; } = NoRealtimeDebugger.Instance;
    }
}

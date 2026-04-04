using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using ExperimentalGame.Features.Physic;
using SFML.Graphics;
using SFML.System;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Numerics;

namespace ExperimentalGame.Features.Draw
{

    public static class DebugC
    {

    }
    public class DebugInformation
    {
        public interface IDebugValueHolder
        {
            public string AsString();
            public void Reset();
        }
        public interface IDebugValueHolder<T> : IDebugValueHolder
            where T : IAdditionOperators<T, T, T>
        {
            public T Value { get; set; }
        }
        public class DebugValueHolder<T>(T defaultValue) : IDebugValueHolder<T>
            where T : notnull, IAdditionOperators<T, T, T>
        {
            public T Value { get; set; } = defaultValue;
            public T Default = defaultValue;

            public override string ToString() => AsString();
            public string AsString()
                => Value.ToString() ?? "NULL";

            public void Reset()
                => Value = Default;
        }

        public void Set<T>(string name, T value, T defaultValue = default)
            where T : notnull, IAdditionOperators<T, T, T>
        {
            var counter = Counter(name, defaultValue);
            counter.Value = value;
        }
        public IDebugValueHolder<T> Counter<T>(string name, T defaultValue = default)
            where T : notnull, IAdditionOperators<T, T, T>
        {
            var counter = Counters.GetOrAdd(name, (_) => new DebugValueHolder<T>(defaultValue));
            if (counter is IDebugValueHolder<T> correntCounter)
                return correntCounter;
            else
                throw new Exception("Debug Counter Types Mismatch");
        }
        public ConcurrentDictionary<string, IDebugValueHolder> Counters { get; set; } = [];
        public void Reset()
        {
            foreach (var val in Counters.Values)
                val.Reset();
        }

        public int EntityCount { get => Counter(nameof(EntityCount), 0).Value; set => Counter(nameof(EntityCount), 0).Value = value; }
        public int PhysicEntityCount { get => Counter(nameof(PhysicEntityCount), 0).Value; set => Counter(nameof(PhysicEntityCount), 0).Value = value; }
        public int AABBResultsCount { get => Counter(nameof(AABBResultsCount), 0).Value; set => Counter(nameof(AABBResultsCount), 0).Value = value; }
        public int DirectCollisionChecksCount { get => Counter(nameof(DirectCollisionChecksCount), 0).Value; set => Counter(nameof(DirectCollisionChecksCount), 0).Value = value; }
        public int CollisionsCount { get => Counter(nameof(CollisionsCount), 0).Value; set => Counter(nameof(CollisionsCount), 0).Value = value; }
        public IEnumerable<string> GetStrings()
            => Counters.Select((pair) => $"{pair.Key}: {pair.Value}");
    }

    public class DebugInformationResetMechanism(
        Func<DebugInformation?> debugInformation
        ) : IMechanism
    {
        private readonly Func<DebugInformation?> DebugInformation = debugInformation;
        public void Iterate(IMechanismIterationContext context)
        {
            var debug = DebugInformation();
            if (debug != null)
            {
                debug.Reset();
                debug.EntityCount = context.Query().Count();
                debug.PhysicEntityCount = context.Should<SizeComponent, PositionComponent>().Query().Count();
            }
        }
    }

    public class DrawDebugInformationMechanism(
        Func<Renderer?> renderer,
        Func<DebugInformation?> debugInformation,
        Func<MeasureMechanismCasing> measureExecutor,
        Func<Font> defaultFont
    ) : IMechanism
    {
        private readonly Func<Renderer?> Renderer = renderer;
        private readonly Func<DebugInformation?> DebugInformation = debugInformation;
        private readonly Func<MeasureMechanismCasing> MeasureExecutor = measureExecutor;
        private readonly Func<Font> DefaultFont = defaultFont;

        public void Iterate(IMechanismIterationContext context)
        {
            var renderer = Renderer();
            if (renderer is not null)
            {
                var executor = MeasureExecutor();
                var font = DefaultFont();
                var str = string.Join(Environment.NewLine, executor.Measures.OrderByDescending(x => x.SlidingMean).Select(x => x.ToString()));

                var obj = new Text(str, font, 14)
                {
                    Position = renderer.Target.MapPixelToCoords(new Vector2i(0, 0)),
                };
                renderer.Target.Draw(obj);

                var debug = DebugInformation();
                if (debug is not null)
                {
                    //debug.Set("Phys / AABB", (float)debug.PhysicEntityCount / debug.AABBResultsCount);
                    //debug.Set("AABB / Direct", (float)debug.AABBResultsCount / debug.DirectCollisionChecksCount);

                    var str2 = string.Join(Environment.NewLine, debug.GetStrings());
                    var obj2 = new Text(str2, font, 14)
                    {
                        Position = renderer.Target.MapPixelToCoords(new Vector2i(600, 0))
                    };
                    renderer.Target.Draw(obj2);
                }
            }
        }
    }
}

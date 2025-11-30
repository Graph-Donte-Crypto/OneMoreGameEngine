using ConcurrentCollections;
using AbsoluteEngine.Action;
using AbsoluteEngine.Entity;
using System.Collections.Concurrent;

namespace ExperimentalGame.Components
{
    public class HasActionQueueComponent : IEntityComponent<HasActionQueueComponent> { }

    public class ActionQueueComponent2 : IEntityComponent<ActionQueueComponent2>
    {
        public interface IUHashSet
        {
            public void Clear();
        }
        public class UHashSet<T> : ConcurrentHashSet<T>, IUHashSet { }
        public ConcurrentDictionary<EntityActionTypeId, IUHashSet> Actions { get; } = [];

        public ConcurrentHashSet<T> Get<T>()
            where T : IEntityAction
        {
            if (!Actions.TryGetValue(T.EntityActionTypeId, out var actions))
            {
                actions = new UHashSet<T>();
                if (!Actions.TryAdd(T.EntityActionTypeId, actions) && !Actions.TryGetValue(T.EntityActionTypeId, out actions))
                    throw new Exception("Invariant violation: impossible state of concurrent dictionary");
            }
            return (ConcurrentHashSet<T>)actions;
        }
        public void Add<T>(T action) where T : IEntityAction
        {
            Get<T>().Add(action);
        }
        public void Clear()
        {
            foreach (var action in Actions.Values)
                action.Clear();
        }
    }
}

using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Event.V1;
using AbsoluteEngine.Core.Ext;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IEventQueue
    {
        public void AddEvent<T>(T e)
            where T : IEvent<T>;
        public IEnumerable<T> GetReadonlyEvents<T>()
            where T : IEvent<T>;

        public IEnumerable<T> GetExclusiveEvents<T>()
            where T : IEvent<T>;
    }
  
    internal class EventQueue : IEventQueue
    {
        public required List<IInternalEvent> ReadonlyEvents { get; set; }

        private List<IInternalEvent> ExclusiveEventStorage = null!;
        public required List<IInternalEvent> ExclusiveEvents { 
            get => ExclusiveEventStorage; 
            set => ExclusiveEventStorage = value; 
        }
        public void AddEvent<T>(T e)
            where T : IEvent<T>
        {
            ExclusiveEventStorage.Add(e);
            ReadonlyEvents.Add(e);
        }

        public IEnumerable<T> GetReadonlyEvents<T>()
            where T : IEvent<T>
            => ReadonlyEvents.Cast<T>();

        public IEnumerable<T> GetExclusiveEvents<T>()
             where T : IEvent<T>
        {
            List<IInternalEvent> localEventStorage = Interlocked.Exchange(ref ExclusiveEventStorage, []);
            return localEventStorage.Cast<T>();
        }
    }
    public class EventManager : IEventView, IEventManager
    {

        /*
        EventId -> N EntityId
        EventId -> 1 EventTypeId
        EventTypeId -> N EventId
        EventTypeId -> N EntityId
        EntityId -> N EventId
        EntityId -> N EventTypeId

        (EventId, EventTypeId) -> N EntityId
        (EventId, EntityId) -> 1 EventTypeId
        (EntityId, EventTypeId) -> N EventId

        //

        EventId -> N EntityId
        EntityId -> N EventId

        (EventId, EntityId) -> 1 EventTypeId

        ---

        EventId -> 1 EventTypeId
        EventTypeId -> N EventId

        (EventId, EventTypeId) -> N EntityId

        ---

        EventTypeId -> N EntityId
        EntityId -> N EventTypeId

        (EntityId, EventTypeId) -> N EventId

        */

        //bool - Exclusivly taked? 
        readonly MetaDictionary2<EventId, EntityId, bool> Events = new();
        readonly Dictionary<EventId, IInternalEvent> EventStorage = [];
        readonly Dictionary<EventTypeId, HashSet<EventId>> EventTypeIndex = [];

        //Dictionary<EventTypeId, HashSet<EntityId>> a5;
        //Dictionary<EntityId, HashSet<EventTypeId>> a6;


        public void Iteration()
        {
            Events.Clear();
            EventStorage.Clear();
            EventTypeIndex.Clear();
        }

        public EventId AddEvent<T>(T e, params EntityId[] entityIds) where T : IEvent<T>
        {
            var eventId = new EventId(Guid.NewGuid());
            EventTypeIndex.EnsureGet(T.EventTypeId).Add(eventId);
            EventStorage.Add(eventId, e);
            foreach (var entityId in entityIds)
                Events.Add(eventId, entityId, true);
            return eventId;
        }

        

        public IEnumerable<T> QueryEvents<T>() where T : IEvent<T>
        {
            if (!EventTypeIndex.TryGetValue(T.EventTypeId, out var eventIds))
                return [];
            return eventIds.Select(x => (T)EventStorage[x]);
        }

        public IEnumerable<T> QueryEventsByEntities<T>(params EntityId[] entities) where T : IEvent<T>
        {
            return Events.IndexPK2().QueryAnd(entities).Select(x => (T)EventStorage[x]);
        }

        /*
        public IEnumerable<EntityId> QueryEntities(params EventTypeId[] eventTypeIds)
        {
            if (eventTypeIds.Length == 0)
                return [];

            var subIndex = EventTypeIndex.Where(x => eventTypeIds.Contains(x.Key)).Select(x => x.Value).ToArray();

            if (subIndex.Length != eventTypeIds.Length)
                return [];
        }
        
        public IEnumerable<EventTypeId> QueryTypes(params EntityId[] entities)
        {
            throw new NotImplementedException();
        }
        */

        

    }
}

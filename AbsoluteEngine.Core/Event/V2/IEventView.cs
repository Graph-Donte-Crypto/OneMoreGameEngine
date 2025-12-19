using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IEventView
    {
        public IEnumerable<T> QueryEvents<T>()
            where T : IEvent<T>;

        public IEnumerable<T> QueryEventsByEntities<T>(params EntityId[] entities)
            where T : IEvent<T>;

        //public IEnumerable<EventTypeId> QueryTypes(params EntityId[] entities);
        //public IEnumerable<EntityId> QueryEntities(params EventTypeId[] eventTypeIds);

    }
}

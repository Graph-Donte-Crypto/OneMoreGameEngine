using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Event.V2
{
    public interface IEventManager
    {
        public EventId AddEvent<T>(T e, params EntityId[] entityIds)
            where T : IEvent<T>;

    }
}

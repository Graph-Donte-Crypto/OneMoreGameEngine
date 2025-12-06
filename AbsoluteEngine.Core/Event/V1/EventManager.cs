using ConcurrentCollections;
using AbsoluteEngine.Entity;
using System.Collections.Concurrent;

namespace AbsoluteEngine.Event.V1
{
    public interface IEventExclusivitySync
    {
        public bool TryExclusivelyTake(IEvent @event);
    }
    public interface IEventQueue
    {
        public void Enqueue(IEvent e);
    }

    public interface IEvent
    {
        public Guid EventId { get; set; }
    }
    public abstract class AEvent : IEvent
    {
        public Guid EventId { get; set; } = Guid.NewGuid();
    }

    public static class IEventExt
    {
        public static bool TryExclusiveTake(this IEvent ev, IEventExclusivitySync exclusivitySync)
            => exclusivitySync.TryExclusivelyTake(ev);
    }
    public class EventManager : IEventQueue, IEventExclusivitySync
    {
        public List<IEventProducer> Producers { get; } = [];
        public List<IEventConsumer> Consumers { get; } = [];

        protected ConcurrentBag<IEvent> eventStorage = [];
        public ConcurrentBag<IEvent> Events => eventStorage;
        //public ConcurrentHashSet<(Guid eventId, Guid consumerId)> ProcessHashSet { get; } = [];
        public ConcurrentHashSet<Guid> ExclusivelyTakedEvents { get; } = [];

        public void Iteration(IEntityView entityView, IEntityManager entityManager)
        {
            eventStorage ??= [];
            eventStorage.Clear();
            ExclusivelyTakedEvents.Clear();
            //ProcessHashSet.Clear();


            var eventProducerContext = new EventProducerContext(entityView, this);

            Parallel.ForEach(Producers, producer => producer.CreateEvents(eventProducerContext));

            var eventConsumerContext = new EventConsumerContext(entityView, entityManager, this, this);

            while (!Events.IsEmpty)
            {
                ConcurrentBag<IEvent> localEventStorage = Interlocked.Exchange(ref eventStorage, []);

                Parallel.ForEach(Consumers, consumer =>
                {
                    foreach (var @event in localEventStorage)
                    {
                        consumer.ProcessOneEvent(eventConsumerContext, @event);
                    }
                });

                localEventStorage.Clear();
            }

        }

        void IEventQueue.Enqueue(IEvent e) => Events.Add(e);

        bool IEventExclusivitySync.TryExclusivelyTake(IEvent @event)
            => ExclusivelyTakedEvents.Add(@event.EventId);
    }
}

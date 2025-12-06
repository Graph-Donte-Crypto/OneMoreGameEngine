using ConcurrentCollections;
using System.Collections.Concurrent;
using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Event.V1
{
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

    public class EventManager : IEventQueue
    {
        public List<IEventProducer> Producers { get; } = [];
        public List<IEventConsumer> Consumers { get; } = [];

        protected ConcurrentBag<IEvent> eventStorage = [];
        public ConcurrentBag<IEvent> Events => eventStorage;
        //public ConcurrentHashSet<(Guid eventId, Guid consumerId)> ProcessHashSet { get; } = [];

        public void Iteration(IEntityView entityView, IEntityManager entityManager)
        {
            eventStorage.Clear();

            var eventProducerContext = new EventProducerContext(entityView, this);

            Parallel.ForEach(Producers, producer => producer.CreateEvents(eventProducerContext));

            var eventConsumerContext = new EventConsumerContext(entityView, entityManager, this);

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
    }
}

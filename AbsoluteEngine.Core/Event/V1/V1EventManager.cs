using ConcurrentCollections;
using System.Collections.Concurrent;
using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Event.V1
{
    public interface IV1EventQueue
    {
        public void Enqueue(IV1Event e);
    }

    public interface IV1Event
    {
        public Guid EventId { get; set; }
    }
    public abstract class AV1Event : IV1Event
    {
        public Guid EventId { get; set; } = Guid.NewGuid();
    }

    public class V1EventManager : IV1EventQueue
    {
        public List<IEventProducer> Producers { get; } = [];
        public List<IEventConsumer> Consumers { get; } = [];

        protected ConcurrentBag<IV1Event> eventStorage = [];
        public ConcurrentBag<IV1Event> Events => eventStorage;
        //public ConcurrentHashSet<(Guid eventId, Guid consumerId)> ProcessHashSet { get; } = [];

        public void Iteration(IEntityView entityView, IEntityManager entityManager)
        {
            eventStorage.Clear();

            var eventProducerContext = new EventProducerContext(entityView, this);

            Parallel.ForEach(Producers, producer => producer.CreateEvents(eventProducerContext));

            var eventConsumerContext = new EventConsumerContext(entityView, entityManager, this);

            while (!Events.IsEmpty)
            {
                ConcurrentBag<IV1Event> localEventStorage = Interlocked.Exchange(ref eventStorage, []);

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

        void IV1EventQueue.Enqueue(IV1Event e) => Events.Add(e);
    }
}

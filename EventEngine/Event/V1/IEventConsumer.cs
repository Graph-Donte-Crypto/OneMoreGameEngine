namespace AbsoluteEngine.Event.V1;
public interface IEventConsumer
{
    public void ProcessOneEvent(EventConsumerContext context, IEvent @event);
}

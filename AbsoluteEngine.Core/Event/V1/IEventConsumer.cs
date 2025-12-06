namespace AbsoluteEngine.Core.Event.V1;
public interface IEventConsumer
{
    public void ProcessOneEvent(EventConsumerContext context, IEvent @event);
}

namespace AbsoluteEngine.Core.Event.V1;
public interface IEventConsumer
{
    public void ProcessOneEvent(EventConsumerContext context, IV1Event @event);
}

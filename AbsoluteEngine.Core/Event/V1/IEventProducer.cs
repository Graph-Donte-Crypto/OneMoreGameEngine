namespace AbsoluteEngine.Event.V1;
public interface IEventProducer
{
    public void CreateEvents(EventProducerContext context);
}

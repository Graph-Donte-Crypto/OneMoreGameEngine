using AbsoluteEngine.Entity;
namespace AbsoluteEngine.Event.V1;
public record EventProducerContext(IEntityView EntityView, IEventQueue EventQueue);

using EventEngine.Entity;
namespace EventEngine.Event.V1;
public record EventProducerContext(IEntityView EntityView, IEventQueue EventQueue);

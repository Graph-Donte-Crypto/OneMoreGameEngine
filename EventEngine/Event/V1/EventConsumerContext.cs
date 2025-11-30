using AbsoluteEngine.Entity;
namespace AbsoluteEngine.Event.V1;
public record EventConsumerContext(IEntityView EntityView, IEntityManager EntityManager, IEventExclusivitySync EventExclusivitySync, IEventQueue EventQueue);

using AbsoluteEngine.Core.Entity;
namespace AbsoluteEngine.Core.Event.V1;
public record EventConsumerContext(IEntityView EntityView, IEntityManager EntityManager, IEventQueue EventQueue);

using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Event.V1;
public record EventProducerContext(IEntityView EntityView, IEventQueue EventQueue);

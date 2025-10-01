using EventEngine.Entity;
using EventEngine.Mechanism;

namespace EventEngine.Action
{
    public class ActionConsumerComponent<T> : IEntityComponent<ActionConsumerComponent<T>>
        where T : IBaseEntityAction
    { }
}

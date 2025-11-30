using AbsoluteEngine.Entity;
using AbsoluteEngine.Mechanism;

namespace AbsoluteEngine.Action
{
    public class ActionConsumerComponent<T> : IEntityComponent<ActionConsumerComponent<T>>
        where T : IBaseEntityAction
    { }
}

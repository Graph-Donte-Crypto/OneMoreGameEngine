using AbsoluteEngine.Core.Entity;

namespace AbsoluteEngine.Core.Action
{
    public class ActionConsumerComponent<T> : IEntityComponent<ActionConsumerComponent<T>>
        where T : IBaseEntityAction
    { }
}

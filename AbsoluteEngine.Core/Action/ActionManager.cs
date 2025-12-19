using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Ext;

namespace AbsoluteEngine.Core.Action;

public class ActionManager : IActionManager
{
    protected readonly MetaDictionary2<EntityId, EntityActionTypeId, IBaseEntityAction> EntityAndActions = new();

    public void Add<T>(EntityId entity, T entityComponent) where T : IEntityAction
    {
        EntityAndActions.Add(entity, T.EntityActionTypeId, entityComponent);
    }

    public IEnumerable<T> Get<T>(EntityId entityId) where T : IEntityAction
    {
        return EntityAndActions[entityId].Select(actionId => (T)EntityAndActions[entityId, actionId]);
    }

    public void Iteration()
    {
        EntityAndActions.SoftClear();
    }
}

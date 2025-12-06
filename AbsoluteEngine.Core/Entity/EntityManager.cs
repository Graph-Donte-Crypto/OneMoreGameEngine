using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Ext;

namespace AbsoluteEngine.Core.Entity;


public class ActionManager : IActionManager
{
    protected readonly MetaDictionary2<EntityId, EntityActionTypeId, IBaseEntityAction> EntityAndActions = new();

    public void AddEntityAction<T>(EntityId entity, T entityComponent) where T : IEntityAction
    {
        EntityAndActions.Add(entity, T.EntityActionTypeId, entityComponent);
    }

    public IEnumerable<T> GetEntityActions<T>(EntityId entityId) where T : IEntityAction
    {
        return EntityAndActions[entityId].Select(actionId => (T)EntityAndActions[entityId, actionId]);
    }

    public void Iteration()
    {
        EntityAndActions.SoftClear();
    }
}

public class EntityManager
    : IEntityView, IEntityManager
{
    public readonly struct NextTurnAction
    {
        public enum ActionType
        {
            Add,
            Remove,
        }
        public readonly EntityId EntityId;
        public readonly ActionType Type;

        private NextTurnAction(EntityId affectedEntity, ActionType type)
        {
            EntityId = affectedEntity;
            Type = type;
        }

        public static NextTurnAction Add(EntityId entity)
            => new(entity, ActionType.Add);
        public static NextTurnAction Remove(EntityId entity)
            => new(entity, ActionType.Remove);
    }
    public ConcurrentBag<NextTurnAction> NextTurnActions { get; } = [];

    public EntityMutRef AddEntity()
    {
        EntityId entity = new(Guid.NewGuid());
        NextTurnActions.Add(NextTurnAction.Add(entity));
        TempEntityAndComponents.Add(entity);
        return new EntityMutRef(entity, this, this);
    }
    public void RemoveEntity(EntityId entity)
        => NextTurnActions.Add(NextTurnAction.Remove(entity));

    public void Iteration()
    {
        var lookup = NextTurnActions.ToLookup(x => x.Type, x => x.EntityId);
        //Add Entities
        foreach (var entityId in lookup[NextTurnAction.ActionType.Add])
        {
            InternalAddEntity(entityId);

            foreach (var componentId in TempEntityAndComponents[entityId])
                InternalAddNormalEntityComponent(entityId, componentId, TempEntityAndComponents[entityId, componentId]);
        }

        //Remove Entities
        foreach (var entityId in lookup[NextTurnAction.ActionType.Remove])
            InternalRemoveEntity(entityId);

        NextTurnActions.Clear();
        TempEntityAndComponents.Clear();
    }

    protected readonly IMetaDictionary2<EntityId, ComponentTypeId, IBaseEntityComponent> EntityAndComponents = new MetaDictionary2<EntityId, ComponentTypeId, IBaseEntityComponent>();
    protected readonly IMetaDictionary2<EntityId, ComponentTypeId, IBaseEntityComponent> TempEntityAndComponents = new MetaDictionary2<EntityId, ComponentTypeId, IBaseEntityComponent>();
    protected void InternalRemoveEntity(EntityId entityId) 
        => EntityAndComponents.Remove(entityId);

    protected void InternalAddEntity(EntityId entityId) 
        => EntityAndComponents.Add(entityId);

    protected void InternalAddTempEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IBaseEntityComponent component) 
        => TempEntityAndComponents.Add(entityId, componentTypeId, component);

    protected void InternalAddNormalEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IBaseEntityComponent component) 
        => EntityAndComponents.Add(entityId, componentTypeId, component);

    protected void InternalAddEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IBaseEntityComponent component)
    {
        if (TempEntityAndComponents.Contains(entityId))
        {
            //Next turn entity
            InternalAddTempEntityComponent(entityId, componentTypeId, component);
        }
        else
        {
            //Existing entity
            InternalAddNormalEntityComponent(entityId, componentTypeId, component);
        }
    }

    protected void InternalRemoveEntityComponent(EntityId entityId, ComponentTypeId componentTypeId)
    {
        if (TempEntityAndComponents.Contains(entityId))
        {
            TempEntityAndComponents.Remove(entityId, componentTypeId);
            //_ = components.Remove(componentTypeId, out _);
        }
        else
        {
            EntityAndComponents.Remove(entityId, componentTypeId);

        }
    }

    public void AddOrReplaceEntityComponent<T>(EntityId entityId, T entityComponent) where T : IEntityComponent
        => InternalAddEntityComponent(entityId, T.ComponentTypeId, entityComponent);
    public void RemoveEntityComponent<T>(EntityId entity) where T : IEntityComponent
        => InternalRemoveEntityComponent(entity, T.ComponentTypeId);

    public bool TryGetEntityComponent<T>(EntityId entityId, [NotNullWhen(true)] out T? value) where T : IEntityComponent
    {
        var res = EntityAndComponents.TryGetValue(entityId, T.ComponentTypeId, out IBaseEntityComponent? component);
        value = (T?)component;
        return res;

    }

    public T GetEntityComponentUnsafe<T>(EntityId entityId) where T : IEntityComponent
        => (T)EntityAndComponents[entityId, T.ComponentTypeId];

    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds)
        => EntityAndComponents.Query(componentTypeIds);
}

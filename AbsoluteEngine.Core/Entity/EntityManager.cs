using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using AbsoluteEngine.Core.Ext;

namespace AbsoluteEngine.Core.Entity;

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

    /*
    EntityId -> N Component
    EntityId -> N ComponentTypeId
    ComponentTypeId -> N EntityId
    ComponentTypeId -> N Component
    Component -> 1 EntityId
    Component -> 1 ComponentTypeId

    (EntityId, ComponentTypeId) -> 1 Component
    (EntityId, Component) -> 1 ComponentTypeId
    (ComponentTypeId, Component) -> 1 EntityId
    */
    protected readonly IMetaDictionary2<EntityId, ComponentTypeId, IInternalEntityComponent> EntityAndComponents = new MetaDictionary2<EntityId, ComponentTypeId, IInternalEntityComponent>();
    protected readonly IMetaDictionary2<EntityId, ComponentTypeId, IInternalEntityComponent> TempEntityAndComponents = new MetaDictionary2<EntityId, ComponentTypeId, IInternalEntityComponent>();
    protected void InternalRemoveEntity(EntityId entityId) 
        => EntityAndComponents.Remove(entityId);

    protected void InternalAddEntity(EntityId entityId) 
        => EntityAndComponents.Add(entityId);

    protected void InternalAddTempEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IInternalEntityComponent component) 
        => TempEntityAndComponents.Add(entityId, componentTypeId, component);

    protected void InternalAddNormalEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IInternalEntityComponent component) 
        => EntityAndComponents.Add(entityId, componentTypeId, component);

    protected void InternalAddEntityComponent(EntityId entityId, ComponentTypeId componentTypeId, IInternalEntityComponent component)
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
        var res = EntityAndComponents.TryGetValue(entityId, T.ComponentTypeId, out IInternalEntityComponent? component);
        value = (T?)component;
        return res;

    }

    public T GetEntityComponentUnsafe<T>(EntityId entityId) where T : IEntityComponent
        => (T)EntityAndComponents[entityId, T.ComponentTypeId];

    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds)
        => EntityAndComponents.Query(componentTypeIds);
}

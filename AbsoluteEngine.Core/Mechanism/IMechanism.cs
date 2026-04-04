using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Event.V2;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Core.Mechanism;

public interface IHaveCustomName
{
    public string Name { get; }
}
public interface IBaseMechanism
{
    public void Execute(IMechanismIterationContext context, IMechanismCasing casing);
}

public interface IMechanism : IBaseMechanism
{
    public void Iterate(IMechanismIterationContext context);
    void IBaseMechanism.Execute(IMechanismIterationContext context, IMechanismCasing _) => Iterate(context);
}





public interface IMechanismIterationContext
    : IEntityView, IEntityManager, IEventView, IEventManager
{
    public IEntityView EntityView { get; }
    public IEntityManager EntityManager { get; }
    public IEventView EventView { get; }
    public IEventManager EventManager { get; }
    public TimeSpan CurrentTime { get; }
    public TimeSpan StepTime { get; }
    //public IActionManager Action { get; }
}
public class MechanismIterationContext : IMechanismIterationContext
{

    readonly Stopwatch Stopwatch = new();

    public void UpdateTime()
    {
        StepTime = Stopwatch.Elapsed;
        CurrentTime += StepTime;
        Stopwatch.Restart();
        StepNumber += 1;
    }

    public TimeSpan StepTime { get; set; } = TimeSpan.Zero;
    //public required IEntityView View { get; set; }
    //public required IEntityManager Manager { get; set; }
    //public required IActionManager Action { get; set; }
    public TimeSpan CurrentTime { get; set; } = TimeSpan.Zero;
    public long StepNumber { get; set; } = 0;

    public required IEntityView EntityView { get; set; }
    public required IEntityManager EntityManager { get; set; }
    public required IEventView EventView { get; set; }
    public required IEventManager EventManager { get; set; }

    public EntityMutRef AddEntity()
        => EntityManager.AddEntity();

    /*
    public void Add<T>(EntityId entity, T entityComponent) where T : IEntityAction
        => Action.Add(entity, entityComponent);
    */
    public void AddOrReplaceEntityComponent<T>(EntityId entity, T entityComponent) where T : IEntityComponent
        => EntityManager.AddOrReplaceEntityComponent(entity, entityComponent);

    /*
    public IEnumerable<T> Get<T>(EntityId entityId) where T : IEntityAction
        => Action.Get<T>(entityId);
    */
    public T GetEntityComponentUnsafe<T>(EntityId entity) where T : IEntityComponent
        => EntityView.GetEntityComponentUnsafe<T>(entity);

    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds)
        => EntityView.Query(componentTypeIds);

    public void RemoveEntity(EntityId entity)
        => EntityManager.RemoveEntity(entity);

    public void RemoveEntityComponent<T>(EntityId entity) where T : IEntityComponent
        => EntityManager.RemoveEntityComponent<T>(entity);

    public bool TryGetEntityComponent<T>(EntityId entity, [NotNullWhen(true)] out T? value) where T : IEntityComponent
        => EntityView.TryGetEntityComponent(entity, out value);

    public IEnumerable<T> QueryEvents<T>() where T : IEvent<T>
        => EventView.QueryEvents<T>();

    public IEnumerable<T> QueryEventsByEntities<T>(params EntityId[] entities) where T : IEvent<T>
        => EventView.QueryEventsByEntities<T>(entities);

    public EventId AddEvent<T>(T e, params EntityId[] entityIds) where T : IEvent<T>
        => EventManager.AddEvent<T>(e, entityIds);
}
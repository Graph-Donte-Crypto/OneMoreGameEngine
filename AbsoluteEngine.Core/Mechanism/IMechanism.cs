using AbsoluteEngine.Core.Action;
using AbsoluteEngine.Core.Entity;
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





public interface IMechanismIterationContext : IEntityView, IEntityManager, IActionManager
{
    public TimeSpan CurrentTime { get; }
    public TimeSpan StepTime { get;}
    public IEntityView View { get; }
    public IEntityManager Manager { get; }
    public IActionManager Action { get; }
}
public class MechanismIterationContext : IMechanismIterationContext
{

    readonly Stopwatch Stopwatch = new();

    public void UpdateTime()
    {
        StepTime = Stopwatch.Elapsed;
        CurrentTime += StepTime;
        Stopwatch.Restart();
    }

    public TimeSpan StepTime { get; set; } = TimeSpan.Zero;
    public required IEntityView View { get; set; }
    public required IEntityManager Manager { get; set; }
    public required IActionManager Action { get; set; }
    public TimeSpan CurrentTime { get; set; } = TimeSpan.Zero;

    public EntityMutRef AddEntity() 
        => Manager.AddEntity();

    public void AddEntityAction<T>(EntityId entity, T entityComponent) where T : IEntityAction
        => Action.AddEntityAction(entity, entityComponent);

    public void AddOrReplaceEntityComponent<T>(EntityId entity, T entityComponent) where T : IEntityComponent
        => Manager.AddOrReplaceEntityComponent(entity, entityComponent);

    public IEnumerable<T> GetEntityActions<T>(EntityId entityId) where T : IEntityAction
        => Action.GetEntityActions<T>(entityId);

    public T GetEntityComponentUnsafe<T>(EntityId entity) where T : IEntityComponent
        => View.GetEntityComponentUnsafe<T>(entity);

    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds)
        => View.Query(componentTypeIds);

    public void RemoveEntity(EntityId entity)
        => Manager.RemoveEntity(entity);

    public void RemoveEntityComponent<T>(EntityId entity) where T : IEntityComponent
        => Manager.RemoveEntityComponent<T>(entity);

    public bool TryGetEntityComponent<T>(EntityId entity, [NotNullWhen(true)] out T? value) where T : IEntityComponent
        => View.TryGetEntityComponent(entity, out value);
}
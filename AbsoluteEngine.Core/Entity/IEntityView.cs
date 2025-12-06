using AbsoluteEngine.Core.Action;
using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Core.Entity;

public interface IActionManager
{
    public void AddEntityAction<T>(EntityId entity, T entityComponent)
        where T : IEntityAction;
    //На сущности нужна class метка
    //Механизм по комбинации class метка + IEntityAction сможет выполнить код
    //

    public IEnumerable<T> GetEntityActions<T>(EntityId entityId)
        where T : IEntityAction;

}

public interface IEntityView
{
    public bool TryGetEntityComponent<T>(EntityId entity, [NotNullWhen(true)] out T? value)
        where T : IEntityComponent;
    public T GetEntityComponentUnsafe<T>(EntityId entity)
        where T : IEntityComponent;
    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds);
}

public interface IEntityQuery : IEntityView
{
    public IEntityView View { get; set; }
    public ComponentTypeId[] Types { get; set; }
}
public class EntityQuery : IEntityQuery
{
    public required IEntityView View { get; set; }
    public required ComponentTypeId[] Types { get; set; }

    public T GetEntityComponentUnsafe<T>(EntityId entity) where T : IEntityComponent
        => View.GetEntityComponentUnsafe<T>(entity);

    public IEnumerable<EntityId> Query(params ComponentTypeId[] componentTypeIds)
        => View.Query([..Types, ..componentTypeIds]);

    public bool TryGetEntityComponent<T>(EntityId entity, [NotNullWhen(true)] out T? value) where T : IEntityComponent
        => View.TryGetEntityComponent(entity, out value);
}
public static class IEntityViewExt
{
    public static IEntityQuery Should(this IEntityView view, params ComponentTypeId[] types) 
        => new EntityQuery { Types = types, View = view};
    public static IEntityQuery Should<T1>(this IEntityView view)
        where T1 : IEntityComponent
        => view.Should(T1.ComponentTypeId);
    public static IEntityQuery Should<T1, T2>(this IEntityView view)
        where T1 : IEntityComponent
        where T2 : IEntityComponent
        => view.Should(T1.ComponentTypeId, T2.ComponentTypeId);

    public static IEnumerable<(EntityRef entity, T1 c1)> Query<T1>(this IEntityView view)
        where T1 : IEntityComponent
    => view.Query(T1.ComponentTypeId)
        .Select(entityId => (
            new EntityRef(entityId, view), 
            view.GetEntityComponentUnsafe<T1>(entityId)
        ));
    public static IEnumerable<(EntityRef entity, T1 c1, T2 c2)> Query<T1, T2>(this IEntityView view)
        where T1 : IEntityComponent
        where T2 : IEntityComponent
    => view.Query(T1.ComponentTypeId, T2.ComponentTypeId)
        .Select(entityId => (
            new EntityRef(entityId, view),
            view.GetEntityComponentUnsafe<T1>(entityId),
            view.GetEntityComponentUnsafe<T2>(entityId)
        ));
    public static IEnumerable<(EntityRef entity, T1 c1, T2 c2, T3 c3)> Query<T1, T2, T3>(this IEntityView view)
        where T1 : IEntityComponent
        where T2 : IEntityComponent
        where T3 : IEntityComponent
    => view.Query(T1.ComponentTypeId, T2.ComponentTypeId, T3.ComponentTypeId)
        .Select(entityId => (
            new EntityRef(entityId, view),
            view.GetEntityComponentUnsafe<T1>(entityId),
            view.GetEntityComponentUnsafe<T2>(entityId),
            view.GetEntityComponentUnsafe<T3>(entityId)
        ));
}

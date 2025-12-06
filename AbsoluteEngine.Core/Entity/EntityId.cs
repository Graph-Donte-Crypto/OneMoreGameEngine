using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Entity;
public record struct EntityId(Guid Guid)
{
    public override readonly int GetHashCode() => Guid.GetHashCode();
    public override readonly string ToString() => Guid.ToString();
}

public readonly record struct EntityRef(EntityId EntityId, IEntityView View)
{
    public readonly bool TryGetComponent<T>([NotNullWhen(true)] out T? value)
        where T : IEntityComponent => View.TryGetEntityComponent(EntityId, out value);
    public readonly bool TryGetComponent<T1, T2>([NotNullWhen(true)] out T1? c1, [NotNullWhen(true)] out T2? c2)
        where T1 : IEntityComponent
        where T2 : IEntityComponent {
        c2 = default;
        return View.TryGetEntityComponent(EntityId, out c1) && View.TryGetEntityComponent(EntityId, out c2);
    }
}

public readonly record struct EntityMutRef(EntityId EntityId, IEntityView View, IEntityManager Manager)
{
    public readonly bool TryGetComponent<T>([NotNullWhen(true)] out T? value)
        where T : IEntityComponent => View.TryGetEntityComponent(EntityId, out value);
    public readonly EntityMutRef AddOrReplaceComponent<T>(T entityComponent)
        where T : IEntityComponent
    {
        Manager.AddOrReplaceEntityComponent(EntityId, entityComponent);
        return this;
    }
    public readonly EntityMutRef RemoveComponent<T>()
        where T : IEntityComponent
    {
        Manager.RemoveEntityComponent<T>(EntityId);
        return this;
    }

    public readonly EntityMutRef PrototypeWith(IEntityPrototyper prototype)
    {
        prototype.Apply(this);
        return this;
    }
}

public interface IEntityPrototyper
{
    public void Apply(EntityMutRef entity);
}
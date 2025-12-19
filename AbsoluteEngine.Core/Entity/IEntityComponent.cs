namespace AbsoluteEngine.Core.Entity;
public interface IEntityComponent : IInternalEntityComponent
{
    public static abstract ComponentTypeId ComponentTypeId { get; set; }
    public static abstract string CommonName { get; set; }
}
public interface IEntityComponent<TSelf> : IEntityComponent
    where TSelf : IEntityComponent<TSelf>
{
    static ComponentTypeId IEntityComponent.ComponentTypeId { get; set; } = new(Guid.NewGuid());
    static string IEntityComponent.CommonName { get; set; } = typeof(TSelf).Name;
}

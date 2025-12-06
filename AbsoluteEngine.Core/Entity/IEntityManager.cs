namespace AbsoluteEngine.Core.Entity;
public interface IEntityManager
{
    public EntityMutRef AddEntity();
    public void RemoveEntity(EntityId entity);
    public void AddOrReplaceEntityComponent<T>(EntityId entity, T entityComponent)
        where T : IEntityComponent;
    public void RemoveEntityComponent<T>(EntityId entity)
        where T : IEntityComponent;
}

namespace AbsoluteEngine.Core.Mechanism;

public interface IMechanismContainer : IBaseMechanism, IEnumerable<IBaseMechanism>, IHaveCustomName
{
    public void Add(IBaseMechanism mechanism);
    public void Remove(IBaseMechanism mechanism);
}

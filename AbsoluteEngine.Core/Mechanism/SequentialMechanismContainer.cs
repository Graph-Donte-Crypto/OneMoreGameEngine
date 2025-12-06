using System.Collections;

namespace AbsoluteEngine.Core.Mechanism;

public class SequentialMechanismContainer(string name) : IMechanismContainer
{
    public string Name { get; set; } = name;

    public readonly List<IBaseMechanism> Mechanisms = [];
    public void Add(IBaseMechanism mechanism)
        => Mechanisms.Add(mechanism);

    public IEnumerator<IBaseMechanism> GetEnumerator()
        => Mechanisms.GetEnumerator();

    public void Execute(IMechanismIterationContext iterationContext, IMechanismCasing casing)
    {
        foreach (var mechanism in Mechanisms)
            casing.Encase(mechanism, iterationContext);
            //mechanism.Execute(iterationContext, casing);
    }

    public void Remove(IBaseMechanism mechanism)
        => Mechanisms.Remove(mechanism);

    IEnumerator IEnumerable.GetEnumerator()
        => Mechanisms.GetEnumerator();
}

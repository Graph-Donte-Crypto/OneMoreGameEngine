using System.Collections;

namespace AbsoluteEngine.Core.Mechanism;

public class ParallelMechanismContainer(string name) : IMechanismContainer
{
    public readonly HashSet<IBaseMechanism> Mechanisms = [];

    public string Name { get; set; } = name;

    public void Add(IBaseMechanism mechanism)
        => Mechanisms.Add(mechanism);

    public IEnumerator<IBaseMechanism> GetEnumerator()
        => Mechanisms.GetEnumerator();

    public void Execute(IMechanismIterationContext iterationContext, IMechanismCasing casing)
    {
        Parallel.ForEach(Mechanisms, mechanism => casing.Encase(mechanism, iterationContext));
    }

    public void Remove(IBaseMechanism mechanism)
        => Mechanisms.Remove(mechanism);

    IEnumerator IEnumerable.GetEnumerator()
        => Mechanisms.GetEnumerator();
}
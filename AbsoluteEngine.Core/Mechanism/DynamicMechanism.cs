using System.Collections;

namespace AbsoluteEngine.Core.Mechanism;

public class DynamicMechanism(string name, Func<IEnumerable<IBaseMechanism>> mechanisms) : IBaseMechanism, IHaveCustomName
{
    public string Name { get; set; } = name;
    public Func<IEnumerable<IBaseMechanism>> Mechanisms { get; } = mechanisms;

    public void Execute(IMechanismIterationContext context, IMechanismCasing casing)
    {
        foreach (var mechanism in Mechanisms())
            casing.Encase(mechanism, context);
    }
}

public class DynamicMechanism2(string name, Func<int> mechanismNumber) : IMechanismContainer, IHaveCustomName
{
    public Func<int> MechanismNumber = mechanismNumber;
    public string Name { get; set; } = name;
    public List<IBaseMechanism> Mechanisms = [];

    public void Add(IBaseMechanism mechanism)
        => Mechanisms.Add(mechanism);

    public void Execute(IMechanismIterationContext iterationContext, IMechanismCasing casing)
    {
        var number = MechanismNumber();
        if (number < 0 || number >= Mechanisms.Count)
            return;
        var mechanism = Mechanisms[number];
        casing.Encase(mechanism, iterationContext);
    }

    public IEnumerator<IBaseMechanism> GetEnumerator()
        => Mechanisms.GetEnumerator();

    public void Remove(IBaseMechanism mechanism)
        => Mechanisms.Remove(mechanism);

    IEnumerator IEnumerable.GetEnumerator()
        => Mechanisms.GetEnumerator();
}

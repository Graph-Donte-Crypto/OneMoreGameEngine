using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Event.V1;
public class ComplexGuidEQ : IEqualityComparer<HashSet<Guid>>
{
    public bool Equals(HashSet<Guid>? x, HashSet<Guid>? y)
    {
        return ReferenceEquals(x, y) ||
            x is not null &&
            y is not null &&
            x.SetEquals(y)
        ;
    }

    public int GetHashCode([DisallowNull] HashSet<Guid> obj) => obj.GetHashCode();
    public static readonly ComplexGuidEQ Instance = new();
}

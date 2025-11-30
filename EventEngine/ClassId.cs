using System.Net.Sockets;
using AbsoluteEngine.Event.V1;
namespace EventEngine;
public static class ClassId
{
    static readonly DoubleLockedDictionary<HashSet<Guid>, Guid> ComplexTypes = new(ComplexGuidEQ.Instance);

    static readonly DoubleLockedDictionary<Type, Guid> SimpleTypes = new();
    public static Guid ResolveSimple(Type type) 
        => SimpleTypes.Get(type, _ => Guid.NewGuid());
    public static Guid ResolveComplex(IEnumerable<Type> types)
        => ResolveComplex(types.Select(ResolveSimple).ToHashSet());
    public static Guid ResolveComplex(HashSet<Guid> types) 
        => ComplexTypes.Get(types, _ => Guid.NewGuid());
    public static Guid Resolve(params Type[] types)
    {
        return types.Length switch
        {
            0 => throw new Exception("No types was provided"),
            1 => ResolveSimple(types[0]),
            _ => ResolveComplex(types)
        };
    }
}





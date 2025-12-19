using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Core.Ext;
/// <summary>
/// Pair of <see cref="TKey1"/> and <see cref="TKey2"/> -> one <see cref="TValue"/>
/// <br/>
/// Have Indexes: <br/>
///   - <see cref="TKey1"/> to many <see cref="TKey2"/> <br/>
///   - <see cref="TKey2"/> to many <see cref="TKey1"/>
/// </summary>
/// <typeparam name="TKey1"></typeparam>
/// <typeparam name="TKey2"></typeparam>
/// <typeparam name="TValue"></typeparam>
public interface IMetaDictionary2<TKey1, TKey2, TValue>
    where TKey1 : notnull
    where TKey2 : notnull
{
    IReadOnlyDictionary<TKey1, HashSet<TKey2>> IndexPK1();
    IReadOnlyDictionary<TKey2, HashSet<TKey1>> IndexPK2();

    void Remove(TKey1 key);
    void Remove(TKey2 key);
    void Remove(TKey1 key1, TKey2 key2);
    void Add(TKey1 key1, TKey2 key2, TValue value);
    void Add(TKey1 key);
    void Add(TKey2 key);

    bool Contains(TKey1 key);
    bool Contains(TKey2 key);
    bool Contains(TKey1 key1, TKey2 key2);

    ISet<TKey2> this[TKey1 key1] { get; }
    ISet<TKey1> this[TKey2 key2] { get; }
    TValue this[TKey1 key1, TKey2 key2] { get; set; }

    public bool TryGetValue(TKey1 key1, TKey2 key2, [NotNullWhen(true)] out TValue? value);
    void Clear();
    void SoftClear();

    IEnumerable<TKey1> Query(params TKey2[] keys);
    IEnumerable<TKey2> Query(params TKey1[] keys);
}

public static class IMetaDictionary2Ext
{
    public static void Remove<TKey1, TKey2, TValue>(this IMetaDictionary2<TKey1, TKey2, TValue> meta, TKey2 key2, TKey1 key1)
        where TKey1 : notnull
        where TKey2 : notnull
        => meta.Remove(key1, key2);
    public static void Add<TKey1, TKey2, TValue>(this IMetaDictionary2<TKey1, TKey2, TValue> meta, TKey2 key2, TKey1 key1, TValue value)
        where TKey1 : notnull
        where TKey2 : notnull
        => meta.Add(key1, key2, value);

    public static void Contains<TKey1, TKey2, TValue>(this IMetaDictionary2<TKey1, TKey2, TValue> meta, TKey2 key2, TKey1 key1)
        where TKey1 : notnull
        where TKey2 : notnull
        => meta.Contains(key1, key2);
}
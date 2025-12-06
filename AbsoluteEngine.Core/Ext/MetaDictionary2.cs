using AbsoluteEngine.Entity;
using System.Diagnostics.CodeAnalysis;

namespace AbsoluteEngine.Ext;

public class MetaDictionary2<TKey1, TKey2, TValue> : IMetaDictionary2<TKey1, TKey2, TValue>
    where TKey1 : notnull
    where TKey2 : notnull
    where TValue : notnull
{

    public readonly Dictionary<(TKey1, TKey2), TValue> Values = [];

    public readonly Dictionary<TKey1, HashSet<TKey2>> PK1Index = [];
    public readonly Dictionary<TKey2, HashSet<TKey1>> PK2Index = [];

    public TValue this[TKey1 key1, TKey2 key2]
    {
        get => Values[(key1, key2)];
        set => Add(key1, key2, value);
    }


    public ISet<TKey1> this[TKey2 key2] => EnsureGet(key2);
    public ISet<TKey2> this[TKey1 key1] => EnsureGet(key1);

    public MetaDictionary2() { }

    public void Remove(TKey1 key1)
    {
        if (PK1Index.TryGetValue(key1, out var values))
        {
            foreach (var key2 in values)
            {
                _ = PK2Index[key2].Remove(key1);
                _ = Values.Remove((key1, key2));
            }
            values.Clear();
        }
        _ = PK1Index.Remove(key1);
    }
    public void Remove(TKey2 key2)
    {
        if (PK2Index.TryGetValue(key2, out var values))
        {
            foreach (var key1 in values)
            {
                _ = PK1Index[key1].Remove(key2);
                _ = Values.Remove((key1, key2));
            }
            values.Clear();
        }
        _ = PK2Index.Remove(key2);
    }

    public void Remove(TKey1 key1, TKey2 key2)
    {
        if (PK1Index.TryGetValue(key1, out var index1))
            _ = index1.Remove(key2);

        if (PK2Index.TryGetValue(key2, out var index2))
            _ = index2.Remove(key1);

        _ = Values.Remove((key1, key2));

    }

    public static ISet<TIKey2> EnsureGet<TIKey1, TIKey2>(TIKey1 key, IDictionary<TIKey1, HashSet<TIKey2>> meta)
        where TIKey1 : notnull
        where TIKey2 : notnull
    {
        if (!meta.TryGetValue(key, out var fk2index))
        {
            fk2index = [];
            meta.Add(key, fk2index);
        }
        return fk2index;
    }
    public ISet<TKey2> EnsureGet(TKey1 key1) => EnsureGet(key1, PK1Index);
    public ISet<TKey1> EnsureGet(TKey2 key2) => EnsureGet(key2, PK2Index);

    public void Add(TKey1 key1, TKey2 key2, TValue value)
    {
        _ = EnsureGet(key1).Add(key2);
        _ = EnsureGet(key2).Add(key1);
        Values[(key1, key2)] = value;
    }
    public static void JustEnsure<TIKey1, TIKey2>(TIKey1 key, IDictionary<TIKey1, HashSet<TIKey2>> meta)
        where TIKey1 : notnull
        where TIKey2 : notnull
        => EnsureGet(key, meta);

    public void Add(TKey1 key1) => JustEnsure(key1, PK1Index);
    public void Add(TKey2 key2) => JustEnsure(key2, PK2Index);

    public bool Contains(TKey1 key) => PK1Index.ContainsKey(key);
    public bool Contains(TKey2 key) => PK2Index.ContainsKey(key);
    public bool Contains(TKey1 key1, TKey2 key2) => Values.ContainsKey((key1, key2));

    public void Clear()
    {
        PK1Index.Clear();
        PK2Index.Clear();
        Values.Clear();
    }
    public void SoftClear()
    {
        var p1Index = Values.Keys.Select(x => x.Item1).ToHashSet();
        var p2Index = Values.Keys.Select(x => x.Item2).ToHashSet();
        
        foreach (var p1 in p1Index)
            PK1Index[p1].Clear();

        foreach (var p2 in p2Index)
            PK2Index[p2].Clear();

        Values.Clear();
    }

    public static IEnumerable<TIKey1> Query<TIKey1, TIKey2>(Dictionary<TIKey2, HashSet<TIKey1>> index, params TIKey2[] keys)
        where TIKey1 : notnull
        where TIKey2 : notnull
    {
        if (keys.Length == 0)
            return [];

        var subIndexes = index.Where(x => keys.Contains(x.Key)).Select(x => x.Value).ToArray();

        if (subIndexes.Length != keys.Length)
            return [];

        if (subIndexes.Length == 1)
            return subIndexes[0];

        HashSet<TIKey1> intersection = new(subIndexes[0]);
        for (int i = 1; i < subIndexes.Length; i++)
            intersection.IntersectWith(subIndexes[i]);

        return intersection;

    }

    public IEnumerable<TKey1> Query(params TKey2[] keys)
        => Query(PK2Index, keys);
    public IEnumerable<TKey2> Query(params TKey1[] keys)
        => Query(PK1Index, keys);

    public bool TryGetValue(TKey1 key1, TKey2 key2, [NotNullWhen(true)] out TValue? value)
        => Values.TryGetValue((key1, key2), out value);

    
}

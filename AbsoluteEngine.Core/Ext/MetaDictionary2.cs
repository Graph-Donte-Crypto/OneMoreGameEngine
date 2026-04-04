using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AbsoluteEngine.Core.Ext;

public struct HiveBlock<T2>(int size)
{
    public T2[] Values = new T2[size];
    public readonly ref T2 this[int pos] => ref Values[pos];
}

public static class MyBagBuilder
{
    public static SimpleBag<T> Create<T>(ReadOnlySpan<T> items)
        where T : notnull
        => new(items);
}

[CollectionBuilder(typeof(MyBagBuilder), nameof(MyBagBuilder.Create))]
public struct SimpleBag<T>(int size = 4) where T : notnull {
    public int Count = 0;
    public readonly int LastElementIndex => Count - 1;
    public T[] Elements = new T[size];

    public SimpleBag(ReadOnlySpan<T> span, int size = 4) : this(span.Length > size ? span.Length : size)
    {
        span.CopyTo(Elements);
    }

    public readonly T this[int index]
    {
        get => Elements[index];
        set => Elements[index] = value;
    }
    public readonly ref T AsRef(int index) => ref Elements[index];
    public readonly IEnumerable<T> GetEnumerable() => Elements.Take(Count);
    public readonly IEnumerator<T> GetEnumerator() => GetEnumerable().GetEnumerator();

    public static T1[] CopyWithNewSize<T1>(T1[] source, int size)
    {
        T1[] arr = new T1[size];
        source.CopyTo(arr, 0);
        return arr;
    }
    public void Realloc(int size) => Elements = CopyWithNewSize(Elements, size);

    public readonly void Swap(int i, int j) => (Elements[i], Elements[j]) = (Elements[j], Elements[i]);
    public void UnsafeRemoveLast() => Count--;

    public int Add(T element)
    {
        if (Count >= Elements.Length)
            Realloc(Elements.Length * 2);
        Elements[Count] = element;
        return Count++;
    }

    public bool TryPop([NotNullWhen(true)] out T? value)
    {
        if (Count == 0)
        {
            value = default;
            return false;
        }
        value = Elements[LastElementIndex];
        UnsafeRemoveLast();
        return true;
    }

    public void Remove(int index)
    {
        //Maybe replace swap
        //Elements[index] = Elements[LastElementIndex]
        Swap(index, LastElementIndex);
        UnsafeRemoveLast();
    }

    
}

public class IndexedBag<T>
    where T : notnull
{
    public int Count = 0;

    /*
    0  1  2  3  4
    0  1  2  3  4
    A0 B1 C2 D3 E4
    REMOVE 1(B)
        SWAP B/E
    0  4  2  3  1
    0  4  2  3  1
    A0 E4 C2 D3 B1
    ADD F
    0  4  2  3  1
    0  4  2  3  1
    A0 E4 C2 D3 F1
    REMOVE 2(C)
        SWAP (C/F)
    0  4  2  3  1
    0  4  1  3  2
    A0 E4 F1 D3 C2
        


    0 2 4 3 1
    0 4 1 3 2
    A E F D C

    */

    public SimpleBag<int> FreeIndexes = [];
    public SimpleBag<int> ForwardIndex = [];
    public SimpleBag<int> BackwardIndex = [];
    public SimpleBag<T> Values = [];

    
    public int Add(T value)
    {
        if (FreeIndexes.TryPop(out var index))
        {
            Values[index] = value;
            Count++;
            return index;
        }
        else
        {
            //Mo FreeIndex -> Count == new index
            ForwardIndex.Add(Count);
            BackwardIndex.Add(Count);
            Values.Add(value);
            return Count++;
        }
    }

    public void Remove(int index)
    {
        var targetValuesIndex = ForwardIndex[index];
        var lastValuesIndex = Count - 1;
        
        Values.Swap(targetValuesIndex, lastValuesIndex);
        BackwardIndex.Swap(targetValuesIndex, lastValuesIndex);

        var targetForwardIndex = BackwardIndex[targetValuesIndex];
        var lastForwardIndex = BackwardIndex[lastValuesIndex];
        ForwardIndex.Swap(targetForwardIndex, lastForwardIndex);

        Count--;
        FreeIndexes.Add(index);
    }
}

public class IndexedBagDictionary<TValue> : IMetaDictionary2<int, int, TValue>
{

}

/// <inheritdoc cref="IMetaDictionary2{TKey1, TKey2, TValue}"/>
public class MetaDictionary2<TKey1, TKey2, TValue> : IMetaDictionary2<TKey1, TKey2, TValue>
    where TKey1 : notnull
    where TKey2 : notnull
    where TValue : notnull
{

    public readonly Dictionary<(TKey1, TKey2), TValue> Values = [];

    public readonly Dictionary<TKey1, HashSet<TKey2>> PK1Index = [];
    public readonly Dictionary<TKey2, HashSet<TKey1>> PK2Index = [];

    public IReadOnlyDictionary<TKey1, HashSet<TKey2>> IndexPK1() => PK1Index;
    public IReadOnlyDictionary<TKey2, HashSet<TKey1>> IndexPK2() => PK2Index;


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

    public ISet<TKey2> EnsureGet(TKey1 key1) => PK1Index.EnsureGet(key1);
    public ISet<TKey1> EnsureGet(TKey2 key2) => PK2Index.EnsureGet(key2);

    public void Add(TKey1 key1, TKey2 key2, TValue value)
    {
        _ = EnsureGet(key1).Add(key2);
        _ = EnsureGet(key2).Add(key1);
        Values[(key1, key2)] = value;
    }

    public void Add(TKey1 key1) => PK1Index.JustEnsure(key1);
    public void Add(TKey2 key2) => PK2Index.JustEnsure(key2);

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

    public IEnumerable<TKey1> Query(params TKey2[] keys)
        => PK2Index.QueryAnd(keys);
    public IEnumerable<TKey2> Query(params TKey1[] keys)
        => PK1Index.QueryAnd(keys);

    public bool TryGetValue(TKey1 key1, TKey2 key2, [NotNullWhen(true)] out TValue? value)
        => Values.TryGetValue((key1, key2), out value);
}

public static class QueryExt
{
    public static IEnumerable<TIKey1> QueryAnd<TIKey1, TIKey2>(
        this IReadOnlyDictionary<TIKey2, HashSet<TIKey1>> index,
        params TIKey2[] keys
    )
        where TIKey1 : notnull
        where TIKey2 : notnull
    {
        if (keys.Length == 0)
        {
            var altIndex = new HashSet<TIKey1>();
            foreach (var (_, value) in index)
                altIndex.UnionWith(value);
            return altIndex;
        }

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

    public static ISet<TIKey2> EnsureGet<TIKey1, TIKey2>(this IDictionary<TIKey1, HashSet<TIKey2>> index, TIKey1 key)
        where TIKey1 : notnull
        where TIKey2 : notnull
    {
        if (!index.TryGetValue(key, out var fk2index))
        {
            fk2index = [];
            index.Add(key, fk2index);
        }
        return fk2index;
    }

    public static void JustEnsure<TIKey1, TIKey2>(this IDictionary<TIKey1, HashSet<TIKey2>> meta, TIKey1 key)
        where TIKey1 : notnull
        where TIKey2 : notnull
        => meta.EnsureGet(key);
}
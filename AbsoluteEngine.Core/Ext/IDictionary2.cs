namespace AbsoluteEngine.Core.Ext;

public interface IDictionary2<TKey1, TKey2, TValue, TSup> : IDictionary<TKey1, TSup>
    where TSup : IDictionary<TKey2, TValue>
{

}

public interface IDictionary2<TKey1, TKey2, TValue>
    : IDictionary2<TKey1, TKey2, TValue, Dictionary<TKey2, TValue>>
    where TKey2 : notnull
{

}

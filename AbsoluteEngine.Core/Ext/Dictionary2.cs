namespace AbsoluteEngine.Core.Ext;

public class Dictionary2<TKey1, TKey2, TValue>
    : Dictionary<TKey1, Dictionary<TKey2, TValue>>
    , IDictionary2<TKey1, TKey2, TValue>
     where TKey1 : notnull
     where TKey2 : notnull
{ }

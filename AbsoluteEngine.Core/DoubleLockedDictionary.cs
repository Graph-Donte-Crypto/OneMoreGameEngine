namespace AbsoluteEngine.Core;

public class DoubleLockedDictionary<TKey, TValue>(IDictionary<TKey, TValue> collection) : DoubleLocker
    where TKey : notnull
{
    public readonly IDictionary<TKey, TValue> Dictionary = collection;
    public TValue Get(TKey key, Func<TKey, TValue> generator)
    {
        return Get(key, Dictionary.TryGetValue, k =>
        {
            var value = generator(k);
            Dictionary.Add(k, value);
            return value;
        });
    }
    public DoubleLockedDictionary(IEqualityComparer<TKey> comparer) : this(new Dictionary<TKey, TValue>(comparer)) { }
    public DoubleLockedDictionary() : this(new Dictionary<TKey, TValue>()) { }
}





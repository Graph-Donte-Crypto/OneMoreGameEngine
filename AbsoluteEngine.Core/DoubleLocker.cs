namespace AbsoluteEngine.Core;

public class DoubleLocker
{
    private readonly object locker = new();
    public T Get<T>(Func<(bool getted, T value)> getter, Func<T> setter)
    {
        var (success, value) = getter();
        if (success)
            return value;
        lock (locker) {
            (success, value) = getter();
            return success
                ? value
                : setter();
        }
    }
    public T Get<T>(Func<bool> canGet, Func<T> getter, Func<T> setter)
    {
        if (canGet())
            return getter();
        lock (locker)
        {
            return canGet() 
                ? getter() 
                : setter();
        }
    }

    public delegate bool TryGet<T>(out T value);
    public T Get<T>(TryGet<T> getter, Func<T> setter)
    {
        if (getter(out var value))
            return value;
        lock (locker)
        {
            return getter(out value) 
                ? value 
                : setter();
        }
    }

    public delegate bool TryGet1<T1, TRes>(T1 t1, out TRes value);
    public TRes Get<T1, TRes>(T1 t1, TryGet1<T1, TRes> getter, Func<T1, TRes> setter)
        where T1 : notnull
    {
        if (getter(t1, out var value))
            return value;
        lock (locker)
        {
            return getter(t1, out value)
                ? value
                : setter(t1);
        }
    }

}





namespace AbsoluteEngine.Presets
{
    public record struct PNValue<T>(T Prev, T Next)
    {
        public static implicit operator PNValue<T>(T x) => PNValue.From(x);
        public static implicit operator T(PNValue<T> x) => x.Next;
        public PNValue<T> WithNext(T x) => new() { Next = x, Prev = Next };
    }
    public static class PNValue
    {
        public static PNValue<T> From<T>(T x) => new(x, x);
    }
}

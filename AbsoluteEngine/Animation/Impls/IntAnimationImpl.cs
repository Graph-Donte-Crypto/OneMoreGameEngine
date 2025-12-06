namespace AbsoluteEngine.Presets.Animation.Impls
{
    public class IntAnimationImpl : ITypeAnimationImpl<int, IntAnimationImpl>
    {
        public static int Add(int left, int right) => left + right;
        public static int Mul(int left, double value) => (int)(left * value);
        public static int Sub(int left, int right) => left - right;
    }
}

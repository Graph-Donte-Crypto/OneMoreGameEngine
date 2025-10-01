namespace SFML.Base.Transforms
{
    public static class Transforms
    {
        class SimpleTransformF(Func<float, float> func) : ITransformF
        {
            public Func<float, float> Func { get; } = func;
            public float Apply(float x) => Func(x);
        }
        class SimpleTransform(Func<double, double> func) : ITransform
        {
            public Func<double, double> Func { get; } = func;
            public double Apply(double x) => Func(x);
        }

        public static ITransform From(Func<float, float> func) => new SimpleTransformF(func);
        public static ITransform From(Func<double, double> func) => new SimpleTransform(func);

        public static float OutExpo(float x) => x == 1 ? 1 : 1 - MathF.Pow(2, -10 * x);
        const float c1 = 1.70158f;
        const float c3 = c1 + 1;
        public static float OutBack(float x) => 1 + c3 * MathF.Pow(x - 1, 3) + c1 * MathF.Pow(x - 1, 2);
        public static float InOutCubic(float x) => x < 0.5 ? 4 * x * x * x : 1 - MathF.Pow(-2 * x + 2, 3) / 2;
        public static float Linear(float x) => x;

        public static float InOutExpo(float x) {
            if (x == 0)
                return 0;
            if (x == 1)
                return 1;

            return x < 0.5
                ? MathF.Pow(2, 20 * x - 10) / 2
                : (2 - MathF.Pow(2, -20 * x + 10)) / 2;
        }
    }
}

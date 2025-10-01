namespace SFML.Base.Transforms
{
    public interface ITransform
    {
        public double Apply(double x);
    }
    public interface ITransformF : ITransform
    {
        double ITransform.Apply(double x) => Apply((float)x);
        public float Apply(float x);
    }
}

namespace ExperimentalGame.Other
{
    public static class GenMath
    {
        public static TimeSpan Min(TimeSpan t1, TimeSpan t2) => t1 < t2 ? t1 : t2;
        public static TimeSpan Min(TimeSpan t1, params TimeSpan[] array)
        {
            foreach (var item in array)
                t1 = Min(t1, item);
            return t1;
        }
    }
}

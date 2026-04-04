using SFML.Base.Math;
using SFML.System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AbsoluteEngine.TestDrive
{
    internal class Program
    {
        public static long NormalCount = 0;
        public static void Test(int i)
        {
            var x = Random.Shared.NextSingle();
            var y = Random.Shared.NextSingle();

            var v = new Vector2f(x, y);

            var n1 = v.Normalize();

            var n1m = n1.Mag();

            if (n1m == 1f)
                Interlocked.Increment(ref NormalCount);
        }

        static void Main(string[] args)
        {


            var iters = 1_000_000_000;
            Parallel.For(0, iters, Test);
            Console.WriteLine($"{NormalCount}, {(float)NormalCount / iters}");
        }
    }
}

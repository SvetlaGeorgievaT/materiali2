namespace RekursiqSqrt
{
    internal class Program
    {
        static double SumStep(int x,int n)
        {
            if (n == 1) return 1;
            else
            {
                return x + SumStep(x, n - 1);
            }
        }
        static void Main(string[] args)
        {
            Console.Write("x=");
            int x = int.Parse(Console.ReadLine());

            if (x != 0)
            {
                Console.Write("n=");
                int n = int.Parse(Console.ReadLine());
                Console.WriteLine($"sum={SumStep(x, n)}");
                int k=int.Parse(Console.ReadLine());
                Console.WriteLine($"sum={SumStep(x, k)}");
            }
        }
    }
}

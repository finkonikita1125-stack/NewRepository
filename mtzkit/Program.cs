using System.Text;

namespace _3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Введіть перше число: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введіть друге число: ");
            int b = Convert.ToInt32(Console.ReadLine());
            int nsd = Nsd(a, b);
            Console.WriteLine($"p = {a / nsd}; q = {b / nsd}");
        }
        static int Nsd(int a, int b)
        {
            while (b != 0) //за алгоритмом Евкліда
            {
                int n = b;
                b = a % b;
                a = n;
            }
            return a;
        }
    }
}

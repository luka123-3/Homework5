namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x = ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y = ");
            int y = Convert.ToInt32(Console.ReadLine());

            int m = x + y;
            Console.WriteLine("x + y = " + m);
            int m1 = x * y;
            Console.WriteLine("x * y = " + m1);

            if (x > y)
            {
                int m2 = x - y;
                Console.WriteLine("x - y = " + m2);
                if (y == 0)
                {
                Console.WriteLine("Division by zero is not allowed.");
                    return;
                }
                int m3 = x / y;
                Console.WriteLine("x / y = " + m3);
            }
            else
            {
                int m4 = y - x;
                Console.WriteLine("y - x = " + m4);
                if (x == 0)
                {
                    Console.WriteLine("Division by zero is not allowed.");
                    return;
                }
                int m5 = y / x;
                Console.WriteLine("y / x = " + m5);
            }
        }
    }
}

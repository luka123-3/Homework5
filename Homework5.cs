namespace ConsoleApp7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("X = ");
            int x = Convert.ToInt32(Console.ReadLine());
            for(int i = 2; i < x; i++)
            {
                if (i % 2 == 0)
                {
                    Console.WriteLine(i * i);
                }
            }
        }
    }
}

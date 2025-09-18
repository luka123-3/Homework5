namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("X = ");
            int x = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i <= 9; i++)
            {
                Console.WriteLine($"{x} * {i} = {(x * i)}");            
            }
        }
    }
}

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("x = ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("y = ");
            int y = Convert.ToInt32(Console.ReadLine());
            int z = x;
            x = y;  
            y = z;
            Console.WriteLine($"x = {x}, y = {y}");
        }
    }
}

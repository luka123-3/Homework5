namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("input: ");

            int k = Convert.ToInt32(Console.ReadLine());

            if ((k % 5) == 0)
            {
                Console.WriteLine("Output: YES");
            }
            else
            {
                Console.WriteLine("Output: NO");
            }
        }
    }
}

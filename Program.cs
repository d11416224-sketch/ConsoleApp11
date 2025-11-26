
namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int total = 0;

            plus2();
            plus2();
            Console.WriteLine(total);

            void plus2()
            {
                total += 2;
            }


        }
    }
}

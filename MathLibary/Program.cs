using MathLibrary2;
namespace MathLibrary
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MathTools2 math = new MathTools2();

            Console.WriteLine(math.Add(2, 5));
            Console.WriteLine(math.Multiply(2, 5));
        }
    }
}
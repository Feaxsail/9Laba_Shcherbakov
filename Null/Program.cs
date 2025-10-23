namespace Null
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string? name = null;
            string result = name ?? "Default";
            Console.WriteLine(name!.Length);

            int? number = null;
            number = 10;

        }
    }
}

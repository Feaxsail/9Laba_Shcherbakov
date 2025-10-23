namespace HomeWork_5


{
    internal class Program
    {
        static void PrintLength(string? input)
        {
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Строка отсутствует или пустая");
            }
            else
            {
                Console.WriteLine($"Длина строки: {input.Length} символов");
            }
        }
        static void Main(string[] args)
        {
            PrintLength("Hello");
            PrintLength("");
            PrintLength(null);
            PrintLength("Привет мир!");

        }
    }
}
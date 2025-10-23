namespace _3_Task
{
    internal class Program
    {
        public delegate void Logger(string message);
        static void Main(string[] args)
        {
            Logger del = LogToConsole;
            del("123321");
        }
        static void LogToConsole(string message) => Console.WriteLine($"Сообщение: {message}");
    }
}
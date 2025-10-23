namespace Delegate
{
    internal class Program
    {

        static void Main(string[] args)
        {
            MessageHandler handler = ShowMessage;
            handler("Hello");

            NumberHandler number = Double;
            number += Square;
            number(10);
                
        }
        static void ShowMessage(string message)
            { Console.WriteLine($"Message: {message}"); }

        static void Double(int number)
        {
            Console.WriteLine($"Удвоено: {number * 2} ");
        }
        static void Square(int number)
        {
            Console.WriteLine($"Квадрат: {number * number}");
        }

        public delegate void NumberHandler (int number);
        public delegate void MessageHandler(string text);
    }
}

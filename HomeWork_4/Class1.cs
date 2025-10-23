namespace HomeWork_4
{
    public delegate void TemperatureHandler(string message);
    internal class Thermometer
    {
        public event TemperatureHandler TemperatureTooHigh;
        public void Measure(int value)
        {
            Console.WriteLine($"Измерена температура: {value}°C");

            if (value > 100)
            {
                TemperatureTooHigh?.Invoke($"‼️ КРИТИЧЕСКАЯ ТЕМПЕРАТУРА: {value}°C");
            }
        }
    }
}

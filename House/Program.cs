namespace asfd
{
    class Aldsfkgf
    {
        static void Main(string[] args)
        {
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();

            tempSensor.OnOverheat += Notifier.SendTempAlert;
            motionSensor.onMotionDetected += Notifier.LogMotionEvent;

            Console.WriteLine("=== Симуляция умного дома ===");
            tempSensor.CheckTemperature(15);
            tempSensor.CheckTemperature(35);
            motionSensor.DetectedMotion(false);
            motionSensor.DetectedMotion(true);

            var smartLight = new SmartLight();
            smartLight.OnStateChanged += (isOn) =>
                Console.WriteLine(isOn ? "Свет включён" : "Свет выключен");

            smartLight.Toggle();
            smartLight.Toggle();

            string json = smartLight.ToJson();
            Console.WriteLine($"JSON: {json}");
        }
    }
}
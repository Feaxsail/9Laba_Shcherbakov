using Newtonsoft.Json;

public delegate void TemperatureEventHandler(string message);
public delegate void MotionEventHandler(string message);
public delegate void StateChangedHandler(bool isOn);
public delegate void BrightnessChangedHandler(int brightness);

public class TemperatureSensor
{
    public event TemperatureEventHandler OnOverheat;

    public void CheckTemperature(int currentTemp)
    {
        if (currentTemp > 30)
        {
            OnOverheat?.Invoke($"Критическая температура! {currentTemp}°C!");
        }
    }
}
public class MotionSensor
{
    public event MotionEventHandler onMotionDetected;

    public void DetectedMotion(bool isMotion)
    {
        if (isMotion == true)
            onMotionDetected?.Invoke("!! Обнаружено движение в коридоре!");
    }
}
public class Notifier
{
    public static void SendTempAlert(string message)
    {
        Console.WriteLine($"[Уведомление] {message}");
    }

    public static void LogMotionEvent(string message)
    {
        Console.WriteLine($"[Лог] {message} (время: {DateTime.Now})");
    }
}

public class SmartLight
{
    public bool IsOn { get; set; }
    public int Brightness { get; set; }

    public event StateChangedHandler OnStateChanged;
    public event BrightnessChangedHandler OnBrightnessChanged;

    public void Toggle()
    {
        IsOn = !IsOn;
        OnStateChanged?.Invoke(IsOn);
    }

    public void SetBrightness(int brightness)
    {
        Brightness = brightness;
        OnBrightnessChanged?.Invoke(Brightness);
    }
    public string ToJson()
    {
        return JsonConvert.SerializeObject(this, Formatting.Indented);
    }
    public static SmartLight FromJson(string json)
    {
        return JsonConvert.DeserializeObject<SmartLight>(json);
    }
}
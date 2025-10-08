using static SmartHome;

class SmartHome
{
    public delegate void TemperatureEventHandler(string message);
    public delegate void MotionEventHandler(string message);

    public class TemperatureSensor
    {
        public event TemperatureEventHandler OnOverheart;
        public void CheckTemperature(double currentTemp)
        {
            if (currentTemp > 30.0)
            {
                OnOverheart?.Invoke($"Внимание! Температура превысила 30°C: {currentTemp}°C");
            }
        }
    }
    public class MotionSensor
    {
    public event MotionEventHandler OnMotionDetected;

    public void DetectMotion(bool isMotion)
        {
            if (isMotion)
            {
            OnMotionDetected?.Invoke("Обнаружено движение!");
            }
        }
    }
    public class Notifier
    {
        public static void SendTemperatureAlert(string message)
        {
            Console.WriteLine($"[Уведомление] {message}");
        }

        public static void LogMitionEvent(string message)
        {
            Console.WriteLine($"[Лог] {message} (время: {DateTime.Now})");
        }
    }

}

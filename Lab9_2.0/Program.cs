using static SmartHome;

namespace Lab9_2._0
{
    internal class Program
    {
        public delegate void MassageHandler(string text);
        static void Main(string[] args)
        {
            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            tempSensor.OnOverheart += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMitionEvent;
            Console.WriteLine("=== Симуляция умного дома ===");
            tempSensor.CheckTemperature(15);
        }
    }

}

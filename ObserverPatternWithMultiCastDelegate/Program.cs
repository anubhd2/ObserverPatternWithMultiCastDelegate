using System;

namespace ObserverPatternDemo 
{
    // Subject (Publisher)
    public class Thermostat
    {
        // Event declaration: observers can subscribe/unsubscribe
        public event Action<float> OnTemperatureChange;

        private float? _currentTemperature;
        public float? CurrentTemperature
        {
            get => _currentTemperature;
            set
            {
                if (value != _currentTemperature)
                {
                    _currentTemperature = value;

                    // Notify all subscribers (if any)
                    OnTemperatureChange?.Invoke(value.Value);
                }
            }
        }
    }

    // Observer: Heater
    public class Heater
    {
        public float Temperature { get; set; }

        public Heater(float temperature) => Temperature = temperature;

        public void OnTemperatureChange(float newTemperature)
        {
            if (newTemperature < Temperature)
                Console.WriteLine("[HEATER] It's cold. Heater is ON.");
            else
                Console.WriteLine("[HEATER] Temperature is fine. Heater is OFF.");
        }
    }

    // Observer: Cooler
    public class Cooler
    {
        public float Temperature { get; set; }

        public Cooler(float temperature) => Temperature = temperature;

        public void OnTemperatureChange(float newTemperature)
        {
            if (newTemperature > Temperature)
                Console.WriteLine("[COOLER] It's hot. Cooler is ON.");
            else
                Console.WriteLine("[COOLER] Temperature is fine. Cooler is OFF.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create subject
            Thermostat thermostat = new Thermostat();

            // Create observers
            Heater heater = new Heater(60);
            Cooler cooler = new Cooler(80);

            // Subscribe both observers
            thermostat.OnTemperatureChange += heater.OnTemperatureChange;
            thermostat.OnTemperatureChange += cooler.OnTemperatureChange;

            Console.WriteLine("\n--- First Reading: 25 ---");
            thermostat.CurrentTemperature = 25;

            Console.WriteLine("\n--- Second Reading: 90 ---");
            thermostat.CurrentTemperature = 90;

            // Unsubscribe Heater
            Console.WriteLine("\n--Unsubscribe Heater");
            thermostat.OnTemperatureChange -= heater.OnTemperatureChange;

            Console.WriteLine("\n--- Third Reading: 30 ---");
            thermostat.CurrentTemperature = 30;

            Console.ReadLine();
        }
    }
}

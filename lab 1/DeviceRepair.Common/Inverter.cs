using System;

namespace DeviceRepair.Common
{
    public class Inverter : Device
    {
        public int CapacityWatts { get; set; }
        public int BatteryVoltage { get; set; }
        public bool IsHybrid { get; set; }

        public Inverter(string brand, string model) : base(brand, model) { }

        // Новий метод для лаби 2: генерація випадкового об'єкта
        public static Inverter CreateNew()
        {
            var random = new Random();
            return new Inverter($"Must-{random.Next(100, 999)}", $"Pro-{random.Next(1, 10)}")
            {
                CapacityWatts = random.Next(1000, 10000), // Потужність від 1 до 10 кВт
                BatteryVoltage = random.Next(12, 49),     // Напруга
                IsHybrid = random.Next(2) == 0            // Випадково true або false
            };
        }
    }
}
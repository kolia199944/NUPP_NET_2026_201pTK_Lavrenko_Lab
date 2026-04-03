using System;

namespace DeviceRepair.Common
{
    public class Device : IEntity
    {
        public Guid Id { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }

        public delegate void RepairHandler(string message);
        public event RepairHandler OnRepaired;

        public static int TotalDevicesProcessed;

        static Device()
        {
            TotalDevicesProcessed = 0;
        }

        public Device(string brand, string model)
        {
            Id = Guid.NewGuid();
            Brand = brand;
            Model = model;
            TotalDevicesProcessed++;
        }

        public Device() : this("Unknown", "Unknown") { }

        public virtual void PerformRepair()
        {
            // Виклик події при завершенні ремонту
            OnRepaired?.Invoke($"Пристрій {Brand} {Model} успішно відремонтовано.");
        }
        public static void ShowTotalDevices()
        {
            Console.WriteLine($"Загальна кількість зареєстрованих пристроїв: {TotalDevicesProcessed}");
        }
    }
}

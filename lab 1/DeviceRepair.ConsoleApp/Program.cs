using System;
using System.Linq;
using DeviceRepair.Common;

namespace DeviceRepair.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестування CRUD сервісу ===");

            // Створення сервісу
            var inverterService = new CrudService<Inverter>();

            // 1. Create (Створення)
            var myInverter = new Inverter("Must", "PV18-3024 Pro")
            {
                CapacityWatts = 3000,
                BatteryVoltage = 24,
                IsHybrid = true
            };
            
            // Підписка на подію (Делегат)
            myInverter.OnRepaired += message => Console.WriteLine($"[Сповіщення]: {message}");

            inverterService.Create(myInverter);
            Console.WriteLine($"Додано інвертор: {myInverter.Brand} {myInverter.Model}");

            // 2. ReadAll (Вивід усіх)
            var allInverters = inverterService.ReadAll();
            Console.WriteLine($"\nВсього інверторів у базі: {allInverters.Count()}");

            // Виклик методу (який викличе подію)
            myInverter.PerformRepair();

            // Виклик статичного методу
            Device.ShowTotalDevices();

            // Тестування методу розширення на іншому класі
            var order = new RepairOrder { CustomerName = "Олександр", TotalCost = 1500 };
            Console.WriteLine($"\nВартість ремонту до знижки: {order.TotalCost} грн");
            order.ApplyDiscount(10); // Застосовуємо метод розширення
            Console.WriteLine($"Вартість після знижки (10%): {order.TotalCost} грн");

            // 3. Тестування додаткового завдання (Серіалізація)
            string filePath = "inverters_data.json";
            inverterService.Save(filePath);
            Console.WriteLine($"\nДані збережено у файл {filePath}");

            var newService = new CrudService<Inverter>();
            newService.Load(filePath);
            Console.WriteLine($"Завантажено інверторів з файлу: {newService.ReadAll().Count()}");

            Console.ReadLine();
        }
    }
}
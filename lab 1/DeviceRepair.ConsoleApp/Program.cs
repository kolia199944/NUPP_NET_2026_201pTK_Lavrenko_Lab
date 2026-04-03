using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DeviceRepair.Common;

namespace DeviceRepair.ConsoleApp
{
    class Program
    {
        private static readonly object _consoleLock = new object();

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== Лабораторна робота 2: Багатопотоковість та LINQ ===");

            var service = new CrudServiceAsync<Inverter>();
            int itemsToGenerate = 1500;

            Console.WriteLine($"\nГенерація {itemsToGenerate} інверторів...");

            // Паралельне створення об'єктів (Parallel.For)
            Parallel.For(0, itemsToGenerate, i =>
            {
                var newInverter = Inverter.CreateNew();
                
                // Виводимо перші 5 для демонстрації (блокуємо консоль, щоб текст не "злипнувся")
                if (i < 5)
                {
                    lock (_consoleLock)
                    {
                        Console.WriteLine($"[Потік {Thread.CurrentThread.ManagedThreadId}] Створено: {newInverter.Brand} {newInverter.CapacityWatts}W");
                    }
                }
                
                service.CreateAsync(newInverter).GetAwaiter().GetResult();
            });

            var allItems = await service.ReadAllAsync();
            Console.WriteLine($"\nУспішно збережено: {allItems.Count()} інверторів.");

            // Використання LINQ
            var maxCapacity = allItems.Max(i => i.CapacityWatts);
            var minCapacity = allItems.Min(i => i.CapacityWatts);
            var avgCapacity = allItems.Average(i => i.CapacityWatts);

            Console.WriteLine("\n=== Статистика (LINQ) ===");
            Console.WriteLine($"Максимальна потужність: {maxCapacity} Вт");
            Console.WriteLine($"Мінімальна потужність: {minCapacity} Вт");
            Console.WriteLine($"Середня потужність: {Math.Round(avgCapacity, 2)} Вт");

            // Демонстрація пагінації
            int page = 2;
            int size = 3;
            var pagedItems = await service.ReadAllAsync(page, size);
            
            Console.WriteLine($"\n=== Пагінація (Сторінка {page}, {size} елементи) ===");
            foreach (var item in pagedItems)
            {
                Console.WriteLine($"- {item.Brand} {item.Model} ({item.CapacityWatts}W)");
            }

            // Асинхронне збереження у файл
            string filePath = "parallel_data.json";
            Console.WriteLine($"\nЗбереження у файл {filePath}...");
            bool saved = await service.SaveAsync(filePath);
            Console.WriteLine(saved ? "Успішно збережено!" : "Помилка збереження.");
        }
    }
}
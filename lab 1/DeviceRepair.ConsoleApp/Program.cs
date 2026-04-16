using DeviceRepair.Infrastructure;
using System;
using System.Threading.Tasks;

namespace DeviceRepair.ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using var context = new DeviceRepairContext();
            
            // "Костиль" студента: створює БД без міграцій
            await context.Database.EnsureDeletedAsync(); // Очищаємо стару, якщо була
            await context.Database.EnsureCreatedAsync();
            Console.WriteLine("База даних SQLite створена!");

            var shopRepo = new Repository<ShopModel>(context);
            var inverterRepo = new Repository<InverterModel>(context);

            var shop = new ShopModel { Id = Guid.NewGuid(), Name = "Ремонт ПК" };
            await shopRepo.CreateAsync(shop);

            var inverter = new InverterModel 
            { 
                Id = Guid.NewGuid(), 
                Brand = "Must", 
                CapacityWatts = 3000, 
                ShopId = shop.Id 
            };
            await inverterRepo.CreateAsync(inverter);

            var inverters = await inverterRepo.ReadAllAsync();
            foreach (var inv in inverters)
            {
                Console.WriteLine($"Збережено в БД: {inv.Brand}, Потужність: {inv.CapacityWatts} Вт");
            }
        }
    }
}
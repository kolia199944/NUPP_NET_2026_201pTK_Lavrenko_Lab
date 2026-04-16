using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DeviceRepair.Infrastructure
{
    // 1. Моделі
    public class ShopModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public List<DeviceModel> Devices { get; set; } = new();
    }

    public class DiagnosticReportModel
    {
        public Guid Id { get; set; }
        public string Issue { get; set; }
        public Guid DeviceId { get; set; }
        public DeviceModel Device { get; set; }
    }

    public class DeviceModel
    {
        public Guid Id { get; set; }
        public string Brand { get; set; }
        public Guid ShopId { get; set; }
        public ShopModel Shop { get; set; }
        public DiagnosticReportModel Report { get; set; }
    }

    public class InverterModel : DeviceModel
    {
        public int CapacityWatts { get; set; }
    }

    // 2. Контекст БД
    public class DeviceRepairContext : DbContext
    {
        public DbSet<ShopModel> Shops { get; set; }
        public DbSet<DeviceModel> Devices { get; set; }
        public DbSet<InverterModel> Inverters { get; set; }
        public DbSet<DiagnosticReportModel> Reports { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=simple_repair.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeviceModel>().ToTable("Devices");
            modelBuilder.Entity<InverterModel>().ToTable("Inverters");
        }
    }
}
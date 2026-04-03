using System;

namespace DeviceRepair.Common
{
    public class RepairOrder : IEntity
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public double TotalCost { get; set; }
        public DateTime OrderDate { get; set; }

        public RepairOrder()
        {
            Id = Guid.NewGuid();
            OrderDate = DateTime.Now;
        }
    }
}
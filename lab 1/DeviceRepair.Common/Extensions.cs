namespace DeviceRepair.Common
{
    public static class OrderExtensions
    {
        public static void ApplyDiscount(this RepairOrder order, double discountPercent)
        {
            order.TotalCost -= order.TotalCost * (discountPercent / 100);
        }
    }
}
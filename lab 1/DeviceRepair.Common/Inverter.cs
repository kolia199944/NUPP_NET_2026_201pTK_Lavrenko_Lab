namespace DeviceRepair.Common
{
    public class Inverter : Device
    {
        public int CapacityWatts { get; set; }
        public int BatteryVoltage { get; set; }
        public bool IsHybrid { get; set; }

        public Inverter(string brand, string model) : base(brand, model)
        {
        }
    }
}
namespace DeviceRepair.Common
{
    public class Computer : Device
    {
        public int RamGb { get; set; }
        public string Processor { get; set; }
        public bool HasDedicatedGpu { get; set; }

        public Computer(string brand, string model) : base(brand, model)
        {
        }
    }
}
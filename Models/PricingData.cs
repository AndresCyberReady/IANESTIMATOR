namespace IANESTIMATOR.Models
{
    public class PricingData
    {
        public List<Material> Materials { get; set; } = new();
        public List<Hardware> HardwareItems { get; set; } = new();

        /// <summary>
        /// Finish prices per square foot
        /// </summary>
        public Dictionary<FinishOption, decimal> FinishPricesPerSquareFoot { get; set; } = new();

        /// <summary>
        /// Door style complexity multipliers (affects labor)
        /// </summary>
        public Dictionary<DoorStyle, decimal> DoorStyleMultipliers { get; set; } = new();

        /// <summary>
        /// Default labor rate per hour
        /// </summary>
        public decimal DefaultLaborRatePerHour { get; set; } = 65.00m;

        /// <summary>
        /// Default waste factor percentage for materials
        /// </summary>
        public decimal DefaultWasteFactorPercent { get; set; } = 12.0m;

        /// <summary>
        /// Default tax rate
        /// </summary>
        public decimal DefaultTaxRate { get; set; } = 0.0825m;  // 8.25%

        /// <summary>
        /// Last time pricing was updated
        /// </summary>
        public DateTime LastUpdated { get; set; } = DateTime.Now;

        /// <summary>
        /// Get material by type
        /// </summary>
        public Material? GetMaterial(MaterialType type)
        {
            return Materials.FirstOrDefault(m => m.Type == type);
        }

        /// <summary>
        /// Get hardware by type
        /// </summary>
        public Hardware? GetHardware(HardwareType type)
        {
            return HardwareItems.FirstOrDefault(h => h.Type == type);
        }

        /// <summary>
        /// Get finish price per square foot
        /// </summary>
        public decimal GetFinishPrice(FinishOption finish)
        {
            return FinishPricesPerSquareFoot.TryGetValue(finish, out var price) ? price : 0m;
        }

        /// <summary>
        /// Get door style multiplier
        /// </summary>
        public decimal GetDoorStyleMultiplier(DoorStyle style)
        {
            return DoorStyleMultipliers.TryGetValue(style, out var mult) ? mult : 1.0m;
        }
    }
}

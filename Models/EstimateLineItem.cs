namespace IANESTIMATOR.Models
{
    public class EstimateLineItem
    {
        public ItemCategory Category { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal Quantity { get; set; }
        public string Unit { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Calculate extended price (quantity * unit price)
        /// </summary>
        public decimal ExtendedPrice => Math.Round(Quantity * UnitPrice, 2);

        /// <summary>
        /// Create a formatted line for display
        /// </summary>
        public string GetDisplayLine()
        {
            return $"{Description}: {Quantity:0.##} {Unit} @ {UnitPrice:C} = {ExtendedPrice:C}";
        }
    }
}

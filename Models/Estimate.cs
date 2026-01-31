namespace IANESTIMATOR.Models
{
    public class Estimate
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Project Information
        public string ProjectName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string CustomerCity { get; set; } = string.Empty;
        public string CustomerState { get; set; } = string.Empty;
        public string CustomerZip { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;

        // Dates
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public DateTime? ExpirationDate { get; set; }

        // Cabinets in this estimate
        public List<Cabinet> Cabinets { get; set; } = new();

        // Calculated line items
        public List<EstimateLineItem> LineItems { get; set; } = new();

        // Cut list for sheet goods
        public List<CutListItem> CutList { get; set; } = new();

        // Configuration
        public decimal WasteFactorPercent { get; set; } = 12.0m;
        public decimal LaborRatePerHour { get; set; } = 65.00m;
        public decimal TaxRate { get; set; } = 0.0825m;  // 8.25%

        // Labor
        public decimal EstimatedLaborHours { get; set; }

        // Cost Breakdown (calculated)
        public decimal MaterialsCost { get; set; }
        public decimal HardwareCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal FinishCost { get; set; }
        public decimal WasteCost { get; set; }

        /// <summary>
        /// Subtotal before tax
        /// </summary>
        public decimal SubTotal => MaterialsCost + HardwareCost + LaborCost + FinishCost + WasteCost;

        /// <summary>
        /// Calculated tax amount
        /// </summary>
        public decimal TaxAmount => Math.Round(SubTotal * TaxRate, 2);

        /// <summary>
        /// Grand total including tax
        /// </summary>
        public decimal GrandTotal => SubTotal + TaxAmount;

        // Timeline
        public int EstimatedWorkingDays { get; set; }

        // Notes
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Get total cabinet count (including quantities)
        /// </summary>
        public int TotalCabinetCount => Cabinets.Sum(c => c.Quantity);

        /// <summary>
        /// Get total door count
        /// </summary>
        public int TotalDoorCount => Cabinets.Sum(c => c.NumberOfDoors * c.Quantity);

        /// <summary>
        /// Get total drawer count
        /// </summary>
        public int TotalDrawerCount => Cabinets.Sum(c => c.NumberOfDrawers * c.Quantity);

        /// <summary>
        /// Get line items by category
        /// </summary>
        public IEnumerable<EstimateLineItem> GetLineItemsByCategory(ItemCategory category)
        {
            return LineItems.Where(li => li.Category == category);
        }

        /// <summary>
        /// Get subtotal for a specific category
        /// </summary>
        public decimal GetCategorySubtotal(ItemCategory category)
        {
            return GetLineItemsByCategory(category).Sum(li => li.ExtendedPrice);
        }

        /// <summary>
        /// Get customer full address
        /// </summary>
        public string GetFullAddress()
        {
            var parts = new List<string>();
            if (!string.IsNullOrWhiteSpace(CustomerAddress)) parts.Add(CustomerAddress);

            var cityStateZip = new List<string>();
            if (!string.IsNullOrWhiteSpace(CustomerCity)) cityStateZip.Add(CustomerCity);
            if (!string.IsNullOrWhiteSpace(CustomerState)) cityStateZip.Add(CustomerState);
            if (!string.IsNullOrWhiteSpace(CustomerZip)) cityStateZip.Add(CustomerZip);

            if (cityStateZip.Count > 0)
            {
                parts.Add(string.Join(", ", cityStateZip.Take(2)) + " " + (cityStateZip.Count > 2 ? cityStateZip[2] : ""));
            }

            return string.Join(Environment.NewLine, parts).Trim();
        }

        /// <summary>
        /// Generate estimate number based on date and ID
        /// </summary>
        public string GetEstimateNumber()
        {
            return $"EST-{CreatedDate:yyyy}-{Id.ToString()[..4].ToUpper()}";
        }

        /// <summary>
        /// Clear all calculated values for recalculation
        /// </summary>
        public void ClearCalculations()
        {
            LineItems.Clear();
            CutList.Clear();
            MaterialsCost = 0;
            HardwareCost = 0;
            LaborCost = 0;
            FinishCost = 0;
            WasteCost = 0;
            EstimatedLaborHours = 0;
            EstimatedWorkingDays = 0;
        }
    }
}

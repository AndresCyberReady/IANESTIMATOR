namespace IANESTIMATOR.Models
{
    public class Material
    {
        public MaterialType Type { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;  // "Sheet Goods", "Hardwood"
        public decimal PricePerUnit { get; set; }
        public string Unit { get; set; } = string.Empty;  // "4x8 sheet", "board foot", "linear foot"

        // Sheet dimensions (for sheet goods)
        public decimal SheetWidth { get; set; } = 48;   // inches (4 feet)
        public decimal SheetHeight { get; set; } = 96;  // inches (8 feet)
        public decimal Thickness { get; set; }  // inches (0.75, 0.5, 0.25, etc.)

        /// <summary>
        /// Calculate area of a standard sheet in square inches
        /// </summary>
        public decimal SheetAreaSquareInches => SheetWidth * SheetHeight;

        /// <summary>
        /// Calculate area of a standard sheet in square feet
        /// </summary>
        public decimal SheetAreaSquareFeet => (SheetWidth * SheetHeight) / 144m;

        /// <summary>
        /// Check if this is a sheet goods material
        /// </summary>
        public bool IsSheetGood => Category == "Sheet Goods";

        /// <summary>
        /// Check if this is a hardwood material
        /// </summary>
        public bool IsHardwood => Category == "Hardwood";
    }
}

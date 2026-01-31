namespace IANESTIMATOR.Models
{
    public class CutListItem
    {
        public string PartName { get; set; } = string.Empty;  // "Side Panel", "Top", "Bottom", "Door", "Drawer Front"
        public string CabinetReference { get; set; } = string.Empty;  // "B24-1" (cabinet name + instance)
        public MaterialType Material { get; set; }
        public decimal Length { get; set; }   // inches (grain direction)
        public decimal Width { get; set; }    // inches (cross grain)
        public decimal Thickness { get; set; } // inches
        public int Quantity { get; set; } = 1;
        public string EdgeBanding { get; set; } = "None";  // "Front", "Front+Back", "All Edges", "None"
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Calculate area of this part in square inches
        /// </summary>
        public decimal AreaSquareInches => Length * Width * Quantity;

        /// <summary>
        /// Calculate area of this part in square feet
        /// </summary>
        public decimal AreaSquareFeet => AreaSquareInches / 144m;

        /// <summary>
        /// Get formatted dimensions string
        /// </summary>
        public string GetDimensionString()
        {
            return $"{Length:0.###}\" x {Width:0.###}\" x {Thickness:0.###}\"";
        }

        /// <summary>
        /// Get a display-friendly material name
        /// </summary>
        public string GetMaterialDisplayName()
        {
            return Material.ToString().Replace("_", " ");
        }
    }
}

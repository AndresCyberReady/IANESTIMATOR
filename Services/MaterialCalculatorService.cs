using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR.Services
{
    public class MaterialCalculatorService
    {
        /// <summary>
        /// Calculate all material requirements for a single cabinet
        /// </summary>
        public MaterialRequirements CalculateForCabinet(Cabinet cabinet)
        {
            return new MaterialRequirements
            {
                CarcassAreaSquareInches = cabinet.CalculateCarcassArea(),
                BackPanelAreaSquareInches = cabinet.CalculateBackPanelArea(),
                DoorAreaSquareInches = cabinet.CalculateDoorArea(),
                DrawerFrontAreaSquareInches = cabinet.CalculateDrawerFrontArea(),
                FaceFrameLinearInches = cabinet.CalculateFaceFrameLinearInches(),
                EdgeBandingLinearInches = CalculateEdgeBanding(cabinet)
            };
        }

        /// <summary>
        /// Calculate total material requirements for all cabinets
        /// </summary>
        public MaterialRequirements CalculateTotal(IEnumerable<Cabinet> cabinets)
        {
            var total = new MaterialRequirements();

            foreach (var cabinet in cabinets)
            {
                var cabinetReqs = CalculateForCabinet(cabinet);
                total.CarcassAreaSquareInches += cabinetReqs.CarcassAreaSquareInches;
                total.BackPanelAreaSquareInches += cabinetReqs.BackPanelAreaSquareInches;
                total.DoorAreaSquareInches += cabinetReqs.DoorAreaSquareInches;
                total.DrawerFrontAreaSquareInches += cabinetReqs.DrawerFrontAreaSquareInches;
                total.FaceFrameLinearInches += cabinetReqs.FaceFrameLinearInches;
                total.EdgeBandingLinearInches += cabinetReqs.EdgeBandingLinearInches;
            }

            return total;
        }

        /// <summary>
        /// Calculate edge banding linear inches needed
        /// </summary>
        private decimal CalculateEdgeBanding(Cabinet cabinet)
        {
            // Edge banding is applied to:
            // - Exposed shelf edges (front edge of each shelf)
            // - Door edges (all 4 sides of each door)
            // - Drawer front edges (all 4 sides)

            decimal shelfEdges = cabinet.NumberOfShelves * (cabinet.Width - 1.5m) * cabinet.Quantity;

            // Doors: perimeter of each door
            decimal doorWidth = cabinet.NumberOfDoors > 0 ? cabinet.Width / cabinet.NumberOfDoors : 0;
            decimal doorPerimeter = 2 * (doorWidth + cabinet.Height) * cabinet.NumberOfDoors * cabinet.Quantity;

            // Drawer fronts: simplified calculation
            decimal drawerPerimeter = cabinet.NumberOfDrawers > 0
                ? 2 * (cabinet.Width + 8) * cabinet.NumberOfDrawers * cabinet.Quantity // Assuming ~8" drawer height avg
                : 0;

            return shelfEdges + doorPerimeter + drawerPerimeter;
        }

        /// <summary>
        /// Calculate number of sheets required for a given area with waste factor
        /// </summary>
        public int CalculateSheetsRequired(decimal areaSquareInches, decimal wasteFactorPercent)
        {
            if (areaSquareInches <= 0) return 0;

            decimal sheetArea = Constants.SheetAreaSquareInches;
            decimal usableArea = sheetArea * (1 - wasteFactorPercent / 100m);

            return (int)Math.Ceiling(areaSquareInches / usableArea);
        }

        /// <summary>
        /// Calculate sheets required for carcass material
        /// </summary>
        public int CalculateCarcassSheetsRequired(IEnumerable<Cabinet> cabinets, decimal wasteFactorPercent)
        {
            var total = CalculateTotal(cabinets);
            return CalculateSheetsRequired(total.CarcassAreaSquareInches, wasteFactorPercent);
        }

        /// <summary>
        /// Calculate sheets required for door material
        /// </summary>
        public int CalculateDoorSheetsRequired(IEnumerable<Cabinet> cabinets, decimal wasteFactorPercent)
        {
            var total = CalculateTotal(cabinets);
            decimal doorAndDrawerArea = total.DoorAreaSquareInches + total.DrawerFrontAreaSquareInches;
            return CalculateSheetsRequired(doorAndDrawerArea, wasteFactorPercent);
        }

        /// <summary>
        /// Calculate 1/4" back panels sheets required
        /// </summary>
        public int CalculateBackPanelSheetsRequired(IEnumerable<Cabinet> cabinets, decimal wasteFactorPercent)
        {
            var total = CalculateTotal(cabinets);
            return CalculateSheetsRequired(total.BackPanelAreaSquareInches, wasteFactorPercent);
        }

        /// <summary>
        /// Calculate board feet for face frames (assuming 1.5" wide stiles/rails)
        /// </summary>
        public decimal CalculateFaceFrameBoardFeet(IEnumerable<Cabinet> cabinets)
        {
            var total = CalculateTotal(cabinets);
            // Board foot = (thickness * width * length) / 144
            // Face frames are 3/4" thick x 1.5" wide
            decimal boardFeet = (0.75m * 1.5m * total.FaceFrameLinearInches) / 144m;

            // Add 20% for waste on hardwood
            return boardFeet * 1.20m;
        }

        /// <summary>
        /// Calculate edge banding in linear feet
        /// </summary>
        public decimal CalculateEdgeBandingLinearFeet(IEnumerable<Cabinet> cabinets)
        {
            var total = CalculateTotal(cabinets);
            // Add 10% for waste
            return FormatHelper.InchesToFeet(total.EdgeBandingLinearInches) * 1.10m;
        }
    }

    /// <summary>
    /// Material requirements breakdown
    /// </summary>
    public class MaterialRequirements
    {
        public decimal CarcassAreaSquareInches { get; set; }
        public decimal BackPanelAreaSquareInches { get; set; }
        public decimal DoorAreaSquareInches { get; set; }
        public decimal DrawerFrontAreaSquareInches { get; set; }
        public decimal FaceFrameLinearInches { get; set; }
        public decimal EdgeBandingLinearInches { get; set; }

        public decimal TotalCarcassSquareFeet => FormatHelper.SquareInchesToSquareFeet(CarcassAreaSquareInches);
        public decimal TotalDoorSquareFeet => FormatHelper.SquareInchesToSquareFeet(DoorAreaSquareInches + DrawerFrontAreaSquareInches);
        public decimal TotalFaceFrameLinearFeet => FormatHelper.InchesToFeet(FaceFrameLinearInches);
        public decimal TotalEdgeBandingLinearFeet => FormatHelper.InchesToFeet(EdgeBandingLinearInches);
    }
}

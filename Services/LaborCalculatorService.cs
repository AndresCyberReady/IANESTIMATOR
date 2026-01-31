using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR.Services
{
    public class LaborCalculatorService
    {
        /// <summary>
        /// Calculate labor hours for a single cabinet
        /// </summary>
        public decimal CalculateForCabinet(Cabinet cabinet)
        {
            // Get base hours for cabinet type
            decimal baseHours = Constants.GetBaseLaborHours(cabinet.CabinetType);

            // Apply door style complexity multiplier
            decimal doorStyleMultiplier = Constants.GetDoorStyleMultiplier(cabinet.DoorStyle);
            baseHours *= doorStyleMultiplier;

            // Add time for each drawer (0.5 hours per drawer)
            baseHours += cabinet.NumberOfDrawers * 0.5m;

            // Add time for extra doors beyond 2
            if (cabinet.NumberOfDoors > 2)
            {
                baseHours += (cabinet.NumberOfDoors - 2) * 0.25m;
            }

            // Add time for extra shelves beyond 1
            if (cabinet.NumberOfShelves > 1)
            {
                baseHours += (cabinet.NumberOfShelves - 1) * 0.15m;
            }

            // Add finishing time
            baseHours += Constants.GetFinishLaborHours(cabinet.Finish);

            // Face frame construction adds time
            if (cabinet.HasFaceFrame)
            {
                baseHours += 0.5m;
            }

            // Multiply by quantity
            return baseHours * cabinet.Quantity;
        }

        /// <summary>
        /// Calculate total labor hours for all cabinets
        /// </summary>
        public decimal CalculateTotal(IEnumerable<Cabinet> cabinets)
        {
            return cabinets.Sum(c => CalculateForCabinet(c));
        }

        /// <summary>
        /// Calculate labor cost based on hours and rate
        /// </summary>
        public decimal CalculateLaborCost(IEnumerable<Cabinet> cabinets, decimal laborRate)
        {
            decimal totalHours = CalculateTotal(cabinets);
            return Math.Round(totalHours * laborRate, 2);
        }

        /// <summary>
        /// Estimate working days based on labor hours
        /// </summary>
        public int EstimateWorkingDays(decimal laborHours, decimal hoursPerDay = 8)
        {
            if (laborHours <= 0) return 0;
            return (int)Math.Ceiling(laborHours / hoursPerDay);
        }

        /// <summary>
        /// Get labor breakdown by category for detailed reporting
        /// </summary>
        public LaborBreakdown GetLaborBreakdown(IEnumerable<Cabinet> cabinets)
        {
            var breakdown = new LaborBreakdown();

            foreach (var cabinet in cabinets)
            {
                // Base construction
                decimal baseHours = Constants.GetBaseLaborHours(cabinet.CabinetType) * cabinet.Quantity;
                breakdown.CabinetConstruction += baseHours;

                // Door/drawer construction
                decimal doorStyleMultiplier = Constants.GetDoorStyleMultiplier(cabinet.DoorStyle);
                decimal doorHours = (baseHours * (doorStyleMultiplier - 1)) +
                                   (cabinet.NumberOfDrawers * 0.5m * cabinet.Quantity);
                breakdown.DoorDrawerConstruction += doorHours;

                // Face frame
                if (cabinet.HasFaceFrame)
                {
                    breakdown.FaceFrameConstruction += 0.5m * cabinet.Quantity;
                }

                // Finishing
                breakdown.Finishing += Constants.GetFinishLaborHours(cabinet.Finish) * cabinet.Quantity;

                // Hardware installation (estimated at 0.25 hours per cabinet)
                breakdown.HardwareInstallation += 0.25m * cabinet.Quantity;
            }

            return breakdown;
        }
    }

    /// <summary>
    /// Labor breakdown by category
    /// </summary>
    public class LaborBreakdown
    {
        public decimal CabinetConstruction { get; set; }
        public decimal DoorDrawerConstruction { get; set; }
        public decimal FaceFrameConstruction { get; set; }
        public decimal Finishing { get; set; }
        public decimal HardwareInstallation { get; set; }

        public decimal TotalHours => CabinetConstruction + DoorDrawerConstruction +
                                     FaceFrameConstruction + Finishing + HardwareInstallation;
    }
}

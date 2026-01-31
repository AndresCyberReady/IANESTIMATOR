using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR.Services
{
    public class HardwareCalculatorService
    {
        /// <summary>
        /// Calculate hardware requirements for a single cabinet
        /// </summary>
        public HardwareRequirements CalculateForCabinet(Cabinet cabinet)
        {
            var requirements = new HardwareRequirements();

            // Calculate hinges (2 per door, 3 for tall doors)
            int hingesPerDoor = Constants.GetHingesPerDoor(cabinet.Height);
            requirements.HingeCount = cabinet.NumberOfDoors * hingesPerDoor * cabinet.Quantity;

            // Drawer slides (1 pair per drawer)
            requirements.DrawerSlidesPairs = cabinet.NumberOfDrawers * cabinet.Quantity;

            // Pulls/Knobs (1 per door and 1 per drawer)
            requirements.PullsKnobsCount = (cabinet.NumberOfDoors + cabinet.NumberOfDrawers) * cabinet.Quantity;

            // Shelf pins (4 per adjustable shelf)
            requirements.ShelfPins = cabinet.NumberOfShelves * 4 * cabinet.Quantity;

            // Shelf clips (optional, for glass shelves - 0 for standard)
            requirements.ShelfClips = 0;

            // Cabinet screws (approximately 20 per cabinet for assembly)
            requirements.CabinetScrews = 20 * cabinet.Quantity;

            // Drawer box hardware (if using separate drawer boxes)
            requirements.DrawerBoxScrews = cabinet.NumberOfDrawers * 8 * cabinet.Quantity;

            return requirements;
        }

        /// <summary>
        /// Calculate total hardware requirements for all cabinets
        /// </summary>
        public HardwareRequirements CalculateTotal(IEnumerable<Cabinet> cabinets)
        {
            var total = new HardwareRequirements();

            foreach (var cabinet in cabinets)
            {
                var cabinetReqs = CalculateForCabinet(cabinet);
                total.HingeCount += cabinetReqs.HingeCount;
                total.DrawerSlidesPairs += cabinetReqs.DrawerSlidesPairs;
                total.PullsKnobsCount += cabinetReqs.PullsKnobsCount;
                total.ShelfPins += cabinetReqs.ShelfPins;
                total.ShelfClips += cabinetReqs.ShelfClips;
                total.CabinetScrews += cabinetReqs.CabinetScrews;
                total.DrawerBoxScrews += cabinetReqs.DrawerBoxScrews;
            }

            return total;
        }

        /// <summary>
        /// Calculate hardware cost based on cabinet selections
        /// </summary>
        public decimal CalculateHardwareCost(Cabinet cabinet, PricingData pricing)
        {
            decimal cost = 0;

            // Hinges
            var hinge = pricing.GetHardware(cabinet.HingeType);
            if (hinge != null)
            {
                int hingesPerDoor = Constants.GetHingesPerDoor(cabinet.Height);
                cost += hinge.PricePerUnit * cabinet.NumberOfDoors * hingesPerDoor * cabinet.Quantity;
            }

            // Drawer slides
            var slides = pricing.GetHardware(cabinet.DrawerSlideType);
            if (slides != null)
            {
                cost += slides.PricePerUnit * cabinet.NumberOfDrawers * cabinet.Quantity;
            }

            // Pulls/Knobs
            var pulls = pricing.GetHardware(cabinet.PullType);
            if (pulls != null)
            {
                int totalPulls = (cabinet.NumberOfDoors + cabinet.NumberOfDrawers) * cabinet.Quantity;
                cost += pulls.PricePerUnit * totalPulls;
            }

            return cost;
        }

        /// <summary>
        /// Calculate total hardware cost for all cabinets
        /// </summary>
        public decimal CalculateTotalHardwareCost(IEnumerable<Cabinet> cabinets, PricingData pricing)
        {
            return cabinets.Sum(c => CalculateHardwareCost(c, pricing));
        }
    }

    /// <summary>
    /// Hardware requirements breakdown
    /// </summary>
    public class HardwareRequirements
    {
        public int HingeCount { get; set; }
        public int DrawerSlidesPairs { get; set; }
        public int PullsKnobsCount { get; set; }
        public int ShelfPins { get; set; }
        public int ShelfClips { get; set; }
        public int CabinetScrews { get; set; }
        public int DrawerBoxScrews { get; set; }
    }
}

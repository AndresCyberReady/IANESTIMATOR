using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR.Services
{
    /// <summary>
    /// Main orchestrator service that coordinates all calculations
    /// </summary>
    public class CabinetCalculatorService
    {
        private readonly MaterialCalculatorService _materialCalc;
        private readonly HardwareCalculatorService _hardwareCalc;
        private readonly LaborCalculatorService _laborCalc;
        private readonly CutListService _cutListService;
        private readonly PricingService _pricingService;

        public CabinetCalculatorService()
        {
            _materialCalc = new MaterialCalculatorService();
            _hardwareCalc = new HardwareCalculatorService();
            _laborCalc = new LaborCalculatorService();
            _cutListService = new CutListService();
            _pricingService = new PricingService();
        }

        /// <summary>
        /// Calculate complete estimate for all cabinets
        /// </summary>
        public void CalculateEstimate(Estimate estimate)
        {
            if (estimate.Cabinets.Count == 0)
            {
                estimate.ClearCalculations();
                return;
            }

            estimate.ClearCalculations();
            var pricing = _pricingService.LoadPricing();

            // Calculate materials
            CalculateMaterialsCost(estimate, pricing);

            // Calculate hardware
            CalculateHardwareCost(estimate, pricing);

            // Calculate labor
            CalculateLaborCost(estimate);

            // Calculate finish cost
            CalculateFinishCost(estimate, pricing);

            // Calculate waste cost
            CalculateWasteCost(estimate);

            // Generate cut list
            estimate.CutList = _cutListService.GenerateCutList(estimate.Cabinets);

            // Estimate timeline
            estimate.EstimatedWorkingDays = _laborCalc.EstimateWorkingDays(
                estimate.EstimatedLaborHours, Constants.HoursPerWorkDay);
        }

        /// <summary>
        /// Calculate materials cost and add line items
        /// </summary>
        private void CalculateMaterialsCost(Estimate estimate, PricingData pricing)
        {
            var cabinets = estimate.Cabinets;
            decimal totalMaterialsCost = 0;

            // Group cabinets by carcass material
            var carcassByMaterial = cabinets.GroupBy(c => c.CarcassMaterial);
            foreach (var group in carcassByMaterial)
            {
                var material = pricing.GetMaterial(group.Key);
                if (material == null) continue;

                // Calculate sheets needed for this material
                var materialReqs = _materialCalc.CalculateTotal(group);
                int sheetsNeeded = _materialCalc.CalculateSheetsRequired(
                    materialReqs.CarcassAreaSquareInches,
                    estimate.WasteFactorPercent);

                if (sheetsNeeded > 0)
                {
                    decimal cost = sheetsNeeded * material.PricePerUnit;
                    totalMaterialsCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Materials,
                        Description = $"{material.DisplayName} (Carcass)",
                        Quantity = sheetsNeeded,
                        Unit = material.Unit,
                        UnitPrice = material.PricePerUnit
                    });
                }
            }

            // Group cabinets by door material
            var doorsByMaterial = cabinets.GroupBy(c => c.DoorMaterial);
            foreach (var group in doorsByMaterial)
            {
                var material = pricing.GetMaterial(group.Key);
                if (material == null) continue;

                var materialReqs = _materialCalc.CalculateTotal(group);
                decimal doorAndDrawerArea = materialReqs.DoorAreaSquareInches +
                                            materialReqs.DrawerFrontAreaSquareInches;

                int sheetsNeeded = _materialCalc.CalculateSheetsRequired(
                    doorAndDrawerArea,
                    estimate.WasteFactorPercent);

                if (sheetsNeeded > 0)
                {
                    decimal cost = sheetsNeeded * material.PricePerUnit;
                    totalMaterialsCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Materials,
                        Description = $"{material.DisplayName} (Doors/Drawers)",
                        Quantity = sheetsNeeded,
                        Unit = material.Unit,
                        UnitPrice = material.PricePerUnit
                    });
                }
            }

            // Back panels (1/4" plywood - use birch as standard)
            var backPanelMaterial = pricing.GetMaterial(MaterialType.Plywood_Birch);
            if (backPanelMaterial != null)
            {
                var totalReqs = _materialCalc.CalculateTotal(cabinets);
                int backPanelSheets = _materialCalc.CalculateSheetsRequired(
                    totalReqs.BackPanelAreaSquareInches,
                    estimate.WasteFactorPercent);

                if (backPanelSheets > 0)
                {
                    // Back panels are typically 50% of regular plywood price (1/4" vs 3/4")
                    decimal backPanelPrice = backPanelMaterial.PricePerUnit * 0.5m;
                    decimal cost = backPanelSheets * backPanelPrice;
                    totalMaterialsCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Materials,
                        Description = "Birch Plywood 1/4\" (Back Panels)",
                        Quantity = backPanelSheets,
                        Unit = "4x8 sheet",
                        UnitPrice = backPanelPrice
                    });
                }
            }

            // Face frame hardwood
            var faceFrameCabinets = cabinets.Where(c => c.HasFaceFrame).ToList();
            if (faceFrameCabinets.Any())
            {
                decimal boardFeet = _materialCalc.CalculateFaceFrameBoardFeet(faceFrameCabinets);
                if (boardFeet > 0)
                {
                    // Use maple as default face frame material
                    var hardwood = pricing.GetMaterial(MaterialType.Hardwood_Maple);
                    if (hardwood != null)
                    {
                        decimal cost = Math.Ceiling(boardFeet) * hardwood.PricePerUnit;
                        totalMaterialsCost += cost;

                        estimate.LineItems.Add(new EstimateLineItem
                        {
                            Category = ItemCategory.Materials,
                            Description = hardwood.DisplayName + " (Face Frames)",
                            Quantity = Math.Ceiling(boardFeet),
                            Unit = hardwood.Unit,
                            UnitPrice = hardwood.PricePerUnit
                        });
                    }
                }
            }

            // Edge banding
            decimal edgeBandingFeet = _materialCalc.CalculateEdgeBandingLinearFeet(cabinets);
            if (edgeBandingFeet > 0)
            {
                decimal edgeBandingPricePerFoot = 0.30m; // Standard edge banding
                decimal cost = edgeBandingFeet * edgeBandingPricePerFoot;
                totalMaterialsCost += cost;

                estimate.LineItems.Add(new EstimateLineItem
                {
                    Category = ItemCategory.Materials,
                    Description = "Edge Banding",
                    Quantity = Math.Ceiling(edgeBandingFeet),
                    Unit = "linear ft",
                    UnitPrice = edgeBandingPricePerFoot
                });
            }

            estimate.MaterialsCost = Math.Round(totalMaterialsCost, 2);
        }

        /// <summary>
        /// Calculate hardware cost and add line items
        /// </summary>
        private void CalculateHardwareCost(Estimate estimate, PricingData pricing)
        {
            var cabinets = estimate.Cabinets;
            var hwReqs = _hardwareCalc.CalculateTotal(cabinets);
            decimal totalHardwareCost = 0;

            // Group by hinge type
            var hingeGroups = cabinets.GroupBy(c => c.HingeType);
            foreach (var group in hingeGroups)
            {
                var hardware = pricing.GetHardware(group.Key);
                if (hardware == null) continue;

                int hingeCount = group.Sum(c =>
                {
                    int hingesPerDoor = Constants.GetHingesPerDoor(c.Height);
                    return c.NumberOfDoors * hingesPerDoor * c.Quantity;
                });

                if (hingeCount > 0)
                {
                    decimal cost = hingeCount * hardware.PricePerUnit;
                    totalHardwareCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Hardware,
                        Description = hardware.DisplayName,
                        Quantity = hingeCount,
                        Unit = hardware.Unit,
                        UnitPrice = hardware.PricePerUnit
                    });
                }
            }

            // Group by drawer slide type
            var slideGroups = cabinets.Where(c => c.NumberOfDrawers > 0).GroupBy(c => c.DrawerSlideType);
            foreach (var group in slideGroups)
            {
                var hardware = pricing.GetHardware(group.Key);
                if (hardware == null) continue;

                int slidePairs = group.Sum(c => c.NumberOfDrawers * c.Quantity);

                if (slidePairs > 0)
                {
                    decimal cost = slidePairs * hardware.PricePerUnit;
                    totalHardwareCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Hardware,
                        Description = hardware.DisplayName,
                        Quantity = slidePairs,
                        Unit = hardware.Unit,
                        UnitPrice = hardware.PricePerUnit
                    });
                }
            }

            // Group by pull type
            var pullGroups = cabinets.GroupBy(c => c.PullType);
            foreach (var group in pullGroups)
            {
                var hardware = pricing.GetHardware(group.Key);
                if (hardware == null) continue;

                int pullCount = group.Sum(c => (c.NumberOfDoors + c.NumberOfDrawers) * c.Quantity);

                if (pullCount > 0)
                {
                    decimal cost = pullCount * hardware.PricePerUnit;
                    totalHardwareCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Hardware,
                        Description = hardware.DisplayName,
                        Quantity = pullCount,
                        Unit = hardware.Unit,
                        UnitPrice = hardware.PricePerUnit
                    });
                }
            }

            // Shelf pins
            if (hwReqs.ShelfPins > 0)
            {
                decimal shelfPinPrice = 0.15m;
                decimal cost = hwReqs.ShelfPins * shelfPinPrice;
                totalHardwareCost += cost;

                estimate.LineItems.Add(new EstimateLineItem
                {
                    Category = ItemCategory.Hardware,
                    Description = "Shelf Pins",
                    Quantity = hwReqs.ShelfPins,
                    Unit = "each",
                    UnitPrice = shelfPinPrice
                });
            }

            estimate.HardwareCost = Math.Round(totalHardwareCost, 2);
        }

        /// <summary>
        /// Calculate labor cost
        /// </summary>
        private void CalculateLaborCost(Estimate estimate)
        {
            decimal totalHours = _laborCalc.CalculateTotal(estimate.Cabinets);
            estimate.EstimatedLaborHours = Math.Round(totalHours, 1);
            estimate.LaborCost = Math.Round(totalHours * estimate.LaborRatePerHour, 2);

            estimate.LineItems.Add(new EstimateLineItem
            {
                Category = ItemCategory.Labor,
                Description = "Cabinet Construction & Assembly",
                Quantity = estimate.EstimatedLaborHours,
                Unit = "hours",
                UnitPrice = estimate.LaborRatePerHour
            });
        }

        /// <summary>
        /// Calculate finish cost based on surface area
        /// </summary>
        private void CalculateFinishCost(Estimate estimate, PricingData pricing)
        {
            // Group cabinets by finish type
            var finishGroups = estimate.Cabinets
                .Where(c => c.Finish != FinishOption.Unfinished)
                .GroupBy(c => c.Finish);

            decimal totalFinishCost = 0;

            foreach (var group in finishGroups)
            {
                decimal pricePerSqFt = pricing.GetFinishPrice(group.Key);
                if (pricePerSqFt <= 0) continue;

                // Calculate total surface area for this finish group
                var totalReqs = _materialCalc.CalculateTotal(group);
                decimal totalSqFt = totalReqs.TotalCarcassSquareFeet +
                                   totalReqs.TotalDoorSquareFeet;

                // Both sides of doors/panels need finishing
                totalSqFt *= 1.5m; // Approximate for interior surfaces

                if (totalSqFt > 0)
                {
                    decimal cost = totalSqFt * pricePerSqFt;
                    totalFinishCost += cost;

                    estimate.LineItems.Add(new EstimateLineItem
                    {
                        Category = ItemCategory.Finish,
                        Description = FormatHelper.GetFinishName(group.Key),
                        Quantity = Math.Round(totalSqFt, 1),
                        Unit = "sq ft",
                        UnitPrice = pricePerSqFt
                    });
                }
            }

            estimate.FinishCost = Math.Round(totalFinishCost, 2);
        }

        /// <summary>
        /// Calculate waste cost (percentage of materials)
        /// </summary>
        private void CalculateWasteCost(Estimate estimate)
        {
            // Waste is already factored into sheet counts, but we can show it as a line item
            // This represents the additional cost due to waste factor
            decimal materialSubtotal = estimate.MaterialsCost;
            decimal wasteMultiplier = estimate.WasteFactorPercent / 100m;

            // The waste is the difference between what we calculated and what we'd need without waste
            // But since waste is already in the sheet calculations, we'll show it differently
            // We'll calculate what the "net" material cost would be and show waste as the difference

            // For transparency, we'll just note that waste factor is included
            estimate.WasteCost = 0; // Waste is already included in material sheets

            // Optional: Add a note line item
            // estimate.LineItems.Add(new EstimateLineItem
            // {
            //     Category = ItemCategory.Waste,
            //     Description = $"Waste Factor ({estimate.WasteFactorPercent}%) - Included in material quantities",
            //     Quantity = 1,
            //     Unit = "",
            //     UnitPrice = 0
            // });
        }

        /// <summary>
        /// Get quick estimate without full line items
        /// </summary>
        public EstimateSummary GetQuickEstimate(List<Cabinet> cabinets, decimal laborRate, decimal wastePercent)
        {
            var estimate = new Estimate
            {
                Cabinets = cabinets,
                LaborRatePerHour = laborRate,
                WasteFactorPercent = wastePercent
            };

            CalculateEstimate(estimate);

            return new EstimateSummary
            {
                TotalCabinets = estimate.TotalCabinetCount,
                TotalDoors = estimate.TotalDoorCount,
                TotalDrawers = estimate.TotalDrawerCount,
                MaterialsCost = estimate.MaterialsCost,
                HardwareCost = estimate.HardwareCost,
                LaborCost = estimate.LaborCost,
                FinishCost = estimate.FinishCost,
                SubTotal = estimate.SubTotal,
                GrandTotal = estimate.GrandTotal,
                EstimatedHours = estimate.EstimatedLaborHours,
                EstimatedDays = estimate.EstimatedWorkingDays
            };
        }
    }

    /// <summary>
    /// Quick estimate summary
    /// </summary>
    public class EstimateSummary
    {
        public int TotalCabinets { get; set; }
        public int TotalDoors { get; set; }
        public int TotalDrawers { get; set; }
        public decimal MaterialsCost { get; set; }
        public decimal HardwareCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal FinishCost { get; set; }
        public decimal SubTotal { get; set; }
        public decimal GrandTotal { get; set; }
        public decimal EstimatedHours { get; set; }
        public int EstimatedDays { get; set; }
    }
}

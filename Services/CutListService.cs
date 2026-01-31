using IANESTIMATOR.Models;

namespace IANESTIMATOR.Services
{
    public class CutListService
    {
        /// <summary>
        /// Generate a complete cut list for all cabinets
        /// </summary>
        public List<CutListItem> GenerateCutList(IEnumerable<Cabinet> cabinets)
        {
            var cutList = new List<CutListItem>();
            int cabinetIndex = 1;

            foreach (var cabinet in cabinets)
            {
                for (int q = 0; q < cabinet.Quantity; q++)
                {
                    string reference = cabinet.Quantity > 1
                        ? $"{cabinet.Name}-{q + 1}"
                        : cabinet.Name;

                    cutList.AddRange(GenerateCabinetCutList(cabinet, reference));
                    cabinetIndex++;
                }
            }

            return cutList;
        }

        /// <summary>
        /// Generate cut list for a single cabinet
        /// </summary>
        private List<CutListItem> GenerateCabinetCutList(Cabinet cabinet, string reference)
        {
            var parts = new List<CutListItem>();
            decimal thickness = Cabinet.CarcassThickness;
            decimal interiorWidth = cabinet.Width - (2 * thickness);

            // Side panels (2)
            parts.Add(new CutListItem
            {
                PartName = "Side Panel",
                CabinetReference = reference,
                Material = cabinet.CarcassMaterial,
                Length = cabinet.Height,
                Width = cabinet.Depth,
                Thickness = thickness,
                Quantity = 2,
                EdgeBanding = "Front",
                Notes = "Left and right sides"
            });

            // Top panel
            parts.Add(new CutListItem
            {
                PartName = "Top Panel",
                CabinetReference = reference,
                Material = cabinet.CarcassMaterial,
                Length = interiorWidth,
                Width = cabinet.Depth,
                Thickness = thickness,
                Quantity = 1,
                EdgeBanding = "Front",
                Notes = cabinet.CabinetType == CabinetType.Base ? "Stretcher rails instead for base" : ""
            });

            // Bottom panel
            parts.Add(new CutListItem
            {
                PartName = "Bottom Panel",
                CabinetReference = reference,
                Material = cabinet.CarcassMaterial,
                Length = interiorWidth,
                Width = cabinet.Depth,
                Thickness = thickness,
                Quantity = 1,
                EdgeBanding = "Front",
                Notes = ""
            });

            // Back panel (1/4" material)
            parts.Add(new CutListItem
            {
                PartName = "Back Panel",
                CabinetReference = reference,
                Material = cabinet.CarcassMaterial, // Typically would be 1/4" version
                Length = cabinet.Height - 0.5m,  // Inset into rabbets
                Width = cabinet.Width - 0.5m,
                Thickness = Cabinet.BackPanelThickness,
                Quantity = 1,
                EdgeBanding = "None",
                Notes = "1/4\" back panel"
            });

            // Adjustable shelves
            if (cabinet.NumberOfShelves > 0)
            {
                parts.Add(new CutListItem
                {
                    PartName = "Adjustable Shelf",
                    CabinetReference = reference,
                    Material = cabinet.CarcassMaterial,
                    Length = interiorWidth - 0.125m, // Slight clearance
                    Width = cabinet.Depth - 1,       // Setback from front
                    Thickness = thickness,
                    Quantity = cabinet.NumberOfShelves,
                    EdgeBanding = "Front",
                    Notes = "Adjustable shelves"
                });
            }

            // Face frame parts (if applicable)
            if (cabinet.HasFaceFrame)
            {
                // Stiles (vertical)
                parts.Add(new CutListItem
                {
                    PartName = "Face Frame Stile",
                    CabinetReference = reference,
                    Material = GetFaceFrameMaterial(cabinet.CarcassMaterial),
                    Length = cabinet.Height,
                    Width = 1.5m,
                    Thickness = thickness,
                    Quantity = 2,
                    EdgeBanding = "None",
                    Notes = "Solid wood stiles"
                });

                // Rails (horizontal)
                decimal railLength = cabinet.Width - 3; // Width minus two stiles
                parts.Add(new CutListItem
                {
                    PartName = "Face Frame Rail",
                    CabinetReference = reference,
                    Material = GetFaceFrameMaterial(cabinet.CarcassMaterial),
                    Length = railLength,
                    Width = 1.5m,
                    Thickness = thickness,
                    Quantity = 2, // Top and bottom rails
                    EdgeBanding = "None",
                    Notes = "Solid wood rails"
                });

                // Center stile for 2-door cabinets
                if (cabinet.NumberOfDoors == 2)
                {
                    parts.Add(new CutListItem
                    {
                        PartName = "Center Stile",
                        CabinetReference = reference,
                        Material = GetFaceFrameMaterial(cabinet.CarcassMaterial),
                        Length = cabinet.Height - 3, // Between top and bottom rails
                        Width = 1.5m,
                        Thickness = thickness,
                        Quantity = 1,
                        EdgeBanding = "None",
                        Notes = "Center divider stile"
                    });
                }
            }

            // Doors
            if (cabinet.NumberOfDoors > 0)
            {
                decimal doorWidth = CalculateDoorWidth(cabinet);
                decimal doorHeight = cabinet.Height - 0.25m;

                parts.Add(new CutListItem
                {
                    PartName = "Door",
                    CabinetReference = reference,
                    Material = cabinet.DoorMaterial,
                    Length = doorHeight,
                    Width = doorWidth,
                    Thickness = Cabinet.DoorThickness,
                    Quantity = cabinet.NumberOfDoors,
                    EdgeBanding = "All Edges",
                    Notes = $"{cabinet.DoorStyle} style"
                });
            }

            // Drawer fronts
            if (cabinet.NumberOfDrawers > 0)
            {
                decimal drawerFrontWidth = cabinet.Width + 1; // Full overlay
                decimal drawerFrontHeight = CalculateDrawerFrontHeight(cabinet);

                parts.Add(new CutListItem
                {
                    PartName = "Drawer Front",
                    CabinetReference = reference,
                    Material = cabinet.DoorMaterial,
                    Length = drawerFrontHeight,
                    Width = drawerFrontWidth,
                    Thickness = Cabinet.DoorThickness,
                    Quantity = cabinet.NumberOfDrawers,
                    EdgeBanding = "All Edges",
                    Notes = $"{cabinet.DoorStyle} style"
                });

                // Drawer box parts (simplified - sides, front, back, bottom)
                decimal drawerBoxHeight = drawerFrontHeight - 1.5m;
                decimal drawerBoxWidth = cabinet.Width - 2; // Account for slides
                decimal drawerBoxDepth = cabinet.Depth - 3; // Setback for slides

                parts.Add(new CutListItem
                {
                    PartName = "Drawer Side",
                    CabinetReference = reference,
                    Material = MaterialType.Plywood_Birch, // Drawer boxes typically birch
                    Length = drawerBoxDepth,
                    Width = drawerBoxHeight,
                    Thickness = 0.5m, // 1/2" material
                    Quantity = cabinet.NumberOfDrawers * 2,
                    EdgeBanding = "Top",
                    Notes = "Drawer box sides"
                });

                parts.Add(new CutListItem
                {
                    PartName = "Drawer Front/Back",
                    CabinetReference = reference,
                    Material = MaterialType.Plywood_Birch,
                    Length = drawerBoxWidth - 1, // Account for side dadoes
                    Width = drawerBoxHeight,
                    Thickness = 0.5m,
                    Quantity = cabinet.NumberOfDrawers * 2,
                    EdgeBanding = "Top",
                    Notes = "Drawer box front and back"
                });

                parts.Add(new CutListItem
                {
                    PartName = "Drawer Bottom",
                    CabinetReference = reference,
                    Material = MaterialType.Plywood_Birch,
                    Length = drawerBoxDepth - 0.5m,
                    Width = drawerBoxWidth - 0.5m,
                    Thickness = 0.25m,
                    Quantity = cabinet.NumberOfDrawers,
                    EdgeBanding = "None",
                    Notes = "1/4\" drawer bottom"
                });
            }

            return parts;
        }

        /// <summary>
        /// Calculate door width based on cabinet configuration
        /// </summary>
        private decimal CalculateDoorWidth(Cabinet cabinet)
        {
            decimal overlay = 0.5m; // 1/2" overlay on each side
            decimal gap = 0.125m;   // 1/8" gap between doors

            if (cabinet.NumberOfDoors == 1)
            {
                return cabinet.Width + (overlay * 2);
            }

            // For 2 doors, split the cabinet width
            return (cabinet.Width / 2) + overlay - (gap / 2);
        }

        /// <summary>
        /// Calculate drawer front height based on number of drawers
        /// </summary>
        private decimal CalculateDrawerFrontHeight(Cabinet cabinet)
        {
            // For base cabinets with drawers, typical heights:
            // 3 drawer: 6", 6", 12" (from top)
            // 4 drawer: 6", 6", 6", 12"
            // We'll use an average for simplicity
            decimal availableHeight = cabinet.Height * 0.7m; // Drawers use ~70% of height
            decimal gap = 0.125m;

            return (availableHeight / cabinet.NumberOfDrawers) - gap;
        }

        /// <summary>
        /// Get appropriate face frame material based on carcass material
        /// </summary>
        private MaterialType GetFaceFrameMaterial(MaterialType carcassMaterial)
        {
            return carcassMaterial switch
            {
                MaterialType.Plywood_Maple or MaterialType.MDF_Standard or MaterialType.MDF_Premium
                    => MaterialType.Hardwood_Maple,
                MaterialType.Plywood_Oak => MaterialType.Hardwood_Oak,
                MaterialType.Plywood_Cherry => MaterialType.Hardwood_Cherry,
                MaterialType.Plywood_Walnut => MaterialType.Hardwood_Walnut,
                MaterialType.Plywood_Birch => MaterialType.Hardwood_Poplar, // Birch ply often paired with poplar
                _ => MaterialType.Hardwood_Maple
            };
        }

        /// <summary>
        /// Group cut list by material for efficient cutting
        /// </summary>
        public Dictionary<MaterialType, List<CutListItem>> GroupByMaterial(List<CutListItem> cutList)
        {
            return cutList
                .GroupBy(c => c.Material)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(c => c.AreaSquareInches).ToList());
        }

        /// <summary>
        /// Get cut list summary statistics
        /// </summary>
        public CutListSummary GetSummary(List<CutListItem> cutList)
        {
            return new CutListSummary
            {
                TotalParts = cutList.Sum(c => c.Quantity),
                UniquePartTypes = cutList.Select(c => c.PartName).Distinct().Count(),
                TotalSquareFeet = cutList.Sum(c => c.AreaSquareFeet),
                MaterialTypes = cutList.Select(c => c.Material).Distinct().Count()
            };
        }
    }

    public class CutListSummary
    {
        public int TotalParts { get; set; }
        public int UniquePartTypes { get; set; }
        public decimal TotalSquareFeet { get; set; }
        public int MaterialTypes { get; set; }
    }
}

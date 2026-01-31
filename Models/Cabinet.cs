namespace IANESTIMATOR.Models
{
    public class Cabinet
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;  // e.g., "B24" for 24" base

        public CabinetType CabinetType { get; set; }

        // Dimensions in inches
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public decimal Depth { get; set; }

        // Configuration
        public int NumberOfDoors { get; set; }
        public int NumberOfDrawers { get; set; }
        public int NumberOfShelves { get; set; } = 1;
        public bool HasFaceFrame { get; set; } = true;  // Frameless vs face-frame

        // Material Selections
        public DoorStyle DoorStyle { get; set; } = DoorStyle.Shaker;
        public MaterialType CarcassMaterial { get; set; } = MaterialType.Plywood_Maple;
        public MaterialType DoorMaterial { get; set; } = MaterialType.Plywood_Maple;
        public FinishOption Finish { get; set; } = FinishOption.Paint_Standard;

        // Hardware Selections
        public HardwareType HingeType { get; set; } = HardwareType.Hinge_Concealed_SoftClose;
        public HardwareType DrawerSlideType { get; set; } = HardwareType.DrawerSlide_SoftClose_FullExtension;
        public HardwareType PullType { get; set; } = HardwareType.Pull_Bar_128mm;

        public int Quantity { get; set; } = 1;

        // Standard material thickness in inches
        public const decimal CarcassThickness = 0.75m;  // 3/4"
        public const decimal BackPanelThickness = 0.25m; // 1/4"
        public const decimal DoorThickness = 0.75m;  // 3/4"

        /// <summary>
        /// Calculate the total carcass surface area in square inches
        /// Includes: 2 sides, top, bottom, back, and shelves
        /// </summary>
        public decimal CalculateCarcassArea()
        {
            // Two sides: Height x Depth each
            decimal sides = 2 * Height * Depth;

            // Top and bottom: (Width - 2*thickness) x Depth
            decimal interiorWidth = Width - (2 * CarcassThickness);
            decimal topBottom = 2 * interiorWidth * Depth;

            // Back panel: Width x Height (usually 1/4" plywood, tracked separately)
            // Not included here as it's a different material

            // Adjustable shelves: (Width - 2*thickness) x (Depth - 1") for setback
            decimal shelfDepth = Depth - 1;
            decimal shelves = NumberOfShelves * interiorWidth * shelfDepth;

            return (sides + topBottom + shelves) * Quantity;
        }

        /// <summary>
        /// Calculate back panel area in square inches (1/4" material)
        /// </summary>
        public decimal CalculateBackPanelArea()
        {
            // Back is inset into rabbets, typically full width x height
            return Width * Height * Quantity;
        }

        /// <summary>
        /// Calculate door surface area in square inches
        /// </summary>
        public decimal CalculateDoorArea()
        {
            if (NumberOfDoors == 0) return 0;

            // Doors typically overlay the cabinet opening
            // For overlay doors: door width = cabinet width / number of doors + overlay
            decimal overlayPerSide = 0.5m; // 1/2" overlay on each side
            decimal doorWidth = (Width / NumberOfDoors) + (overlayPerSide * 2) - 0.125m; // small gap between doors
            decimal doorHeight = Height - 0.25m; // small gap top and bottom

            return doorWidth * doorHeight * NumberOfDoors * Quantity;
        }

        /// <summary>
        /// Calculate drawer front area in square inches
        /// </summary>
        public decimal CalculateDrawerFrontArea()
        {
            if (NumberOfDrawers == 0) return 0;

            // Drawer fronts: full width with overlay
            decimal overlayPerSide = 0.5m;
            decimal drawerFrontWidth = Width + (overlayPerSide * 2);

            // Height varies by number of drawers, assuming equal distribution
            // Typical drawer heights: 6-10" depending on configuration
            decimal totalDrawerHeight = Height * 0.7m; // Drawers take ~70% of cabinet height for base cabinets
            decimal drawerFrontHeight = (totalDrawerHeight / NumberOfDrawers) - 0.125m; // gap between

            return drawerFrontWidth * drawerFrontHeight * NumberOfDrawers * Quantity;
        }

        /// <summary>
        /// Calculate face frame linear feet (stiles and rails)
        /// </summary>
        public decimal CalculateFaceFrameLinearInches()
        {
            if (!HasFaceFrame) return 0;

            // Stiles: 2 x Height (left and right vertical pieces)
            decimal stiles = 2 * Height;

            // Top and bottom rails: Width - (2 * stile width, typically 1.5")
            decimal railWidth = Width - 3; // 1.5" stiles on each side
            decimal rails = 2 * railWidth;

            // Middle rails for drawers
            decimal middleRails = NumberOfDrawers > 0 ? (NumberOfDrawers - 1) * railWidth : 0;

            // Center stile if 2 doors
            decimal centerStile = NumberOfDoors >= 2 ? Height : 0;

            return (stiles + rails + middleRails + centerStile) * Quantity;
        }

        /// <summary>
        /// Get display string for dimensions
        /// </summary>
        public string GetDimensionString()
        {
            return $"{Width:0.#}\"W x {Height:0.#}\"H x {Depth:0.#}\"D";
        }

        /// <summary>
        /// Create a deep copy of this cabinet
        /// </summary>
        public Cabinet Clone()
        {
            return new Cabinet
            {
                Id = Guid.NewGuid(), // New ID for clone
                Name = Name + " (Copy)",
                CabinetType = CabinetType,
                Width = Width,
                Height = Height,
                Depth = Depth,
                NumberOfDoors = NumberOfDoors,
                NumberOfDrawers = NumberOfDrawers,
                NumberOfShelves = NumberOfShelves,
                HasFaceFrame = HasFaceFrame,
                DoorStyle = DoorStyle,
                CarcassMaterial = CarcassMaterial,
                DoorMaterial = DoorMaterial,
                Finish = Finish,
                HingeType = HingeType,
                DrawerSlideType = DrawerSlideType,
                PullType = PullType,
                Quantity = Quantity
            };
        }
    }
}

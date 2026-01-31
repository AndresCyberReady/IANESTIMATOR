using IANESTIMATOR.Models;

namespace IANESTIMATOR.Utilities
{
    public static class Constants
    {
        /// <summary>
        /// Standard cabinet dimensions by type (Width, Height, Depth in inches)
        /// </summary>
        public static class StandardDimensions
        {
            // Base Cabinets
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_12 = (12, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_15 = (15, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_18 = (18, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_21 = (21, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_24 = (24, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_27 = (27, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_30 = (30, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_33 = (33, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_36 = (36, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_42 = (42, 34.5m, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Base_48 = (48, 34.5m, 24);

            // Wall Cabinets (standard 12" depth)
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_12x30 = (12, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_15x30 = (15, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_18x30 = (18, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_21x30 = (21, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_24x30 = (24, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_27x30 = (27, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_30x30 = (30, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_33x30 = (33, 30, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_36x30 = (36, 30, 12);

            // Wall Cabinets (36" height)
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_24x36 = (24, 36, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_30x36 = (30, 36, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_36x36 = (36, 36, 12);

            // Wall Cabinets (42" height)
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_24x42 = (24, 42, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_30x42 = (30, 42, 12);
            public static readonly (decimal Width, decimal Height, decimal Depth) Wall_36x42 = (36, 42, 12);

            // Tall/Pantry Cabinets
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_18x84 = (18, 84, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_24x84 = (24, 84, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_30x84 = (30, 84, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_18x96 = (18, 96, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_24x96 = (24, 96, 24);
            public static readonly (decimal Width, decimal Height, decimal Depth) Tall_30x96 = (30, 96, 24);

            // Corner Cabinets
            public static readonly (decimal Width, decimal Height, decimal Depth) Corner_Base_36 = (36, 34.5m, 36);
            public static readonly (decimal Width, decimal Height, decimal Depth) Corner_Wall_24 = (24, 30, 24);
        }

        /// <summary>
        /// Default configurations by cabinet type
        /// </summary>
        public static (int Doors, int Drawers, int Shelves) GetDefaultConfiguration(CabinetType type, decimal width)
        {
            return type switch
            {
                CabinetType.Base when width <= 21 => (1, 0, 1),
                CabinetType.Base when width <= 36 => (2, 0, 1),
                CabinetType.Base => (2, 0, 1),

                CabinetType.Wall when width <= 18 => (1, 0, 2),
                CabinetType.Wall when width <= 36 => (2, 0, 2),
                CabinetType.Wall => (2, 0, 3),

                CabinetType.Tall when width <= 24 => (2, 0, 4),
                CabinetType.Tall => (2, 0, 5),

                CabinetType.Corner => (1, 0, 2),

                CabinetType.Island when width <= 36 => (2, 3, 0),
                CabinetType.Island => (4, 4, 0),

                _ => (2, 0, 1)
            };
        }

        /// <summary>
        /// Base labor hours by cabinet type
        /// </summary>
        public static decimal GetBaseLaborHours(CabinetType type)
        {
            return type switch
            {
                CabinetType.Base => 4.0m,
                CabinetType.Wall => 3.0m,
                CabinetType.Tall => 6.0m,
                CabinetType.Corner => 6.5m,
                CabinetType.Island => 8.0m,
                _ => 4.0m
            };
        }

        /// <summary>
        /// Door style labor multipliers
        /// </summary>
        public static decimal GetDoorStyleMultiplier(DoorStyle style)
        {
            return style switch
            {
                DoorStyle.FlatPanel => 1.0m,
                DoorStyle.Shaker => 1.15m,
                DoorStyle.RaisedPanel => 1.30m,
                DoorStyle.Glass => 1.25m,
                _ => 1.0m
            };
        }

        /// <summary>
        /// Finish labor hours per cabinet
        /// </summary>
        public static decimal GetFinishLaborHours(FinishOption finish)
        {
            return finish switch
            {
                FinishOption.Unfinished => 0m,
                FinishOption.Stain_Standard => 1.0m,
                FinishOption.Stain_Custom => 1.5m,
                FinishOption.Paint_Standard => 1.5m,
                FinishOption.Paint_Premium => 2.0m,
                FinishOption.Lacquer_Clear => 2.0m,
                FinishOption.Lacquer_Tinted => 2.5m,
                _ => 1.0m
            };
        }

        /// <summary>
        /// Standard hinge count for door heights
        /// </summary>
        public static int GetHingesPerDoor(decimal doorHeight)
        {
            if (doorHeight > 48) return 3;  // Tall doors need 3 hinges
            return 2;  // Standard doors need 2 hinges
        }

        /// <summary>
        /// Application-wide constants
        /// </summary>
        public const decimal DefaultLaborRate = 65.00m;
        public const decimal DefaultWasteFactor = 12.0m;
        public const decimal DefaultTaxRate = 0.0825m;
        public const int DefaultQuoteValidDays = 30;
        public const decimal HoursPerWorkDay = 8.0m;

        /// <summary>
        /// Material constants
        /// </summary>
        public const decimal StandardSheetWidth = 48m;  // 4 feet
        public const decimal StandardSheetHeight = 96m; // 8 feet
        public const decimal SheetAreaSquareInches = 4608m;  // 48 x 96
        public const decimal SheetAreaSquareFeet = 32m;      // 4 x 8
    }
}

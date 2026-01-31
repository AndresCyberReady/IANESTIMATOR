using System.Globalization;
using IANESTIMATOR.Models;

namespace IANESTIMATOR.Utilities
{
    public static class FormatHelper
    {
        /// <summary>
        /// Format a decimal value as currency
        /// </summary>
        public static string ToCurrency(decimal value)
        {
            return value.ToString("C2", CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Format a decimal value as currency without cents if whole number
        /// </summary>
        public static string ToCurrencyShort(decimal value)
        {
            if (value == Math.Floor(value))
                return value.ToString("C0", CultureInfo.CurrentCulture);
            return value.ToString("C2", CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Format a decimal value as a percentage
        /// </summary>
        public static string ToPercentage(decimal value)
        {
            return $"{value:0.##}%";
        }

        /// <summary>
        /// Format dimensions in inches (W x H x D format)
        /// </summary>
        public static string ToDimensions(decimal width, decimal height, decimal depth)
        {
            return $"{FormatInches(width)} x {FormatInches(height)} x {FormatInches(depth)}";
        }

        /// <summary>
        /// Format a single dimension in inches with proper fractions
        /// </summary>
        public static string FormatInches(decimal inches)
        {
            decimal whole = Math.Floor(inches);
            decimal fraction = inches - whole;

            if (fraction == 0)
                return $"{whole:0}\"";

            // Common fractions
            string fractionStr = fraction switch
            {
                0.5m => "1/2",
                0.25m => "1/4",
                0.75m => "3/4",
                0.125m => "1/8",
                0.375m => "3/8",
                0.625m => "5/8",
                0.875m => "7/8",
                _ => $"{fraction:0.###}"
            };

            if (whole == 0)
                return $"{fractionStr}\"";

            return $"{whole:0}-{fractionStr}\"";
        }

        /// <summary>
        /// Convert square inches to square feet
        /// </summary>
        public static decimal SquareInchesToSquareFeet(decimal squareInches)
        {
            return squareInches / 144m;
        }

        /// <summary>
        /// Convert linear inches to linear feet
        /// </summary>
        public static decimal InchesToFeet(decimal inches)
        {
            return inches / 12m;
        }

        /// <summary>
        /// Format square footage
        /// </summary>
        public static string ToSquareFeet(decimal squareFeet)
        {
            return $"{squareFeet:0.##} sq ft";
        }

        /// <summary>
        /// Format linear feet
        /// </summary>
        public static string ToLinearFeet(decimal linearFeet)
        {
            return $"{linearFeet:0.##} lin ft";
        }

        /// <summary>
        /// Format hours
        /// </summary>
        public static string ToHours(decimal hours)
        {
            return $"{hours:0.#} hrs";
        }

        /// <summary>
        /// Format working days
        /// </summary>
        public static string ToWorkingDays(int days)
        {
            return days == 1 ? "1 working day" : $"{days} working days";
        }

        /// <summary>
        /// Get display name for enum value (converts underscore to space)
        /// </summary>
        public static string GetDisplayName<TEnum>(TEnum value) where TEnum : struct, Enum
        {
            return value.ToString().Replace("_", " ");
        }

        /// <summary>
        /// Get display name for cabinet type
        /// </summary>
        public static string GetCabinetTypeName(CabinetType type)
        {
            return type switch
            {
                CabinetType.Base => "Base Cabinet",
                CabinetType.Wall => "Wall Cabinet",
                CabinetType.Tall => "Tall Cabinet",
                CabinetType.Corner => "Corner Cabinet",
                CabinetType.Island => "Island Cabinet",
                _ => type.ToString()
            };
        }

        /// <summary>
        /// Get display name for door style
        /// </summary>
        public static string GetDoorStyleName(DoorStyle style)
        {
            return style switch
            {
                DoorStyle.FlatPanel => "Flat Panel (Slab)",
                DoorStyle.Shaker => "Shaker",
                DoorStyle.RaisedPanel => "Raised Panel",
                DoorStyle.Glass => "Glass Panel",
                _ => style.ToString()
            };
        }

        /// <summary>
        /// Get display name for material type
        /// </summary>
        public static string GetMaterialName(MaterialType type)
        {
            return type switch
            {
                MaterialType.Plywood_Birch => "Birch Plywood",
                MaterialType.Plywood_Maple => "Maple Plywood",
                MaterialType.Plywood_Oak => "Oak Plywood",
                MaterialType.Plywood_Walnut => "Walnut Plywood",
                MaterialType.Plywood_Cherry => "Cherry Plywood",
                MaterialType.MDF_Standard => "MDF (Standard)",
                MaterialType.MDF_Premium => "MDF (Premium)",
                MaterialType.Hardwood_Maple => "Solid Maple",
                MaterialType.Hardwood_Oak => "Solid Oak",
                MaterialType.Hardwood_Cherry => "Solid Cherry",
                MaterialType.Hardwood_Walnut => "Solid Walnut",
                MaterialType.Hardwood_Alder => "Solid Alder",
                MaterialType.Hardwood_Poplar => "Solid Poplar",
                _ => type.ToString().Replace("_", " ")
            };
        }

        /// <summary>
        /// Get display name for finish option
        /// </summary>
        public static string GetFinishName(FinishOption finish)
        {
            return finish switch
            {
                FinishOption.Unfinished => "Unfinished",
                FinishOption.Paint_Standard => "Paint (Standard)",
                FinishOption.Paint_Premium => "Paint (Premium)",
                FinishOption.Stain_Standard => "Stain (Standard)",
                FinishOption.Stain_Custom => "Stain (Custom Match)",
                FinishOption.Lacquer_Clear => "Lacquer (Clear)",
                FinishOption.Lacquer_Tinted => "Lacquer (Tinted)",
                _ => finish.ToString().Replace("_", " ")
            };
        }

        /// <summary>
        /// Get display name for hardware type
        /// </summary>
        public static string GetHardwareName(HardwareType type)
        {
            return type switch
            {
                HardwareType.Hinge_Concealed_SoftClose => "Soft-Close Concealed Hinge",
                HardwareType.Hinge_Concealed_Standard => "Standard Concealed Hinge",
                HardwareType.Hinge_European => "European Hinge",
                HardwareType.DrawerSlide_SoftClose_FullExtension => "Soft-Close Full Extension Slide",
                HardwareType.DrawerSlide_Standard => "Standard Drawer Slide",
                HardwareType.DrawerSlide_UnderMount => "Undermount Drawer Slide",
                HardwareType.Pull_Bar_96mm => "Bar Pull (96mm)",
                HardwareType.Pull_Bar_128mm => "Bar Pull (128mm)",
                HardwareType.Pull_Bar_160mm => "Bar Pull (160mm)",
                HardwareType.Pull_Cup => "Cup Pull",
                HardwareType.Knob_Round => "Round Knob",
                HardwareType.Knob_Square => "Square Knob",
                _ => type.ToString().Replace("_", " ")
            };
        }

        /// <summary>
        /// Format a date for display
        /// </summary>
        public static string FormatDate(DateTime date)
        {
            return date.ToString("MMMM d, yyyy");
        }

        /// <summary>
        /// Format a date for short display
        /// </summary>
        public static string FormatDateShort(DateTime date)
        {
            return date.ToString("MM/dd/yyyy");
        }
    }
}

namespace IANESTIMATOR.Models
{
    public class Hardware
    {
        public HardwareType Type { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;  // "Hinges", "Drawer Slides", "Pulls", "Knobs"
        public decimal PricePerUnit { get; set; }
        public string Unit { get; set; } = "each";  // "each", "pair"

        /// <summary>
        /// Number of this hardware item needed per door (e.g., 2 hinges per door)
        /// </summary>
        public int QuantityPerDoor { get; set; }

        /// <summary>
        /// Number of this hardware item needed per drawer (e.g., 1 pair slides per drawer)
        /// </summary>
        public int QuantityPerDrawer { get; set; }

        /// <summary>
        /// Check if this is a hinge
        /// </summary>
        public bool IsHinge => Category == "Hinges";

        /// <summary>
        /// Check if this is a drawer slide
        /// </summary>
        public bool IsDrawerSlide => Category == "Drawer Slides";

        /// <summary>
        /// Check if this is a pull or knob
        /// </summary>
        public bool IsPullOrKnob => Category == "Pulls" || Category == "Knobs";
    }
}

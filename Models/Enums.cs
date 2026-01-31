namespace IANESTIMATOR.Models
{
    public enum CabinetType
    {
        Base,       // Standard base cabinet (34.5" height)
        Wall,       // Upper wall cabinet (30-42" height)
        Tall,       // Full-height pantry/utility (84-96" height)
        Corner,     // Corner cabinet (base or wall)
        Island      // Island cabinet (accessible from multiple sides)
    }

    public enum DoorStyle
    {
        FlatPanel,      // Slab/flat door
        Shaker,         // 5-piece recessed panel
        RaisedPanel,    // Traditional raised center panel
        Glass           // Frame with glass insert
    }

    public enum MaterialType
    {
        // Sheet Goods - Plywood
        Plywood_Birch,
        Plywood_Maple,
        Plywood_Oak,
        Plywood_Walnut,
        Plywood_Cherry,

        // Sheet Goods - MDF
        MDF_Standard,
        MDF_Premium,

        // Hardwoods (for face frames, doors)
        Hardwood_Maple,
        Hardwood_Oak,
        Hardwood_Cherry,
        Hardwood_Walnut,
        Hardwood_Alder,
        Hardwood_Poplar
    }

    public enum FinishOption
    {
        Unfinished,
        Paint_Standard,
        Paint_Premium,
        Stain_Standard,
        Stain_Custom,
        Lacquer_Clear,
        Lacquer_Tinted
    }

    public enum HardwareType
    {
        // Hinges
        Hinge_Concealed_SoftClose,
        Hinge_Concealed_Standard,
        Hinge_European,

        // Drawer Slides
        DrawerSlide_SoftClose_FullExtension,
        DrawerSlide_Standard,
        DrawerSlide_UnderMount,

        // Pulls and Knobs
        Pull_Bar_96mm,
        Pull_Bar_128mm,
        Pull_Bar_160mm,
        Pull_Cup,
        Knob_Round,
        Knob_Square
    }

    public enum ItemCategory
    {
        Materials,
        Hardware,
        Labor,
        Finish,
        Waste
    }
}

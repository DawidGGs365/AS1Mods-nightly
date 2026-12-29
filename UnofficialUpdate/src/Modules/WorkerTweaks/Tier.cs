namespace UnofficialUpdate.Modules.WorkerTweaks
{
    internal enum HelperTier { Normal, Skilled, Expert }

    /// <summary>
    /// The tier is stored in the helper's hiring fee (HelperInfo.Wage), which the save file already keeps:
    /// vanilla always uses $100, skilled helpers cost 2x, experts 3x. Saves need no extra data, and without
    /// the mod these helpers simply act as normal ones.
    /// </summary>
    internal static class Tiers
    {
        public const int BaseWage = 100;

        public static HelperTier Of(HelperInfo? h)
        {
            if (h == null || !Cfg.SkilledWorkers.Value) return HelperTier.Normal;   // switch off = every helper acts as vanilla
            if (h.Wage >= BaseWage * 3) return HelperTier.Expert;
            if (h.Wage >= BaseWage * 2) return HelperTier.Skilled;
            return HelperTier.Normal;
        }

        public static bool IsExpert(HelperInfo? h) => Of(h) == HelperTier.Expert;

        /// <summary>Skilled and expert helpers give the need-decline bonus even while working.</summary>
        public static bool GivesBonusWhileWorking(HelperInfo? h) => Of(h) != HelperTier.Normal;

        // AssignmentType bits for experts (vanilla values: None 0, Cleaner 1, Caretaker 2; both = 3).
        public const int CleanerBit = 1 << ((int)HelperAssignmentType.Cleaner - 1);     // 1
        public const int CaretakerBit = 1 << ((int)HelperAssignmentType.Caretaker - 1); // 2

        public static int Bit(HelperAssignmentType t) => t switch
        {
            HelperAssignmentType.Cleaner => CleanerBit,
            HelperAssignmentType.Caretaker => CaretakerBit,
            _ => 0,
        };

        public static bool Has(HelperInfo h, HelperAssignmentType t) => (h.AssignmentType & Bit(t)) != 0;
    }
}

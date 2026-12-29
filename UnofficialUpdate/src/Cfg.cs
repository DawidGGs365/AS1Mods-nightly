using BepInEx.Configuration;
using WorkerMedicineMode = UnofficialUpdate.Modules.WorkerTweaks.MedicineMode;

namespace UnofficialUpdate
{
    /// <summary>
    /// Every setting of the pack, in one place. Each module reads its switch from here at the moment it runs,
    /// so a switch takes effect as soon as it is applied in Settings -> Mods (no restart), except where noted.
    /// Saved in BepInEx/config/com.dawidggs.unofficialupd.cfg.
    /// </summary>
    internal static class Cfg
    {
        // ---- Player booster
        public static ConfigEntry<bool> JumpEnabled = null!;
        public static ConfigEntry<float> JumpForce = null!;
        public static ConfigEntry<bool> SpeedEnabled = null!;
        public static ConfigEntry<float> SpeedMultiplier = null!;

        // ---- DLC unlocker
        public static ConfigEntry<bool> DlcUnlockAll = null!;
        public static ConfigEntry<string> DlcSpecific = null!;
        public static ConfigEntry<string> DlcSeasonal = null!;

        // ---- Small fixes / quality of life
        public static ConfigEntry<bool> HideMenuAds = null!;
        public static ConfigEntry<bool> WaterRefill = null!;
        public static ConfigEntry<bool> PetOutfits = null!;
        public static ConfigEntry<bool> DosageTracker = null!;

        // ---- Building and tools
        public static ConfigEntry<bool> BuilderUnlocked = null!;
        public static ConfigEntry<bool> AnimalCapacity = null!;
        public static ConfigEntry<bool> ReTweeze = null!;

        // ---- Autosave
        public static ConfigEntry<string> SaveName = null!;
        public static ConfigEntry<bool> ShowSaveNotification = null!;
        public static ConfigEntry<bool> SaveOnQuit = null!;
        public static ConfigEntry<bool> SyncSaveName = null!;

        // ---- Worker tweaks (Skilled / Expert helpers)
        public static ConfigEntry<bool> SkilledWorkers = null!;
        public static ConfigEntry<WorkerMedicineMode> ExpertMedicine = null!;

        public static void Bind(ConfigFile c)
        {
            JumpEnabled = c.Bind("Player", "JumpEnabled", true, "Space makes the player jump.");
            JumpForce = c.Bind("Player", "JumpForce", 5f, "Force applied when jumping.");
            SpeedEnabled = c.Bind("Player", "SpeedEnabled", true, "Apply SpeedMultiplier to the walking speed.");
            SpeedMultiplier = c.Bind("Player", "SpeedMultiplier", 1f,
                new ConfigDescription("Walking speed as a multiple of the game's own speed (1 = vanilla).",
                    new AcceptableValueRange<float>(0.25f, 5f)));

            DlcUnlockAll = c.Bind("DLC", "UnlockAllDLCs", true,
                "Unlock all NON-SEASONAL DLCs. Seasonal DLCs only come from ActiveSeasonalDLC. DLC changes apply after restarting the game.");
            DlcSpecific = c.Bind("DLC", "SpecificDLCs", "",
                "Comma-separated NON-SEASONAL DLCs to unlock when UnlockAllDLCs is off (empty = none). Available: Photographer, DogsCatsTextures, KittensAndPuppies, Horses, FreeDLC, VetDLC.");
            DlcSeasonal = c.Bind("DLC", "ActiveSeasonalDLC", "None",
                "Seasonal DLCs. Default = leave them exactly as the game has them. None = block every seasonal DLC. Or name the ONE seasonal DLC to activate (the others are blocked).\n" +
                "Options: Default, None, Valentine, NewYear, Halloween, Christmas, Chinese, HomelessAnimals.");

            HideMenuAds = c.Bind("Fixes", "HideMenuAds", true, "Hide the DLC store cards and the 'Available now!' banner in the main menu.");
            WaterRefill = c.Bind("Fixes", "WaterRefill", true, "Refill the water canister at fountains, troughs, rain tanks, barrels and IBC tanks.");
            PetOutfits = c.Bind("Fixes", "PetOutfits", true, "Pets keep the costume from the photo table, and it is saved with the game.");
            DosageTracker = c.Bind("Fixes", "DosageTracker", true, "Show treatment doses and timers on the Tab (More Info) 'Animal Conditions' cards.");

            BuilderUnlocked = c.Bind("Building", "BuilderUnlocked", true,
                "Ignore placement restrictions for buildings, furniture, items and animals, and let occupied buildings be moved or demolished.");
            AnimalCapacity = c.Bind("Building", "UnlimitedAnimalCapacity", true,
                "Ignore the animal limits of shelters and cages.");
            ReTweeze = c.Bind("Tools", "ReTweeze", true,
                "Clear the item held by the tweezers when you put them away, so they can be used again.");

            SaveName = c.Bind("AutoSave", "AutoSaveName", "Auto_Save",
                "File name for autosaves. Used for every autosave when 'SyncSaveName' is off, otherwise only for a new game that hasn't been saved yet.");
            ShowSaveNotification = c.Bind("AutoSave", "ShowSaveNotification", true, "Show the game's 'Game saved' popups.");
            SaveOnQuit = c.Bind("AutoSave", "SaveOnQuit", true,
                "'Exit to main menu' and 'Exit game' in the pause menu save first. If the save fails you are asked whether to quit anyway.");
            SyncSaveName = c.Bind("AutoSave", "SyncSaveName", true,
                "Autosaves go to the save file you loaded (or last saved to from the game's Save window). AutoSaveName is only used for a new game that hasn't been saved yet, or when this is off.");

            SkilledWorkers = c.Bind("Helpers", "Enabled", true,
                "Master switch. Off = every helper acts as in vanilla (skilled / expert tiers are ignored).");
            ExpertMedicine = c.Bind("Helpers", "ExpertMedicine", WorkerMedicineMode.DiagnosedOnly,
                "What experts do for sick animals. Each dose costs the medicine's shop price (per dose) from the shelter funds.\n" +
                "Off: nothing.\n" +
                "DiagnosedOnly: give due doses only to diagnosed (discovered) diseases.\n" +
                "DiagnoseAndTreat: experts also diagnose sick animals themselves (one animal per round), then treat them.");
        }
    }
}

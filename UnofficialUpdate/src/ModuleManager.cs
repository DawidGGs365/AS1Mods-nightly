using System;
using UnofficialUpdate.Frameworks.NativeModUI;
using UnofficialUpdate.Modules.SaveTools;
using UnofficialUpdate.Modules.WorkerTweaks;

namespace UnofficialUpdate
{
    /// <summary>
    /// The Mods tab: everything lives in one "Extras" section. Rows that only make sense with a switch on are greyed out
    /// while it is off (EnabledWhen follows unapplied edits live). Core fixes (pet turning, head look) and the AutoSave
    /// tools have no master switch: they are always active.
    /// </summary>
    internal static class ModMenu
    {
        // "Default" = leave seasonal DLCs to the game, "None" = block them all, otherwise activate that one.
        private static readonly string[] SeasonalDlcs = { "Default", "None", "Valentine", "NewYear", "Halloween", "Christmas", "Chinese", "HomelessAnimals" };
        // Non-seasonal DLCs: config name (stored in Cfg.DlcSpecific) and the label of its checkbox.
        private static readonly (string Name, string Label)[] PlainDlcs =
        {
            ("Photographer", "Photographer"),
            ("DogsCatsTextures", "Dogs and cats textures"),
            ("KittensAndPuppies", "Kittens and puppies"),
            ("Horses", "Horses"),
            ("FreeDLC", "Free DLC"),
            ("VetDLC", "Vet DLC"),
        };

        public static void Register()
        {
            var page = ModSettings.Register(MyPluginInfo.PLUGIN_GUID + ".extras", "Extras")
                // Player
                .Toggle("Jump", Cfg.JumpEnabled)
                .Slider("Jump force", Cfg.JumpForce, 1f, 20f, step: 0.5f, format: "0.0").EnabledWhen(Cfg.JumpEnabled)
                .Toggle("Walking speed boost", Cfg.SpeedEnabled)
                .Slider("Walking speed multiplier", Cfg.SpeedMultiplier, 0.5f, 3f, step: 0.25f, format: "0.0#").EnabledWhen(Cfg.SpeedEnabled)
                // DLC (applies after restarting the game)
                .Toggle("Unlock all non-seasonal DLCs", Cfg.DlcUnlockAll);

            // One checkbox per DLC (greyed out while "unlock all" is on); the choice is kept in Cfg.DlcSpecific as a list.
            foreach (var dlc in PlainDlcs)
            {
                string name = dlc.Name;
                page.Toggle("Unlock: " + dlc.Label, () => HasDlc(name), on => SetDlc(name, on), false).EnabledWhen(Cfg.DlcUnlockAll, false);
            }

            page.Dropdown("Seasonal DLC", Cfg.DlcSeasonal, SeasonalDlcs)
                // AutoSave
                .Toggle("Show save popup", Cfg.ShowSaveNotification)
                .Toggle("Save when quitting", Cfg.SaveOnQuit)
                .Toggle("Save to the currently loaded save", Cfg.SyncSaveName)
                .Text("Save file name", Cfg.SaveName, ValidateSaveName).EnabledWhen(Cfg.SyncSaveName, false)
                .Button("Save game now", "Save", SaveNow)
                // Skilled helpers
                .Toggle("Enable skilled and expert workers", Cfg.SkilledWorkers)
                .Dropdown("Expert workers give medicine", () => (int)Cfg.ExpertMedicine.Value, i => Cfg.ExpertMedicine.Value = (MedicineMode)i,
                          (int)MedicineMode.DiagnosedOnly, new[] { "Off", "Only diagnosed animals", "Diagnose and treat" }).EnabledWhen(Cfg.SkilledWorkers)
                // Pets and animals
                .Toggle("Pets keep outfits", Cfg.PetOutfits)
                .Toggle("Dosage tracker on the notification center", Cfg.DosageTracker)
                // Building and tools
                .Toggle("Bypass building mode rules", Cfg.BuilderUnlocked)
                .Toggle("Bypass animal limit", Cfg.AnimalCapacity)
                .Toggle("Reuse Tweezers", Cfg.ReTweeze)
                // Other
                .Toggle("Refill canister at water tanks", Cfg.WaterRefill)
                .Toggle("Hide main menu ads", Cfg.HideMenuAds);
        }

        private static bool HasDlc(string name)
        {
            foreach (var part in Cfg.DlcSpecific.Value.Split(','))
                if (part.Trim().Equals(name, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        private static void SetDlc(string name, bool on)
        {
            var chosen = new System.Collections.Generic.List<string>();
            foreach (var dlc in PlainDlcs)
                if (dlc.Name == name ? on : HasDlc(dlc.Name)) chosen.Add(dlc.Name);
            Cfg.DlcSpecific.Value = string.Join(", ", chosen);
        }

        private static string? ValidateSaveName(string name)
        {
            if (name.Length == 0) return Loc.T("can't be empty");
            // "Auto_Save" (the game's own autosave name) is the default, so it must stay valid
            char[] invalid = System.IO.Path.GetInvalidFileNameChars();
            return Array.FindIndex(name.ToCharArray(), c => Array.IndexOf(invalid, c) >= 0) >= 0 ? Loc.T("invalid character") : null;
        }

        private static string SaveNow()
        {
            if (!Saver.InGame) return Loc.T("no game loaded");
            return Saver.Save(out var why)
                ? Loc.T("saved to '{0}' {1}", SaveSlot.Target, DateTime.Now.ToString("HH:mm:ss"))
                : Loc.T(why);   // Saver keeps English for the log
        }
    }
}

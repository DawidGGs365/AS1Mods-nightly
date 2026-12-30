using BepInEx.Configuration;
using System.Linq;
using NativeModUI;

namespace DLCUnlocker
{
    public static class UIPlug
    {
        private static readonly (string Name, string Label)[] PlainDlcs =
        {
            ("Photographer", "Photographer"),
            ("DogsCatsTextures", "Dogs and cats textures"),
            ("KittensAndPuppies", "Kittens and puppies"),
            ("Horses", "Horses"),
            ("FreeDLC", "Free DLC"),
            ("VetDLC", "Vet DLC")
        };

        private static bool HasDlc(string name)
        {
            foreach (var part in DLCUnlockerPlugin.specificDLCsToUnlock.Value.Split(','))
            {
                if (part.Trim().Equals(name, System.StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private static void SetDlc(string name, bool on)
        {
            var chosen = new System.Collections.Generic.List<string>();

            foreach (var dlc in PlainDlcs)
            {
                if (dlc.Name == name ? on : HasDlc(dlc.Name))
                    chosen.Add(dlc.Name);
            }

            DLCUnlockerPlugin.specificDLCsToUnlock.Value =
                string.Join(", ", chosen);
        }

        public static void Init(ConfigFile config)
        {
            DLCUnlockerPlugin.unlockAllDLCs = config.Bind(
                "General",
                "UnlockAllDLCs",
                true,
                "If true, unlocks all NON-SEASONAL DLCs. Seasonal DLCs are configured separately."
            );

            DLCUnlockerPlugin.specificDLCsToUnlock = config.Bind(
                "General",
                "SpecificDLCs",
                "",
                "Selected NON-SEASONAL DLCs to unlock when UnlockAllDLCs is disabled."
            );

            DLCUnlockerPlugin.activeSeasonalDLC = config.Bind(
                "General",
                "ActiveSeasonalDLC",
                "Default",
                "Default: let the game manage seasonal DLCs. None: disable all seasonal DLCs. Otherwise, activate only the selected DLC."
            );

            var page = ModSettings.Register("com.dawidggs.dlcunlocker", "DLC Unlocker")
                .Header("General")
                .Toggle("Unlock All DLCs", DLCUnlockerPlugin.unlockAllDLCs);

            foreach (var dlc in PlainDlcs)
            {
                string name = dlc.Name;
                page.Toggle(
                    "Unlock: " + dlc.Label,
                    () => HasDlc(name),
                    on => SetDlc(name, on),
                    false
                ).EnabledWhen(DLCUnlockerPlugin.unlockAllDLCs, false);
            }

            page.Header("Seasonal DLC")
                .Dropdown(
                    "Active Seasonal DLC",
                    DLCUnlockerPlugin.activeSeasonalDLC,
                    System.Array.ConvertAll(
                        DLCUnlockerPlugin.seasonalDLCs,
                        dlc => dlc.ToString()
                    ).Prepend("None").Prepend("Default").ToArray()
                );
        }
    }
}

using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(AnimalInteraction))]
internal static class AnimalDropPatches
{
    [HarmonyPatch("AbleToDrop")]
    [HarmonyPrefix]
    private static bool Prefix_AbleToDrop(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("InsideAllowedLocation")]
    [HarmonyPrefix]
    private static bool Prefix_InsideAllowedLocation(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }
}

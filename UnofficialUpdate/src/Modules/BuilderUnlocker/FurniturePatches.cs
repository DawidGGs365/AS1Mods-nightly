using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(Furniture))]
internal static class FurniturePatches
{
    [HarmonyPatch("CanPlace")]
    [HarmonyPrefix]
    private static bool Prefix_CanPlace(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("CanPlaceOutside")]
    [HarmonyPrefix]
    private static bool Prefix_CanPlaceOutside(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("IsOutside")]
    [HarmonyPrefix]
    private static bool Prefix_IsOutside(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }
}

using System;
using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(Building))]
internal static class BuildingPatches
{
    [HarmonyPatch("CanPlace")]
    [HarmonyPrefix]
    private static bool Prefix_CanPlace(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("DoAnimalsBlockDemolishion", new Type[] { typeof(bool) })]
    [HarmonyPrefix]
    private static bool Prefix_DoAnimalsBlockDemolishion(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = false;
        return false;
    }

    [HarmonyPatch("DoAnimalsBlockMove", new Type[] { typeof(bool) })]
    [HarmonyPrefix]
    private static bool Prefix_DoAnimalsBlockMove(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = false;
        return false;
    }
}

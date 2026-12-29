using System;
using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(Placeable))]
internal static class PlaceablePatches
{
    [HarmonyPatch("CanPlace")]
    [HarmonyPrefix]
    private static bool Prefix_CanPlace(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("AbleToInteract")]
    [HarmonyPrefix]
    private static bool Prefix_AbleToInteract(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("NoBlockingElementsInside", new Type[] { })]
    [HarmonyPrefix]
    private static bool Prefix_NoBlockingElementsInside(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("IsInDestinedShelter")]
    [HarmonyPrefix]
    private static bool Prefix_IsInDestinedShelter(ref bool __result)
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

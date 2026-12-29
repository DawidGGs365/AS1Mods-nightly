using System;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(HologramSystem))]
internal static class HologramPatches
{
    [HarmonyPatch("CanBePlaced", new Type[] { typeof(LayerMask) })]
    [HarmonyPrefix]
    private static bool Prefix_CanBePlaced(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("CanBeDropped")]
    [HarmonyPrefix]
    private static bool Prefix_CanBeDropped(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("AllowedLocation")]
    [HarmonyPrefix]
    private static bool Prefix_AllowedLocation(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("LateUpdate")]
    [HarmonyPrefix]
    private static void Prefix_LateUpdate(HologramSystem __instance)
    {
        if (!Cfg.BuilderUnlocked.Value) return;

        __instance.CantPlace = false;
    }
}

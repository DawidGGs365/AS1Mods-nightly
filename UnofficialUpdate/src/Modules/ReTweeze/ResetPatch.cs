#nullable disable
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.ReTweeze;

/// <summary>Whatever the tweezers still hold is destroyed when you put them away, so they can be used again.</summary>
[HarmonyPatch(typeof(Tweezers), "OnExitUsableMode")]
internal static class ResetPatch
{
    [HarmonyPostfix]
    private static void Postfix(Tweezers __instance)
    {
        if (!Cfg.ReTweeze.Value) return;

        Traverse held = Traverse.Create(__instance).Field("_heldItem");
        GameObject item = held.GetValue<GameObject>();
        if (item != null)
        {
            Object.Destroy(item);
            held.SetValue(null);
        }
    }
}

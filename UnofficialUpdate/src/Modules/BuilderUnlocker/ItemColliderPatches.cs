using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(ItemPlaceCollider))]
internal static class ItemColliderPatches
{
    [HarmonyPatch("GetCantDrop")]
    [HarmonyPrefix]
    private static bool Prefix_GetCantDrop(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = false;
        return false;
    }

    [HarmonyPatch("CheckColliding")]
    [HarmonyPrefix]
    private static bool Prefix_CheckColliding(ref bool __result)
    {
        if (!Cfg.BuilderUnlocked.Value) return true;
        __result = false;
        return false;
    }
}

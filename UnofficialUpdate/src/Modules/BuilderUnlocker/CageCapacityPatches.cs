using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(Cage))]
internal static class CageCapacityPatches
{
    [HarmonyPatch("AbleToPutAnimal")]
    [HarmonyPrefix]
    private static bool Prefix_AbleToPutAnimal(ref bool __result)
    {
        if (!Cfg.AnimalCapacity.Value) return true;
        __result = true;
        return false;
    }
}

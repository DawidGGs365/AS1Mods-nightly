using HarmonyLib;

namespace UnofficialUpdate.Modules.BuilderUnlocker;

[HarmonyPatch(typeof(ShelterDatabase))]
internal static class ShelterCapacityPatches
{
    [HarmonyPatch("AbleToTakeAnimal")]
    [HarmonyPrefix]
    private static bool Prefix_AbleToTakeAnimal(ref bool __result)
    {
        if (!Cfg.AnimalCapacity.Value) return true;
        __result = true;
        return false;
    }

    [HarmonyPatch("IsEnoughCagesForAnimals")]
    [HarmonyPrefix]
    private static bool Prefix_IsEnoughCagesForAnimals(ref bool __result)
    {
        if (!Cfg.AnimalCapacity.Value) return true;
        __result = true;
        return false;
    }
}

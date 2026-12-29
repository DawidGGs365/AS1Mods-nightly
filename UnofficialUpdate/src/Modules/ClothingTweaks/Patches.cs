using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using UnityEngine;

namespace UnofficialUpdate.Modules.Clothing;

[HarmonyPatch]
internal static class Patches
{
    // Keep the Pet Clothing mod's own key: outfits already stored in existing saves are found under it.
    private const string KeyPrefix = "com.dawidggs.petclothing|";
    private const string LegacyKeyPrefix = "com.dawidggs.keeppetoutfits|";   // pre-release name, still read on load

    private static readonly AccessTools.FieldRef<AnimalDecoration, List<SpawnedDecorations>> Spawned =
        AccessTools.FieldRefAccess<AnimalDecoration, List<SpawnedDecorations>>("_spawnedDecorations");
    private static readonly AccessTools.FieldRef<AnimalDecoration, Dictionary<DecorationType, DecorationData>> Data =
        AccessTools.FieldRefAccess<AnimalDecoration, Dictionary<DecorationType, DecorationData>>("_decorationData");
    private static readonly AccessTools.FieldRef<AnimalDecoration, AnimalInfo> CurrAnimal =
        AccessTools.FieldRefAccess<AnimalDecoration, AnimalInfo>("_currAnimal");
    private static readonly AccessTools.FieldRef<AnimalDecoration, AnimalBehaviourController> Behaviour =
        AccessTools.FieldRefAccess<AnimalDecoration, AnimalBehaviourController>("_animalBehaviour");
    private static readonly AccessTools.FieldRef<AnimalDecoration, AnimalDecorationController> Controller =
        AccessTools.FieldRefAccess<AnimalDecoration, AnimalDecorationController>("_animalDecorationController");

    // ---- photo table: keep the costume instead of destroying it -------------------------------------------------

    [HarmonyPrefix, HarmonyPatch(typeof(AnimalDecoration), nameof(AnimalDecoration.RemoveAllDecoration))]
    private static bool RemoveAllDecoration_Prefix(AnimalDecoration __instance)
    {
        if (!Cfg.PetOutfits.Value) return true;   // switch off = vanilla removal
        var animal = CurrAnimal(__instance);
        if (animal == null || animal.AnimalBehaviourController == null) return true;
        try
        {
            var spawned = Spawned(__instance);
            var data = Data(__instance);
            var worn = WornOutfit.GetOrAdd(animal);
            worn.Clear();

            WornOutfit.ExtraExclude = spawned.Where(s => s?.DecorationObject != null).Select(s => s.DecorationObject).ToList();
            foreach (var sd in spawned)
            {
                if (sd?.DecorationObject == null) continue;
                var d = data[sd.DecorationType];
                if (d.DecorationsIndexes >= 0 && d.DecorationsIndexes < d.DecorationsLists.Count)
                    worn.Adopt(animal, sd.DecorationType, d.DecorationsLists[d.DecorationsIndexes].Prefab.name, sd.DecorationObject);
                else
                    UnityEngine.Object.Destroy(sd.DecorationObject);
            }
            WornOutfit.ExtraExclude = new();
            spawned.Clear();

            // Vanilla never writes back "-1" when a slot is emptied, so the next visit would re-add it. Sync to what is worn.
            SyncIndexes(animal, worn, data);

            Behaviour(__instance) = null!;
            Controller(__instance) = null!;
            if (!worn.IsEmpty) Plugin.Log.LogDebug($"{animal.Name} keeps outfit: {string.Join(", ", worn.Items.Select(i => i.Value))}");
            return false;
        }
        catch (Exception e)
        {
            WornOutfit.ExtraExclude = new();
            Plugin.Log.LogError($"Keeping outfit failed, vanilla removal used: {e}");
            return true;
        }
    }

    private static void SyncIndexes(AnimalInfo animal, WornOutfit worn, Dictionary<DecorationType, DecorationData> data)
    {
        var ctrl = animal.GetComponent<AnimalDecorationController>();
        if (ctrl == null) return;
        var wornTypes = new HashSet<DecorationType>(worn.Items.Select(i => i.Key));
        foreach (DecorationType t in Enum.GetValues(typeof(DecorationType)))
            ctrl.DecorationIndexes[t] = wornTypes.Contains(t) ? data[t].DecorationsIndexes : -1;
    }

    // Back on the table vanilla re-spawns its own copies from AnimalDecorationController.DecorationIndexes.
    [HarmonyPrefix, HarmonyPatch(typeof(PhotoStation), nameof(PhotoStation.PutAnimalOnTable))]
    private static void PutAnimalOnTable_Prefix(PhotoStation __instance, AnimalInteraction animal)
    {
        if (__instance.CurrAnimal == null && animal != null) WornOutfit.Get(animal.AnimalInfo)?.Clear();
    }

    [HarmonyPrefix, HarmonyPatch(typeof(PhotoStation), nameof(PhotoStation.BindAnimalToPhotoStation))]
    private static void BindAnimalToPhotoStation_Prefix(AnimalInteraction animal)
    {
        if (animal != null) WornOutfit.Get(animal.AnimalInfo)?.Clear();
    }

    // ---- save / load ---------------------------------------------------------------------------------------------

    [HarmonyPostfix, HarmonyPatch(typeof(AnimalSaveInfo), MethodType.Constructor, typeof(AnimalInfo), typeof(int))]
    private static void AnimalSaveInfo_Postfix(AnimalSaveInfo __instance, AnimalInfo animal)
    {
        try
        {
            if (animal == null || !Cfg.PetOutfits.Value) return;
            var items = CurrentOutfit(animal);
            if (items.Count == 0) return;
            __instance.HygieneParameters ??= new Dictionary<string, float>();
            foreach (var (type, prefab) in items) __instance.HygieneParameters[KeyPrefix + type + "|" + prefab] = 1f;
        }
        catch (Exception e) { Plugin.Log.LogError($"Saving outfit failed: {e}"); }
    }

    /// <summary>What the pet visibly wears: our worn pieces, or the photo table's copies if it is on a table now.</summary>
    private static List<(DecorationType, string)> CurrentOutfit(AnimalInfo animal)
    {
        var worn = WornOutfit.Get(animal);
        if (worn != null && !worn.IsEmpty) return worn.Items.Select(i => (i.Key, i.Value)).ToList();

        var result = new List<(DecorationType, string)>();
        foreach (var deco in Decorations())
        {
            if (CurrAnimal(deco) != animal) continue;
            var data = Data(deco);
            foreach (var sd in Spawned(deco))
            {
                if (sd?.DecorationObject == null) continue;
                var d = data[sd.DecorationType];
                if (d.DecorationsIndexes >= 0 && d.DecorationsIndexes < d.DecorationsLists.Count)
                    result.Add((sd.DecorationType, d.DecorationsLists[d.DecorationsIndexes].Prefab.name));
            }
        }
        return result;
    }

    // One AnimalDecoration per photo station. A save builds AnimalSaveInfo for every pet in the same frame, so the
    // (expensive, every-object) search runs at most once per frame instead of once per pet.
    private static AnimalDecoration[] _decorations = new AnimalDecoration[0];
    private static int _decorationsFrame = -1;

    private static AnimalDecoration[] Decorations()
    {
        if (_decorationsFrame != Time.frameCount)
        {
            _decorations = Resources.FindObjectsOfTypeAll<AnimalDecoration>();
            _decorationsFrame = Time.frameCount;
        }
        return _decorations;
    }

    [HarmonyPrefix, HarmonyPatch(typeof(MyAnimalsDataBase), nameof(MyAnimalsDataBase.LoadAnimal))]
    private static void LoadAnimal_Prefix(AnimalSaveInfo animalSaveInfo, out List<(DecorationType, string)>? __state)
    {
        __state = null;
        var hp = animalSaveInfo?.HygieneParameters;
        if (hp == null) return;
        foreach (var key in hp.Keys.Where(k => k.StartsWith(KeyPrefix) || k.StartsWith(LegacyKeyPrefix)).ToList())
        {
            hp.Remove(key); // keep vanilla's "HygieneParameters.Count == 0" check unaffected
            var prefix = key.StartsWith(KeyPrefix) ? KeyPrefix : LegacyKeyPrefix;
            var parts = key.Substring(prefix.Length).Split(new[] { '|' }, 2);
            if (parts.Length == 2 && Enum.TryParse(parts[0], out DecorationType type))
                (__state ??= new()).Add((type, parts[1]));
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MyAnimalsDataBase), nameof(MyAnimalsDataBase.LoadAnimal))]
    private static void LoadAnimal_Postfix(AnimalInfo __result, List<(DecorationType, string)>? __state)
    {
        if (__state == null || __result == null || !Cfg.PetOutfits.Value) return;
        try
        {
            var ctrl = __result.GetComponent<AnimalDecorationController>();
            var worn = WornOutfit.GetOrAdd(__result);
            foreach (var (type, prefab) in __state)
            {
                var list = Elements(__result, type);
                int idx = list.FindIndex(e => PrefabOf(e)?.name == prefab);
                if (idx < 0) { Plugin.Log.LogWarning($"{__result.Name}: costume '{prefab}' not available (missing DLC?), skipped"); continue; }
                if (ctrl != null) ctrl.DecorationIndexes[type] = idx;
                worn.Spawn(__result, type, PrefabOf(list[idx])!);
            }
        }
        catch (Exception e) { Plugin.Log.LogError($"Restoring outfit for {__result.Name} failed: {e}"); }
    }

    private static readonly AccessTools.FieldRef<DecorationElement, GameObject> PrefabRef =
        AccessTools.FieldRefAccess<DecorationElement, GameObject>("_prefab");

    private static GameObject? PrefabOf(DecorationElement e) => PrefabRef(e);

    private static DecorationDatabase? _db;
    private static DLCManager? _dlc;

    /// <summary>Same list AnimalDecoration.GetDecorationElementsFromDatabase builds (index space of DecorationIndexes).</summary>
    private static List<DecorationElement> Elements(AnimalInfo animal, DecorationType type)
    {
        if (_db == null) _db = Resources.FindObjectsOfTypeAll<GameSettingInstaller>().FirstOrDefault()?.AnimalDecoration;
        if (_dlc == null) _dlc = Resources.FindObjectsOfTypeAll<DLCInstaller>().FirstOrDefault()?.DLCManager;
        var db = _db;
        var dlc = _dlc;
        if (db == null || dlc == null) throw new InvalidOperationException("decoration database / DLC manager not found");

        var sets = (IList)Traverse.Create(db).Field("_decorations").GetValue();
        var collections = new List<AnimalDecorationCollection>();
        foreach (var set in sets)
        {
            var tr = Traverse.Create(set);
            if (!Equals(tr.Field("DecorationAnimalType").GetValue(), animal.Type)) continue;
            collections = tr.Field("DecorationCollections").GetValue<List<AnimalDecorationCollection>>()
                .Where(c => dlc.IsDLCAvailable(c.CollectionDLC)).ToList();
            break;
        }
        if (animal.Type == AnimalType.Horse && animal.HorseAppearance != null)
        {
            var body = animal.HorseAppearance.BodyType == HorseBodyType.Heavy ? DecorationBodyType.Heavy : DecorationBodyType.Normal;
            collections = collections.Where(c => c.DecorationBodyType == body || c.DecorationBodyType == DecorationBodyType.Universal).ToList();
        }
        return collections.SelectMany(c => c.GetDecorationElements(type, animal.AnimalDecorationType))
            .Where(e => dlc.IsDLCAvailable(e.DecorationDLC)).ToList();
    }
}

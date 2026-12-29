using HarmonyLib;
using System;
using System.Collections.Generic;

/// <summary>
/// Oddzielny loader dla modułów opartych na Harmony.
/// Działa niezależnie od CheatInvoker — refleksja na ConsoleCommands nie jest dotknięta.
///
/// Patchery są aplikowane jednorazowo przy starcie (w konstruktorze).
/// Każdy Prefix sprawdza własną flagę IsEnabled — toggle nie wymaga
/// odpinania/przypinania patchy w runtime.
/// </summary>
internal class HarmonyModuleLoader
{
    private static readonly Harmony _harmony = new("com.dawidggs.pawsmenu.modules");

    /// <summary>Słownik akcji toggle indeksowany kluczem cheata (jak w CheatData).</summary>
    private readonly Dictionary<string, Action> _togglers;

    /// <summary>Lokalny stan ON/OFF dla każdego klucza.</summary>
    private readonly Dictionary<string, bool> _state = new();

    /// <summary>Zawsze true — brak zależności od obiektów sceny.</summary>
    public bool IsReady => true;

    public HarmonyModuleLoader()
    {
        // Aplikuj patchery raz — Prefixy same się wyłączają gdy IsEnabled == false
        _harmony.PatchAll(typeof(PatchAreCompatible));

        _togglers = new Dictionary<string, Action>
        {
            {
                "UniversalAdopt",
                () => PatchAreCompatible.IsEnabled = !PatchAreCompatible.IsEnabled
            }
            // Nowe moduły Harmony dodajesz tutaj:
            // { "NazwaKluczaWCheatData", () => PatchXyz.IsEnabled = !PatchXyz.IsEnabled }
        };

        foreach (var key in _togglers.Keys)
            _state[key] = false;
    }

    /// <summary>Zwraca true jeśli ten loader obsługuje dany klucz cheata.</summary>
    public bool CanInvoke(string name) => _togglers.ContainsKey(name);

    /// <summary>Toggleuje stan modułu. Bezpiecznie ignoruje nieznane klucze.</summary>
    public void Invoke(string name)
    {
        if (!_togglers.TryGetValue(name, out var toggle)) return;

        toggle(); // flip flag inside the patch class

        // Sync lokalny stan (zaczyna od false, każdy Invoke odwraca)
        _state[name] = !(_state.TryGetValue(name, out var cur) && cur);
    }

    /// <summary>Zwraca aktualny stan ON/OFF dla klucza (np. do oznaczania przycisku).</summary>
    public bool IsActive(string name) => _state.TryGetValue(name, out var v) && v;
}

// ---------------------------------------------------------------------------
// Harmony patch — przeniesiony z UniAdopt.cs
// Prefix odpala się zawsze, ale logika działa tylko gdy IsEnabled == true.
// Dzięki temu nie trzeba odpinać patcha w runtime.
// ---------------------------------------------------------------------------
[HarmonyPatch(typeof(AdoptionMatchSystem), "AreCompatible")]
internal static class PatchAreCompatible
{
    /// <summary>Przełączany przez HarmonyModuleLoader.Invoke("UniversalAdopt").</summary>
    internal static bool IsEnabled;

    static bool Prefix(AnimalInfo animal, Human human, ref bool __result)
    {
        if (!IsEnabled)
            return true; // patch nieaktywny — puść oryginalną metodę

        if (human == null || animal == null)
        {
            __result = false;
            return false;
        }

        // Respektuj rezerwację: jeśli zwierzę jest zarezerwowane dla kogoś innego — blokuj
        if (!string.IsNullOrEmpty(animal.MatchedToHumanKey) && animal.MatchedToHumanKey != human.Key)
        {
            __result = false;
            return false;
        }

        __result = true;
        return false; // pomiń oryginalną metodę
    }
}

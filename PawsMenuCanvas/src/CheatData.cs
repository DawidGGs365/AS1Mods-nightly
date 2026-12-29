using System.Collections.Generic;

internal static class CheatData
{
    internal static readonly string[] Methods =
    {
        "FreeMoney", "TestSummary", "MakeMeFamous", "CancelMe", "EnlightenMe",
        "SkipTask", "SkipMission", "SendEmail", "HealAll", "GetRandomAnimal",
        "GenerateDog", "GenerateCat", "GenerateKitten", "GeneratePuppy",
        "GenerateHorse", "AdoptAnimal", "AllAnimalsHappy",
        "ResetSteamStats", "HelperFillFoodBowls", "HelperFillWaterBowls",
        // --- Moduły Harmony (obsługiwane przez HarmonyModuleLoader, nie CheatInvoker) ---
        "UniversalAdopt"
    };

    internal static readonly Dictionary<string, string> Names = new()
    {
        { "FreeMoney",           "Add $150000" },
        { "TestSummary",         "Show Test Adoption Summary (not working)" },
        { "MakeMeFamous",        "Add 500 Reputation" },
        { "CancelMe",            "Lose 500 Reputation" },
        { "EnlightenMe",         "Unlock Encyclopedia" },
        { "SkipTask",            "Skip Task" },
        { "SkipMission",         "Skip Mission" },
        { "SendEmail",           "Send Test Email" },
        { "HealAll",             "Cure All Animals" },
        { "GetRandomAnimal",     "Generate Random Animal" },
        { "GenerateDog",         "Generate Dog" },
        { "GenerateCat",         "Generate Cat" },
        { "GeneratePuppy",       "Generate Puppy" },
        { "GenerateKitten",      "Generate Kitten" },
        { "GenerateHorse",       "Generate Horse" },
        { "AdoptAnimal",         "Force Adopt Animal (not working)" },
        { "AllAnimalsHappy",     "Make All Animals Happy" },
        { "ResetSteamStats",     "Reset Steam Stats (DANGEROUS)" },
        { "HelperFillFoodBowls", "Fill Food Bowls" },
        { "HelperFillWaterBowls","Fill Water Bowls" },

        { "UniversalAdopt",      "Universal Adoption" }
    };
}

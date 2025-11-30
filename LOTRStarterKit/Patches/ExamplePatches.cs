using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;

namespace LOTRStarterKit.Patches
{
    /// <summary>
    /// Example Harmony patches demonstrating different patch types.
    /// Harmony allows you to modify game behavior without editing game files.
    /// </summary>
    
    // ============================================================
    // PATCH TYPE 1: PREFIX
    // Runs BEFORE the original method. Can skip original by returning false.
    // ============================================================
    
    // Uncomment to enable this patch:
    // [HarmonyPatch(typeof(Hero), "CanHaveQuestsOrIssues")]
    // public static class HeroQuestPatch
    // {
    //     [HarmonyPrefix]
    //     public static bool Prefix(Hero __instance, ref bool __result)
    //     {
    //         // Example: Prevent certain heroes from giving quests
    //         // if (__instance.Culture?.StringId == "lotr_mordor")
    //         // {
    //         //     __result = false;
    //         //     return false; // Skip original method
    //         // }
    //         return true; // Continue to original method
    //     }
    // }

    // ============================================================
    // PATCH TYPE 2: POSTFIX
    // Runs AFTER the original method. Can modify the return value.
    // ============================================================
    
    // Uncomment to enable this patch:
    // [HarmonyPatch(typeof(CharacterObject), "GetPower")]
    // public static class TroopPowerPatch
    // {
    //     [HarmonyPostfix]
    //     public static void Postfix(CharacterObject __instance, ref float __result)
    //     {
    //         // Example: Boost power of elite LOTR troops
    //         // if (__instance.StringId.StartsWith("lotr_gondor_knight"))
    //         // {
    //         //     __result *= 1.5f; // 50% power boost
    //         // }
    //     }
    // }

    // ============================================================
    // PATCH TYPE 3: TRANSPILER (Advanced)
    // Modifies the IL code of the original method.
    // Use when Prefix/Postfix aren't sufficient.
    // ============================================================
    
    // Transpilers are complex - start with Prefix/Postfix first!

    // ============================================================
    // USEFUL HARMONY FEATURES
    // ============================================================
    
    /// <summary>
    /// Access private fields using Harmony's AccessTools
    /// </summary>
    public static class HarmonyHelpers
    {
        // Example: Access a private field
        // private static readonly AccessTools.FieldRef<SomeClass, int> PrivateFieldRef =
        //     AccessTools.FieldRefAccess<SomeClass, int>("_privateFieldName");
        
        // Example: Call a private method
        // private static readonly MethodInfo PrivateMethod =
        //     AccessTools.Method(typeof(SomeClass), "PrivateMethodName");
    }
}


using HarmonyLib;
using TaleWorlds.Core;

namespace MyFirstMod.Patches
{
    /// <summary>
    /// Example Harmony patch - uncomment and modify to use
    /// This demonstrates how to patch game methods at runtime
    /// </summary>
    
    // [HarmonyPatch(typeof(TargetClass), "TargetMethodName")]
    // public class ExamplePatch
    // {
    //     // Prefix runs BEFORE the original method
    //     // Return false to skip the original method entirely
    //     [HarmonyPrefix]
    //     public static bool Prefix()
    //     {
    //         // Your code here
    //         return true; // true = continue to original, false = skip original
    //     }
    //
    //     // Postfix runs AFTER the original method
    //     [HarmonyPostfix]
    //     public static void Postfix(ref object __result)
    //     {
    //         // Modify __result to change return value
    //     }
    // }

    /// <summary>
    /// Example: Patch to log when a game is started
    /// Uncomment to enable
    /// </summary>
    // [HarmonyPatch(typeof(Game), "OnGameStart")]
    // public class GameStartPatch
    // {
    //     [HarmonyPostfix]
    //     public static void Postfix()
    //     {
    //         InformationManager.DisplayMessage(new InformationMessage("MyFirstMod loaded successfully!", Colors.Green));
    //     }
    // }
}


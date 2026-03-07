using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Library;
using HarmonyLib;
using System;

namespace LOTRStarterKit
{
    /// <summary>
    /// Main entry point for the LOTR Starter Kit mod.
    /// This demonstrates the core structure of a Bannerlord total conversion mod.
    /// </summary>
    public class LOTRSubModule : MBSubModuleBase
    {
        private Harmony _harmony;
        
        public const string ModuleId = "LOTRStarterKit";
        public const string HarmonyId = "com.lotr.starterkit";

        /// <summary>
        /// Called when the module is first loaded (before any game starts).
        /// Use this for one-time initialization like Harmony patches.
        /// </summary>
        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            
            try
            {
                // Initialize Harmony for runtime patching
                _harmony = new Harmony(HarmonyId);
                _harmony.PatchAll();
                
                InformationManager.DisplayMessage(
                    new InformationMessage("LOTR Starter Kit loaded successfully!", Colors.Green));
            }
            catch (Exception ex)
            {
                InformationManager.DisplayMessage(
                    new InformationMessage($"LOTR Starter Kit failed to load: {ex.Message}", Colors.Red));
            }
        }

        /// <summary>
        /// Called when the module is unloaded.
        /// Clean up Harmony patches here.
        /// </summary>
        protected override void OnSubModuleUnloaded()
        {
            base.OnSubModuleUnloaded();
            if (_harmony != null) _harmony.UnpatchAll(HarmonyId);
        }

        /// <summary>
        /// Called when a game (campaign or custom battle) is about to start.
        /// This is where you register CampaignBehaviors.
        /// </summary>
        protected override void OnGameStart(Game game, IGameStarter gameStarter)
        {
            base.OnGameStart(game, gameStarter);
            
            // Only add campaign behaviors for Campaign games
            if (game.GameType is Campaign)
            {
                CampaignGameStarter campaignStarter = (CampaignGameStarter)gameStarter;
                
                // Register custom campaign behaviors
                campaignStarter.AddBehavior(new Behaviors.LOTRCampaignBehavior());
                
                InformationManager.DisplayMessage(
                    new InformationMessage("LOTR campaign behaviors registered.", Colors.Cyan));
            }
        }

        /// <summary>
        /// Called every frame during gameplay.
        /// Use sparingly - expensive operations here will tank FPS!
        /// </summary>
        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            // Only use for things that MUST run every frame
        }

        /// <summary>
        /// Called before the initial module screen (main menu) is set.
        /// Good for UI modifications.
        /// </summary>
        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();
            
            InformationManager.DisplayMessage(
                new InformationMessage("Welcome to Middle-earth!", Colors.Yellow));
        }
    }
}


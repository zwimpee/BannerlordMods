using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.MapEvents;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace LOTRStarterKit.Behaviors
{
    /// <summary>
    /// Main campaign behavior for LOTR-specific game logic.
    /// CampaignBehaviors are the primary way to add custom game mechanics.
    /// </summary>
    public class LOTRCampaignBehavior : CampaignBehaviorBase
    {
        /// <summary>
        /// Register event handlers for campaign events.
        /// This is called when the behavior is added to the campaign.
        /// </summary>
        public override void RegisterEvents()
        {
            // Subscribe to campaign events
            CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, OnSessionLaunched);
            CampaignEvents.DailyTickEvent.AddNonSerializedListener(this, OnDailyTick);
            CampaignEvents.OnNewGameCreatedEvent.AddNonSerializedListener(this, OnNewGameCreated);
            CampaignEvents.HeroPrisonerTaken.AddNonSerializedListener(this, OnHeroPrisonerTaken);
            CampaignEvents.MapEventEnded.AddNonSerializedListener(this, OnBattleEnded);
        }

        /// <summary>
        /// Synchronize data for save/load.
        /// Use this to persist custom data across saves.
        /// </summary>
        public override void SyncData(IDataStore dataStore)
        {
            // Example: Save custom data
            // dataStore.SyncData("lotr_custom_data", ref _customData);
        }

        /// <summary>
        /// Called when the campaign session is fully initialized.
        /// Safe to access all campaign data here.
        /// </summary>
        private void OnSessionLaunched(CampaignGameStarter campaignGameStarter)
        {
            InformationManager.DisplayMessage(
                new InformationMessage("The shadow grows in the East...", Colors.White));
            
            // Add custom dialogs, menu options, etc.
            // AddDialogs(campaignGameStarter);
            // AddGameMenus(campaignGameStarter);
        }

        /// <summary>
        /// Called once per in-game day.
        /// Good for periodic checks, resource generation, etc.
        /// </summary>
        private void OnDailyTick()
        {
            // Example: Daily checks for LOTR events
            // CheckForRingwraithSightings();
            // UpdateFactionInfluence();
        }

        /// <summary>
        /// Called when a new game is started (not loaded).
        /// Use for initial setup of your mod's state.
        /// </summary>
        private void OnNewGameCreated(CampaignGameStarter campaignGameStarter)
        {
            InformationManager.DisplayMessage(
                new InformationMessage("A new age begins in Middle-earth...", Colors.Yellow));
            
            // Initialize LOTR-specific starting conditions
            // SetupInitialFactionRelations();
            // SpawnInitialLOTRCharacters();
        }

        /// <summary>
        /// Called when a hero is taken prisoner.
        /// Example of reacting to specific game events.
        /// </summary>
        private void OnHeroPrisonerTaken(PartyBase capturer, Hero prisoner)
        {
            // Example: Special handling for important characters
            // if (prisoner.StringId == "lotr_frodo")
            // {
            //     // Trigger special event
            // }
        }

        /// <summary>
        /// Called when any battle ends.
        /// </summary>
        private void OnBattleEnded(MapEvent mapEvent)
        {
            // Track battles, update statistics, trigger events
        }
    }
}


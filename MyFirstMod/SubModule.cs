using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;
using HarmonyLib;

namespace MyFirstMod
{
    public class SubModule : MBSubModuleBase
    {
        private Harmony _harmony;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();
            _harmony = new Harmony("com.zwimp.myfirstmod");
            _harmony.PatchAll();
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarter)
        {
            base.OnGameStart(game, gameStarter);
            // Your mod initialization here
        }
    }
}


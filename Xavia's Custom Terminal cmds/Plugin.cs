using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Reflection;
using FORTUNE_10.CMDs;
using FORTUNE_10.Patches;
using System;

namespace FORTUNE_10
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    [BepInDependency("atomic.terminalapi", MinimumDependencyVersion: "1.5.4")]
    [BepInDependency("com.rune580.LethalCompanyInputUtils", MinimumDependencyVersion: "0.7.14")]
    public partial class Plugin : BaseUnityPlugin
    {
        internal static readonly Keybinds keybinds = new Keybinds();
        internal static ManualLogSource mls;
        internal static Harmony _Harmony;
        internal static TermHistory history = null;
        //(GameNetworkManager.Instance.isHosting) variableName = true;
        private void Awake()
        {
            mls = base.Logger;
            SetupConfig();

            //_Harmony = new Harmony(MyPluginInfo.PLUGIN_GUID);
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            
            history = new TermHistory();
            
            new TermClock();
            new SwitchKeys();
            new GameCMDs();

            mls.LogInfo($"{MyPluginInfo.PLUGIN_GUID} Finished Loading!");
        }
        internal bool OperatingSystem = false;
        [HarmonyPatch(typeof(StartOfRound))]
        private static void ModCheak()
        {
            
        }
    }
}
using BepInEx.Configuration;

namespace FORTUNE_10
{
    public partial class Plugin
    {
        internal static ConfigEntry<bool> configDisplayUnkownTime;
        internal static ConfigEntry<bool> hours24;
        internal static ConfigEntry<bool> NiceTime;

        internal static ConfigEntry<int> HistoryLength;

        internal void SetupConfig()
        {
            configDisplayUnkownTime = Config.Bind("Terminal Clock", "displayUnknown", true, "Whether or not to show '??:??' when the time is unkown.");
            hours24 = Config.Bind("Terminal Clock", "24hours", true, "Chooses between 24 hour clock and 12 hour clock");
            NiceTime = Config.Bind("Terminal Clock", "00:00", false, "Removes Trailing 0's so it's \"1:00\" and not \"01:00\"");
            
            HistoryLength = Config.Bind("History", "HistoryLength", 25, "Sets the maximum amount of cmds for history");
        }
    }
}
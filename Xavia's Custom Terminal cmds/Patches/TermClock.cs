using HarmonyLib;
using TMPro;
using UnityEngine;
using static TerminalApi.Events.Events;

namespace FORTUNE_10.Patches
{
    internal class TermClock
    {
        public TermClock()
        {
            TerminalAwake += AddTerminalClock;
        }
        private static GameObject clock = null;
        private static TextMeshProUGUI ClockText => clock.GetComponent<TextMeshProUGUI>();
        private static readonly string SpaceTime = (Plugin.hours24.Value) ? "00:00" : "00:00 AM";

        //Main Function
        private static void AddTerminalClock(object sender, TerminalEventArgs e)
        {
            Transform terminalMainContainer = e.Terminal.transform.parent.parent.Find("Canvas").Find("MainContainer");

            if (clock == null)
            {
                clock = GameObject.Instantiate(terminalMainContainer.Find("CurrentCreditsNum").gameObject, terminalMainContainer);
                clock.name = "Clock";
                clock.transform.localPosition = new Vector3(255f, 200.6003f, -1.0003f);
                clock.transform.localScale = new Vector3(0.9f, 0.9f, 1);

                ClockText.horizontalAlignment = HorizontalAlignmentOptions.Left;
                ClockText.text = SpaceTime;
            }
            clock = terminalMainContainer.Find("Clock").gameObject;
        }
        private static void SetTerminalClock(float timeNormalized, float numberOfHours)
        {
            int time = (int)(timeNormalized * (numberOfHours * 60f)) + 360;
            int hours = (time / 60) % 24;
            int minutes = time % 60;

            string timeText;

            if (Plugin.hours24.Value)
            {
                timeText = $"{hours:D2}:{minutes:D2}";
            }
            else
            {
                if (hours >= 12) timeText = $"{(hours - 12):D2}:{minutes:D2} PM";
                else timeText = $"{hours:D2}:{minutes:D2} AM";
            }

            if (Plugin.NiceTime.Value && timeText.Length >= 3 && timeText[0] == '0' && timeText[2] == ':')
                timeText = timeText.Substring(1);

            ClockText.text = timeText.Replace('\n', ' ');
        }

        [HarmonyPatch(typeof(HUDManager), "FillEndGameStats")]
        [HarmonyPostfix]
        internal static void FillEndGameStats()
        {
            ClockText.text = SpaceTime;
        }

        private static int lastTime = -1;
        [HarmonyPatch(typeof(TimeOfDay), nameof(TimeOfDay.MoveTimeOfDay))]
        [HarmonyPostfix]
        public static void PostfixMoveTimeOfDay(ref TimeOfDay __instance)
        {
            int time = (int)(__instance.normalizedTimeOfDay * (60f * __instance.numberOfHours));
            if (time != lastTime)
            {
                lastTime = time;
                SetTerminalClock(__instance.normalizedTimeOfDay, __instance.numberOfHours);
            }
        }
    }
}
using HarmonyLib;
using System.Collections;
using UnityEngine.InputSystem;
using static TerminalApi.Events.Events;

namespace FORTUNE_10.Patches
{
    internal class SwitchKeys
    {
        public SwitchKeys()
        {
            TerminalStarted += OnTerminalStarted;
            TerminalExited += OnTerminalExited;
            TerminalBeginUsing += OnTerminalBeginUsing;
        }
        readonly Keybinds keybinds = Plugin.keybinds;
        public static bool flipSwitchDirection = false;

        private void OnTerminalExited(object sender, TerminalEventArgs e)
        {
            keybinds.SwitchMonitorNextKey.performed -= OnLeftArrowPerformed;
            keybinds.SwitchMonitorNextKey.Disable();

            keybinds.SwitchMonitorPrevKey.performed -= OnRightArrowPerformed;
            keybinds.SwitchMonitorPrevKey.Disable();
        }
        private void OnTerminalBeginUsing(object sender, TerminalEventArgs e)
        {
            keybinds.SwitchMonitorNextKey.Enable();
            keybinds.SwitchMonitorNextKey.performed += OnLeftArrowPerformed;

            keybinds.SwitchMonitorPrevKey.Enable();
            keybinds.SwitchMonitorPrevKey.performed += OnRightArrowPerformed;
        }
        private void OnTerminalStarted(object sender, TerminalEventArgs e)
        {
            keybinds.SwitchMonitorNextKey = new InputAction("RightArrow", 0, "<Keyboard>/RightArrow", "Press");
            keybinds.SwitchMonitorPrevKey = new InputAction("LeftArrow", 0, "<Keyboard>/LeftArrow", "Press");
        }

        private void OnRightArrowPerformed(InputAction.CallbackContext context)
        {
            flipSwitchDirection = false;
            StartOfRound.Instance.mapScreen.SwitchRadarTargetForward(true);
        }
        private void OnLeftArrowPerformed(InputAction.CallbackContext context)
        {
            flipSwitchDirection = true;
            StartOfRound.Instance.mapScreen.SwitchRadarTargetForward(true);
        }

        [HarmonyPatch]
        internal class GetRadarTargetIndexPlusOne_Patch
        {
            [HarmonyPatch(typeof(ManualCameraRenderer), "GetRadarTargetIndexPlusOne")]
            [HarmonyPrefix]
            internal static bool Prefix(ManualCameraRenderer __instance, ref int __result, int index)
            {
                if (SwitchKeys.flipSwitchDirection)
                //Condition cannot be 'TermSwitchKeys.hotkeys.SwitchMonitorPrevKey.triggered == true' since 
                // SwitchRadarTargetForward starts a Coroutine. Because of that Coroutine, picking 
                // a radar target index takes more than one frame. The triggered flag is reset at the
                // end of the frame it is set... hence the problem.
                //This is why the 'flipSwitchDirection' variable is used.
                {
                    __result = ((index - 1) < 0) ? __instance.radarTargets.Count - 1 : index - 1;
                    return false;
                }

                return true;
            }

            [HarmonyPatch(typeof(ManualCameraRenderer), "updateMapTarget")]
            [HarmonyPostfix]
            internal static IEnumerator UpdateMapTarget_EnumeratorWrapper(IEnumerator result)
            {
                while (result.MoveNext())
                {
                    yield return result.Current;
                }

                //Reset the variable at the end of the Coroutine.
                SwitchKeys.flipSwitchDirection = false;
            }
        }
    }
}
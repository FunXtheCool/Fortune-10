using LethalCompanyInputUtils.Api;
using LethalCompanyInputUtils.BindingPathEnums;
using UnityEngine.InputSystem;

namespace FORTUNE_10
{
    internal class Keybinds : LcInputActions
    {
        [InputAction(KeyboardControl.DownArrow, Name = "Next Command")]
        public InputAction NextTerminalKey { get; set; }
        [InputAction(KeyboardControl.UpArrow, Name = "Previous Command")]
        public InputAction PrevTerminalKey { get; set; }

        [InputAction(KeyboardControl.RightArrow, Name = "Switch Monitor Next", GamepadControl = GamepadControl.LeftShoulder)]
        public InputAction SwitchMonitorNextKey { get; set; }
        [InputAction(KeyboardControl.LeftArrow, Name = "Switch Monitor Prev", GamepadControl = GamepadControl.RightShoulder)]
        public InputAction SwitchMonitorPrevKey { get; set; }
    }
}
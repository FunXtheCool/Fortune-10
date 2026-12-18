using System.Collections.Generic;
using UnityEngine.InputSystem;
using static TerminalApi.Events.Events;

namespace FORTUNE_10.Patches
{
    internal class TermHistory
    {   
        public TermHistory() {
            TerminalStarted += OnTerminalStarted;
            TerminalExited += OnTerminalExited;
            TerminalBeginUsing += OnTerminalBeginUsing;
            TerminalParsedSentence += OnTerminalSubmit;
            TerminalTextChanged += OnTerminalTextChange;
        }
        public List<string> History = new List<string>();
        readonly Keybinds keybinds = Plugin.keybinds;

        private string Draft = "";
        private int index = -1;
        private Terminal Terminal;

        private void OnTerminalTextChange(object sender, TerminalTextChangedEventArgs e)
        {
            if (index != -1)
            {
                if (e.CurrentInputText != History[index])
                {
                    Draft = e.CurrentInputText;
                    index = -1;
                }
            }
        }
        private void OnTerminalSubmit(object sender, TerminalParseSentenceEventArgs e)
        {

            if (History.Contains(e.SubmittedText))
            {
                History.Remove(e.SubmittedText);
            }

            History.Insert(0, e.SubmittedText);

            if (History.Count > Plugin.HistoryLength.Value)
            {
                History.RemoveRange(Plugin.HistoryLength.Value, History.Count - Plugin.HistoryLength.Value);
            }

            index = -1;
        }
        private void OnTerminalExited(object sender, TerminalEventArgs e)
        {
            keybinds.NextTerminalKey.performed -= OnUpArrowPerformed;
            keybinds.NextTerminalKey.Disable();

            keybinds.PrevTerminalKey.performed -= OnDownArrowPerformed;
            keybinds.PrevTerminalKey.Disable();

            index = -1; //? reset the index when the terminal is exited
            Draft = ""; //? reset the command draft when the terminal is exited
        }
        private void OnTerminalBeginUsing(object sender, TerminalEventArgs e)
        {
            keybinds.NextTerminalKey.Enable();
            keybinds.NextTerminalKey.performed += OnUpArrowPerformed;

            keybinds.PrevTerminalKey.Enable();
            keybinds.PrevTerminalKey.performed += OnDownArrowPerformed;
        }
        private void OnTerminalStarted(object sender, TerminalEventArgs e)
        {
            History.Clear();

            keybinds.NextTerminalKey = new InputAction("UpArrow", 0, "<Keyboard>/uparrow", "Press");
            keybinds.PrevTerminalKey = new InputAction("DownArrow", 0, "<Keyboard>/downarrow", "Press");

            Terminal = TerminalApi.TerminalApi.Terminal;
        }

        private void SetTerminalText(string text)
        {
            Terminal.TextChanged(TerminalApi.TerminalApi.Terminal.currentText.Substring(0, TerminalApi.TerminalApi.Terminal.currentText.Length - TerminalApi.TerminalApi.Terminal.textAdded) + text);
            Terminal.screenText.text = TerminalApi.TerminalApi.Terminal.currentText;
            Terminal.textAdded = text.Length;
        }
        
        private void OnDownArrowPerformed(InputAction.CallbackContext context)
        {
            if (History.Count > 0 && Terminal.terminalInUse)
            {
                index--;
                if (index <= -1)
                {
                    if (index == -1)
                    {
                        SetTerminalText(Draft);
                    }
                    index = -1;

                }
                else
                {
                    string command = History[index];
                    SetTerminalText(command);
                }
            }
        }
        private void OnUpArrowPerformed(InputAction.CallbackContext context)
        {
            if (Terminal.terminalInUse && History.Count > 0)
            {
                if (index == -1)
                {
                    Draft = TerminalApi.TerminalApi.GetTerminalInput();
                }

                index++;
                if (index >= History.Count)
                {
                    index = History.Count - 1;
                    string command = History[History.Count - 1];
                    SetTerminalText(command);
                }
                else
                {
                    string command = History[index];
                    SetTerminalText(command);
                }
            }
        }
    }
}
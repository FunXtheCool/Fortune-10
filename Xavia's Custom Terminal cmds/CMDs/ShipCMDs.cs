using TerminalApi.Classes;
using UnityEngine;
using static TerminalApi.TerminalApi;

namespace FORTUNE_10.CMDs
{
    internal class ShipCMDs
    {
        public ShipCMDs()
        {
            Door();
            
            Teleporter();
            InverseTeleporter();
            
            Lights();
            Launch();
            Magnet();
        }

        static void Door()
        {
            AddCommand("door", new CommandInfo
            {
                Category = "Ship",
                Description = "Opens or closes the ship door.",
                DisplayTextSupplier = OnDoorCommand
            }, clearPreviousText: false);

            static string OnDoorCommand()
            {
                HangarShipDoor door = Object.FindObjectOfType<HangarShipDoor>();
                if (door != null && !door.overheated)
                {
                    if (door.doorPower == 1f)
                    {
                        door.triggerScript.onInteract.Invoke(GameNetworkManager.Instance.localPlayerController);
                    }
                    else
                    {
                        door.triggerScript.onStopInteract.Invoke(GameNetworkManager.Instance.localPlayerController);
                    }
                    return "Toggling door...\n";
                }
                return "Door not found or cannot be toggled.\n";
            }
        }
        
        // Teleporters
        void Teleporter()
        {
            AddCommand("teleport", new CommandInfo
            {
                Category = "Ship",
                Description = "Teleports selected player back to the ship.",
                DisplayTextSupplier = OnTeleporterCommand
            },
            clearPreviousText: false);

            AddCommand("tp", new CommandInfo { 
                DisplayTextSupplier = OnTeleporterCommand,
                Category = "ShortHands"
            }, clearPreviousText: false);

            static string OnTeleporterCommand()
            {
                ShipTeleporter[] teleporters = Object.FindObjectsOfType<ShipTeleporter>();
                foreach (var teleporter in teleporters)
                {
                    if (teleporter.buttonTrigger.interactable && !teleporter.isInverseTeleporter)
                    {
                        teleporter.buttonTrigger.onInteract.Invoke(GameNetworkManager.Instance.localPlayerController);
                        return "Teleporting...\n";
                    }
                }
                return "Teleportation failed. No valid teleporter found.\n";
            }
        }
        void InverseTeleporter()
        {
            AddCommand("inverseTeleport", new CommandInfo
            {
                Category = "Ship",
                Description = "Activates the Inverse Teleporter.",
                DisplayTextSupplier = OnInverseTeleporterCommand
            },
            clearPreviousText: false);

            AddCommand("itp", new CommandInfo {
                DisplayTextSupplier = OnInverseTeleporterCommand,
                Category = "ShortHands"
            }, clearPreviousText: false);

            static string OnInverseTeleporterCommand()
            {
                ShipTeleporter[] teleporters = Object.FindObjectsOfType<ShipTeleporter>();
                foreach (var teleporter in teleporters)
                {
                    if (teleporter.buttonTrigger.interactable && teleporter.isInverseTeleporter)
                    {
                        teleporter.buttonTrigger.onInteract.Invoke(GameNetworkManager.Instance.localPlayerController);
                        return "Inverse teleporting...\n";
                    }
                }
                return "Inverse teleportation failed. No valid inverse teleporter found.\n";
            }
        }

        // levers
        void Lights()
        {
            AddCommand("lights", new CommandInfo
            {
                Category = "Ship",
                Description = "Toggles the lights on or off.",
                DisplayTextSupplier = OnLightsCommand
            }, clearPreviousText: false);

            static string OnLightsCommand()
            {
                ShipLights lights = Object.FindObjectOfType<ShipLights>();
                if (lights != null)
                {
                    lights.ToggleShipLights();
                    return "Toggling lights...\n";
                }
                return "Light switch not found.\n";
            }
        }
        void Launch()
        {
            AddCommand("lever", new CommandInfo
            {
                Category = "Ship",
                Description = "Lands/Lanches the ship",
                DisplayTextSupplier = OnLaunch
            }, clearPreviousText: false);

            static string OnLaunch()
            {
                const string Transit = "Unable to comply. The ship is already in transit.\n";
                StartMatchLever lever = Object.FindObjectOfType<StartMatchLever>();
                if (lever != null)
                {
                    // Doors are enabled (on a moon), ship is either not landed or is leaving
                    if (StartOfRound.Instance.shipDoorsEnabled && !(StartOfRound.Instance.shipHasLanded || StartOfRound.Instance.shipIsLeaving)) { return Transit; }
                    // Doors are disabled (in space), ship is in transit to another moon
                    if (!StartOfRound.Instance.shipDoorsEnabled && StartOfRound.Instance.travellingToNewLevel) { return Transit; }

                    bool newState = !lever.leverHasBeenPulled;
                    lever.PullLever();
                    lever.LeverAnimation();
                    if (newState) lever.StartGame(); else lever.EndGame();
                    return "Initiating " + (lever.leverHasBeenPulled ? "landing" : "launch") + " sequence.\n";
                }
                return "Lever cannot be found or cannot be toggled.\n";
            }
        }
        void Magnet()
        {
            // Added at the correct time / OnMagnet Works
            AddCommand("magnet", new CommandInfo
            {
                Category = "Ship",
                Description = "Toggles the Magnet Switch for the Crusier",
                DisplayTextSupplier = OnMagnet
            }, clearPreviousText: false);
            
            AddCommand("mag", new CommandInfo {
                DisplayTextSupplier = OnMagnet,
                Category = "ShortHands"
            }, clearPreviousText: false);

            static string OnMagnet()
            {
                StartOfRound SoR = Object.FindObjectOfType<StartOfRound>();
                if (SoR.inShipPhase) return "Cannot turn off magnet in space \n";
                if (SoR != null && SoR.inShipPhase == false)
                {
                    if (SoR.magnetOn == true)
                    {
                        SoR.magnetLever.triggerAnimator.SetBool(SoR.magnetLever.animationString ,false);
                        SoR.magnetLever.boolValue = false;
                        SoR.SetMagnetOn(false);
                        return "toggling Magnet off\n";
                    }
                    else
                    {
                        SoR.magnetLever.triggerAnimator.SetBool(SoR.magnetLever.animationString, true);
                        SoR.magnetLever.boolValue = true;
                        SoR.SetMagnetOn(true);
                        return "toggling Magnet on\n";
                    }
                }
                return "Magnet switch not found.\n";
            }
        }
    }
}
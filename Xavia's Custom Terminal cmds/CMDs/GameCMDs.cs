using GameNetcodeStuff;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TerminalApi.Classes;
using UnityEngine;
using static TerminalApi.TerminalApi;

namespace FORTUNE_10.CMDs
{
    internal class GameCMDs
    {
        public GameCMDs() 
        {
            Ship();
            Clear();
            History();

            // To disable When Host dosn't have mod
            ScrapScan();
            Vitals();
            new ShipCMDs();
            //new FileCommands();
        }

        void Clear()
        {
            AddCommand("clear", new CommandInfo
            {
                Category = "other",
                Description = "Clears the screen.",
                DisplayTextSupplier = OnClearCommand
            },
            clearPreviousText: true);

            AddCommand("cls", OnClearCommand(), clearPreviousText: true);

            static string OnClearCommand()
            {
                return "";
            }
        }
        
        // info CMDS
        void Ship()
        {
            AddCommand("ship", new CommandInfo
            {
                Category = "other",
                Description = "Displays the amount of scrap on the ship.",
                DisplayTextSupplier = GetShipLootCount
            },
            clearPreviousText: false);


            static string GetShipLootCount()
            {
                int lootCount = 0;
                int lootValue = 0;

                // Find all grabbable objects in the game
                GrabbableObject[] allObjects = UnityEngine.Object.FindObjectsOfType<GrabbableObject>();

                // Filter out the objects that are considered loot and are located on the ship
                foreach (var obj in allObjects)
                {
                    if (obj.itemProperties.isScrap && obj.isInShipRoom && obj.isInElevator)
                    {
                        lootCount++;
                        lootValue += obj.scrapValue;
                    }
                }

                return $"There are {lootCount} items on the ship, worth a total of '{lootValue}.\n";
            }
        }
        void Vitals()
        {
            AddCommand("vitals", new CommandInfo {
                Category = "other",
                Description = "Shows players Vitals",
                DisplayTextSupplier = OnVitals
            }, clearPreviousText: true);

            AddCommand("vital", new CommandInfo
            {
                Category = "other",
                Description = "Shows the Vitals of the current view monitor player",
                DisplayTextSupplier = OnVital

            }, clearPreviousText: false);
            
            static string OnVital()
            {
                PlayerControllerB[] players = Object.FindObjectsOfType<PlayerControllerB>();
                string result = string.Empty;
                string Player = Object.FindObjectOfType<Terminal>().GetComponent<ManualCameraRenderer>().name ?? Object.FindObjectOfType<StartOfRound>().mapScreenPlayerName.text;
                    foreach (PlayerControllerB player in players)
                {
                    if (player.playerUsername == Player)
                        result += $"{player.playerUsername} health is {player.health.ToString()} / 100 \n";
                }
                return result;
            }

            static string OnVitals()
            {
                PlayerControllerB[] players = Object.FindObjectsOfType<PlayerControllerB>();
                string result = string.Empty;
                foreach (PlayerControllerB player in players)
                {
                    result += $"{player.playerUsername} health is {player.health.ToString()} / 100 \n";
                }
                return result;
            }
        }
        void ScrapScan()
        {
            AddCommand("Detailed Scan", new CommandInfo
            {
                Category = "other",
                Description = "Shows a detailed scan of current objects outside the ship",
                DisplayTextSupplier = OnDetailedScan
            }, clearPreviousText: true);

            AddCommand("ds", new CommandInfo
            {
                DisplayTextSupplier = OnDetailedScan,
                Category = "ShortHands"
            }, clearPreviousText: true);

            static string OnDetailedScan()
            {
                System.Collections.Generic.List<GrabbableObject> sortedItems = new System.Collections.Generic.List<GrabbableObject>();
                GrabbableObject[] unSortedItems = UnityEngine.Object.FindObjectsOfType<GrabbableObject>();
                int totalValue = 0;
                for (int n = 0; n < unSortedItems.Length; n++)
                {
                    if (unSortedItems[n].itemProperties.isScrap && !unSortedItems[n].scrapPersistedThroughRounds && !unSortedItems[n].isInShipRoom)
                    {
                        sortedItems.Add(unSortedItems[n]);
                        totalValue += unSortedItems[n].scrapValue;
                    }
                }

                string itemStr = string.Join("\n", sortedItems.Select(x => x.itemProperties.itemName + " : " + x.scrapValue.ToString() + " Value"));
                string finStr = "Scrap not in ship: " + sortedItems.Count().ToString() + "\n\n" + itemStr + "\n\nWith a total value of: " + totalValue.ToString() + "\n\n";
                return finStr;
            }
        }
        void History()
        {
            AddCommand("History", new CommandInfo
            {
                Category = "other",
                Description = "Shows the Last few CMDs",
                DisplayTextSupplier = GetHistory
            }, clearPreviousText: true);

            AddCommand("hs", new CommandInfo
            {
                DisplayTextSupplier = GetHistory,
                Category = "ShortHands"
            });

            static string GetHistory()
            {
                List<string> History = FORTUNE_10.Plugin.history.History;

                StringBuilder result = new StringBuilder();
                for (int i = History.Count - 1; i >= 0; i--)
                {
                    result.AppendLine(History[i]);
                }

                return result.ToString();
            }
        }

        void EnemyScan()
        {
            static string BuildEnemyCountString()
            {
                var enemies = Object.FindObjectsOfType<EnemyAI>()
                    .Where(ai => ai.GetComponentInChildren<ScanNodeProperties>()) // do not show what we cannot scan
                    .GroupBy(ai => ai.enemyType.enemyName)
                    .OrderBy(g => g.Key)
                    .ToList();

                if (enemies.Count != 0 && enemies != null)
                {
                    StringBuilder sb = new StringBuilder();
                    foreach (var group in enemies)
                    {
                        sb.Append(group.Key);
                        sb.Append(": ");
//                        sb.AppendLine(group.().ToString());
                    }

                    sb.AppendLine();
                    return sb.ToString();
                }

                return "DefaultString";
            }
        }
    }
}
using Saga.Assets;
using Saga.Dungeon.Enemies;
using Saga.Dungeon.Enemies.Interfaces;
using Saga.Dungeon.Quests;
using Saga.Dungeon.Rooms.Room_Objects;
using System.Text.Json;

namespace Saga.Items.Loot
{
    public static class LootSystem
    {
        public static List<IItem> RollLoot(LootTable table) {
            int numberOfDrops = table.NumberOfDrops;
            var drops = new List<IItem>();
            foreach (var loot in table.Items) {
                IItem? item = null;
                if (loot.Class != string.Empty && loot.Class != Program.CurrentPlayer.CurrentClass) continue;
                else if (Program.Rand.NextDouble() <= loot.DropChance && loot.ItemId == "gold") {
                    int upper = 26 * Program.CurrentPlayer.Level + 61;
                    int lower = 5 * Program.CurrentPlayer.Level;
                    int g = (int)Math.Floor(Program.Rand.Next(lower, upper + 1) * loot.Modifier);
                    item = new GoldPouch { GoldAmount = g };
                    if (item != null) drops.Add(item);
                    numberOfDrops++;
                } else if (Program.Rand.NextDouble() <= loot.DropChance && loot.ItemId == "healingpotion") {
                    int potionsToGet;                     
                    potionsToGet = Program.Rand.Next(loot.MinQuantity, loot.MaxQuantity + 1);
                    if (potionsToGet > 0) item = new HealingPotion { PotionQuantity = potionsToGet };
                    if (item != null) drops.Add(item);
                    numberOfDrops++;
                } else if (Program.Rand.NextDouble() <= loot.DropChance && loot.ItemId == "manapotion") {
                    int potionsToGet;
                    potionsToGet = Program.Rand.Next(loot.MinQuantity, loot.MaxQuantity + 1);
                    if (potionsToGet > 0) item = new ManaPotion { PotionQuantity = potionsToGet };
                    if (item != null) drops.Add(item);
                    numberOfDrops++;
                } else if (Program.Rand.NextDouble() <= loot.DropChance && drops.Count < numberOfDrops) {
                    item = ItemDatabase.GetByItemId(loot.ItemId);
                    if (item != null) drops.Add(item);
                }
            }
            return drops;
        }

        public static void GetLootFromTable(LootTable table) {
            List<IItem> drops = RollLoot(table);
            if (drops.Count == 0) {                
                return;
            }
            foreach (var item in drops) {
                var (isQuest, amount) = HUDTools.GetQuestItemInfo(item);
                if (item is GoldPouch goldPouch) {
                    HUDTools.Print($"\u001b[33m You loot {goldPouch.GoldAmount} gold coins.\u001b[0m", 15);
                    Program.CurrentPlayer.Equipment.AddGold(goldPouch.GoldAmount);
                    continue;
                } else if (item is IConsumable potion) {
                    GetPotionsByType([(potion.PotionType, potion.PotionQuantity)]);
                    continue;
                } else if (item is ICraftingItem cItem) {
                    int index = Array.FindIndex(Program.CurrentPlayer.Inventory, i => i is not null && i.ItemName == cItem.ItemName);
                    if (index != -1) {
                        cItem.Amount++;
                    } else {
                        index = Array.FindIndex(Program.CurrentPlayer.Inventory, i => i == null || Program.CurrentPlayer.Inventory.Length == 0);
                        Program.CurrentPlayer.Inventory.SetValue(item, index);
                    }                                      
                } else {
                    int index = Array.FindIndex(Program.CurrentPlayer.Inventory, i => i == null || Program.CurrentPlayer.Inventory.Length == 0);
                    Program.CurrentPlayer.Inventory.SetValue(item, index);
                }
                if (isQuest) {
                    HUDTools.Print($"\u001b[96m You gain {item?.ItemName}\u001b[0m", 15);
                    Quest.UpdateQuestLog(Program.CurrentPlayer);
                } else {
                    HUDTools.Print($" You gain {item?.ItemName}", 15);
                }
            }           
        }

        public static void GetPotionsByType(List<(PotionType, int)> potions) {
            foreach (var potion in potions) {
                switch (potion.Item1) {
                    case PotionType.Healing:
                        GetHealingPotions(potion.Item2);
                        break;
                    case PotionType.Mana:
                        GetManaPotions(potion.Item2);
                        break;
                    case PotionType.Poison:
                        break;
                    case PotionType.Buff:
                        break;
                }
            }
        }
        //Metode til at få healing potions, default random 0-2:
        public static void GetHealingPotions(int amount = 0) {
            int potionsToGet;
            if (amount == 0) {
                int[] numbers = [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 2];
                var picked = Program.Rand.Next(0, numbers.Length);
                potionsToGet = numbers[picked];
            } else {
                potionsToGet = amount;
            }
            if (potionsToGet > 0) {
                var equippedPotion = Array.Find(Program.CurrentPlayer.Equipment.Potions, p => p is IItem { ItemId: "healingpotion" });
                var potionInInv = Array.Find(Program.CurrentPlayer.Inventory, p => p is IItem { ItemId: "healingpotion" });
                if (equippedPotion != null) {
                    equippedPotion.PotionQuantity += potionsToGet;
                } else if (potionInInv != null && potionInInv is IConsumable cPotion) {
                    cPotion.PotionQuantity += potionsToGet;
                } else {
                    var emptySlot = Array.FindIndex(Program.CurrentPlayer.Inventory, slot => slot == null || Program.CurrentPlayer.Inventory.Length == 0);
                    Program.CurrentPlayer.Inventory.SetValue(new HealingPotion { PotionQuantity = potionsToGet }, emptySlot);
                }
                HUDTools.Print($"\u001b[31m You loot {potionsToGet} healing potions\u001b[0m", 20);
            }
        }
        //Metode til at få healing potions, default random 0-2:
        public static void GetManaPotions(int amount = 0) {
            int potionsToGet;
            if (amount == 0) {
                int[] numbers = [0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 2];
                var picked = Program.Rand.Next(0, numbers.Length);
                potionsToGet = numbers[picked];
            } else {
                potionsToGet = amount;
            }
            if (potionsToGet > 0) {
                var equippedPotion = Array.Find(Program.CurrentPlayer.Equipment.Potions, p => p is IItem { ItemId: "manapotion" });
                var potionInInv = Array.Find(Program.CurrentPlayer.Inventory, p => p is IItem { ItemId: "manapotion" });
                if (equippedPotion != null) {
                    equippedPotion.PotionQuantity += potionsToGet;
                } else if (potionInInv != null && potionInInv is IConsumable cPotion) {
                    cPotion.PotionQuantity += potionsToGet;
                } else {
                    var emptySlot = Array.FindIndex(Program.CurrentPlayer.Inventory, slot => slot == null || Program.CurrentPlayer.Inventory.Length == 0);
                    Program.CurrentPlayer.Inventory.SetValue(new ManaPotion { PotionQuantity = potionsToGet }, emptySlot);
                }
                HUDTools.Print($"\u001b[34m You loot {potionsToGet} mana potions\u001b[0m", 20);
            }
        }
        //Metode til at få loot efter successfuld kamp:
        public static void GetCombatLoot(EnemyBase monster, string message) {
            HUDTools.Print(message, 15);
            GetLootFromTable(monster.LootTable);
            GetExp(monster.Power, monster.ExpGain);
            TextInput.PressToContinue();
        }

        //Metode til at få en tilfældig mængde guld:
        public static void GetGold(float modifier = 1) {
            int upper = 26 * Program.CurrentPlayer.Level + 61;
            int lower = 5 * Program.CurrentPlayer.Level;
            int g = (int)Math.Floor(Program.Rand.Next(lower, upper + 1) * modifier);
            if (g > 0) {
                HUDTools.Print($"\u001b[33m You loot {g} gold coins.\u001b[0m", 15);
                Program.CurrentPlayer.Equipment.AddGold(g);
            }
        }
        //Metode til at få en bestemt mængde guld:
        public static void GetFixedGold(int g) {
            if (g > 0) {
                HUDTools.Print($"\u001b[33m You loot {g} gold coins.\u001b[0m", 15);
                Program.CurrentPlayer.Equipment.AddGold(g);
            }
        }

        //Metode til at få en tilfældig mængde exp eller en bestemt mængde:
        public static void GetExp(int monsterPower, int monsterExp = 0) {
            int powerDifference = monsterPower - Program.CurrentPlayer.Level;
            int xpGain;
            if (powerDifference >= 0) {
                xpGain = powerDifference switch {
                    0 => monsterExp,
                    1 => (int)(monsterExp * 1.1),
                    2 => (int)(monsterExp * 1.25),
                    3 => (int)(monsterExp * 1.5),
                    4 => (int)(monsterExp * 1.9),
                    5 => (int)(monsterExp * 2.5),
                    _ => (int)(monsterExp * 0.5 * powerDifference),
                };
            } else {
                xpGain = powerDifference switch {
                    -1 => (int)(monsterExp * 0.9),
                    -2 => (int)(monsterExp * 0.75),
                    -3 => (int)(monsterExp * 0.5),
                    -4 => (int)(monsterExp * 0.1),
                    _ => monsterExp * 0,
                };
            }
            if (xpGain > 0) {
                HUDTools.Print($"\u001b[32m You've gained {xpGain} experience points!\u001b[0m", 10);
                Program.CurrentPlayer.Exp += xpGain;
            }
            Program.CurrentPlayer.CheckForLevelUp();
        }
        public static void GetFixedExp(int expGain) {
            if (expGain > 0) {
                HUDTools.Print($"\u001b[32m You've gained {expGain} experience points!\u001b[0m", 10);
                Program.CurrentPlayer.Exp += expGain;
            }
            Program.CurrentPlayer.CheckForLevelUp();
        }

    }
}

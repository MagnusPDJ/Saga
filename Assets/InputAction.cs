using Saga.Character.DmgLogic;
using Saga.Dungeon.Rooms;
using Saga.Dungeon.Rooms.Room_Objects;
using Saga.Items;

namespace Saga.Assets
{
    public abstract class InputAction(string keyWord, string? abrKeyWord = null) {
        public string KeyWord { get; set; } = keyWord;
        public string? AbrKeyWord { get; set; } = abrKeyWord;

        public abstract string RespondToInput(string[] separatedInputWords);
    }

    public class Go(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            if (separatedInputWords.Length == 1) {
                HUDTools.Print($"You go nowhere, not very productive...", 10);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            } else if (Program.RoomController.CurrentRoom.Event) {
                HUDTools.Print($"You cannot leave the room until you have completed the event...", 10);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }

            // Universal "go home" support
            if (separatedInputWords[1].Equals("home", StringComparison.OrdinalIgnoreCase)) {
                HUDTools.Print("Are you sure you want to return? (Y/N)", 10);
                string confirm = TextInput.UserKeyInput();
                if (confirm == "y") {
                    HUDTools.Print("You return to your camp.", 10);
                    TextInput.PressToContinue();
                    return "home";
                } else {
                    HUDTools.Print("You decide to stay.", 10);
                    TextInput.PressToContinue();
                    HUDTools.ClearLastLine(5);
                    return "";
                }
            }

            bool foundRoom = false;
            for (int i = 0; i < Program.RoomController.CurrentRoom.Exits.Count; i++) {
                var exit = Program.RoomController.CurrentRoom.Exits[i];
                if (separatedInputWords[1] == "back" && exit.hasPreviousRoom) {
                    exit.hasPreviousRoom = false;
                    foundRoom = true;
                    separatedInputWords.SetValue(exit.keyString, 1);
                    break;
                }
                if (exit.keyString == separatedInputWords[1]) {
                    foundRoom = true;
                    break;
                }
            }
            if (foundRoom) {
                return separatedInputWords[1];
            } else {
                HUDTools.Print($"You cannot go {separatedInputWords[1]}, \u001b[96mlook around\u001b[0m to find places to go.", 10);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
        }
    }
    public class ExamineItem(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string itemToSearchFor = String.Join(" ", separatedInputWords.Skip(1));
            (int, int) startCursor = Console.GetCursorPosition();
            var equipped = Program.CurrentPlayer.Equipment.AsEnumerable().FirstOrDefault(x => x.Value != null && x.Value.ItemName.Equals(itemToSearchFor, StringComparison.CurrentCultureIgnoreCase));
            var potion = Program.CurrentPlayer.Equipment.Potions.FirstOrDefault(x => x != null && (x as IItem)!.ItemName.Equals(itemToSearchFor, StringComparison.CurrentCultureIgnoreCase));
            var item = Program.CurrentPlayer.Inventory.FirstOrDefault(x => x?.ItemName.ToLower() == itemToSearchFor);
            if (potion != null && potion is IItem iPotion) {
                HUDTools.Print($"\n {iPotion.ItemDescription.Replace("\\n", "\n")}", 3);
            } else if (equipped.Value != null) {
                if (equipped.Value is IWeapon weapon) {
                    if (equipped.Value.ItemSlot == Slot.Left_Hand) {
                        Program.CurrentPlayer.Equipment.TryGetSlot(Slot.Right_Hand, out IEquipable? equipped1);
                        HUDTools.Print($"\n This is a {weapon.WeaponCategory} weapon. {DamageHelper.Describe((IDamageType)weapon)}\n {equipped1?.ItemDescription.Replace("\\n", "\n")}", 3);
                    }
                    HUDTools.Print($"\n This is a {weapon.WeaponCategory} weapon. {DamageHelper.Describe((IDamageType)weapon)}\n {weapon.ItemDescription.Replace("\\n", "\n")}", 3);
                } else if (equipped.Value is IArmor armor) {
                    HUDTools.Print($"\n This is an armor of type {armor.ArmorType}.\n {armor.ItemDescription.Replace("\\n", "\n")}", 3);
                } else {
                    HUDTools.Print($"\n {equipped.Value.ItemDescription.Replace("\\n", "\n")}", 3);
                }
            } else if (item != null) {
                if (item is IWeapon weapon) {
                    HUDTools.Print($"\n This is a {weapon.WeaponCategory} weapon. {DamageHelper.Describe((IDamageType)weapon)}\n {weapon.ItemDescription.Replace("\\n", "\n")}", 3);
                } else if (item is IArmor armor) {
                    HUDTools.Print($"\n This is an armor of type {armor.ArmorType}.\n {armor.ItemDescription.Replace("\\n", "\n")}", 3);
                } else {
                    HUDTools.Print($"\n {item.ItemDescription.Replace("\\n", "\n")}", 3);
                }
            } else {
                Console.WriteLine("\n No such item exists...");
            }
            TextInput.PressToContinue();
            HUDTools.ClearLastText((startCursor.Item1, startCursor.Item2 - 1));
            return "";
        }
    }
    public class Equip(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string itemToSearchFor = String.Join(" ", separatedInputWords.Skip(1));
            (int, int) startCursor = Console.GetCursorPosition();
            if (Program.CurrentPlayer.Inventory.All(x => x == null)) {
                Console.WriteLine("\nNo items in inventory...");
            } else {
                var item = Program.CurrentPlayer.Inventory.FirstOrDefault(x => x?.ItemName.ToLower() == itemToSearchFor);
                if (item != null) {
                    if (item is IEquipable equipable) {
                        HUDTools.Print($"\n{equipable.Equip()}", 3);
                    } else {
                        HUDTools.Print("\nYou cannot equip this item...", 3);
                    }
                } else {
                    Console.WriteLine("\nNo such item in inventory...");
                }
            }
            TextInput.PressToContinue();
            HUDTools.ClearLastText((startCursor.Item1, startCursor.Item2 - 1));
            return "";
        }
    }
    public class UnEquip(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string itemToSearchFor = String.Join(" ", separatedInputWords.Skip(1));
            (int, int) startCursor = Console.GetCursorPosition();
            var equipped = Program.CurrentPlayer.Equipment.AsEnumerable().FirstOrDefault(x => x.Value != null && x.Value.ItemName.Equals(itemToSearchFor, StringComparison.CurrentCultureIgnoreCase));
            var potion = Program.CurrentPlayer.Equipment.Potions.FirstOrDefault(x => x != null && (x as IItem)!.ItemName.Equals(itemToSearchFor, StringComparison.CurrentCultureIgnoreCase));
            if (equipped.Value == null && potion == null) {
                Console.WriteLine("\nNo such item equipped...");
            } else if (potion != null && potion is IEquipable ePotion) {
                HUDTools.Print($"\n{ePotion.UnEquip()}", 3);
            } else if (equipped.Value != null) {
                HUDTools.Print($"\n{equipped.Value.UnEquip()}", 3);
            }
            TextInput.PressToContinue();
            HUDTools.ClearLastText((startCursor.Item1, startCursor.Item2 - 1));
            return "";
        }
    }
    public class Use(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            throw new NotImplementedException();
        }
    }
    public class Back(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            return "back";
        }
    }
    public class Look(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            (int, int) startCursorPosition = Console.GetCursorPosition();
            if (separatedInputWords[1] == "around") {
                HUDTools.Print(Program.RoomController.CurrentRoom.Description, 10);
                foreach (IInteractable interactable in Program.RoomController.CurrentRoom.Interactables) {
                    HUDTools.Print(interactable.LookDescription, 10);
                }
                HUDTools.Print(Program.RoomController.CurrentRoom.CorpseDescription, 10);
                foreach (Exit exit in Program.RoomController.CurrentRoom.Exits) {
                    HUDTools.Print(exit.exitDescription, 10);
                }
            } else {
                HUDTools.Print($"You try to look at \u001b[90m{separatedInputWords[1]}\u001b[0m, but you realise that would be silly.");
            }
            TextInput.PressToContinue();
            (int, int) endCursorPosition = Console.GetCursorPosition();
            HUDTools.ClearLastLine(endCursorPosition.Item2 - startCursorPosition.Item2 + 1);
            return "";
        }
    }
    public class DrinkHealingPotion(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            var potion = Program.CurrentPlayer.Equipment.ChoosePotionToDrink();
            potion?.Consume();
            HUDTools.RoomHUD();
            return "";
        }
    }
    public class SeeCharacterScreen(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            HUDTools.CharacterScreen();
            TextInput.PressToContinue();
            HUDTools.RoomHUD();
            return "";
        }
    }
    public class SeeInventory(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            while (true) {
                HUDTools.InventoryScreen();
                string input = TextInput.SelectPlayerAction(1);
                if (input == "back") {
                    break;
                }
            }
            HUDTools.RoomHUD();
            return "";
        }
    }
    public class SeeQuestLog(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            HUDTools.QuestLogHUD();
            TextInput.PressToContinue();
            HUDTools.RoomHUD();
            return "";
        }
    }
    public class SeeSkillTree(string keyWord, string abrKeyWord) : InputAction(keyWord, abrKeyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            HUDTools.ShowSkillTree(Program.CurrentPlayer);
            while (true) {
                string input = TextInput.SelectPlayerAction(2);
                if (input == "back") {
                    break;
                }
            }
            HUDTools.RoomHUD();
            return "";
        }
    }
    public class LearnSkill(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string skillToLearn = String.Join(" ", separatedInputWords.Skip(1));
            int skillToLearnBranch = -1;
            int skillToLearnIndex = -1;
            foreach (var branch in Program.CurrentPlayer.SkillTree.Skills) {
                skillToLearnBranch = Program.CurrentPlayer.SkillTree.Skills.IndexOf(branch);
                skillToLearnIndex = branch.FindIndex(s => s.Name.Equals(skillToLearn, StringComparison.CurrentCultureIgnoreCase));
                if (skillToLearnIndex != -1) {
                    break;
                }
            }
            if (skillToLearnIndex == -1) {
                HUDTools.Print($" No such skill as '{skillToLearn}' exists...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            if (Program.CurrentPlayer.GetFreeSkillPoints() <= 0) {
                HUDTools.Print(" You have no free skill points to spend...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            if (Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex].Tier.Min == Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex].Tier.Max) {
                HUDTools.Print($" You have '{skillToLearn}' already maxed...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            if (Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex].LevelRequired > Program.CurrentPlayer.Level) {
                HUDTools.Print($" You are not high enough level to learn this skill...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            if (Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex].IsUnlocked) {
                Program.CurrentPlayer.SkillTree.UpgradeSkill(skillToLearnBranch, skillToLearnIndex);
            } else if (skillToLearnIndex != 0 && Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex - 1].IsUnlocked || skillToLearnIndex == 0) {
                Program.CurrentPlayer.SkillTree.UnlockSkill(skillToLearnBranch, skillToLearnIndex);
            } else {
                HUDTools.Print($" You need to unlock '{Program.CurrentPlayer.SkillTree.Skills[skillToLearnBranch][skillToLearnIndex - 1].Name}' before '{skillToLearn}'...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            HUDTools.ShowSkillTree(Program.CurrentPlayer);
            return "";
        }
    }
    public class InfoSkill(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            (int, int) startCursor = Console.GetCursorPosition();
            string skillForInfo = String.Join(" ", separatedInputWords.Skip(1));
            int skillForInfoBranch = -1;
            int skillForInfoIndex = -1;
            foreach (var branch in Program.CurrentPlayer.SkillTree.Skills) {
                skillForInfoBranch = Program.CurrentPlayer.SkillTree.Skills.IndexOf(branch);
                skillForInfoIndex = branch.FindIndex(s => s.Name.Equals(skillForInfo, StringComparison.CurrentCultureIgnoreCase));
                if (skillForInfoIndex != -1) {
                    break;
                }
            }
            if (skillForInfoIndex == -1) {
                HUDTools.Print($" No such skill as '{skillForInfo}' exists...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            } else {
                Program.CurrentPlayer.SkillTree.GetSkillInfo(skillForInfoBranch, skillForInfoIndex);
                TextInput.PressToContinue();
                HUDTools.ClearLastText((startCursor.Item1, startCursor.Item2 - 1));
            }
            return "";
        }
    }
    public class ChangeQuickCast(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string skillToSet = String.Join(" ", separatedInputWords.Skip(1));
            int skillToSetIndex = Program.CurrentPlayer.SkillTree.GetLearnedSkills().FindIndex(s => s.Name.Equals(skillToSet, StringComparison.CurrentCultureIgnoreCase));
            if (skillToSetIndex == -1) {
                HUDTools.Print($" No such skill as '{skillToSet}' exists...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            } else if (skillToSetIndex == 0) {
                HUDTools.Print($" Basic attack cannot be set as quickcast...", 3);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return "";
            }
            Program.CurrentPlayer.SkillTree.ChangeQuickCast(skillToSetIndex);
            HUDTools.ShowSkillTree(Program.CurrentPlayer);
            return "";
        }
    }
    public class ExamineObject(string keyWord) : InputAction(keyWord) {
        public override string RespondToInput(string[] separatedInputWords) {
            string objectToExamine = String.Join(" ", separatedInputWords.Skip(1));
            foreach (IInteractable interactable in Program.RoomController.CurrentRoom.Interactables) {
                if (interactable is IExaminable examinable) {
                    if (interactable.Name.Equals(objectToExamine, StringComparison.CurrentCultureIgnoreCase)) {                     
                        return examinable.Examine(); ;
                    }
                }
            }
            HUDTools.Print($" There is no \u001b[90m{objectToExamine}\u001b[0m here to examine...", 3);
            TextInput.PressToContinue();
            HUDTools.ClearLastLine(3);
            return "";
        }
    }
    public class Search(string keyWord) : InputAction(keyWord)
    {
        public override string RespondToInput(string[] separatedInputWords) {
            string areaToSearch = String.Join(" ", separatedInputWords.Skip(1));
            foreach (IInteractable interactable in Program.RoomController.CurrentRoom.Interactables) {
                if (interactable is ISearchable searchable) {
                    if (interactable.Name.Equals(areaToSearch, StringComparison.CurrentCultureIgnoreCase)) {
                        searchable.Search();
                        return "";
                    }
                }
            }
            HUDTools.Print($" There is no \u001b[90m{areaToSearch}\u001b[0m here to search...", 3);
            TextInput.PressToContinue();
            HUDTools.ClearLastLine(3);
            return "";
        }
    }
}


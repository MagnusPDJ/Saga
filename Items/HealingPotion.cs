using Saga.Assets;
using Saga.Character;
using Saga.Character.Buffs;
using Saga.Character.DmgLogic;

namespace Saga.Items
{
    [Discriminator("healingPotion")]
    public class HealingPotion : IConsumable, IEquipable, IMagical
    {
        public string ItemId { get; init; }
        public string ItemName { get; set; }
        public int ItemLevel { get; init; }
        public int ItemPrice { get; set; }
        public string ItemDescription { get; init; }
        public int PotionPotency { get; set; }
        public int PotionQuantity { get; set; }
        public int ActionPointCost { get; set; } = 1;
        public PotionType PotionType => PotionType.Healing;
        public Slot ItemSlot => Slot.Potion;
        public MagicalType MagicalType => MagicalType.Life;

        public HealingPotion() {
            PotionPotency = 5;
            PotionQuantity = 0;
            ItemId = "healingpotion";
            ItemName = "Healing Potion";
            ItemDescription = "They have a metallic taste and are somewhat sweet, but they reek of sulphur.";
            ItemPrice = CalculateItemPrice();
        }

        public int CalculateItemPrice() {
            return 20 + 10 * PotionPotency;
        }
        public string Equip() {
            int index = Array.FindIndex(Program.CurrentPlayer.Equipment.Potions, i => i == null || Program.CurrentPlayer.Equipment.Potions.Length == 0);
            if (index != -1) {
                Program.CurrentPlayer.Equipment.Potions.SetValue(this, index);
                int a = Array.IndexOf(Program.CurrentPlayer.Inventory, this);
                if (a == -1) {
                } else {
                    Program.CurrentPlayer.Inventory.SetValue(null, a);
                }
                return " New potion equipped!";
            } else {
                return " No empty potion slot available!";
            }
        }
        public string UnEquip() {
            int index1 = Array.FindIndex(Program.CurrentPlayer.Inventory, i => i == null || Program.CurrentPlayer.Inventory.Length == 0);
            Program.CurrentPlayer.Inventory.SetValue(this, index1);
            int index2 = Array.FindIndex(Program.CurrentPlayer.Equipment.Potions, i => i is IItem { ItemId: "healingpotion" });
            Program.CurrentPlayer.Equipment.Potions.SetValue(null, index2);
            return " Potion unequipped!";
        }
        public bool Consume() {
            int mageBonus = 0;
            if (Program.CurrentPlayer.Health == Program.CurrentPlayer.DerivedStats.MaxHealth) {
                HUDTools.Print(" You are already at max health...", 5);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
                return false;
            }         
            if (Program.CurrentPlayer.CurrentClass == "Mage") {
                mageBonus = 1 + Program.CurrentPlayer.Level * 2;
                HUDTools.Print(" You use a healing potion amplified by your magic", 10);
            } else {
                HUDTools.Print(" You use a healing potion", 10);
            }     
            PotionQuantity--;
            if (PotionQuantity == 0) {
                Program.CurrentPlayer.Equipment.RemovePotion();
            }
            Program.CurrentPlayer.RegainHealth(PotionPotency + mageBonus);
            
            if (Program.CurrentPlayer.Health == Program.CurrentPlayer.DerivedStats.MaxHealth) {
                HUDTools.Print(" You heal to max health!", 10);
            } else {
                HUDTools.Print($" You gain {PotionPotency + mageBonus} health", 10);
            }

            TextInput.PressToContinue();
            HUDTools.ClearLastLine(4);

            int hbIndex = Program.CurrentPlayer.BuffedStats.ActiveBuffs.FindIndex(buff => buff.Name == "Haste");
            if (hbIndex != -1 && !((HasteBuff)Program.CurrentPlayer.BuffedStats.ActiveBuffs[hbIndex]).PotionDrunk) {
                ((HasteBuff)Program.CurrentPlayer.BuffedStats.ActiveBuffs[hbIndex]).PotionDrunk = true;
                return false;
            }
            return true;
        }
        public IItem Clone() {
            return (HealingPotion)this.MemberwiseClone();
        }
    }
}

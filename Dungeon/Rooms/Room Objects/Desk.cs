using Saga.Assets;
using Saga.Items.Loot;

namespace Saga.Dungeon.Rooms.Room_Objects
{
    public class Desk : ILootable
    {
        public string Name { get; set; } = "desk";
        public string InteractableId { get; init; } = "prisoncelldesk";
        public string DescriptionBeforeInteracted => " An old wooden \u001b[96mdesk\u001b[0m you could examine.";
        public string DescriptionAfterInteracted => " An empty wooden \u001b[90mdesk\u001b[0m.";
        public string LookDescription { set; get; } = string.Empty;
        public bool Examined { get; set; } = false;

        public LootTable LootTable { get; set; } = new() {
            NumberOfDrops = 2,
            Items = [
                        new LootEntry() {ItemId = "oldkey", DropChance = 1},
                        new LootEntry() {ItemId = "gold", DropChance = 1, Modifier = 1}
                    ]
        };

        public Desk() {
            LookDescription = DescriptionBeforeInteracted;
        }

        public string Examine() {
            if (!Examined) {
                Examined = true;
                HUDTools.Print(" You rummage through dusty documents and moldy records illegible or in unknown languages,\n but in a drawer you find some gold and a key.", 20);
                LootSystem.GetLootFromTable(LootTable);
                LookDescription = DescriptionAfterInteracted;
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(6);
            } else {
                HUDTools.Print($" You have already examined the {Name}.", 20);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
            }
            return "";
        }

        public IInteractable Clone() {
            return (Desk)this.MemberwiseClone();
        }
    }
}

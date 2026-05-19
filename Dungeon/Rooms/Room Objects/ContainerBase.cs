using Saga.Assets;
using Saga.Items.Loot;

namespace Saga.Dungeon.Rooms.Room_Objects
{
    [Discriminator("containerBase")]
    public class ContainerBase : ILootable
    {
        public string Name { get; set; } = string.Empty;
        public string InteractableId { get; init; } = string.Empty;
        public string DescriptionBeforeInteracted { get; set; } = string.Empty;
        public string DescriptionAfterInteracted { get; set; } = string.Empty;
        public string LookDescription { get; set; } = string.Empty;
        public bool Examined { get; set; } = false;

        public LootTable LootTable { get; set; } = new LootTable();

        public virtual string Examine() {
            if (!Examined) {
                Examined = true;
                Program.SoundController.Play("win");
                HUDTools.Print($" You rummage through the {Name}:", 20);
                LootSystem.GetLootFromTable(LootTable);
                LookDescription = DescriptionAfterInteracted;
                TextInput.PressToContinue();
                HUDTools.RoomHUD();
            } else {
                HUDTools.Print($" You have already examined the {Name}.", 20);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
            }
            return "";
        }

        public virtual IInteractable Clone() {
            return (ContainerBase)this.MemberwiseClone();
        }
    }
}

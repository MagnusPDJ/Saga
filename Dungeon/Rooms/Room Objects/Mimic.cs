using Saga.Assets;
using Saga.Dungeon.Enemies;
using Saga.Items;

namespace Saga.Dungeon.Rooms.Room_Objects
{
    [Discriminator("mimic")]
    public class Mimic : ContainerBase
    {
        public override string Examine() {
            if (!Examined) {
                Program.SoundController.Play("mimic");
                HUDTools.Print(" As you touch the frame of the chest, it springs open splashing you with saliva!");
                Program.SoundController.Play("troldmandskamp");
                HUDTools.Print(" Inside are multiple rows of sharp teeth and a swirling tongue that reaches for you.", 15);
                HUDTools.Print($" You ready your {(Program.CurrentPlayer.Equipment.Right_Hand as IItem)?.ItemName}!", 15);
                TextInput.PressToContinue();

                Program.RoomController.CurrentRoom.Enemy = EnemyFactory.CreateByName("Mimic");
                Program.RoomController.CurrentRoom.EnemySpawned = true;
                LookDescription = DescriptionAfterInteracted;
                Examined = true;
                new CombatController(Program.CurrentPlayer, Program.RoomController.CurrentRoom.Enemy).Combat();
                if (Program.RoomController.Ran == true) {
                    Program.RoomController.Ran = false;
                    Program.RoomController.CurrentRoom.EntranceDescription = $" You return to the room where you left the {Program.RoomController.CurrentRoom.Enemy.Name}...";
                    return Program.RoomController.CurrentRoom.Exits[0].keyString;
                } else {
                    Program.RoomController.CurrentRoom.Cleared = true;
                    Program.RoomController.CurrentRoom.Enemy = null;
                    HUDTools.RoomHUD();
                }
            } else {
                HUDTools.Print($" The mimic is dead and the chest is empty.", 20);
                TextInput.PressToContinue();
                HUDTools.ClearLastLine(3);
            }
            return "";
        }
        public override IInteractable Clone() {
            return (Mimic)this.MemberwiseClone();
        }
    }
}

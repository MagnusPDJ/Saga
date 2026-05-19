using Saga.Items.Loot;

namespace Saga.Dungeon.Rooms.Room_Objects
{
    public interface ILootable : IExaminable
    {
        LootTable LootTable { get; set; }
    }
}

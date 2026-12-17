using Saga.Character.DmgLogic;
using Saga.Character.Skills;
using Saga.Items.Loot;

namespace Saga.Dungeon.Enemies.Behaviour
{
    public abstract class EnemyWrapperBase(EnemyBase inner) : EnemyBase
    {
        protected readonly EnemyBase inner = inner;

        public override string Name { get => inner.Name; set => inner.Name = value; }
        public override int Power { get => inner.Power; set => inner.Power = value; }
        public override string PlayerDeathDescription { get => inner.PlayerDeathDescription; set => inner.PlayerDeathDescription = value; }
        public override string EnemyCorpseDescription { get => inner.EnemyCorpseDescription; set => inner.EnemyCorpseDescription = value; }
        public override int MaxHealth { get => inner.MaxHealth; set => inner.MaxHealth = value; }
        public override int Health { get => inner.Health; set => inner.Health = value; }
        public override int Attack { get => inner.Attack; set => inner.Attack = value; }
        public override int Initiative { get => inner.Initiative; set => inner.Initiative = value; }
        public override int Armor { get => inner.Armor; set => inner.Armor = value; }

        public override Dictionary<PhysicalType, int> PhysicalResistance { get => inner.PhysicalResistance; set => inner.PhysicalResistance = value; }
        public override Dictionary<ElementalType, int> ElementalResistance { get => inner.ElementalResistance; set => inner.ElementalResistance = value; }
        public override Dictionary<MagicalType, int> MagicalResistance { get => inner.MagicalResistance; set => inner.MagicalResistance = value; }
        public override List<List<ISkill>> Skills { get => inner.Skills; set => inner.Skills = value; }

        public override List<string> Tags { get => inner.Tags; set => inner.Tags = value; }
        public override int ExpGain { get => inner.ExpGain; set => inner.ExpGain = value; }
        public override LootTable LootTable { get => inner.LootTable; set => inner.LootTable = value; }
    }
}
using Saga.Assets;
using Saga.Character.DmgLogic;
using Saga.Dungeon.Enemies;

namespace Saga.Character.Skills
{
    [Discriminator("monsterBasicAttack")]
    public class MonsterBasicAttack : ITargetedSkill
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int LevelRequired => 0;
        public bool IsUnlocked { get; set; } = true;
        public TierRange Tier {  get; set; } = new TierRange(1,1);
        public int ManaCost {  get; set; } = 0;
        public int Cooldown => 1;
        public int Timer { get; set; } = 0;
        public int ActionPointCost { get; set; } = 10;
        public IDamageType DamageType { get; set; } = new PhysicalDamage(PhysicalType.Normal);
        public int DamageAmount { get; set; } = 0;
        public string SpeedType => "Attack Speed";

        public bool Activate(EnemyBase enemy, Player target) {            
            int damageDealt = target.TakeDamage(DamageType, DamageAmount);
            HUDTools.Print($" {Description} and dealt {damageDealt} damage! \n", 10);
            TextInput.PressToContinue();
            HUDTools.ClearLastLine(3);
            return true;
        }

        public string GetDamageInfo() {
            if (DamageType is PhysicalDamage physicalDamage) {
                return $"{DamageAmount} ({physicalDamage.PhysicalType})";
            } else if (DamageType is ElementalDamage elementalDamage) {
                return $"{DamageAmount} ({elementalDamage.ElementalType})";
            } else if (DamageType is MagicalDamage magicalDamage) {
                return $"{DamageAmount} ({magicalDamage.MagicalType})";
            }
            return $"{DamageAmount} (Unknown)";
        }
    }
}

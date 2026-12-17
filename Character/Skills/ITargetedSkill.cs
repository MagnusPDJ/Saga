using Saga.Dungeon.Enemies;
using Windows.UI.WebUI;

namespace Saga.Character.Skills
{
    internal interface ITargetedSkill : IActiveSkill
    {
        virtual bool Activate(Player player, EnemyBase target) { return false; }
        virtual bool Activate(EnemyBase enemy, Player target) { return false; }
    }
}

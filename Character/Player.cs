using System.Text.Json.Serialization;
using Saga.Assets;
using Saga.Character.DmgLogic;
using Saga.Character.Skills;
using Saga.Dungeon.Enemies;
using Saga.Dungeon.People;
using Saga.Dungeon.Quests;
using Saga.Items;

namespace Saga.Character
{
    [JsonDerivedType(typeof(Warrior), typeDiscriminator: "warrior")]
    [JsonDerivedType(typeof(Archer), typeDiscriminator: "archer")]
    [JsonDerivedType(typeof(Mage), typeDiscriminator: "mage")]
    public abstract class Player {
        public string CurrentClass { get; }
        public Act CurrentAct { get; set; }
        public string Name { get; set; }
        public int Id { get; set; }
        public int Level { get; set; }
        public int Exp { get; set; }
        private int LevelUpValue { get; set; } = 265;
        public int Health { get; private set; }
        public int Mana { get; set; }
        private int FreeAttributePoints { get; set; }
        public Attributes Attributes { get; set; }
        public DerivedStats DerivedStats { get; set; }
        public BuffedStats BuffedStats { get; set; }      
        public SkillTree SkillTree { get; init; }
        private int FreeSkillPoints { get; set; }
        public Equipment Equipment { get; set; }
        public IItem[] Inventory { get; set; }
        public List<Quest> QuestLog { get; set; }
        public List<Quest> FailedQuests { get; set; }
        public List<Quest> CompletedQuests { get; set; }
        public List<NonPlayableCharacters> NpcsInCamp { get; set; }
        public int TimesExplored { get; set; }
        public int MonstersDefeated { get; set; }

        public event Action? PlayerChanged;

        public Player(string name, string currentClass, SkillTree skillTree, int strength, int dexterity, int intellect) {
            Name = name;
            CurrentClass = currentClass;
            SkillTree = skillTree;
            Level = 1;
            CurrentAct = Act.Start;
            Equipment = new Equipment(this);
            Inventory = new IItem[10];
            QuestLog = [];
            FailedQuests = [];
            CompletedQuests = [];
            NpcsInCamp = [];
            Exp = 0;
            FreeAttributePoints = 0;
            BuffedStats = new BuffedStats(this);
            Attributes = new Attributes(this, strength, dexterity, intellect);
            DerivedStats = new DerivedStats(this);
            Health = DerivedStats.MaxHealth;
            Mana = DerivedStats.MaxMana;
            FreeSkillPoints = 0;
            TimesExplored = 0;
            MonstersDefeated = 0;
            BuffedStats.BuffsChanged += () => PlayerChanged?.Invoke();
            Equipment.EquipmentChanged += () => PlayerChanged?.Invoke();
            Attributes.AttributesChanged += () => PlayerChanged?.Invoke();         
        }

        public void AttachAfterLoad() {
            BuffedStats.AttachToPlayer(this);
            Equipment.AttachToPlayer(this);
            Attributes.AttachToPlayer(this);
            DerivedStats.AttachToPlayer(this);
            
            BuffedStats.BuffsChanged += () => PlayerChanged?.Invoke();
            Equipment.EquipmentChanged += () => PlayerChanged?.Invoke();
            Attributes.AttributesChanged += () => PlayerChanged?.Invoke();            
        }

        public void LevelUp() {
            int levels = 0;
            Program.SoundController.Play("levelup");
            int newAttributePoints = 2;
            int newSkillPoints = Program.CurrentPlayer.Level % 2 == 0 ? 1 : 0;
            while (CanLevelUp()) {
                Program.CurrentPlayer.Exp -= LevelUpValue;
                Program.CurrentPlayer.Level++;
                Program.CurrentPlayer.FreeAttributePoints += newAttributePoints;
                Program.CurrentPlayer.FreeSkillPoints += newSkillPoints;
                levels++;
            }
            SetLevelUpValue();
            Program.CurrentPlayer.RegenToFull();

            HUDTools.Print($"\u001b[34m Congratulations! You are now level {Level}! You've gained {newAttributePoints} attribute points{(newSkillPoints == 0 ? "." : " and " + newSkillPoints + " skill points.")}\u001b[0m", 20);
        }
        //Metode til udregning af det exp det koster at level op.
        public void SetLevelUpValue() {
            int temp_lvlupvalue = LevelUpValue;
            temp_lvlupvalue += 5 * Level * Level + 230;
            LevelUpValue = temp_lvlupvalue;
        }
        public int GetLevelUpValue() {
            return LevelUpValue;
        }
        //Metode til at tjekke om lvl op er muligt.
        public bool CanLevelUp() {
            if (Exp >= LevelUpValue) {
                return true;
            } else {
                return false;
            }
        }
        //Metode til at level up hver gang man får exp.
        public void CheckForLevelUp() {
            if (CanLevelUp()) {
                LevelUp();
            }
        }
        public int SpendAttributePoint(int i) {
            if (FreeAttributePoints > 0 && i != 0) {
                HUDTools.Print(" Allocate attribute point? Type the corresponding (A)ttribute abbr. to spent 1 point, else (N)o", 0);
                while (true) {
                    string input = TextInput.UserLineInput();
                    if (input == "s" || input == "strength") {
                        Attributes.AddValues(strength: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "d" || input == "dexterity") {
                        Attributes.AddValues(dexterity: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "i" || input == "intellect") {
                        Attributes.AddValues(intellect: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "c" || input == "constitution") {
                        Attributes.AddValues(constitution: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "w" || input == "willpower") {
                        Attributes.AddValues(willPower: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "a" || input == "awareness") {
                        Attributes.AddValues(awareness: 1);
                        FreeAttributePoints--;
                        break;
                    } else if (input == "n" || input == "no") {
                        return 0;
                    } else {
                        HUDTools.Print("Invalid input", 1);
                        TextInput.PressToContinue();
                        HUDTools.ClearLastLine(3);
                    }
                }               
            }
            return i;
        }
        public int GetFreeAttributePoints() {
            return FreeAttributePoints;
        }
        public int GetFreeSkillPoints() {
            return FreeSkillPoints;
        }
        public void SpendSkillPoint(int amount) {
            FreeSkillPoints -= amount;
        }
        //Metode til at sætte start udstyr.
        public abstract void SetStartingGear();
        public virtual bool RunAway(EnemyBase Monster) {
            bool escaped = false;
            if (Program.Rand.Next(0, 3) == 0 || Monster.Name == "Human captor") {
                HUDTools.Print($" You try to run from the {Monster.Name}, but it knocks you down. You are unable to escape this turn", 15);
            } else {
                HUDTools.Print($" You barely manage to shake off the {Monster.Name} and you successfully escape.", 20);
                escaped = true;
            }
            return escaped;
        }
        public abstract (IDamageType, int) CalculateDamageModifiers((IDamageType, int) damage);
        //Metode til at checke for om spilleren dør som kan kaldes hver gang spilleren tager skade.
        public void CheckForDeath(string message) {
            if (Health <= 0) {
                Program.SoundController.Stop();
                Program.SoundController.Play("gameover");
                HUDTools.Print($"\u001b[31m{message}\u001b[0m", 20);
                TextInput.PressToContinue();
                Program.CurrentPlayer = new Warrior("Adventurer");
                Program.MainMenu();
            }
        }
        public int TakeDamage(IDamageType damageType, int damage) {

            switch (damageType) {
                case IPhysical physical:
                    switch (physical.PhysicalType) {
                        case PhysicalType.Normal:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.PhysicalResistance[PhysicalType.Normal] / 100.0)));
                            break;
                        case PhysicalType.Piercing:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.PhysicalResistance[PhysicalType.Piercing] / 100.0)));
                            break;
                        case PhysicalType.Crushing:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.PhysicalResistance[PhysicalType.Crushing] / 100.0)));
                            break;
                    }
                    break;
                case IElemental elemental:
                    switch (elemental.ElementalType) {
                        case ElementalType.Frost:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.ElementalResistance[ElementalType.Frost] / 100.0)));
                            break;
                        case ElementalType.Fire:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.ElementalResistance[ElementalType.Fire] / 100.0)));
                            break;
                        case ElementalType.Poison:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.ElementalResistance[ElementalType.Poison] / 100.0)));
                            break;
                        case ElementalType.Lightning:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.ElementalResistance[ElementalType.Lightning] / 100.0)));
                            break;
                    }
                    break;
                case IMagical magical:
                    switch (magical.MagicalType) {
                        case MagicalType.Arcane:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Arcane] / 100.0)));
                            break;
                        case MagicalType.Chaos:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Chaos] / 100.0)));
                            break;
                        case MagicalType.Void:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Void] / 100.0)));
                            break;
                        case MagicalType.Nature:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Nature] / 100.0)));
                            break;
                        case MagicalType.Life:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Life] / 100.0)));
                            break;
                        case MagicalType.Death:
                            damage = (int)Math.Ceiling(damage * (1 - (DerivedStats.MagicalResistance[MagicalType.Death] / 100.0)));
                            break;
                    }
                    break;
            }

            Health -= damage;
            return damage;
        }
        public void RegainHealth(int amount) {
            Health += amount;
            if (Health > DerivedStats.MaxHealth) {
                Health = DerivedStats.MaxHealth;
            }
        }
        public void RegenToFull() {
            Health = DerivedStats.MaxHealth;
            Mana = DerivedStats.MaxMana;
        }
        public void SetHealth(int amount) {
            Health = amount;
        }
        public void SetMana(int amount) {
            Mana = amount;
        }
        public void RegainMana(int? amount = null) {
            if (amount != null) {
                Mana += (int)amount;
            } else {
                Mana += DerivedStats.ManaRegenRate;
            }
            if (Mana > DerivedStats.MaxMana) {
                Mana = DerivedStats.MaxMana;
            }
        }
        public bool SpendMana(int cost) {
            if (Mana >= cost) {
                Mana -= cost;
                return true;
            } else { 
                return false; 
            }
        }
    }
}

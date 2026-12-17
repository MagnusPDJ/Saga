using Saga.Assets;

namespace Saga.Character.DmgLogic
{
    [Discriminator("physicalDamage")]
    public class PhysicalDamage(PhysicalType PhysicalType) : IPhysical {
        public PhysicalType PhysicalType { get; } = PhysicalType;
    }
    
    [Discriminator("magicalDamage")]
    public class MagicalDamage(MagicalType MagicalType) : IMagical {
        public MagicalType MagicalType { get; } = MagicalType;
    }
    [Discriminator("elementalDamage")]
    public class ElementalDamage(ElementalType ElementalType) : IElemental {
        public ElementalType ElementalType { get; } = ElementalType;
    
    }  
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Weapon.Constructor
{
    public class WeaponPart
    {
        public string? UniqueName { get; set; }
        public required WeaponPartType Type { get; set; }
        public WeaponPartSubType? SubType { get; set; }
        public required Dictionary<WeaponTrait, WeaponTraitMod> Traits { get; set; }
    }
}

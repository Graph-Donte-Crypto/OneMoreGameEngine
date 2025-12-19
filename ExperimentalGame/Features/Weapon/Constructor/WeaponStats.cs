using Newtonsoft.Json;

namespace ExperimentalGame.Features.Weapon.Constructor
{
    public class WeaponStats(List<WeaponPart> Parts)
    {
        public List<WeaponPart> Parts { get; set; } = Parts;

        [JsonIgnore]
        public Dictionary<WeaponTrait, double> CalculatedAttributes { get; private set; } = Calculate(Parts);

        public static Dictionary<WeaponTrait, double> Calculate(IEnumerable<WeaponPart> parts)
        {
            return parts.SelectMany(part => part.Traits)
                .GroupBy(x => x.Key)
                .Select(x => (
                    trait: x.Key,
                    mod: x.Select(x => x.Value)
                        .Concat([WeaponTraitMod.NewMultiplicative(1)])
                        .Aggregate((a, b) => WeaponTraitMod.Sum(a, b))
                    )
                )
                .ToDictionary(x => x.trait, x => x.mod.Additive * x.mod.Multiplicative);

        }
    }
}

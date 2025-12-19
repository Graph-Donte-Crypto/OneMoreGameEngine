namespace ExperimentalGame.Features.Weapon.Constructor
{
    public struct WeaponTraitMod
    {
        public double Additive { get; set; }
        public double Multiplicative { get; set; }
        public static WeaponTraitMod NewAdditive(double v) => new WeaponTraitMod { Additive = v, Multiplicative = 0 };
        public static WeaponTraitMod NewMultiplicative(double v) => new WeaponTraitMod { Additive = 0, Multiplicative = v };
        public static WeaponTraitMod New(double a, double m) => new WeaponTraitMod { Additive = a, Multiplicative = m };
        public static WeaponTraitMod Sum(WeaponTraitMod a, WeaponTraitMod b)
            => new() { 
                Additive = a.Additive + b.Additive, 
                Multiplicative = a.Multiplicative + b.Multiplicative 
            };
    }
}

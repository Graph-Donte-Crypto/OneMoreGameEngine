using AbsoluteEngine.Core.Entity;
using System.Reflection.Metadata.Ecma335;

namespace ExperimentalGame.Features.Weapon
{
    public class WeaponControlComponent : IEntityComponent<WeaponControlComponent>
    {
        //public TimeSpan ReloadTime { get; set; }
        //public TimeSpan CurrentReloadTime { get; set; }

        public int RoundsPerMinute { get; set; }
        public TimeSpan ShotReloadTime => TimeSpan.FromMinutes(1d / RoundsPerMinute);
        public TimeSpan CurrentShotReloadTime { get; set; }


        public bool CanAttack()
            => CurrentShotReloadTime.Ticks == 0;
        public bool TryDoAttack()
        {
            if (CanAttack())
            {
                CurrentShotReloadTime = ShotReloadTime;
                return true;
            }
            else
                return false;

        }

        //public int AvaliableShotsPerFrame { get; set; }

        /*
        public ScatterPerHundredPoints MinSPHP { get; set; }
        public ScatterPerHundredPoints CurrentSPHP { get; set; }
        public ScatterPerHundredPoints MaxSPHP { get; set; }
        public ScatterPerHundredPoints SPHPControlPerSecond { get; set; }
        public ScatterPerHundredPoints SPHPPerShot { get; set; }
        public ScatterPerHundredPoints SPHPPerHundredPointsMovement { get; set; }
        */
        /*
        public int MaxMagazineSize { get; set; }
        public int CurrentMagSize { get; set; }
        */
    }
}

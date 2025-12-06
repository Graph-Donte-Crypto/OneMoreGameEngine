using AbsoluteEngine.Core.Entity;
using AbsoluteEngine.Core.Mechanism;
using ExperimentalGame.Other;

namespace ExperimentalGame.Features.Weapon
{
    public class WeaponControlMechanism : IMechanism
    {
        public void Iterate(IMechanismIterationContext context)
        {
            foreach (var (_, weaponControl) in context.View.Query<WeaponControlComponent>())
            {
                var totalTime = context.StepTime;

                /*
                TimeSpan getDelta() => GenMath.Min(
                    totalTime,
                    //weaponControl.ReloadTime,
                    //weaponControl.CurrentReloadTime,
                    weaponControl.ShotReloadTime,
                    weaponControl.CurrentShotReloadTime
                );
                */

                //while (totalTime.Ticks > 0)
                //{
                //var deltaTime = getDelta();

                //totalTime -= deltaTime;
                //weaponControl.CurrentReloadTime -= deltaTime;
                weaponControl.CurrentShotReloadTime -= GenMath.Min(weaponControl.CurrentShotReloadTime, totalTime);


                //}


            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Weapon
{
    public class Weapon : IWeapon
    {
        public bool TryShot(TryShotInput input, [NotNullWhen(true)] TryShotResult result)
        {
            throw new NotImplementedException();
        }
    }
}

using AbsoluteEngine.Core.Mechanism;
using AbsoluteEngine.Presets;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExperimentalGame.Features.Weapon
{
    public record TryShotInput(
        IMechanismIterationContext context,
        Vector2f selfPosition,
        Vector2f targetPosition
    );
    public record TryShotResult();

    public interface IWeapon
    {
        public bool TryShot(TryShotInput input, [NotNullWhen(true)] TryShotResult result);
    }
}

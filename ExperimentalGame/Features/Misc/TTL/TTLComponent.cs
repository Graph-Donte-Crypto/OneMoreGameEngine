using AbsoluteEngine.Core.Entity;

namespace ExperimentalGame.Features.Misc.TTL
{
    public class TTLComponent : IEntityComponent<TTLComponent>
    {
        public TimeSpan TTL { get; set; }
    }
}

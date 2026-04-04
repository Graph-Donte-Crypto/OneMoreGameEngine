using AbsoluteEngine.Core.Entity;

namespace ExperimentalGame.Features.Physic.SaP2
{
    public class SaP2Item
    {
        public required float Value { get; set; }
        public required bool IsEnd { get; set; }
        public required bool IsX { get; set; }
        public required EntityId EntityId { get; set; }
    }
}

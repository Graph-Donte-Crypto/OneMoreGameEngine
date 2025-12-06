using AbsoluteEngine.Core.Entity;

namespace ExperimentalGame.Features.Weapon
{
    public class GroupComponent : IEntityComponent<GroupComponent>
    {
        public const string Players = "players";
        public const string DefaultEnemy = "enemy";
        public required string GroupName { get; set; }
    }

}
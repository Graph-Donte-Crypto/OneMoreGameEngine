namespace AbsoluteEngine.Core.Action
{
    public interface IEntityAction : IBaseEntityAction
    {
        public static abstract EntityActionTypeId EntityActionTypeId { get; set; }
    }
    public interface IAction<TSelf> : IEntityAction
        where TSelf : IAction<TSelf>
    {
        static EntityActionTypeId IEntityAction.EntityActionTypeId { get; set; } = new(Guid.NewGuid());
    }
}

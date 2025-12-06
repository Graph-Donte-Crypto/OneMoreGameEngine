using SFML.Base;
using SFML.Graphics;

namespace ExperimentalGame
{
    public static class C
    {
        public const string DEFAULT_FONT = "DefaultFont";
        public const string DEBUG_FONT = "DebugFont";

        public static readonly Color ColorRB02 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.2f);
        public static readonly Color ColorRB04 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.4f);
        public static readonly Color ColorRB06 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.6f);
        public static readonly Color ColorRB08 = DrawHelper.FromTo(Color.Red, Color.Blue, 0.8f);

        public static readonly Color ColorRG02 = DrawHelper.FromTo(Color.Red, Color.Green, 0.2f);
        public static readonly Color ColorRG04 = DrawHelper.FromTo(Color.Red, Color.Green, 0.4f);
        public static readonly Color ColorRG06 = DrawHelper.FromTo(Color.Red, Color.Green, 0.6f);
        public static readonly Color ColorRG08 = DrawHelper.FromTo(Color.Red, Color.Green, 0.8f);

        public static readonly Color ColorGB02 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.2f);
        public static readonly Color ColorGB04 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.4f);
        public static readonly Color ColorGB06 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.6f);
        public static readonly Color ColorGB08 = DrawHelper.FromTo(Color.Green, Color.Blue, 0.8f);
    }
}

using SFML.Graphics;
using SFML.System;

namespace SFML.Base
{

    public class MousePosition
    {
        public Vector2f OnDesktop { get; protected set; }
        public Vector2f InWindow { get; protected set; }
        public Vector2f InWorld { get; protected set; }

        public void Update(RenderWindow window)
        {
            OnDesktop = GetDesktopPosition();
            InWindow = GetWindowPosition(window);
            InWorld = GetWorldPosition(window);
        }

        public static Vector2f GetDesktopPosition()
        {
            var pos = SFML.Window.Mouse.GetPosition();
            return (Vector2f)pos;
        }

        public static Vector2f GetWindowPosition(RenderWindow window)
        {
            var pos = SFML.Window.Mouse.GetPosition(window);
            return (Vector2f)pos;
        }

        public static Vector2f GetWorldPosition(RenderWindow window)
        {
            return window.MapPixelToCoords(SFML.Window.Mouse.GetPosition(window));
        }
    }
}

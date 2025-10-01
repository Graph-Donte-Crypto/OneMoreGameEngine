using SFML.Window;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFML.Base
{

    public enum KeyState { Pressed, Pressing, Released };

    public interface ICopyTo<TSelf> where TSelf : ICopyTo<TSelf>
    {
        public void CopyTo(TSelf target);
    }
    public class InputEventKeeper : ICopyTo<InputEventKeeper>
    {
        interface IKeyClass
        {
            public bool this[Mouse.Button button] { get; set; }
            public bool this[Keyboard.Key key] { get; set; }
            public void Reset();
        }

        public class KeyClass : IKeyClass, ICopyTo<KeyClass>
        {
            readonly bool[] KeyboardEvents = new bool[(int)Keyboard.Key.KeyCount];
            readonly bool[] MouseEvents = new bool[(int)Mouse.Button.ButtonCount];

            public bool this[Keyboard.Key key]
            {
                get => KeyboardEvents[(int)key];
                set => KeyboardEvents[(int)key] = value;
            }
            public bool this[Mouse.Button button]
            {
                get => MouseEvents[(int)button];
                set => MouseEvents[(int)button] = value;
            }

            public void CopyTo(KeyClass target)
            {
                Array.Copy(KeyboardEvents, target.KeyboardEvents, KeyboardEvents.Length);
                Array.Copy(MouseEvents, target.MouseEvents, MouseEvents.Length);
            }

            public void Reset()
            {
                Array.Clear(KeyboardEvents);
                Array.Clear(MouseEvents);
            }
        }

        public KeyClass KeyPressed = new();

        public KeyClass KeyPressing = new();

        public KeyClass KeyReleased = new();

        IKeyClass ByState(KeyState state)
        {
            return state switch
            {
                KeyState.Pressed => KeyPressed,
                KeyState.Pressing => KeyPressing,
                KeyState.Released => KeyReleased
            };
        }
        public bool this[Mouse.Button key, KeyState state]
        {
            get => ByState(state)[key];
            set => ByState(state)[key] = value;
        }
        public bool this[Keyboard.Key key, KeyState state]
        {
            get => ByState(state)[key];
            set => ByState(state)[key] = value;
        }

        public InputEventKeeper()
        {
            FlushStrong();
        }

        void FlushStrong()
        {
            KeyPressing.Reset();
            KeyPressed.Reset();
            KeyReleased.Reset();
        }

        public void Flush()
        {
            KeyPressed.Reset();
            KeyReleased.Reset();
        }
        public void Add(MouseButtonEventArgs mouseEventArgs, bool pressed)
        {
            if (pressed && !KeyPressing[mouseEventArgs.Button])
                KeyPressed[mouseEventArgs.Button] = true;
            KeyReleased[mouseEventArgs.Button] = !pressed;
            KeyPressing[mouseEventArgs.Button] = pressed;

        }
        public void Add(KeyEventArgs keyEventArgs, bool pressed)
        {
            if (pressed && !KeyPressing[keyEventArgs.Code])
                KeyPressed[keyEventArgs.Code] = true;
            KeyReleased[keyEventArgs.Code] = !pressed;
            KeyPressing[keyEventArgs.Code] = pressed;
        }

        public void CopyTo(InputEventKeeper target)
        {
            KeyPressed.CopyTo(target.KeyPressed);
            KeyReleased.CopyTo(target.KeyReleased);
            KeyPressing.CopyTo(target.KeyPressing);
        }
    }
}

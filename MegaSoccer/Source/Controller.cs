using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using V=System.Numerics.Vector2;

sealed partial class Neon
{
    private sealed partial class Session
    {
        public bool PadConnected {get; private set;}
        bool aWasDown;

        static V PadMove(GamePadState pad)
        {
            int Held(Buttons b) => pad.IsButtonDown(b) ? 1 : 0;
            var dpad = new V(Held(Buttons.DPadRight)-Held(Buttons.DPadLeft),
                             Held(Buttons.DPadDown)-Held(Buttons.DPadUp));
            if (dpad != V.Zero) return dpad;
            var stick = pad.ThumbSticks.Left;
            return stick.LengthSquared() < .25f*.25f ? V.Zero : new V(stick.X,-stick.Y);
        }

        KeyboardState WithPad(KeyboardState keyboard, GamePadState pad, bool red=false)
        {
            var keys = new List<Keys>(keyboard.GetPressedKeys());
            void Map(Buttons button, Keys key)
            {
                if (pad.IsButtonDown(button)) keys.Add(key);
            }
            Map(Buttons.Start,Keys.Enter);
            Map(Buttons.RightStick,Keys.Q);
            if (pad.ThumbSticks.Right.X < -.65f) keys.Add(Keys.D1);
            if (pad.ThumbSticks.Right.X > .65f) keys.Add(Keys.D2);
            if(station){
                Map(Buttons.DPadUp,Keys.Up);
                Map(Buttons.DPadDown,Keys.Down);
                Map(Buttons.DPadLeft,Keys.Left);
                Map(Buttons.DPadRight,Keys.Right);
            }
            Map(Buttons.B,Keys.M);
            Map(Buttons.X,Keys.X);
            Map(Buttons.Y,Keys.B);
            Map(Buttons.LeftShoulder,Keys.C);
            Map(Buttons.RightShoulder,Keys.V);
            if (pad.Triggers.Right > .35f) keys.Add(Keys.Z);
            Map(Buttons.LeftStick,Keys.K);
            if(pad.Triggers.Left>.4f) keys.Add(Keys.E);
            if(red)return new KeyboardState(keys.ToArray());
            bool a = pad.IsButtonDown(Buttons.A);
            if (a && !aWasDown) keys.Add(screen >= 0 ? Keys.Enter : Keys.F);
            aWasDown = a;
            return new KeyboardState(keys.ToArray());
        }
    }
}

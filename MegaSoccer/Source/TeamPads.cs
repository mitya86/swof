using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

sealed partial class Neon
{
    [StructLayout(LayoutKind.Sequential)]
    struct PadSample
    {
        public int Connected, Mask;
        public float Lx,Ly,Rx,Ry,Lt,Rt;
        static readonly Buttons[] Mapping = [
            Buttons.A,Buttons.B,Buttons.X,Buttons.Y,Buttons.LeftShoulder,Buttons.RightShoulder,
            Buttons.LeftStick,Buttons.RightStick,Buttons.Start,Buttons.Back,
            Buttons.DPadUp,Buttons.DPadDown,Buttons.DPadLeft,Buttons.DPadRight];

        public readonly GamePadState State()
        {
            if (Connected == 0) return default;
            Buttons held = 0;
            for (int i=0;i<Mapping.Length;i++)
            {
                if ((Mask & (1<<i)) != 0) held |= Mapping[i];
            }
            return new GamePadState(new Vector2(Lx,Ly),new Vector2(Rx,Ry),Lt,Rt,held);
        }
    }

    [DllImport("TeamPads", EntryPoint="ReadTeams")]
    static extern void ReadTeams(out PadSample blue,out PadSample red,int title);

    bool nativeAvailable = OperatingSystem.IsMacOS();
    bool usingNative;
    (GamePadState blue, GamePadState red) PollTeams()
    {
        if (nativeAvailable)
        {
            try
            {
                ReadTeams(out var blue,out var red, session.OnTitle ? 1 : 0);
                // Do not combine two sources that may describe the same physical device.
                if (blue.Connected != 0 && red.Connected != 0) usingNative=true;
                if (blue.Connected == 0 && red.Connected == 0) usingNative=false;
                if (usingNative) return (blue.State(),red.State());
                var first = GamePad.GetState(PlayerIndex.One,GamePadDeadZone.None);
                if (blue.Connected != 0 && !first.IsConnected)
                {
                    usingNative=true;
                    return (blue.State(),red.State());
                }
            }
            catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
            {
                Console.Error.WriteLine(ex.Message);
                nativeAvailable=false;
            }
        }
        GamePadState primary=default;
        for (int i=0;i<GamePad.MaximumGamePadCount;i++)
        {
            var pad=GamePad.GetState(i, GamePadDeadZone.None);
            if (!pad.IsConnected) continue;
            if (primary.IsConnected) return (primary,pad);
            primary=pad;
        }
        return (primary,default);
    }

    private sealed partial class Session
    {
        public bool OnTitle => screen==0;
        bool blueSignal,redSignal;
        static bool SignalFrom(GamePadState pad) => PadMove(pad)!=System.Numerics.Vector2.Zero ||
            pad.Triggers.Left>.35f || pad.Triggers.Right>.35f ||
            (pad.Buttons.A | pad.Buttons.B | pad.Buttons.X | pad.Buttons.Y |
             pad.Buttons.LeftShoulder | pad.Buttons.RightShoulder) != 0;
    }
}

sealed partial class Neon
{
    static void PadChecks()
    {
        var idle=new PadSample {Connected=1};
        var red=new PadSample {Connected=1,Mask=1<<3,Lx=-.8f,Rt=.9f};
        if (!idle.State().IsConnected || default(PadSample).State().IsConnected ||
            !red.State().IsButtonDown(Buttons.Y) || red.State().ThumbSticks.Left.X>-.7f ||
            red.State().Triggers.Right<.8f) throw new Exception("Native input mapping");
        Console.WriteLine("PASS native connection, stick, trigger and button conversion");
        new Session().SecondPadChecks();
    }
    private sealed partial class Session
    {
        public void SecondPadChecks()
        {
            void Frame(int mask=0,float y=0)
            {
                var first=new PadSample{Connected=1};
                var other=new PadSample{Connected=1,Mask=mask,Ly=y};
                PlayFrame(default,1f/60,true,pad:first.State(),second:other.State());
            }
            Frame(8);
            if(!engine.Duel || screen>=0 || !redSignal || blueSignal)throw new Exception("Red Y");
            Frame(y:-1);
            if(engine.RedPlayer.Velocity.Y<=0)throw new Exception("Red stick");
            Console.WriteLine("PASS Red starts Play Dad and moves independently");
            engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
            Frame();
            for(int i=0;i<180 && engine.State.IsBallOutOfPlay;i++)Frame();
            for(int i=0;i<14;i++)Frame(2);
            if(!engine.State.FeedbackEvents.Any(e=>e.Type==Swof.Engine.GameplayFeedbackType.ShotContact && e.Team==Swof.Engine.TeamSide.Away))
                throw new Exception("Red B shot");
            Console.WriteLine("PASS Red B shoots after halftime");
        }
    }
}

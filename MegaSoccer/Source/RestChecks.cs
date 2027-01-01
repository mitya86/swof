using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
sealed partial class Neon
{
    static void RestChecks()
    {
        void Check(bool ok,string label){
            if(!ok)throw new Exception(label);
            Console.WriteLine("PASS "+label);
        }
        var s=new Session();
        // A check session starts after the opening kickoff's wait, so an untouched match is at that tick, not 0.
        long untouched=s.Engine.State.Tick;
        void Pad(Buttons b=0)=>s.PlayFrame(default,1f/60,true,false,new GamePadState(Vector2.Zero,Vector2.Zero,0,0,b));
        void Click(int x,int y)=>s.PlayFrame(default,1f/60,true,true,click:new Point(x,y));
        Click(1110,575);
        Check(s.Resting && s.Engine.State.Tick==untouched,"title rest click");
        Click(640,640);
        Check(!s.Resting && s.Engine.State.Tick==untouched,"return to title without starting");
        Pad(Buttons.RightShoulder);
        Pad(Buttons.Y);
        for(int i=0;i<3600;i++)Pad();
        Check(s.Resting && !s.Engine.Duel && s.Engine.State.Tick==untouched,"controller title rest waits");
        Pad(Buttons.A);Pad(Buttons.A);Pad();
        Check(!s.Resting && s.Engine.State.Tick==untouched,"A returns to title");
        Pad(Buttons.A);Pad();Pad(Buttons.Start);Pad();Pad(Buttons.RightShoulder);
        long frozen=s.Engine.State.Tick;
        for(int i=0;i<120;i++)Pad();
        Check(s.Resting && frozen>0 && s.Engine.State.Tick==frozen,"match rests");
        Pad(Buttons.A);Pad();
        Check(!s.Resting && s.Engine.State.Tick>frozen,"resume match");
        s=new Session();
        s.PlayFrame(new KeyboardState(Keys.R),1f/60,true);
        Check(s.Resting,"keyboard R on title");
        s.PlayFrame(new KeyboardState(Keys.Enter),1f/60,true);
        Check(!s.Resting && s.Engine.State.Tick==untouched,"return to title with keyboard");
    }
}

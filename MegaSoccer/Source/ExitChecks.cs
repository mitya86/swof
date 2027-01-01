using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
sealed partial class Neon
{
    static void ExitChecks()
    {
        void Expect(bool ok,string name){
            if(!ok)throw new Exception(name);
            Console.WriteLine("PASS "+name);
        }
        GamePadState Pad(Buttons b)=>new(Vector2.Zero,Vector2.Zero,0,0,b);
        foreach(var mode in new[]{Buttons.A,Buttons.X,Buttons.Y}){
            var s=new Session();
            void Frame(Buttons b=0,Buttons other=0)=>s.PlayFrame(default,1f/60,true,false,Pad(b),mode==Buttons.Y?Pad(other):default);
            Frame(mode);Frame();Frame(Buttons.B);Frame(Buttons.B|Buttons.Start);Frame(Buttons.B);
            Expect(!s.ExitRequested,"held shot cannot quit "+mode);
            Frame();Frame(Buttons.A);Frame();Frame(Buttons.B);
            Expect(!s.ExitRequested,"resume and shoot "+mode);
            Frame();Frame(Buttons.Start);Frame();
            if(mode==Buttons.Y)Frame(0,Buttons.B);else Frame(Buttons.B);
            Expect(s.ExitRequested,"paused B exits "+mode);
        }
        var mouse=new Session();
        mouse.PlayFrame(new KeyboardState(Keys.Enter),1f/60,true);
        mouse.PlayFrame(new KeyboardState(Keys.P),1f/60,true);
        mouse.PlayFrame(default,1f/60,true,true,click:new Point(100,628));
        Expect(!mouse.ExitRequested,"outside click stays paused");
        mouse.PlayFrame(default,1f/60,true,true,click:new Point(640,628));
        Expect(mouse.ExitRequested,"click exit");
    }
}

using Swof.Engine;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
sealed partial class Neon
{
    private sealed partial class Session
    {
        public void ShopChecks()
        {
            void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
            void Key(params Keys[] keys)=>PlayFrame(new KeyboardState(keys),1f/60,true);
            void Click(int x,int y)=>PlayFrame(default,1f/60,true,true,engine.Duel?Pad():default,click:new Point(x,y));
            GamePadState Pad(Buttons button=0,float lt=0)=>new(Vector2.Zero,Vector2.Zero,lt,0,button);
            void Duo(GamePadState blue,GamePadState red=default,Keys k=Keys.None)=>PlayFrame(new KeyboardState(k),1f/60,true,false,blue,red);
            Click(990,680);
            Check(screen==0,"controller hint keeps title open");
            Key(Keys.Enter);Key();
            var state=engine.CurrentSnapshot;
            var right=state with { Ball=state.Ball with { Position=new System.Numerics.Vector2(19,0) } };
            for(int i=0;i<90;i++) MoveRef(right,1f/60);
            Check(refX>900 && refX<=1180,"ref follows ball to right");
            for(int i=0;i<180;i++) MoveRef(right.TurnedAround(),1f/60);
            Check(refX<300 && refX>=100,"ref tracks opposite side");
            Check(Signal(state with {IsBallOutOfPlay=true,LastEvent=state.LastEvent with { Restart=RestartKind.FreeKick }}) && !Signal(state with {IsBallOutOfPlay=false}),"ref signals restarts");
            Check(engine.State.Players.Count==10 && !engine.IsPractice,"full team match");
            Click(40,570);
            Check(shopping && Coins==3,"solo opens cart by click during play");
            Key(Keys.P);Key();
            long tick=engine.State.Tick;
            Key(Keys.E);Key(Keys.E);Key();
            Check(shopping && Coins==3 && engine.State.Tick==tick,"shop freezes full match");
            Key(Keys.E);Key(Keys.E);
            Check(eating>0 && home.Snacks==1 && Coins==2,"single hot dog purchase");
            for(int i=0;i<146;i++)Key();
            Check(eating==0 && engine.State.Tick>tick,"play resumes after meal");
            Key(Keys.Z,Keys.Right);
            Check(home.Snacks==1,"kickoff preserves extra sprint");
            Key(Keys.Right,Keys.X);
            for(int i=0;i<14;i++)Key(Keys.Right);
            sprintAt=engine.State.Tick-65;
            Key(Keys.Right,Keys.Z);
            Check(home.Snacks==0 && engine.Sprinter!=0,"extra sprint from hot dog");
            engine.Blue.SaveChargeStart=engine.Blue.Tackle=engine.Blue.Dribble=shotAt=engine.State.Tick;
            Click(40,570);Click(700,451);
            Check(drinking && Coins==1 && sprintAt<0 && shotAt<0 && engine.SaveCharge==1 && engine.TackleCharge==1 && engine.DribbleCharge==1,"click drink refills all five powers");
            for(int i=0;i<146;i++)Key();
            Key(Keys.E);Key(Keys.X);
            for(int i=0;i<146;i++)Key();
            Key(Keys.E);Key(Keys.X);
            Check(shopping && Coins==0 && eating==0,"empty wallet blocks purchases");
            Key(Keys.P);
            Check(!shopping && screen<0,"back to full game");
            Reset();screen=0;last=default;
            Duo(Pad(Buttons.Y));
            Check(engine.Duel && screen<0,"Play Dad from title");
            Duo(Pad(),default,Keys.E);
            Click(40,570);
            Check(!shopping && !ShopsOpen,"Play Dad blocks keyboard and mouse cart during play");
            Duo(Pad(0,1));Duo(Pad(),Pad(0,1));Duo(Pad());Duo(Pad(Buttons.A));Duo(Pad());
            Check(!shopping,"both pads locked out of cart during play");
            engine.State.IsBallOutOfPlay=true;
            engine.State.RestartTicksRemaining=engine.Tuning.RestartDelayTicks;
            Duo(Pad(),default,Keys.E);
            Check(shopping && redBuyer && Coins==3,"Dad opens shop from keyboard");
            engine.Blue.Tackle=engine.Red.Tackle=engine.State.Tick;
            Duo(Pad(),default,Keys.X);
            Check(drinking && Coins==2 && engine.TackleMeter(engine.Red)==1 && engine.TackleCharge<1,"only Dad recharged");
            for(int i=0;i<146;i++)Duo(Pad());
            Duo(Pad(0,1));
            Check(shopping && !redBuyer && Coins==3,"Blue has separate wallet");
            Duo(Pad(Buttons.X));
            Check(drinking && Coins==2 && engine.TackleCharge==1,"Blue controller drink");
            for(int i=0;i<146;i++)Duo(Pad());
            Duo(Pad(),Pad(0,1));Duo(Pad(),Pad());Duo(Pad(),Pad(0,1));
            Check(redBuyer && away.Snacks==1 && home.Snacks==0 && Coins==1,"second controller buys red hot dog");
            Reset();screen=0;last=default;
            PlayFrame(default,1f/60,true,true,Pad(),click:new Point(980,679));
            Check(engine.Duel && screen<0,"click Play Dad with controller");
        }
    }
}

using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;

sealed partial class Neon
{
    private sealed partial class Session
    {
        public void CombineChecks()
        {
            void Check(bool ok,string label)
            {
                if(!ok)throw new Exception(label);
                Console.WriteLine("PASS "+label);
            }
            void Frame(Keys key=Keys.None, Point? click=null) =>
                PlayFrame(new KeyboardState(key),1f/60,true,click:click);
            void Tap(Keys key){Frame(key);Frame();}
            void Click(int i)=>Frame(click:Card(i).Center);
            Tap(Keys.Enter);
            Tap(Keys.Q);
            Click(3);Click(5);
            Check(Coins==1 && Buyer.CornerShot && Buyer.ShotSpeed==1.55f,"second shot replaces first before mixing");
            Frame(click:CombineTab.Center);
            Click(0);
            Check(combining && ingredient<0 && Coins==1,"locked card cannot spend coins");
            Click(3);Click(3);
            Check(ingredient<0 && Coins==1,"cancel first pick for free");
            Click(3);Click(5);
            Check(Coins==0 && Buyer.CornerShot && Buyer.ShotSpeed==2 && Buyer.Owned[3] && Buyer.Owned[5],"one coin combines unused Meteor with Corner Shot");
            Tap(Keys.U);
            Check(Buyer.CornerShot && Buyer.ShotSpeed==1.55f,"free split restores former choice");
            Click(5);Click(3);
            Check(Buyer.ShotSpeed==2 && Coins==0,"paid pair works in either order for free");
            Tap(Keys.Q);Tap(Keys.X);
            for(int i=0;i<14 && shotAt<0;i++)Frame();
            var velocity=engine.State.Ball.Velocity;
            Check(shotAt>=0 && velocity.Length()>1.2f && velocity.Y<0,"one shot combines Meteor speed and corner aim");

            Reset();screen=-1;last=default;
            engine=MatchEngine.CreateDefault();
            ai=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
            Tap(Keys.Q);Click(0);Click(11);
            Tap(Keys.G);Click(0);Click(11);Tap(Keys.Q);
            PlayFrame(new KeyboardState(Keys.Right,Keys.Z),1f/60,true);
            Check(engine.Dribbler==engine.Sprinter && engine.Sprinter!=0,"one button starts Rocket Dash and Turbo Feet");
            for(int i=0;i<12;i++)Frame(Keys.Right);
            Check(engine.State.ActivePlayer.Velocity.Length()>engine.State.ActivePlayer.MaxSpeedPerTick*2.1f,"Turbo Feet stacks with Rocket Dash");

            Reset();screen=0;last=default;
            GamePadState Pad(Buttons b)=>new(Vector2.Zero,Vector2.Zero,0,0,b);
            void Duo(Buttons red=0,Buttons blue=0)=>PlayFrame(default,1f/60,true,pad:Pad(blue),second:Pad(red));
            Duo(blue:Buttons.Y);Duo();Duo(Buttons.RightStick);
            Check(!station && !ShopsOpen && engine.Red.Mixes.Count==0,"Play Dad lock covers combining");
            engine.State.IsBallOutOfPlay=true;
            engine.State.RestartTicksRemaining=180;
            Duo();Duo(Buttons.RightStick);Duo(Buttons.X);Duo(Buttons.DPadRight);Duo(Buttons.X);
            Duo(Buttons.Y);Duo(Buttons.X);Duo(Buttons.DPadLeft);Duo(Buttons.X);
            Check(redBuyer && Coins==0 && engine.Red.DashDuration==96 && engine.Red.DashSpeed>2 &&
                engine.Blue.Mixes.Count==0 && home.Spent==0,"red controller combines independently during break");

            Reset();screen=0;last=default;Tap(Keys.Enter);
            Tap(Keys.Q);Click(1);Click(4);Click(12);Tap(Keys.G);Click(1);Click(4);
            Check(Coins==0 && Buyer.Mixes.Count==0 && Purse.PaidMixes.Count==0,"no unpaid mix with empty wallet");
            engine.State.HomeScore=105;
            Array.Fill(Buyer.Owned,true);
            ingredient=-1;
            for(int a=0;a<15;a++)
            for(int b=a+1;b<15;b++)
            {
                Click(a);Click(b);
                var keys=new KeyboardState(PowerKeys[a/3]);
                var expected=(PowerAction)((1<<(a/3))|(1<<(b/3)));
                if(!Buyer.Has(a)||!Buyer.Has(b)||PowerButtons(Buyer,keys,default,false)!=expected ||
                   PowerButtons(Buyer,new KeyboardState(PowerKeys[b/3]),default,false)!=expected ||
                   PowerButtons(Buyer,keys,keys,false)!=0)throw new Exception($"pair {a} {b}");
                Tap(Keys.U);
            }
            Check(Purse.PaidMixes.Count==105 && Coins==0,"all 105 pairs cost one each and map to either button without repeats");
            Click(0);Click(11);Click(3);Click(5);Click(6);Click(7);
            Check(Buyer.Mixes.Count==3 && Buyer.DashSpeed>2 && Buyer.DribbleSpeed>1 &&
                Buyer.ShotSpeed==2 && Buyer.CornerShot && Buyer.SaveDuration==210 && Buyer.CatchBonus>1.5f,
                "three independent mixes keep all six effects");
            Click(0);Click(11);
            Check(ingredient<0 && Coins==0 && Buyer.Mixes.Count==3,"same mix cancels at no cost");
            Click(11);Click(3);
            Check(Buyer.Mixes.Count==3 && ingredient==11 && Coins==0,"no coin keeps both mixes intact");
            engine.State.HomeScore++;
            Click(5);
            Check(Coins==0 && Buyer.Mixes.Count==2 && Buyer.Group(3).Members==Buyer.Group(11).Members &&
                Buyer.Actions(1)==11 && Buyer.Actions(2)==4,"one coin joins two pairs and leaves unrelated mix alone");
            Tap(Keys.U);
            Check(Buyer.Mixes.Count==3 && Buyer.Actions(1)==2 && Buyer.Actions(0)==9 &&
                Buyer.MixNumber(3)==Buyer.MixNumber(5) && Buyer.MixNumber(0)==Buyer.MixNumber(11),
                "split restores both original pairs");
            Click(3);Click(0);
            Check(Buyer.Mixes.Count==2 && Coins==0 && Buyer.Actions(3)==11,"rebuild a paid four-power mix for free");
            engine.State.HomeScore+=2;
            Click(5);Click(6);Click(7);Click(12);
            Check(Buyer.Mixes.Count==1 && Buyer.Actions(0)==31 && Buyer.FuelTackle==false &&
                Buyer.Reach>1 && Buyer.DashSpeed>2 && Buyer.CornerShot && Buyer.CatchBonus>1.5f &&
                Buyer.DribbleSpeed>1 && Coins==0,"mix a mix again and add a single power");
            Tap(Keys.U);
            Check(Buyer.Mixes.Count==1 && Buyer.Actions(0)==15,"split a single power from a nested mix");
            Reset();
            Check(engine.Blue.Mixes.Count==0 && !engine.Blue.Owned.Any(x=>x) && home.PaidMixes.Count==0,"new match clears mix inventory");
        }
    }
}

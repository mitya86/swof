using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
sealed partial class Neon
{
    private sealed partial class Session
    {
        public void StationChecks()
        {
            void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
            void Key(Keys k=Keys.None,Point? p=null)=>PlayFrame(new KeyboardState(k),1f/60,true,click:p);
            Key(Keys.Enter);Key();
            Key(p:Door.Center);
            Check(station && Coins==3,"solo opens station by click during play");
            Key(Keys.P);Key();
            long tick=engine.State.Tick;
            Key(Keys.Q);Key();Key(Keys.Down);Key(Keys.Right);Key(Keys.X);Key(Keys.X);
            Check(station && selected==4 && Coins==2 && Buyer.ShotCooldown==150 && engine.State.Tick==tick,"keyboard selection freezes match and charges once");
            Key();Key(Keys.X);
            Check(Coins==2 && Buyer.ShotCooldown==360,"free original power");
            Key(p:Card(4).Center);
            Check(Coins==2 && Buyer.ShotCooldown==150,"free re-equip");
            Key(p:Card(0).Center);Key(p:Card(1).Center);Key(p:Card(2).Center);
            Check(Coins==0 && !Buyer.Owned[2] && Buyer.DashDuration==96 && Buyer.DashSpeed==1.55f,"empty wallet and replacement");
            engine.State.HomeScore=12;
            for(int i=0;i<15;i++){
                if(Buyer.Equipped[i/3]!=1+i%3)Key(p:Card(i).Center);
                var k=Buyer;
                Check(i switch {0=>k.DashSpeed>2,1=>k.DashDuration==96,2=>k.DashCooldown==120,3=>k.ShotSpeed==2,4=>k.ShotCooldown==150,5=>k.CornerShot,
                    6=>k.CatchBonus>1.5,7=>k.SaveDuration==210,8=>k.SaveCooldown==150,9=>k.DodgeDuration==270,10=>k.DodgeCooldown==240,11=>k.DribbleSpeed==1.25f,
                    12=>k.Reach>1,13=>k.TackleCooldown==150,14=>k.FuelTackle,_=>false},"power "+i);
            }
            Check(Coins==0 && Buyer.Owned.All(v=>v),"fifteen powers cost fifteen coins");
            Key(Keys.Right);Check(selected==12,"wrap right in last row");
            Key(Keys.Left);Check(selected==14,"wrap left to third choice");
            Key(Keys.Down);Check(selected==2,"third column wraps to quick dash");
            Key(p:Play.Center);Key();
            Check(!station && engine.State.Tick>tick,"resume");
            Key(Keys.X);
            for(int i=0;i<16 && shotAt<0;i++)Key();
            Check(shotAt>=0 && engine.State.Ball.Velocity.Y<0,"corner shot aims away from center");
            engine.Blue.SaveChargeStart=engine.State.Tick-149;
            Check(engine.SaveCharge<1,"quick save still charging");
            Key();
            Check(engine.SaveCharge==1,"quick save ready after 2.5 seconds");
            sprintAt=engine.State.Tick-119;
            Key(Keys.Right);
            PlayFrame(new KeyboardState(Keys.Z,Keys.Right),1f/60,true);
            Check(sprintAt==engine.State.Tick-1,"quick dash usable after two seconds");
            float RunSpeed(int choice)
            {
                Reset();screen=-1;last=default;
                engine=Swof.Engine.MatchEngine.CreateDefault();
                ai=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
                engine.Blue.Equipped[3]=choice;
                Key(Keys.V);
                for(int i=0;i<12;i++)Key(Keys.Right);
                return engine.State.ActivePlayer.Velocity.Length();
            }
            Check(MathF.Abs(RunSpeed(3)/RunSpeed(0)-1.25f)<.0001f,"turbo feet adds 25 percent to normal dribbling");
            foreach (bool usePad in new[]{false,true})
            {
                Reset();screen=0;last=default;
                Key(Keys.Enter);Key();
                engine.Blue.Equipped[3]=3;
                Key(Keys.V);
                Check(engine.Dribbler==null && engine.DribbleCharge==1,"kickoff keeps turbo charge");
                Key();Key(Keys.Space);
                Key(Keys.V);
                Check(engine.Dribbler==null && engine.DribbleCharge==1,"incoming pass keeps turbo charge");
                for(int i=0;i<60 && !engine.State.Ball.IsPossessed;i++)Key();
                int receiver=engine.State.ActivePlayerId;
                if(usePad) PlayFrame(default,1f/60,true,pad:Pad(Buttons.RightShoulder));
                else Key(Keys.V);
                Check(engine.Dribbler==receiver && engine.DribbleCharge<1,"turbo on first touch "+(usePad?"RB":"V"));
            }
            Reset();screen=0;last=default;
            GamePadState Pad(Buttons b)=>new(Vector2.Zero,Vector2.Zero,0,0,b);
            void Duo(Buttons a=0,Buttons b=0)=>PlayFrame(default,1f/60,true,false,Pad(a),Pad(b));
            Duo(Buttons.Y);Duo();
            PlayFrame(new KeyboardState(Keys.Q),1f/60,true,pad:Pad(0),second:Pad(0));
            PlayFrame(default,1f/60,true,pad:Pad(0),second:Pad(0),click:Door.Center);
            Check(!station && !ShopsOpen,"Play Dad blocks keyboard and mouse station during play");
            Duo(0,Buttons.RightStick);Duo(Buttons.RightStick);
            Check(!station,"both pads locked out of station during play");
            Duo();
            engine.State.IsBallOutOfPlay=true;
            engine.State.RestartTicksRemaining=engine.Tuning.RestartDelayTicks;
            Duo(0,Buttons.RightStick);Duo(0,Buttons.DPadDown);Duo(0,Buttons.X);
            Check(station && redBuyer && Coins==2 && engine.Red.ShotSpeed==2 && engine.Blue.ShotSpeed==1.55f,"second controller separate loadout");
            Duo(0,Buttons.RightStick);Duo();Duo(Buttons.RightStick);Duo(Buttons.X);
            Check(station && !redBuyer && Coins==2 && engine.Blue.DashSpeed>2,"first controller independent wallet");
            Duo(Buttons.RightStick);
            for(int i=0;i<180;i++)Duo();
            Check(!engine.State.IsBallOutOfPlay && !station && !ShopsOpen,"Play Dad locks both shops on restart");
        }
    }
}

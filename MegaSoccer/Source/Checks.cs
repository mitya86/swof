using Microsoft.Xna.Framework.Input;
using Swof.Engine;
using V=System.Numerics.Vector2;
sealed partial class Neon
{
    private sealed partial class Session
    {
    public void Checks()
    {
        void Expect(bool ok,string name)
        {
            if(!ok)throw new Exception(name);
            Console.WriteLine("PASS "+name);
        }
        void Frame(params Keys[] keys)=>PlayFrame(new KeyboardState(keys),1f/60,true);
        void Fresh(){Reset();screen=0;last=default;Frame(Keys.Enter);Frame();}
        PlayFrame(default,1f/60,true,true,practiceClick:true);
        Expect(engine.IsPractice,"click Practice from title");
        for(int i=0;i<15;i++)Frame(Keys.Up);
        for(int i=0;i<60 && retry==0;i++)Frame(Keys.Right,Keys.M);
        Expect(engine.Result==MatchEngine.Attempt.Goal && goals==1,"step sideways and score using normal controls");
        Reset();screen=0;last=default;
        Frame(Keys.T);
        Expect(screen<0 && engine.IsPractice && engine.State.Players.Count==2 &&
            engine.State.Players.Count(p=>p.IsGoalkeeper && p.Team==TeamSide.Away)==1 &&
            engine.State.ActivePlayer.HasPossession,"T starts solo practice with just one keeper");
        for(int i=0;i<90;i++)Frame();
        Expect(engine.State.ClockSeconds==0 && engine.PassGuide==null,"unlimited practice, no extra teammates");
        for(int i=0;i<75 && retry==0;i++)Frame(Keys.M);
        Expect(engine.Result==MatchEngine.Attempt.Save,"keeper stops straight shot");
        Expect(retry>0 && goals+saves+misses==1,"real shot finishes exactly once");
        Frame(Keys.P);var wait=retry;
        for(int i=0;i<80;i++)Frame();
        Expect(retry==wait,"paused practice waits");
        Frame(Keys.P);
        for(int i=0;i<70;i++)Frame();
        Expect(engine.State.ActivePlayer.HasPossession && goals+saves+misses==1,"fresh ball, same counters");
        Frame(Keys.X,Keys.Right,Keys.Up);
        for(int i=0;i<75 && retry==0;i++)Frame(Keys.Right,Keys.Up);
        Expect(retry>0 && goals+saves+misses==2,"angled fire shot finishes");
        Frame(Keys.R);
        Expect(retry==0 && shotAt<0 && engine.State.ActivePlayer.HasPossession,"R resets immediately with full power");
        void PracticeBall(V position,V velocity){
            var state=engine.State;
            state.ActivePlayer.HasPossession=false;
            state.Ball.PossessorId=null;state.Ball.ControlKind=BallControlKind.None;
            state.Ball.Position=position;state.Ball.Velocity=velocity;
            Frame();
        }
        PracticeBall(new V(19.95f,1.3f),new V(.4f,0));
        Expect(engine.Result==MatchEngine.Attempt.Goal,"practice goal without team restart");
        Frame(Keys.R);
        PracticeBall(new V(10,9.95f),new V(0,.5f));
        Expect(engine.Result==MatchEngine.Attempt.Miss,"practice miss without kick-in");
        Frame(Keys.R);
        var keeperPos=engine.State.Players.Single(p=>p.IsGoalkeeper).Position;
        PracticeBall(keeperPos-new V(.3f,0),new V(.3f,0));
        Expect(engine.Result==MatchEngine.Attempt.Save,"practice save");
        Frame(Keys.H);
        Expect(screen==0 && !engine.IsPractice && engine.State.Players.Count==10,"H restores match");
        PlayFrame(default,1f/60,true,false,new GamePadState(default(Microsoft.Xna.Framework.Vector2),default,0,0,Buttons.X));
        Expect(engine.IsPractice && armed==0 && engine.State.ActivePlayer.HasPossession,"X opens practice without shooting");
        Reset();screen=0;last=default;PadConnected=false;
        var held=engine.State.Tick;
        Frame();
        Expect(screen==0 && engine.State.Tick==held,"cover holds kickoff");
        PlayFrame(default,1f/60,true,true);
        Expect(screen<0,"click opens game");
        PlayFrame(default,1f/60,true,true);
        Expect(screen<0,"click during match does not pause");
        Reset();screen=0;last=default;
        Frame(Keys.Enter);
        Expect(screen<0,"Enter opens game");
        Reset();screen=0;last=default;
        GamePadState Pad(Buttons b=0,float x=0,float y=0,float rt=0) =>
            new(new Microsoft.Xna.Framework.Vector2(x,y),default,0,rt,b);
        void PressPad(Buttons b=0)=>PlayFrame(default,1f/60,true,false,Pad(b));
        Expect(PadMove(Pad(x:.12f))==V.Zero,"ignore stick drift");
        Expect(PadMove(Pad(x:1,y:1)).Y<0 && PadMove(Pad(x:-1)).X<0,"stick up and left");
        Expect(PadMove(Pad(Buttons.DPadDown,x:1))==V.UnitY,"D-pad overrides stick");
        PressPad(Buttons.A);
        PressPad(Buttons.A);
        Expect(PadConnected && screen<0 && engine.State.Ball.PossessorId==9,"A starts without passing");
        PressPad(Buttons.DPadUp);
        var aimedAt=engine.PassGuide?.Id;
        PressPad(Buttons.A);
        Expect(aimedAt!=null && engine.State.ActivePlayerId==aimedAt,"A passes to highlighted player");
        PressPad(Buttons.Start);PressPad(Buttons.Start);
        Expect(screen==1,"Menu pauses once");
        PressPad();PressPad(Buttons.A);
        Expect(screen<0,"A resumes");
        Frame();
        Expect(screen==1 && !PadConnected,"disconnect pauses");
        Frame(Keys.Enter);
        Expect(screen<0,"keyboard takes over");
        var powers=WithPad(default,Pad(Buttons.X|Buttons.Y|Buttons.LeftShoulder|Buttons.RightShoulder,rt:1));
        Expect(new[]{Keys.X,Keys.B,Keys.C,Keys.V,Keys.Z}.All(k=>powers.IsKeyDown(k)),"five powers mapped");
        Fresh();
        for(int n=0;n<15;n++)PressPad(Buttons.B);
        Expect(engine.CurrentSnapshot.FeedbackEvents.Any(e=>e.Type==GameplayFeedbackType.ShotContact),"hold B to shoot");
        void Duo(Buttons blue=0,Buttons red=0,Keys key=Keys.None,bool two=true) =>
            PlayFrame(key==Keys.None?default:new KeyboardState(key),1f/60,true,false,Pad(blue),two?Pad(red):default);
        Reset();screen=0;last=default;
        Duo(Buttons.Y);
        Expect(engine.Duel && screen<0 && engine.State.ActivePlayer.Team==TeamSide.Home,"Y starts two players");
        int redId=engine.RedId.Value;
        var redPlayer=engine.State.Players.Single(p=>p.Id==redId);
        Duo(Buttons.DPadUp,Buttons.DPadDown);
        Expect(redPlayer.Team==TeamSide.Away && redPlayer.Velocity.Y>0 && engine.State.ActivePlayer.Facing.ToUnitVector().Y<0,"two pads aim independently");
        Duo(Buttons.A,Buttons.X);
        Expect(engine.State.Ball.PossessorId==null && armed==0,"duel Blue pass");
        Duo(Buttons.LeftShoulder,Buttons.Start);
        Expect(screen==1 && !engine.SaveActive,"Red pauses and freezes powers");
        Duo();Duo(Buttons.A);
        Expect(screen<0,"controller resume");
        Duo(two:false);
        Expect(screen==1,"second controller disconnect pauses");
        Duo(Buttons.A,two:false);
        Duo(key:Keys.Up,two:false);
        Expect(screen<0,"one pad and keyboard can continue");
        engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
        Duo(two:false);
        for(int i=0;i<180 && engine.State.IsBallOutOfPlay;i++)Duo(two:false);
        Expect(engine.CurrentSnapshot.EndsChanged && engine.State.Ball.PossessorId==engine.RedId,"Dad controls second half kickoff");
        Duo(key:Keys.Up,two:false);
        Expect(engine.State.Players.Single(p=>p.Id==engine.RedId).Facing.ToUnitVector().Y>0,"Red screen direction after halftime");
        var redTarget=engine.PassGuide?.Id;
        Duo(key:Keys.Space,two:false);
        Expect(redTarget!=null && engine.RedId==redTarget && engine.State.Ball.PossessorId==null,"keyboard pass transfers Red control");
        Duo(Buttons.Start,two:false);Duo(Buttons.Back,two:false);
        Expect(screen==0 && !engine.Duel,"return from duel to cover");
        Duo(Buttons.Y);
        engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
        Duo();
        for(int i=0;i<180 && engine.State.IsBallOutOfPlay;i++)Duo();
        Duo(red:Buttons.A);
        Expect(engine.State.Ball.PossessorId==null,"second pad A passes for Red");
        for(int i=0;i<36000 && screen<0;i++){
            Duo(i%60<15?Buttons.B:Buttons.DPadRight,i%65<15?Buttons.B:Buttons.DPadLeft);
            if(engine.State.ActivePlayer.Team!=TeamSide.Home ||
               !engine.State.Players.Any(p=>p.Id==engine.RedId && p.Team==TeamSide.Away))
                throw new Exception("wrong team");
        }
        Expect(screen==2,"two player match reaches full time");
        Duo();Duo(Buttons.A);
        Expect(engine.Duel && screen<0 && engine.State.Period==1,"duel rematch");
        Duo(Buttons.LeftStick|Buttons.LeftShoulder);
        Expect(!engine.Blue.Help && engine.Red.Help && engine.SaveActive && !engine.Saving(engine.Red),"Blue toggles help and saves independently");
        Duo(Buttons.LeftStick,Buttons.LeftShoulder,Keys.K);
        Expect(!engine.Blue.Help && !engine.Red.Help && engine.Saving(engine.Red),"K changes Red only and saves can overlap");
        Expect(MatchEngine.GuideRun(V.Zero,V.Zero,V.UnitX,V.Zero)==V.Zero,"no automatic run when stick released");
        Expect(MatchEngine.GuideRun(-V.UnitX,-V.UnitX,V.UnitX,V.Zero)==-V.UnitX,"can run away from ball");
        var guided=MatchEngine.GuideRun(V.UnitX,V.UnitX,new V(4,0),new V(0,.15f));
        Expect(guided.Y>0 && guided.X>.9f,"steering leads moving loose ball");
        Duo(Buttons.X);
        for(int i=0;i<16;i++)Duo();
        Expect(shotAt>=0 && redShotAt<0,"Blue fire shot has its own timer");
        engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
        Duo();
        for(int i=0;i<180 && engine.State.IsBallOutOfPlay;i++)Duo();
        Duo(red:Buttons.X);
        for(int i=0;i<16;i++)Duo();
        Expect(redShotAt>shotAt,"Dad can fire while Blue recharges");
        Fresh();
        engine=MatchEngine.CreateDefault();engine.StartDuel();
        ai=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        PlayFrame(default,1f/60,true,false,Pad(x:1,rt:1),Pad(x:-1,rt:1));
        Expect(engine.Sprinter!=0 && engine.Red.Sprint!=0,"both teams sprint");
        var defender=engine.RedPlayer;
        defender.Position=engine.State.ActivePlayer.Position+new V(3,0);
        Duo(red:Buttons.Y);
        Expect(engine.Red.Tackle>=0 && engine.LastTackle<0,"Red super tackle has its own charge");
        SetupTackle(4);engine.StartDuel();Duo(red:Buttons.RightShoulder);
        Expect(engine.DribbleMeter(engine.Red)<1 && engine.DribbleCharge==1,"Red dribble has its own timer");
        Fresh();
        Reset();screen=0;last=default;Frame();
        Fresh();
        float Race(int id,bool dribble){
            var run=MatchEngine.CreateDefault();
            var racer=run.State.Players.Single(p=>p.Id==id);
            racer.Position=new V(0,7);
            foreach(var p in run.State.Players)p.HasPossession=dribble && p==racer;
            run.State.Ball.PossessorId=dribble?id:null;
            run.State.Ball.ControlKind=dribble?BallControlKind.Feet:BallControlKind.None;
            var direction=racer.Team==TeamSide.Home?V.UnitX:-V.UnitX;
            run.State.Ball.Position=dribble?racer.Position+direction*run.Tuning.DribbleLeadDistance:new V(0,-7);
            var frame=PlayerControlFrame.ForPlayer(id,new PlayerInput(direction,false));
            for(int n=0;n<24;n++)run.StepTick(frame);
            if(dribble && !racer.HasPossession)throw new Exception("Lost ball during speed test");
            return racer.Velocity.Length()*60;
        }
        foreach(var carrying in new[]{false,true}){
            var blue=new[]{1,2,3,9}.Select(id=>Race(id,carrying)).ToArray();
            var red=new[]{4,5,6,10}.Select(id=>Race(id,carrying)).ToArray();
            Expect(blue.All(b=>red.All(r=>Math.Abs(b/r-1.05f)<.00001f)), $"all matchups with dribbling={carrying}");
            Console.WriteLine($"Ball={carrying}: blue {string.Join(',',blue)} red {string.Join(',',red)}");
        }
        void SetupTackle(float distance){
            Fresh();
            engine=MatchEngine.CreateDefault();
            ai=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
            var st=engine.State;
            st.ActivePlayer.HasPossession=false;
            var opponent=st.Players.Single(p=>p.Id==4);
            opponent.Position=st.ActivePlayer.Position+new V(distance,0);
            opponent.HasPossession=true;
            st.Ball.PossessorId=4;
            st.Ball.Position=opponent.Position-new V(1.15f,0);
            st.LastTouchTeam=TeamSide.Away;
            radius=140;
        }
        SetupTackle(4);PressPad(Buttons.B);
        Expect(tackleStart.Any(t=>t>=0),"B slide tackle");
        SetupTackle(4);PressPad(Buttons.Y);
        Expect(engine.LastTackle==0,"Y super tackle");
        Expect(ScreenRadius(1500,300)==200,"3 cm display scaling");
        Fresh();
        Frame(Keys.Up);
        foreach(bool quick in new[]{true,false}){
            Fresh();
            Frame(Keys.Up);
            if(quick) Frame(Keys.F);
            else {Frame(Keys.Space);Frame();}
            var ball=engine.State.Ball;
            var receiver=engine.State.ActivePlayer;
            var forward=V.Normalize(ball.Velocity);
            var side=new V(-forward.Y,forward.X);
            receiver.Position+=side*1.1f;
            Frame();
            var bend=V.Dot(V.Normalize(ball.Velocity),side);
            Expect(bend>0 && bend<.027f,"gentle steering toward moving teammate "+(quick?"F":"Space"));
            for(int j=0;j<60 && ball.PossessorId==null;j++)Frame();
            Expect(ball.PossessorId==receiver.Id,"teammate controls assisted pass");
        }
        Fresh();
        Frame(Keys.Up);
        Frame(Keys.F);
        var laneBall=engine.State.Ball;
        var blocker=engine.State.Players.Single(p=>p.Id==4);
        blocker.Position=laneBall.Position+V.Normalize(laneBall.Velocity)*1.8f;
        blocker.Velocity=V.Zero;
        for(int i=0;i<4 && laneBall.PossessorId==null;i++)Frame();
        Expect(laneBall.PossessorId==blocker.Id,"Red can intercept a guided pass");
        Fresh();
        Frame(Keys.Up);
        Frame(Keys.M);
        Expect(engine.Blue.Help && engine.State.FeedbackEvents.Any(e=>e.Type==GameplayFeedbackType.ShotContact),"tap M shoots without toggling help");
        Frame(Keys.K);
        Expect(!engine.Blue.Help,"K toggles movement assist");
        Fresh();
        Frame(Keys.Up);
        var upper=engine.PassGuide?.Id;
        Frame(Keys.Down);
        var lower=engine.PassGuide?.Id;
        Expect(upper!=null && lower!=null && upper!=lower,"arrows switch pass guide at kickoff");
        Frame(Keys.Space);
        Expect(engine.State.ActivePlayerId==lower && engine.PassGuide==null,"Space passes to marked player and clears guide");
        for(int i=0;i<24;i++)Frame(Keys.Space);
        Expect(engine.CurrentSnapshot.FeedbackEvents.All(e=>e.Type!=GameplayFeedbackType.ShotContact),"holding Space never shoots");
        SetupTackle(4);
        Expect(engine.PassGuide==null,"no guide while defending");
        Frame(Keys.Space);
        Expect(engine.State.Ball.PossessorId==4 && tackleStart.All(t=>t<0),"Space cannot tackle");
        SetupTackle(4);
        Frame(Keys.Right,Keys.M);
        Expect(tackleStart.Any(t=>t>=0),"M starts slide animation");
        SetupTackle(5.05f);
        Frame(Keys.B);
        Expect(engine.TackleCharge==1 && engine.State.Ball.PossessorId==4,"out of range keeps charge");
        SetupTackle(5);
        Frame(Keys.B);
        Expect(engine.LastTackle==0 && engine.State.Ball.PossessorId!=4 && engine.State.Ball.Velocity.X<0,"B takes ball off Red at ring edge");
        var slider=engine.CurrentSnapshot.Players.Single(p=>tackleStart[p.Id]>=0);
        var slideBegin=tackleStart[slider.Id];
        Expect(Enumerable.Range(0,24).All(i=>CurrentSprite(slider,null,8,0,slideBegin+i)==("slide0",new Microsoft.Xna.Framework.Rectangle(i*76,0,76,82))),"B faces Red through 24 slide poses");
        Expect(!CurrentSprite(slider,null,8,0,slideBegin+24).Item1.StartsWith("slide"),"back on feet");
        Expect(!engine.CanSuperTackle && engine.TackleCharge<1,"tackle cooldown");
        for(int j=0;j<299;j++)engine.StepTick(PlayerControlFrame.Empty);
        Expect(engine.TackleCharge==1,"five second recharge");
        SetupTackle(4);
        engine.Blue.Equipped[4]=3;
        engine.Blue.Dribble=engine.State.Tick;
        Frame(Keys.B);
        Expect(engine.DribbleCharge==1 && engine.TackleCharge<1,"Fuel Tackle refills dribble");
        SetupTackle(3);
        var foe=engine.State.Players.Single(p=>p.Id==4);
        engine.TackleRadii=new V(5,140f/26);
        foe.Position=engine.State.ActivePlayer.Position+new V(0,5.37f);
        Expect(engine.InTackleRange(4),"vertical range inside circle");
        foe.Position+=new V(0,.04f);
        Expect(!engine.InTackleRange(4),"vertical range outside circle");
        Fresh();Frame(Keys.B);
        Expect(engine.TackleCharge==1 && engine.State.Ball.PossessorId==9,"friendly possession protected");
        MatchEngine Challenge(bool useV,int wait){
            var match=MatchEngine.CreateDefault();
            if(useV)match.ActivateDribble();
            for(int n=0;n<wait;n++)match.StepTick(PlayerControlFrame.Empty);
            var defender=match.State.Players.Single(p=>p.Id==4);
            defender.Position=match.State.ActivePlayer.Position+new V(1.3f,0);
            defender.Velocity=new V(-.25f,0);
            defender.SlideTicksRemaining=8;
            match.StepTick(PlayerControlFrame.Empty);
            return match;
        }
        Expect(Challenge(false,0).State.Ball.PossessorId!=1,"normal tackle");
        var dodge=Challenge(true,0);
        Expect(dodge.State.Ball.PossessorId==1,"protected tackle");
        for(int n=0;n<12;n++)dodge.StepTick(PlayerControlFrame.Empty);
        Expect(dodge.State.Ball.PossessorId==1 && Math.Abs(dodge.State.Players[0].Position.Y)>.5f,"sidestep keeps ball");
        Expect(Challenge(true,179).State.Ball.PossessorId==1,"protected through three seconds");
        Expect(Challenge(true,180).State.Ball.PossessorId!=1,"normal tackle after three seconds");
        Fresh();
        engine=MatchEngine.CreateDefault();
        ai=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        Frame(Keys.V);
        Expect(engine.Dribbler==1,"V key");
        Frame(Keys.Space);Frame();
        Expect(engine.Dribbler==null,"passing ends dribble");
        var timer=MatchEngine.CreateDefault();
        timer.ActivateDribble();
        for(int n=0;n<359;n++)timer.StepTick(PlayerControlFrame.Empty);
        timer.ActivateDribble();
        Expect(timer.Dribbler==null && timer.DribbleCharge<1,"dribble cooldown");
        timer.StepTick(PlayerControlFrame.Empty);timer.ActivateDribble();
        Expect(timer.Dribbler==1,"dribble recharged at six seconds");
        foreach(int id in new[]{1,4}){
            var run=MatchEngine.CreateDefault();
            var runner=run.State.Players.Single(p=>p.Id==id);
            var forward=new PlayerInput(id==1?V.UnitX:-V.UnitX,false);
            var input=PlayerControlFrame.ForPlayer(id,forward);
            void CheckPace(float factor,string label){
                for(int i=0;i<20;i++)run.StepTick(input);
                Expect(Math.Abs(runner.Velocity.Length()-(run.Sprinter==id?runner.MaxSpeedPerTick:run.Tuning.PlayerMaxSpeedPerTick*.96f)*factor)<0.00001f,label);
            }
            CheckPace(id == 1 ? .84f : .8f,$"normal speed for {runner.Team}");
            if(id==1){
                run.Sprinter=id;
                CheckPace(1.55f,"original boosted speed");
                run.Sprinter=0;
                CheckPace(.84f,"normal speed after boost");
            }
        }
        void VisibleRestart(string label){
            var s=engine.GetRenderSnapshot().AsSeen();
            var taker=RestartPlayer(s);
            var p=DrawOrder(s,taker).Last();
            if(taker==null || p.Id!=taker)throw new Exception(label+" draw order");
            for(int dir=0;dir<16;dir++)for(int n=0;n<24;n++){
                var (key,source)=Sprite(p,taker,dir,n/24f);
                if(!key.StartsWith("idle") || source.X!=0 || source.Y!=dir*68 ||
                   !File.Exists(Path.Combine(AppContext.BaseDirectory,"Art",key+".png")))
                    throw new Exception(label+" sprite");
            }
            var pos=Pos(p.Position);
            if(Math.Abs(pos.X-StickerAt(s).X)<160 && Math.Abs(pos.Y-20-StickerAt(s).Y)<50)
                throw new Exception(label+" sticker overlap");
            Expect(true,label);
        }
        Reset();
        VisibleRestart("opening kickoff");
        foreach(var side in new[]{-1,1}){
            foreach(var team in new[]{TeamSide.Home, TeamSide.Away}){
                Fresh();
                var setup=engine.State;
                foreach(var p in setup.Players)p.HasPossession=false;
                setup.Ball.PossessorId=null;
                setup.Ball.ControlKind=default;
                setup.Ball.Position=new V(0,side*9.95f);
                setup.Ball.Velocity=new V(0,side*.65f);
                setup.LastTouchTeam=team;
                Frame();
                VisibleRestart($"kick-in {side} last touched by {team}");
            }
        }
        Fresh();
        engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
        Frame();
        VisibleRestart("second-half kickoff");
        Fresh();
        Frame(Keys.Right,Keys.Z);
        Expect(sprintAt<0,"speed not wasted at kickoff");
        Frame(Keys.P);
        long tick=engine.State.Tick;
        Frame(Keys.X,Keys.C);
        Expect(engine.State.Tick==tick && engine.SaveStarted<0,"pause freezes powers");
        Frame(Keys.Enter,Keys.M);
        for(int i=0;i<14;i++)Frame(Keys.M);
        Expect(engine.State.Ball.PossessorId==9,"held M on resume");
        Frame();
        Frame(Keys.Right,Keys.X);
        for(int i=0;i<12;i++)Frame(Keys.Right);
        Expect(shotAt>0 && engine.State.FeedbackEvents.Any(e=>e.Type==GameplayFeedbackType.ShotContact),"fire shot");
        Frame(Keys.Z);
        Expect(sprintAt<0,"no dash while standing");
        Frame(); Frame(Keys.Z,Keys.Right);
        Expect(sprintAt>0,"dash when moving");
        var used=sprintAt;
        Frame();Frame(Keys.Z,Keys.Right);
        Expect(sprintAt==used,"dash cooldown");
        Fresh();
        Frame(Keys.C);
        Expect(engine.SaveActive,"shield activation");
        var start=engine.SaveStarted;
        for(int i=0;i<119;i++)Frame();
        Expect(!engine.SaveActive,"two second shield");
        Frame(Keys.C);
        Expect(engine.SaveStarted==start,"shield cooldown");
        while(engine.State.Tick-start<239)Frame();
        Expect(engine.SaveCharge<1,"meter not full just before four seconds");
        Frame();
        Expect(engine.SaveCharge==1,"meter full at four seconds");
        // The kickoff nobody took goes to Red at this same tick, and a save cannot start while the ball is out.
        for(int i=0;i<400 && engine.State.IsBallOutOfPlay;i++)Frame();
        Frame(Keys.C);
        Expect(engine.SaveStarted>=start+240 && engine.SaveActive,"second Super Save after four seconds");
        Fresh();Frame(Keys.C);
        var state=engine.State;
        foreach(var p in state.Players)p.HasPossession=false;
        state.Ball.PossessorId=null;
        state.Ball.ControlKind=default;
        state.Ball.Position=new V(1,9.95f);
        state.Ball.Velocity=new V(0,.6f);
        state.LastTouchTeam=TeamSide.Away;
        Frame();
        Expect(state.IsBallOutOfPlay && engine.GetRenderSnapshot()==engine.CurrentSnapshot,"no sliding across restart");
        Expect(state.RestartTicksRemaining==180,"three seconds to shop at 60 ticks per second");
        for(int i=0;i<178;i++)Frame();
        var remainingTicks=state.RestartTicksRemaining;
        Expect(ShopsOpen && remainingTicks==2,"shops stay open late in third second");
        Frame(Keys.Q);Frame();
        Expect(station && ShopsOpen && state.RestartTicksRemaining==remainingTicks,"real kick-in opens station and freezes restart");
        Frame(Keys.Q);Frame();Frame(Keys.E);Frame();
        Expect(shopping && ShopsOpen && state.RestartTicksRemaining==remainingTicks-1,"same stoppage opens cart and freezes restart");
        Frame(Keys.P);
        Expect(ShopsOpen && state.RestartTicksRemaining==1,"shopping does not use the final tick");
        Frame();
        Expect(ShopsOpen && !shopping && !station,"solo shops stay available after restart");
        Expect(!state.IsBallOutOfPlay&&!engine.SaveActive,"shield stays off after restart");
        for(int i=-800;i<=800;i++)if(Heading(i*.1f) is <0 or >15)throw new Exception("direction");
        Expect(true,"sprite directions after repeated turns");
        Fresh();
        engine.State.AddFeedback(GameplayFeedbackType.PassContact,engine.State.Players[0],V.Zero,V.UnitX,1);
        engine.State.AddFeedback(GameplayFeedbackType.PossessionChanged,engine.State.Players[1],new V(8,0),V.UnitX,1);
        Frame();Expect(cheer=="BRAVO"&&remaining>0,"good pass");
        Fresh();
        engine.State.AddFeedback(GameplayFeedbackType.PassContact,engine.State.Players[0],V.Zero,V.UnitX,1);
        engine.State.AddFeedback(GameplayFeedbackType.PossessionChanged,engine.State.Players[4],new V(8,0),V.UnitX,1);
        Frame();Expect(remaining<=0,"no cheer for interception");
        Fresh();
        for(int i=0;i<32000 && !engine.State.IsMatchOver;i++){
            var input=new List<Keys>{engine.State.Period==1?Keys.Right:Keys.Left};
            if(i%60<14)input.Add(Keys.M);
            if(i%260==4)input.Add(Keys.Z);
            if(i%420==17)input.Add(Keys.X);
            if(i%500==25)input.Add(Keys.C);
            Frame(input.ToArray());
        }
        // A real session, without the checks' skip of the opening wait.
        checking=false;var real=new Session();checking=true;
        Expect(real.engine.State.Tick==0 && real.engine.State.IsBallOutOfPlay,"a real match opens waiting at the kickoff");
        real.PlayFrame(new KeyboardState(Keys.Enter),1f/60,true);
        int waited=0;
        while(waited<400 && real.engine.State.IsBallOutOfPlay){real.PlayFrame(default,1f/60,true);waited++;}
        Expect(waited>=real.engine.Tuning.RestartDelayTicks-2 && waited<=real.engine.Tuning.RestartDelayTicks+2 && real.engine.State.ActivePlayer.HasPossession,"opening kickoff waits three seconds");
        int counted=0;
        while(counted<400 && !real.engine.State.IsBallOutOfPlay){real.PlayFrame(default,1f/60,true);counted++;}
        Expect(counted>=236 && counted<=244 && real.engine.State.LastEvent is {Type:MatchEventType.FourSeconds,Restart:RestartKind.Kickoff,Team:TeamSide.Away},"untaken kickoff goes to Red after four seconds");
        Expect(engine.State.IsMatchOver&&screen==2,"full match");
        Frame();Frame(Keys.Enter);
        Expect(engine.State.Tick<=engine.Tuning.RestartDelayTicks+2 && !engine.State.IsMatchOver && engine.SaveStarted<0 && sprintAt<0 && shotAt<0,"fresh match after full time");
    }
}
}

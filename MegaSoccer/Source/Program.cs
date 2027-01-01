using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;
using Swof.Engine.AI;
using V = System.Numerics.Vector2;
if(args.Contains("--checks")){
    Neon.RunChecks();
    return;
}
using var game = new Neon();
game.Run();

sealed partial class Neon: Game
{
    readonly GraphicsDeviceManager graphics;
    static bool checking;
    public static void RunChecks(){checking=true;PadChecks();new Session().Checks();new Session().ShopChecks();new Session().StationChecks();new Session().CombineChecks();new Session().SkillChecks();new Session().CardChecks();DisplayChecks();ExitChecks();RestChecks();SleepChecks();new TitleFlag(false).Check();new TitleFlag(true).Check();}
    readonly Session session=new();
    private sealed partial class Session
    {
    static readonly Rectangle ExitButton = new(620,592,380,72);
    static readonly Rectangle CoverRest=new(976,542,280,72);
    static readonly Rectangle PauseRest=new(308,592,280,72);
    static readonly Rectangle Wake=new(445,597,390,76);
    public bool Resting {get; private set;}
    bool restHeld;
    bool exitHeld;
    public bool ExitRequested {get; private set;}
    public float radius=151;
    MatchEngine engine;
    ComputerPlayerController ai;
    PlayerInputBuffer buffer=new();
    KeyboardState last,redLast;
    long redSprint=-1000,redShotAt=-1000,redArmedAt=-1000,helpUntil=-1000,redHelpUntil=-1000;
    int redArmed;
    readonly PlayerInputBuffer redBuffer=new();
    bool redPassHeld,redMenuHeld,redSuppress,secondConnected,yDown;
    float[] angle=new float[11], phase=new float[11];
    int screen=0;
    long seen=-1;
    readonly long[] tackleStart=new long[11];
    readonly int[] tackleDir=new int[11];
    string cheer="";
    float remaining;
    bool fire,super;
    long sprintAt=-1000,shotAt=-1000,armedAt=-1000;
    int armed;
    GameplayFeedbackEvent pendingPass;
    long lastBravo;
    bool suppressAction;
    Queue<Vector2> trail=new();
    public Session(){Reset();}
    bool test=>false;
    static Vector2 Pos(V p)=>Neon.Pos(p);
    int goals,saves,misses;
    float retry;
    void NewBall(KeyboardState keys)
    {
        var help=engine.Blue.Help;
        Reset(true);
        engine.Blue.Help=help;
        screen=-1;last=keys;
        suppressAction=keys.IsKeyDown(Keys.M);
        angle[8]=MathF.PI;
    }
    void Reset(bool practice=false)
    {
        Resting=false;
        ResetStore();
        refX=640;refSpeed=refStep=0;
        retry=0;
        if(!practice)goals=saves=misses=0;
        engine=practice?MatchEngine.Practice():MatchEngine.CreateDefault(seed:7,startWithKickoff:true);
        // The checks were written when a match opened live; they start after the opening kickoff's wait.
        while(checking && engine.State.IsBallOutOfPlay)engine.StepTick(default(PlayerInput));
        ai=ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
        redSprint=redShotAt=redArmedAt=helpUntil=redHelpUntil=-1000;
        redArmed=0;redLast=default;
        sprintAt=shotAt=armedAt=-1000;armed=0;super=false;
        Array.Clear(angle);
        Array.Clear(phase);
        lastBravo=-240;pendingPass=null;suppressAction=false;
        Array.Fill(tackleStart,-1000L);
        redBuffer.Reset();buffer.Reset();seen=-1;remaining=0;fire=false;trail.Clear();
    }
    public void PlayFrame(KeyboardState keys, float dt, bool active, bool startClick=false, GamePadState pad=default,GamePadState second=default,bool practiceClick=false,Point? click=null)
    {
        // Ignore a shot already held when the pause screen appears.
        bool exitDown=pad.IsButtonDown(Buttons.B) || (engine.Duel && second.IsButtonDown(Buttons.B));
        bool exitPressed=exitDown && !exitHeld;
        exitHeld=exitDown;
        bool restDown=keys.IsKeyDown(Keys.R)||pad.IsButtonDown(Buttons.RightShoulder);
        bool restPressed=restDown && !restHeld;
        restHeld=restDown;
        var keyboard=keys;
        var redKeys=second.IsConnected?WithPad(keyboard,second,true):keyboard;
        var prior=redLast;redLast=redKeys;
        bool RedPress(Keys key)=>redKeys.IsKeyDown(key)&&!prior.IsKeyDown(key);
        bool redMenu=second.IsButtonDown(Buttons.Start);
        bool redPass=second.IsButtonDown(Buttons.A)||keyboard.IsKeyDown(Keys.F)||keyboard.IsKeyDown(Keys.Space);
        bool redShot=second.IsButtonDown(Buttons.B)||keyboard.IsKeyDown(Keys.M);
        bool passNow=redPass&&!redPassHeld;
        bool menuNow=redMenu&&!redMenuHeld;
        redMenuHeld=redMenu;redPassHeld=redPass;
        blueSignal=SignalFrom(pad);
        redSignal=SignalFrom(second);
        bool choose=pad.IsButtonDown(Buttons.Y) || (pad.IsConnected && second.IsButtonDown(Buttons.Y));
        bool startDuel=!Resting && active && screen==0 && ((choose && !yDown) || (pad.IsConnected && click is Point dad && dad.Y>=640 && dad.X>=850));
        yDown=choose;
        if(startDuel)engine.StartDuel();
        if((PadConnected && !pad.IsConnected || engine.Duel && secondConnected && !second.IsConnected) && screen<0)active=false;
        secondConnected=second.IsConnected;
        if(engine.Duel)keys=keyboard.IsKeyDown(Keys.Enter)||keyboard.IsKeyDown(Keys.P)
            ?new KeyboardState(Keys.Enter):default;
        PadConnected=pad.IsConnected;
        if(PadConnected)keys=WithPad(keys,pad);
        else aWasDown=false;
        bool Press(Keys k)=>keys.IsKeyDown(k)&&!last.IsKeyDown(k);
        
        if(!active){
            station=shopping=false; if(screen<0)screen=1;
            last=keys;
            return;
        }
        if(Resting)
        {
            if(Press(Keys.Enter) || (click is Point wake && Wake.Contains(wake)))
            {
                Resting=false;
                if(screen==1 && (!engine.Duel || PadConnected))
                {
                    screen=-1;
                    suppressAction=keys.IsKeyDown(Keys.M);
                    redSuppress=redShot;
                    redBuffer.Reset();buffer.Reset();
                }
            }
            last=keys;return;
        }
        if((screen==0 || screen==1) && (restPressed ||
            (click is Point rest && (screen==0?CoverRest:PauseRest).Contains(rest))))
        {
            Resting=true;
            last=keys;return;
        }
        if(screen==1 && (exitPressed || (click is Point hit && ExitButton.Contains(hit))))
        {
            ExitRequested=true;
            return;
        }
        if(screen==0 && !PadConnected && click is Point hint && hint.Y>=640 && hint.X>=700)
        {
            last=keys;return;
        }
        if(screen==0 && !startDuel && (practiceClick||Press(Keys.T)|| (PadConnected && Press(Keys.X)))){
            goals=saves=misses=0;
            NewBall(keys);return;
        }
        if(engine.IsPractice && (Press(Keys.H)||pad.IsButtonDown(Buttons.Back))){
            Reset();screen=0;last=keys;return;
        }
        if(screen==1 && pad.IsButtonDown(Buttons.Back)){
            Reset();screen=0;last=keys;return;
        }
        if(engine.Duel&&!PadConnected && screen==1){
            if(Press(Keys.Enter)){Reset();screen=0;}
            last=keys;return;
        }
        if(ShopsOpen && (StationFrame(keys,redKeys,prior,click) || StoreFrame(keys,redKeys,prior,click,dt)))return;
        if(startDuel || (engine.Duel && menuNow) || Press(Keys.Enter)||Press(Keys.P)||(screen==0 && startClick)){
            if(screen==2){bool replay=engine.Duel;Reset();if(replay)engine.StartDuel();}
            screen=screen<0?1:-1;
            suppressAction=keys.IsKeyDown(Keys.M);
            redSuppress=redShot;redBuffer.Reset();buffer.Reset();
        }
        if(engine.IsPractice){
            if(screen>=0){last=keys;return;}
            if(Press(Keys.R)||(PadConnected && Press(Keys.F))){NewBall(keys);return;}
            if(retry>0){
                retry-=dt;last=keys;
                if(retry<=0)NewBall(keys);
                return;
            }
        }
        if(!redShot)redSuppress=false;
        if(!keys.IsKeyDown(Keys.M))suppressAction=false;
        int Held(Keys a,Keys b)=>keys.IsKeyDown(a)||keys.IsKeyDown(b)?1:0;
        V move=new(Held(Keys.Right,Keys.D)-Held(Keys.Left,Keys.A),Held(Keys.Down,Keys.S)-Held(Keys.Up,Keys.W));
        if(move==V.Zero && PadConnected)move=PadMove(pad);
        var before=engine.CurrentSnapshot;
        var tick=before.Tick;
        if(screen<0 && Press(Keys.K)){engine.Blue.Help=!engine.Blue.Help;helpUntil=tick+90;}
        if(screen<0 && !engine.IsPractice) SkillInput(keys,redKeys,prior,click);
        var blueActions = PowerButtons(engine.Blue, keys, last, startDuel);
        engine.TackleRadii=new V(radius/28f,radius/26f);
        if(screen<0 && engine.Duel){
            if((Press(Keys.Space)||Press(Keys.F))&&!keys.IsKeyDown(Keys.M))engine.RequestQuickPass();
            if(passNow&&!redShot)engine.RequestQuickPass(true);
            int Key(Keys a,Keys b)=>keyboard.IsKeyDown(a)||keyboard.IsKeyDown(b)?1:0;
            V redMove=new(Key(Keys.Right,Keys.D)-Key(Keys.Left,Keys.A),Key(Keys.Down,Keys.S)-Key(Keys.Up,Keys.W));
            if(second.IsConnected && redMove==V.Zero)redMove=PadMove(second);
            var red=engine.Red;
            var redActions = PowerButtons(red, redKeys, prior, startDuel);
            var player=engine.RedPlayer;
            if(RedPress(Keys.K)){red.Help=!red.Help;redHelpUntil=tick+90;}
            if(redActions.HasFlag(PowerAction.C))engine.ActivateSave(true);
            if(!startDuel && redActions.HasFlag(PowerAction.B))engine.RequestTackle(true);
            if(redActions.HasFlag(PowerAction.V))engine.ActivateDribble(true);
            if(redActions.HasFlag(PowerAction.Z)&&(tick-redSprint>=red.DashCooldown||away.BonusReady(tick))&&redMove!=V.Zero&&engine.MaySprint(player)){
                if(tick-redSprint<red.DashCooldown)away.Snacks--;
                red.Sprint=player.Id;away.DashLength=red.DashDuration;away.SprintStart=redSprint=tick;
            }
            if(redActions.HasFlag(PowerAction.X)&&tick-redShotAt>=red.ShotCooldown&&player.HasPossession&&!player.IsGoalkeeper){
                redArmed=player.Id;redArmedAt=tick;
            }
            if(before.IsBallOutOfPlay||tick-away.SprintStart>=red.DashDuration||player.Id!=red.Sprint)red.Sprint=0;
            if(before.IsBallOutOfPlay||redArmed!=player.Id||!player.HasPossession||tick-redArmedAt>20)redArmed=0;
            red.Fire=redArmed;
            redBuffer.Capture(before.FromScreen(new PlayerInput(redMove,redArmed!=0||(redShot&&!redSuppress))));
        }
        if(screen<0&&!before.IsBallOutOfPlay && before.ActivePlayerId!=7){

            if((Press(Keys.Space)||Press(Keys.F)) && armed==0 && !keys.IsKeyDown(Keys.M))engine.RequestQuickPass();
            if(!startDuel&&blueActions.HasFlag(PowerAction.B))engine.RequestTackle();
            if(blueActions.HasFlag(PowerAction.V))engine.ActivateDribble();
            if(blueActions.HasFlag(PowerAction.Z)&&(tick-sprintAt>=engine.Blue.DashCooldown||home.BonusReady(tick))&&move!=V.Zero&&engine.CanSprint){
                engine.Sprinter=before.ActivePlayerId;
                if(tick-sprintAt<engine.Blue.DashCooldown)home.Snacks--;
                home.DashLength=engine.Blue.DashDuration;home.SprintStart=sprintAt=tick;
                if(test)Console.WriteLine("Dash "+engine.Sprinter);
            }
            if(blueActions.HasFlag(PowerAction.X)&&tick-shotAt>=engine.Blue.ShotCooldown&&before.Ball.PossessorId==before.ActivePlayerId){
                armed=before.ActivePlayerId;
                armedAt=tick;
            }
        }
        if(before.IsBallOutOfPlay||tick-home.SprintStart>=engine.Blue.DashDuration||before.ActivePlayerId!=engine.Sprinter)engine.Sprinter=0;
        if(before.IsBallOutOfPlay||armed!=before.ActivePlayerId||armed!=before.Ball.PossessorId||tick-armedAt>20)armed=0;
        engine.BoostShooter=armed;
        if(!engine.IsPractice && screen<0 && blueActions.HasFlag(PowerAction.C))engine.ActivateSave();
        last=keys;
        if(screen>=0)return;
        if(keyboard.IsKeyDown(Keys.M) && !(engine.Duel?redSuppress:suppressAction))
        {
            engine.RequestKeyboardShot(engine.Duel);
        }
        buffer.Capture(before.FromScreen(new PlayerInput(move,armed!=0||(!suppressAction&&keys.IsKeyDown(Keys.M)))));
        if(engine.IsPractice)engine.Step(dt,buffer);
        else engine.Step(dt,buffer,ai,redBuffer:redBuffer);
        var s=engine.CurrentSnapshot.AsSeen();
        if(!engine.IsPractice)MoveRef(s,dt);
        remaining-=dt;
        foreach(var e in engine.CurrentSnapshot.FeedbackEvents.Where(e=>e.Sequence>seen)){
            seen=e.Sequence;
            if(e.Type==GameplayFeedbackType.TackleStarted && e.PlayerId is int pid){
                var direction=s.EndsChanged ? -e.Direction : e.Direction;
                tackleStart[pid]=e.Tick;
                tackleDir[pid]=Heading(MathF.Atan2(direction.Y,direction.X));
            }
            if(e.Type==GameplayFeedbackType.PassContact)pendingPass=e;
            if(e.Type is GameplayFeedbackType.GoalkeeperCatch or GameplayFeedbackType.ShotContact)pendingPass=null;
            if(e.Type==GameplayFeedbackType.PossessionChanged && pendingPass is { } pass){
                pendingPass=null;
                float forward=(e.Position.X-pass.Position.X)*(e.Team==TeamSide.Home?1:-1);
                if(e.Team==pass.Team && e.PlayerId!=pass.PlayerId && e.Tick-lastBravo>=240
                    && (V.Distance(e.Position,pass.Position)>=10 || forward>=6)){
                    cheer="BRAVO";remaining=.85f;lastBravo=e.Tick;
                }
            }
            if(e.Type==GameplayFeedbackType.ShotContact){fire=true;trail.Clear();
                super=armed!=0&&e.PlayerId==armed;
                if(redArmed!=0&&e.PlayerId==redArmed){
                    super=true;redShotAt=s.Tick;redArmed=0;engine.Red.Fire=0;
                }
                else if(super){
                    shotAt=s.Tick;armed=0;engine.BoostShooter=0;
                    if(test)Console.WriteLine($"Power shot {s.Ball.Velocity.Length()}");
                }}
            if(e.Type==GameplayFeedbackType.GoalkeeperCatch){cheer=(e.Team==TeamSide.Home?engine.SuperCatchTick:engine.Red.Catch)>=s.Tick-3?"SAVE":"BRAVO";remaining=.9f;}
            if(e.Type==GameplayFeedbackType.GoalScored){cheer="GOAL";remaining=1;}
        }
        if(s.IsBallOutOfPlay)pendingPass=null;
        if(s.LastEvent.Type==MatchEventType.Foul)remaining=0;
        if(s.Ball.PossessorId!=null||s.IsBallOutOfPlay)fire=false;
        if(fire){trail.Enqueue(Pos(s.Ball.Position));while(trail.Count>9)trail.Dequeue();}
        foreach(var p in s.Players){
            if(s.IsBallOutOfPlay || p.HasPossession || p.KickAnimation01>0) tackleStart[p.Id]=-1000;
            var speed=p.Velocity.Length();
            var v=speed>.025f?p.Velocity:s.Ball.Position-p.Position;
            float target=MathF.Atan2(v.Y,v.X);
            angle[p.Id]=MathHelper.WrapAngle(angle[p.Id]+Math.Clamp(MathHelper.WrapAngle(target-angle[p.Id]),-22*dt,22*dt));
            phase[p.Id]=(phase[p.Id]+dt*Math.Min(2.45f,.84f+8.1f*speed))%1;
        }
        if(engine.Result!=MatchEngine.Attempt.Live){
            switch(engine.Result){
                case MatchEngine.Attempt.Goal: goals++;cheer="GOAL";break;
                case MatchEngine.Attempt.Save: saves++;cheer="SAVE";break;
                default: misses++;cheer="miss";break;
            }
            retry=remaining=.95f;
            fire=false;
        }
        if(s.IsMatchOver)screen=2;

    }
    static int Heading(float a)=>((int)MathF.Round(a*8/MathF.PI)%16+16)%16;
    static int? RestartPlayer(MatchSnapshot s)
    {
        if (s.Ball.PossessorId is not int id) return null;
        if (s.RestartTakerId == id || s.Tick == 0 ||
            (s.IsBallOutOfPlay && s.LastEvent.Restart is RestartKind.Kickoff or RestartKind.KickIn or RestartKind.Corner or RestartKind.FreeKick))
            return id;
        return null;
    }
    static IEnumerable<PlayerSnapshot> DrawOrder(MatchSnapshot s,int? taker) =>
        s.Players.OrderBy(p=>p.Id==taker ? 2 : p.Id==s.ActivePlayerId ? 1 : 0).ThenBy(p=>p.Position.Y);
    (string,Rectangle) CurrentSprite(PlayerSnapshot p,int? taker,int dir,float phase,long tick)
    {
        long age=tick-tackleStart[p.Id];
        if(age is >=0 and <24 && p.Id!=taker && p.Role!=PlayerRole.Goalkeeper)
            return (p.Team==TeamSide.Home?"slide0":"slide1",new Rectangle((int)age*76,tackleDir[p.Id]*82,76,82));
        return Sprite(p,taker,dir,phase);
    }
    static (string,Rectangle) Sprite(PlayerSnapshot p,int? taker,int dir,float phase)
    {
        int frame = (int)(phase*24)%24;
        string sheet;
        int row=dir;
        if (p.Role==PlayerRole.Goalkeeper) sheet=p.HasPossession?"catch":"guard";
        else if (p.Id==taker || (p.Velocity.Length()<.02f && p.KickAnimation01<=0)){
            sheet="idle";
            frame=0;
        }
        else if (p.KickAnimation01>0){
            sheet="kick";
            frame=Math.Clamp((int)(23*(1-p.KickAnimation01)),0,23);
        }
        else{
            sheet="run";
            row+=p.Velocity.Length()<.075f?0:p.Velocity.Length()<.14f?16:32;
        }
        return (sheet+(p.Team==TeamSide.Home?"0":"1"),new Rectangle(frame*60,row*68,60,68));
    }
    static Vector2 StickerAt(MatchSnapshot s) =>
        s.Players.Any(p=>Math.Abs(p.Position.X)<6 && p.Position.Y < -6) ? new Vector2(640,686) : new Vector2(640,162);
    public void Render(Neon host,GameTime time)
    {
        var batch=host.batch;var art=host.art;
        void Center(string name,Vector2 point,float scale=1)=>host.Center(name,point,scale);
        void Score(string value,int x)=>host.Score(value,x);
        void Meter(int i,float fraction,Color color)=>host.Meter(i,fraction,color);
        var s=engine.GetRenderSnapshot().AsSeen();
        batch.Begin(blendState:BlendState.NonPremultiplied,transformMatrix:host.Screen.Transform);
        if(Resting){
            batch.Draw(art["restSky"],new Rectangle(0,0,1280,720),Color.White);
            host.DrawSleep(time.TotalGameTime.TotalSeconds);
            batch.Draw(art[PadConnected?"wakePad":"wakeKey"],Wake,Color.White);
            batch.End();
            return;
        }
        if(screen==0){
            batch.Draw(art["cover"],new Rectangle(0,0,1280,640),Color.White);
            batch.End();
            host.DrawTitleFlags((float)time.TotalGameTime.TotalSeconds);
            batch.Begin(blendState:BlendState.NonPremultiplied,transformMatrix:host.Screen.Transform);
            batch.Draw(art[PadConnected?"restPad":"restKey"],CoverRest,Color.White);
            if (PadConnected)
            {
                Center(blueSignal?"teamPad01":"teamPad00",new Vector2(465,594));
                Center(!secondConnected?"teamPad20":redSignal?"teamPad11":"teamPad10",new Vector2(770,594));
            }
            batch.Draw(art[PadConnected?"padStart":"startBar"],new Rectangle(0,640,1280,80),Color.White);
            batch.End();
            return;
        }
        if(engine.IsPractice)
        {
            batch.Draw(art["court"],Vector2.Zero,new Rectangle(0,0,1280,668),Color.White);
            batch.Draw(art["bar"],new Rectangle(0,668,1280,52),new Color(7,23,46));
        }
        else{
            // Leave a running lane above the control hints.
            batch.Draw(art["court"],Vector2.Zero,new Rectangle(0,0,1280,650),Color.White);
            batch.Draw(art["court"],new Rectangle(0,650,1280,35),new Rectangle(0,650,1280,18),Color.White);
            batch.Draw(art["court"],new Rectangle(0,685,1280,35),new Rectangle(0,670,1280,44),Color.White);
        }
        if(!engine.IsPractice){

            host.DrawFlag(6,208,64,s.Tick/60f,blue:true);
            host.DrawFlag(1210,208,64,s.Tick/60f);
            bool open = ShopsOpen;
            if (open)
            {
                Center("shopOpen", new Vector2(39,588));
                Center("shopOpen", new Vector2(1240,588));
            }
            var tint = open ? Color.White : new Color(145,155,169);
            batch.Draw(art[PadConnected?"powerDoor1":"powerDoor0"],Door,tint);
            batch.Draw(art["hotDogCart"],new Rectangle(2,530,74,76),tint);
            if (open)
            {
                Center(PadConnected?"cartLT":"cartE",new Vector2(39,625),.5f);
            }
            else
            {
                Center("shopLock",new Vector2(39,625));
                Center("shopLock",new Vector2(1240,625));
            }
        }
        if(engine.IsPractice){
            Center(PadConnected?"trainingPad":"training",new Vector2(640,60));
            if(!PadConnected)Center("practiceKeys",new Vector2(640,93));
            Score(goals.ToString(),392);
            Score(saves.ToString(),705);
            Score(misses.ToString(),1030);
        }
        else if(engine.Duel){
            Center(secondConnected?"duoPads":"duoKeys",new Vector2(640,92));
            void Bars(int left,Color color,params float[] amounts){
                for(int j=0;j<5;j++)batch.Draw(art["bar"],new Rectangle(left+j*121,110,(int)(106*amounts[j]),6),color);
            }
            Bars(23,Color.Cyan,home.BonusReady(s.Tick)?1f:Math.Clamp((s.Tick-sprintAt)/(float)engine.Blue.DashCooldown,0,1),Math.Clamp((s.Tick-shotAt)/(float)engine.Blue.ShotCooldown,0,1),engine.SaveCharge,engine.DribbleCharge,engine.TackleCharge);
            var red=engine.Red;
            Bars(667,Color.Salmon,away.BonusReady(s.Tick)?1f:Math.Clamp((s.Tick-redSprint)/(float)red.DashCooldown,0,1),Math.Clamp((s.Tick-redShotAt)/(float)red.ShotCooldown,0,1),engine.SaveMeter(red),engine.DribbleMeter(red),engine.TackleMeter(red));
            if(engine.CanTackle(engine.RedPlayer)&&s.Ball.PossessorId is int carrier){
                var ready=engine.InRange(engine.RedPlayer,carrier);
                Center(ready?"ready":"range",Pos(s.Players.Single(p=>p.Id==engine.RedId).Position),radius*red.Reach/256f);
            }
            if(s.Tick-red.Tackle<15)Center("ready",Pos(s.EndsChanged?-red.Origin:red.Origin),radius*red.Reach/256f*(s.Tick-red.Tackle+1)/15);
        }
        else {
        Meter(0,home.BonusReady(s.Tick)?1f:Math.Clamp((s.Tick-sprintAt)/(float)engine.Blue.DashCooldown,0,1),Color.Cyan);
        Meter(1,Math.Clamp((s.Tick-shotAt)/(float)engine.Blue.ShotCooldown,0,1),Color.Orange);
        Meter(2,engine.SaveCharge,Color.LightGreen);
        Meter(3,engine.DribbleCharge,new Color(209,154,255));
        Meter(4,engine.TackleCharge,new Color(255,220,48));
        }
        if(engine.CanSuperTackle && s.Ball.PossessorId!=null){
            var ready=engine.InTackleRange(s.Ball.PossessorId.Value);
            Center(ready?"ready":"range",Pos(s.ActivePlayer.Position),radius*engine.Blue.Reach/256f);
        }
        if(s.Tick-engine.LastTackle<15){
            var origin=s.EndsChanged?-engine.TackleOrigin:engine.TackleOrigin;
            Center("ready",Pos(origin),radius*engine.Blue.Reach/256f*(s.Tick-engine.LastTackle+1)/15);
        }
        if(!engine.IsPractice){
        Score($"{s.HomeScore}-{s.AwayScore}",531);
        int sec=(int)s.ClockSeconds;
        Score($"{sec/60:00}:{sec%60:00}",853);
        }
        if(!engine.IsPractice)DrawRef(host,s);
        var taker=RestartPlayer(s);
        var targetId=engine.PassGuide?.Id;
        if(targetId is int receiver){
            var from=Pos(s.Ball.Position);
            var to=Pos(s.Players.Single(p=>p.Id==receiver).Position);
            float distance=Vector2.Distance(from,to);
            for(float step=22;step<distance-34;step+=18)
                Center("passDot",Vector2.Lerp(from,to,step/distance));
            Center("passRing",to);
        }
        var first = screen < 0 ? engine.SkillTarget(MatchEngine.TeamSkill.OneTwo)?.Id : null;
        var second = screen < 0 ? engine.SkillTarget(MatchEngine.TeamSkill.Switch)?.Id : null;
        foreach(var p in DrawOrder(s,taker)){
            var xy=Pos(p.Position);
            int id=p.Id,dir=Heading(angle[id]);
            var (sheet,rect)=CurrentSprite(p,taker,dir,phase[id],s.Tick);
            if(engine.OnYellow(id))
                CardIcon(host,(int)xy.X+12,(int)xy.Y-52,7,10,false);
            if(id==targetId)Center(PadConnected && !(engine.Duel && p.Team==TeamSide.Away && !secondConnected)?"padPass":"passKey",xy-new Vector2(0,67));
            if (id == first || id == second)
            {
                bool red = p.Team == TeamSide.Away;
                bool pad = red ? secondConnected : PadConnected;
                int x = id == targetId ? (pad ? 35 : 60) : 0;
                if (xy.X > 1190) x = -x;
                if (id == first) Center($"skillMate{(red?1:0)}{(pad?1:0)}0",xy+new Vector2(x,-67));
                if (id == second) Center($"skillMate{(red?1:0)}{(pad?1:0)}1",xy+new Vector2(x+(first==second?(xy.X>1190?-34:34):0),-67));
            }
            var pivot=rect.Width==76?new Vector2(38,61):new Vector2(30,57);
            var tex=art[sheet];
            if(id==engine.Dribbler)Center("dribble",xy,1+.07f*MathF.Sin(s.Tick*.25f));
            if(p.Role==PlayerRole.Goalkeeper && engine.Saving(p.Team==TeamSide.Home?engine.Blue:engine.Red))Center("shield",xy-new Vector2(0,20),1+.04f*MathF.Sin(s.Tick*.22f));
            if(id==engine.Sprinter||id==engine.Red.Sprint)for(int n=4;n>0;n--)
                batch.Draw(tex,xy-new Vector2(p.Velocity.X,p.Velocity.Y)*n*45,rect,new Color(65,255,255,120-22*n),0,pivot,1,SpriteEffects.None,0);
            if(id==s.ActivePlayerId)Center("mark",xy-new Vector2(0,33));
            if(id==engine.RedId)Center("redMark",xy-new Vector2(0,33));
            if(id==taker && id!=s.ActivePlayerId && id!=engine.RedId)
                batch.Draw(art["mark"],xy-new Vector2(26,7),new Rectangle(0,66,52,18),Color.White);
            batch.Draw(tex,xy,rect,new Color(255,255,255,38),0,new Vector2(pivot.X,rect.Height-pivot.Y),new Vector2(1,.43f),SpriteEffects.FlipVertically,0);
            batch.Draw(tex,xy,rect,Color.White,0,pivot,1,SpriteEffects.None,0);
        }
        if(fire){int i=0;foreach(var p in trail)
            batch.Draw(art["dot"],p,null,Color.Lerp(super?Color.Magenta:Color.OrangeRed,Color.Yellow,i/9f),0,new Vector2(20),(super?1.6f:1f)*(.12f+.06f*i++),SpriteEffects.None,0);}
        Center("ball",Pos(s.Ball.Position)-new Vector2(0,s.Ball.Height*26),.5f);
        if(CardVisible && screen<0)DrawDecision(host,s);
        else if(remaining>0)Center(cheer,StickerAt(s),.75f);
        if(s.Tick<helpUntil)Center(engine.Blue.Help?"blueOn":"blueOff",new Vector2(305,169));
        if(s.Tick<redHelpUntil)Center(engine.Red.Help?"redOn":"redOff",new Vector2(975,169));
        if(engine.IsPractice && screen==1)Center(PadConnected?"practicePausePad":"practicePause",new Vector2(640,360));
        else if(engine.Duel && screen==1)Center(!PadConnected?"reconnect":secondConnected?"twoGuide":"duoGuide",new Vector2(640,311));
        else if(PadConnected && screen==1)Center("padGuide",new Vector2(640,300),.5f);
        else if(PadConnected && screen==2)Center("padEnd",new Vector2(640,218),.83f);
        else if(screen>=0||s.LastEvent.Type==MatchEventType.HalfTime)Center("notice"+(screen>=0?screen:3),new Vector2(640,218),.83f);
        if(screen==1 && engine.Duel && PadConnected && !secondConnected)
        {
            Center("redControls",new Vector2(869,349));
        }
        if(screen==1){
            batch.Draw(art[PadConnected?"restPad":"restKey"],PauseRest,Color.White);
            batch.Draw(art[PadConnected?"exitPad":"exitKey"],ExitButton,Color.White);
        }
        if(screen<0 && !engine.IsPractice){
            DrawSkills(host,first,second);
            DrawLoadout(host);
            if(station)DrawStation(host);else DrawShop(host);
        }
        batch.End();

    }
    public MatchEngine Engine=>engine;
    }
    readonly Dictionary<string,Texture2D> art=new();
    SpriteBatch batch;
    void Meter(int i,float fraction, Color color){
        int x=128+i*256;
        Center((session.PadConnected?"padPower":"power")+i,new Vector2(x,94));
        batch.Draw(art["bar"],new Rectangle(x-105,111,(int)(210*fraction),5),color);
    }
    bool test=Environment.GetEnvironmentVariable("NEON_TEST")=="1";
    bool mouseDown;
    int frames;
    public Neon()
    {
        graphics=new(this){PreferredBackBufferWidth=960,PreferredBackBufferHeight=540,GraphicsProfile=GraphicsProfile.HiDef};
        SetScreen(!test);
        IsMouseVisible=true;
        IsFixedTimeStep=false;
        Window.Title="MEGA SOCCER  •  Lightning FC";
    }
    MatchEngine engine=>session.Engine;
    [StructLayout(LayoutKind.Sequential)]
    struct Size { public double Width,Height; }
    [StructLayout(LayoutKind.Sequential)]
    struct Bounds { public Size Origin,Extent; }
    const string CG="/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics";
    [DllImport(CG)] static extern uint CGMainDisplayID();
    [DllImport(CG)] static extern Size CGDisplayScreenSize(uint id);
    [DllImport(CG)] static extern Bounds CGDisplayBounds(uint id);
    static float ScreenRadius(double points,double mm)
    {
        double pixels=30*points/mm/.75;
        return pixels is >=50 and <=500 ? (float)pixels : 151f;
    }
    protected override void LoadContent()
    {
        if(OperatingSystem.IsMacOS()){
            var id=CGMainDisplayID();
            initialRadius=ScreenRadius(CGDisplayBounds(id).Extent.Width,CGDisplayScreenSize(id).Width);
        }
        batch=new(GraphicsDevice);
        foreach(var file in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory,"Art"),"*.png"))
            art[Path.GetFileNameWithoutExtension(file)]=Texture2D.FromFile(GraphicsDevice,file);
        clothEffect=new BasicEffect(GraphicsDevice){TextureEnabled=true,VertexColorEnabled=true,Texture=art["cover"]};
        Console.WriteLine("Ready");
    }
    protected override void Update(GameTime time)
    {
        var keys=Keyboard.GetState();
        var check=Environment.GetEnvironmentVariable("SAVE_CHECK");
        if(test && check!=null && check!="station" && check!="skills" && check!="pads" && check!="combine" && frames==25){
            var state=engine.State;
            foreach(var p in state.Players)p.HasPossession=false;
            var g=state.Players.Single(p=>p.Id==7);
            g.Position=new V(-18.6f,0);
            g.Velocity=V.Zero;
            state.LastTouchTeam=TeamSide.Away;
            state.Ball.PossessorId=null;
            state.Ball.ControlKind=default;
            state.Ball.Position=new V(-17.9f,1.25f);
            state.Ball.Velocity=new V(-.9f,0);
            state.Ball.Height=.5f;
            state.Ball.VerticalVelocity=0;
        }
        if(test)keys=frames==0?new(Keys.Enter):frames==1?new(Keys.Right,Keys.X):frames==16?new(Keys.Z,Keys.Right):new(Keys.Right);
        if (test && check=="combine")
        {
            keys=frames switch {
                0=>new(Keys.Enter), 2=>new(Keys.Q), 4=>new(Keys.Down),
                6 or 10 or 14 or 18=>new(Keys.X), 8=>new(Keys.Left), 12=>new(Keys.G),
                16=>new(Keys.Right), 55=>new(Keys.Q), _=>default
            };
        }
        if(test && check=="skills")keys=frames==0?new(Keys.Enter):default;
        if(test && check=="station" && frames==20){engine.State.IsBallOutOfPlay=true;engine.State.RestartTicksRemaining=engine.Tuning.RestartDelayTicks;keys=new(Keys.Q);}
        if(test && check=="on" && frames==25)keys=new(Keys.C);
        if(keys.IsKeyDown(Keys.Escape))Exit();
        bool tab=keys.IsKeyDown(Keys.Tab);
        if(IsActive && tab && !tabHeld){
            SetScreen(!graphics.IsFullScreen);
            graphics.ApplyChanges();
        }
        tabHeld=tab;
        var layout=Screen;
        session.radius=initialRadius*.75f/layout.Scale;
        var mouse=Mouse.GetState();
        bool down=mouse.LeftButton==ButtonState.Pressed;
        var click=down && !mouseDown ? layout.Map(mouse.X,mouse.Y) : null;
        bool startClick=click.HasValue;
        mouseDown=down;
        (GamePadState firstPad,GamePadState secondPad) = test ? default : PollTeams();
        if (test && check=="pads")
        {
            (firstPad,secondPad)=PollTeams();
            keys=default;
            if (frames==85)
            {
                Console.WriteLine($"Native={usingNative} Blue={firstPad.IsConnected} Red={secondPad.IsConnected}");
            }
        }
        float buttonX=firstPad.IsConnected?614:521;
        bool practiceClick=click is Point pt && pt.Y>=640 && Math.Abs(pt.X-buttonX)<155;
        session.PlayFrame(keys, test?1f/60:Math.Min(.05f,(float)time.ElapsedGameTime.TotalSeconds), IsActive||test,startClick,
            firstPad,
            secondPad,practiceClick,click);
        if(session.ExitRequested)Exit();
        if(test && check!=null && check!="station" && check!="skills" && check!="pads" && check!="combine" && frames==25) Console.WriteLine($"Shot test {check} caught={engine.State.Ball.PossessorId} super={engine.SuperCatchTick}");
        if(test && check=="pads")System.Threading.Thread.Sleep(15);
        if(test&&++frames==100)Exit();
    }
    static Vector2 Pos(V p)=>new(640+28*p.X,385+26*p.Y);
    void Center(string n,Vector2 p,float scale=1){
        var t=art[n];batch.Draw(t,p,null,Color.White,0,new Vector2(t.Width/2f,t.Height/2f),scale,SpriteEffects.None,0);
    }
    void Score(string value,int x){
        foreach(char ch in value){
            int ix="0123456789:-".IndexOf(ch);
            batch.Draw(art["digits"],new Vector2(x,3),new Rectangle(ix*35,0,35,60),Color.White);x+=35;
        }
    }
    protected override void Draw(GameTime time)
    {
        GraphicsDevice.Clear(new Color(4,8,25));
        session.Render(this,time);
        base.Draw(time);
        if(test && ((frames is 45 or 80 && Environment.GetEnvironmentVariable("SAVE_CHECK")=="combine") || (frames==45 && Environment.GetEnvironmentVariable("SAVE_CHECK") is "station" or "skills") || (frames==86 && Environment.GetEnvironmentVariable("SAVE_CHECK")=="pads"))){
            var pixels=new Color[960*540];
            GraphicsDevice.GetBackBufferData(pixels);
            using var shot=new Texture2D(GraphicsDevice,960,540);
            shot.SetData(pixels);
            using var output=File.Create(frames==80?"Combined.png":"Station.png");
            shot.SaveAsPng(output,960,540);
        }
    }
}

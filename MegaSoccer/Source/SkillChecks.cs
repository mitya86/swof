using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;
using Skill = Swof.Engine.MatchEngine.TeamSkill;
sealed partial class Neon
{
    private sealed partial class Session
    {
        public void SkillChecks()
        {
            void Check(bool ok,string msg){if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+msg);}
            void Frame(Keys k=Keys.None)=>PlayFrame(new KeyboardState(k),1f/60,true);
            Frame(Keys.Enter);Frame();
            var runner=engine.State.ActivePlayer;
            var start=runner.Position;
            var mate=engine.SkillTarget(Skill.OneTwo);
            Check(mate!=null && engine.SkillTarget(Skill.Switch)==null,"kickoff lights only one-two");
            Frame(Keys.D1);
            Check(engine.Returning && engine.State.ActivePlayer==mate,"first pass goes to partner");
            Check(Math.Abs(engine.State.Ball.Velocity.Length() - .85f*engine.Tuning.PassSpeedPerTick)<.0001f,"one-two first pass is 15% slower");
            bool Pace() => engine.State.Players.All(p=>engine.MovementScale(p)==(p==runner||p==mate?1f:.93f));
            Check(Pace(),"only players outside the passing pair move 7% slower");
            bool received=false, returning=false;
            for(int i=0;i<80;i++)
            {
                Frame();
                if(received && !returning && !engine.State.Ball.IsPossessed)
                {
                    returning=true;
                    Check(engine.Returning && Pace() && engine.State.Ball.Velocity.Length()<engine.Tuning.PassSpeedPerTick,"slowdown lasts through return pass");
                }
                received|=mate.HasPossession;
                if(received && runner.HasPossession)break;
            }
            Check(returning && engine.State.Players.All(p=>engine.MovementScale(p)==1),"normal pace after receiving return");
            Check(received && runner.HasPossession && runner.Position.X>start.X && !engine.Returning,"one-two returns to advancing passer");
            Reset();screen=0;last=default;
            Frame(Keys.Enter);Frame();Frame(Keys.D1);
            var blocker=engine.State.Players.Single(p=>p.Id==4);
            var ball=engine.State.Ball;
            blocker.Position=ball.Position+System.Numerics.Vector2.Normalize(ball.Velocity)*1.8f;
            blocker.Velocity=System.Numerics.Vector2.Zero;
            for(int i=0;i<12 && !ball.IsPossessed;i++)Frame();
            Check(ball.PossessorId==blocker.Id && !engine.Returning &&
                engine.State.Players.All(p=>engine.MovementScale(p)==1),"interception immediately ends slowdown");
            Reset(); screen=0; last=default;
            Frame(Keys.Enter); Frame();
            runner=engine.State.ActivePlayer;
            var field=engine.State.Players;
            runner.Position=new(-5,-5);
            engine.State.Ball.Position=runner.Position;
            var far=field.Single(p=>p.Id==3);
            far.Position=new(-5,5);
            var opponent=field.Single(p=>p.Id==4);
            var old=opponent.Position;
            opponent.Position=new(-5,0);
            Check(engine.SkillTarget(Skill.Switch)==null,"blocked switch stays dark");
            engine.RequestSkill(Skill.Switch,false);
            Check(runner.HasPossession,"unavailable skill does not kick");
            opponent.Position=old;
            Check(engine.SkillTarget(Skill.Switch)==far,"open opposite wing lights switch");
            PlayFrame(default,1f/60,true,click:SkillBox(Skill.Switch).Center);
            Check(engine.State.Players.All(p=>engine.MovementScale(p)==1),"switch does not slow anyone");
            Check(engine.State.ActivePlayer==far && !engine.Returning,"switch click transfers to far wing");
            for(int i=0;i<60 && engine.State.Ball.PossessorId==null;i++)Frame();
            Check(far.HasPossession,"far wing receives switch");
            Reset();screen=0;last=default;
            Frame(Keys.Enter);Frame();
            var stick=new GamePadState(Vector2.Zero,-Vector2.UnitX,0,0,0);
            PlayFrame(default,1f/60,true,pad:stick);
            Check(engine.Returning,"right stick left triggers one-two");
            engine.State.IsBallOutOfPlay=true;
            PlayFrame(default,1f/60,true,pad:stick);
            Check(!engine.Returning,"stoppage cancels return");
            Reset();screen=0;last=default;
            var pad=new GamePadState(Vector2.Zero,Vector2.Zero,0,0,0);
            void Duel(Keys k=Keys.None)=>PlayFrame(new KeyboardState(k),1f/60,true,pad:pad);
            PlayFrame(default,1f/60,true,pad:new GamePadState(Vector2.Zero,Vector2.Zero,0,0,Buttons.Y));
            engine.State.ClockSeconds=engine.Tuning.HalfLengthSeconds-.001f;
            Duel();
            for(int i=0;i<180 && engine.State.IsBallOutOfPlay;i++)Duel();
            var red=engine.RedPlayer;
            Check(engine.RedSkill && engine.SkillTarget(Skill.OneTwo)!=null,"red skill after halftime");
            Duel(Keys.D1);
            Check(engine.Returning,"keyboard can trigger red one-two");
            for(int i=0;i<80 && !red.HasPossession;i++)Duel();
            Check(red.HasPossession && engine.RedPlayer==red,"red controls original runner after return");
        }
    }
}

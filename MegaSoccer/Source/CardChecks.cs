using Microsoft.Xna.Framework.Input;
using Swof.Engine;
using V=System.Numerics.Vector2;
sealed partial class Neon
{
    private sealed partial class Session
    {
        public void CardChecks()
        {
            void Check(bool ok,string label){
                if(!ok)throw new Exception(label);
                Console.WriteLine("PASS "+label);
            }
            void Pad(Buttons b=0)=>PlayFrame(default,1f/60,true,false,new GamePadState(default(Microsoft.Xna.Framework.Vector2),default,0,0,b));
            Pad(Buttons.A);Pad();
            Check(PadConnected && screen<0 && !engine.Duel && !engine.IsPractice && engine.State.Players.Count==10,"one controller A starts solo");
            Pad(Buttons.DPadUp);Pad(Buttons.A);
            Check(engine.State.ActivePlayerId!=9,"one controller passes");
            for(int i=0;i<90;i++)Pad();
            Check(engine.State.Players.Any(p=>p.Team==TeamSide.Away && p.Velocity.Length()>0),"computer runs Red in solo");
            void Slide(int id,int victim,bool behind)
            {
                var st=engine.State;
                var player=st.Players.Single(p=>p.Id==id);
                var carrier=st.Players.Single(p=>p.Id==victim);
                foreach(var p in st.Players){
                    p.HasPossession=p.Id==victim;
                    p.Velocity=V.Zero;
                    if(p.Id==10)p.Position=new V(10,4); // keep the other forward out of the ball contest
                }
                player.Position=new V(-1.81f,0);player.Facing=Azimuth.East;
                carrier.Position=V.Zero;carrier.Facing=behind?Azimuth.East:Azimuth.West;
                st.Ball.Position=new V(behind?1.15f:-1.15f,0);
                st.Ball.PossessorId=victim;st.Ball.ControlKind=BallControlKind.Feet;
                st.LastTouchTeam=carrier.Team;
                engine.StepTick(PlayerControlFrame.ForPlayer(id,new PlayerInput(V.UnitX,true)));
            }
            engine=MatchEngine.CreateDefault();
            Slide(9,4,false);
            Check(engine.LastCard==null && !engine.State.IsBallOutOfPlay,"front tackle no card");
            foreach(bool blue in new[]{true,false}){
                engine=MatchEngine.CreateDefault();
                int id=blue?9:4, victim=blue?4:9;
                var original=engine.State.Players.Single(p=>p.Id==id);
                Slide(id,victim,true);
                Check(engine.OnYellow(id) && engine.LastCard is {Red:false} && engine.LastCard.Team==original.Team && engine.State.LastEvent.Restart==RestartKind.FreeKick,"yellow for slide from behind");
                for(int i=0;i<125;i++)engine.StepTick(PlayerInput.Empty);
                Check(!CardVisible && engine.OnYellow(id),"booking stays after banner");
                Check(engine.State.RestartTicksRemaining==55,"free kick still paused for shopping after card banner");
                for(int i=0;i<55;i++)engine.StepTick(PlayerInput.Empty);
                Check(!engine.State.IsBallOutOfPlay,"free kick live after three seconds");
                int taker=engine.State.Ball.PossessorId.Value;
                engine.StepTick(PlayerControlFrame.ForPlayer(taker,new PlayerInput(V.Zero,true)));
                engine.StepTick(PlayerControlFrame.ForPlayer(taker,PlayerInput.Empty));
                engine.StepTick(PlayerInput.Empty);
                Check(engine.State.RestartTakerId==null,"free kick played before next challenge");
                Slide(id,victim,true);
                var sub=engine.State.Players.Single(p=>p.Id==id);
                Check(engine.LastCard.Red && engine.LastCard.Shirt==original.ShirtNumber && !engine.OnYellow(id),"second yellow is red");
                Check(sub!=original && sub.ShirtNumber!=original.ShirtNumber && sub.Team==original.Team && engine.State.Players.Count==10,"substitute replaces sent-off player");
                var computer=Swof.Engine.AI.ComputerPlayerController.CreateDefault(engine.CurrentSnapshot);
                for(int i=0;i<180;i++)engine.StepTick(PlayerInput.Empty,computer);
                Check(engine.State.Tick>300,"match continues after red");
            }
            Reset();
            Check(engine.LastCard==null && !engine.OnYellow(9),"cards clear on rematch");
        }
    }
}

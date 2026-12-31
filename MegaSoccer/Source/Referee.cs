using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework;
using Swof.Engine;
sealed partial class Neon
{
    private sealed partial class Session
    {
        float refX,refSpeed,refStep;
        void MoveRef(MatchSnapshot game,float dt)
        {
            float distance=Math.Clamp(Pos(game.Ball.Position).X,110,1170)-refX;
            float target=Math.Clamp(distance*4,-285,285);
            refSpeed+=(target-refSpeed)*(1-MathF.Exp(-12*dt));
            refX=Math.Clamp(refX+refSpeed*dt,100,1180);
            refStep=(refStep+MathF.Abs(refSpeed)*dt*.38f)%24;
        }
        static bool Signal(MatchSnapshot game) =>
            game.IsBallOutOfPlay && game.LastEvent.Restart!=RestartKind.None;
        bool CardVisible => engine.LastCard is { } card && engine.State.Tick-card.Tick<115;
        static void CardIcon(Neon host,int x,int y,int w,int h,bool red)
        {
            var pixel=host.art["bar"];
            host.batch.Draw(pixel,new Rectangle(x-2,y-2,w+4,h+4),new Color(9,17,39));
            host.batch.Draw(pixel,new Rectangle(x,y,w,h),red?new Color(255,42,67):Color.Yellow);
        }
        void DrawDecision(Neon host,MatchSnapshot game)
        {
            var card=engine.LastCard;
            var point=StickerAt(game);
            point.Y=point.Y>400?597:182;
            host.Center((card.Red?"dismiss":"warn")+card.Team,point,.5f);
            int x=(int)point.X+69;
            foreach(char digit in card.Shirt.ToString()){
                host.batch.Draw(host.art["digits"],new Rectangle(x,(int)point.Y+2,14,24),
                    new Rectangle(35*(digit-'0'),0,35,60),Color.White);
                x+=14;
            }
        }
        void DrawRef(Neon host,MatchSnapshot game)
        {
            bool signal=Signal(game)||CardVisible;
            bool stand=signal || MathF.Abs(refSpeed)<12;
            int row=stand ? 2 : refSpeed>0 ? 0 : 1;
            int frame=stand ? (signal?1:0) : (int)refStep;
            var xy=new Vector2(refX,685);
            host.batch.Draw(host.art["bar"],new Rectangle((int)refX-12,685,24,2),Color.Gold);
            host.batch.Draw(host.art["ref"],xy,new Rectangle(frame*60,row*68,60,68),
                Color.White,0,new Vector2(30,57),.91f,SpriteEffects.None,0);
            if(CardVisible) CardIcon(host,(int)refX+9,627,12,17,engine.LastCard.Red);
        }
    }
}

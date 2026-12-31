using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
sealed partial class Neon
{
    private sealed partial class Session
    {
        sealed class Wallet
        {
            public readonly HashSet<int> PaidMixes = new();
            public int Spent, Snacks;
            public int DashLength=48;
            public long SprintStart=-1000;
            public bool BonusReady(long tick) => Snacks>0 && tick-SprintStart>=DashLength;
        }
        Wallet home,away;
        bool shopping,redBuyer,drinking;
        float eating;
        long yumUntil;
        bool ShopsOpen => screen < 0 && !engine.IsPractice && !engine.State.IsMatchOver && (!engine.Duel || engine.State.IsBallOutOfPlay);
        int Coins => 3+(redBuyer?engine.State.AwayScore-away.Spent:engine.State.HomeScore-home.Spent);
        void ResetStore()
        {
            home=new(); away=new();station=false;selected=0;
            shopping=redBuyer=drinking=false;
            eating=yumUntil=0;
        }
        bool StoreFrame(KeyboardState keys,KeyboardState redKeys,KeyboardState prior,Point? click,float dt)
        {
            bool Hit(int x,int y,int w,int h)=>click is Point p && new Rectangle(x,y,w,h).Contains(p);
            bool BluePress(Keys k)=>keys.IsKeyDown(k)&&!last.IsKeyDown(k);
            bool RedPress(Keys k)=>redKeys.IsKeyDown(k)&&!prior.IsKeyDown(k);
            bool Press(Keys k)=>redBuyer?RedPress(k):BluePress(k);
            if(eating>0) eating=Math.Max(0,eating-dt);
            else if(!shopping)
            {
                bool red=engine.Duel && RedPress(Keys.E);
                if(!red && !BluePress(Keys.E) && !Hit(2,530,74,116))return false;
                redBuyer=red;
                shopping=true;
            }
            else if(Press(Keys.P)||Press(Keys.Enter)||Hit(535,510,210,52)) shopping=false;
            else if(Coins>0)
            {
                bool juice=Press(Keys.X)||Hit(648,425,268,70);
                if(juice||Press(Keys.E)||Hit(364,425,268,70))
                {
                    var wallet=redBuyer?away:home;
                    wallet.Spent++;
                    drinking=juice;
                    if(juice)
                    {
                        engine.RechargePowers(redBuyer);
                        if(redBuyer)redSprint=redShotAt=-1000;
                        else sprintAt=shotAt=-1000;
                    }
                    else wallet.Snacks++;
                    eating=2.4f;
                    yumUntil=engine.State.Tick+100;
                    shopping=false;
                }
            }
            last=keys;
            suppressAction=keys.IsKeyDown(Keys.M);
            redSuppress=redKeys.IsKeyDown(Keys.M);
            return true;
        }
        void DrawShop(Neon host)
        {
            var b=host.batch;var art=host.art;
            if(!shopping && eating<=0)
            {
                if(engine.State.Tick<yumUntil)host.Center(drinking?"juice":"yum",new Vector2(640,158),.5f);
                return;
            }
            b.Draw(art["bar"],new Rectangle(0,0,1280,720),new Color(0,5,18,198));
            if(eating>0)
            {
                int frame=Math.Clamp((int)((2.4f-eating)*30),0,71);
                var src=new Rectangle(frame%9*240,frame/9*272,240,272);
                b.Draw(art[(redBuyer?"red":"")+(drinking?"sip":"bites")],new Rectangle(448,142,384,435),src,Color.White);
                if(frame>=51)host.Center(drinking?"juice":"yum",new Vector2(640,588),.5f);
                return;
            }
            var key=(redBuyer?secondConnected:PadConnected)?"LT":"E";
            host.Center("shop"+key+(Coins>0?"1":"0"),new Vector2(640,360),.5f);
            host.Center(redBuyer?"redWallet":"blueWallet",new Vector2(640,119),.5f);
            b.Draw(art["hotDogCart"],new Rectangle(361,188,162,166),Color.White);
            int x=745;
            foreach(char ch in Coins.ToString()){
                b.Draw(art["digits"],new Rectangle(x,250,19,32),new Rectangle((ch-'0')*35,0,35,60),Color.White);
                x+=19;
            }
        }
    }
}

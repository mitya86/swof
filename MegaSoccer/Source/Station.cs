using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;
sealed partial class Neon
{
    private sealed partial class Session
    {
        static readonly Rectangle Door = new(1202,530,76,116);
        static readonly Rectangle Play = new(1040,618,179,44);
        static Rectangle Card(int i) => new(211+i%3*341,172+i/3*89,325,78);
        bool station;
        int selected;
        MatchEngine.Powers Buyer => redBuyer ? engine.Red : engine.Blue;

        void Pick(int i)
        {
            var kit=Buyer;
            if(!kit.Owned[i])
            {
                if(Coins<=0)return;
                (redBuyer?away:home).Spent++;
                kit.Owned[i]=true;
            }
            if (kit.Linked(i/3))
            {
                // Buying a spare for the same button keeps existing mixes equipped.
                return;
            }
            ref var slot=ref kit.Equipped[i/3];
            int choice=i%3+1;
            slot=slot==choice ? 0 : choice;
        }

        bool StationFrame(KeyboardState blue,KeyboardState red,KeyboardState prior,Point? click)
        {
            if(shopping || eating>0)return false;
            bool Opens(KeyboardState now,KeyboardState old) =>
                (now.IsKeyDown(Keys.Q)&&old.IsKeyUp(Keys.Q)) || (now.IsKeyDown(Keys.G)&&old.IsKeyUp(Keys.G));
            if(!station)
            {
                bool guest=engine.Duel && Opens(red,prior);
                if(!guest && !Opens(blue,last) && !(click is Point p && Door.Contains(p)))return false;
                redBuyer=guest;
                combining=(guest?red:blue).IsKeyDown(Keys.G);
                ingredient=-1;
                station=true;
                selected=0;
            }
            else
            {
                bool Press(Keys k)=>(redBuyer?red:blue).IsKeyDown(k) && !(redBuyer?prior:last).IsKeyDown(k);
                if(Press(Keys.Q)||Press(Keys.Enter)||Press(Keys.P)||click is Point back && Play.Contains(back))station=false;
                else if(Press(Keys.G) || Press(Keys.B) || click is Point tab && CombineTab.Contains(tab))
                {
                    combining=!combining;
                    ingredient=-1;
                }
                else if(combining && (Press(Keys.U) || Press(Keys.M) || click is Point split && SplitButton.Contains(split)))
                {
                    Buyer.Split(selected);
                    ingredient=-1;
                }
                else if(click is Point point)
                {
                    for(int i=0;i<15;i++)if(Card(i).Contains(point)){selected=i;ChooseStationItem(i);break;}
                }
                else if(Press(Keys.Up))selected=(selected+12)%15;
                else if(Press(Keys.Down))selected=(selected+3)%15;
                else if(Press(Keys.Left))selected=selected/3*3+(selected+2)%3;
                else if(Press(Keys.Right))selected=selected/3*3+(selected+1)%3;
                else if(Press(Keys.X))ChooseStationItem(selected);
            }
            last=blue;
            suppressAction=blue.IsKeyDown(Keys.M);
            redSuppress=red.IsKeyDown(Keys.M);
            return true;
        }

        void DrawLoadout(Neon host)
        {
            void Row(MatchEngine.Powers kit,bool pad,int left)
            {
                for(int i=0;i<5;i++){
                    if (kit.Linked(i))
                    {
                        int x=engine.Duel?left+121*i:128+256*i;
                        float scale=engine.Duel?.5f:1f;
                        var center=new Vector2(x,engine.Duel?90:93);
                        host.Center($"mixRow{(pad?1:0)}{i}",center,scale);
                        int index=0;
                        for(int n=0;n<kit.Mixes.Count;n++)
                        {
                            if(!kit.Mixes[n].Uses(i)) continue;
                            host.Center("mixTag"+(n+1),center+new Vector2(-27+53*index,0)*scale,scale);
                            index++;
                        }
                        continue;
                    }
                    int choice=kit.Equipped[i];
                    if(choice==0)continue;
                    string name=$"slot{(pad?1:0)}{(engine.Duel?1:0)}{3*i+choice-1}";
                    host.Center(name,new Vector2(engine.Duel?left+121*i:128+256*i,engine.Duel?90:93));
                }
            }
            Row(engine.Blue,PadConnected,76);
            if(engine.Duel)Row(engine.Red,secondConnected,720);
        }
        void DrawStation(Neon host)
        {
            var b=host.batch;
            b.Draw(host.art["bar"],new Rectangle(0,0,1280,720),new Color(0,5,18,193));
            bool pad=redBuyer?secondConnected:PadConnected;
            host.Center((combining?"combine":"station")+(pad?"1":"0"),new Vector2(640,360));
            if (combining) host.Center("hint"+CombineHint(),new Vector2(640,142));
            host.Center(redBuyer?"buyer1":"buyer0",new Vector2(755,94));
            int x=1158;
            foreach(char ch in Coins.ToString()){
                b.Draw(host.art["digits"],new Rectangle(x,77,19,32),new Rectangle((ch-'0')*35,0,35,60),Color.White);
                x+=19;
            }
            for(int i=0;i<15;i++){
                var r=Card(i);
                if(i==selected)host.Center("selection",r.Center.ToVector2());
                b.Draw(host.art["ability"+i],r,combining && !Buyer.Owned[i] ? new Color(125,133,150) : Color.White);
                string cost=combining?CombineBadge(i):Buyer.MixNumber(i)>0?"mix"+Buyer.MixNumber(i):Buyer.Has(i)?"on":Buyer.Owned[i]?"own":Coins>0?"buy":"empty";
                host.Center("cost"+cost,new Vector2(r.Right-52,r.Top+24));
            }
        }
    }
}

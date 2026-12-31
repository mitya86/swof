using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Swof.Engine;
sealed partial class Neon
{
    private sealed partial class Session
    {
        [Flags]
        enum PowerAction { Z=1, X=2, C=4, V=8, B=16 }
        static readonly Keys[] PowerKeys = [Keys.Z,Keys.X,Keys.C,Keys.V,Keys.B];

        static PowerAction PowerButtons(MatchEngine.Powers kit, KeyboardState keys, KeyboardState old, bool starting)
        {
            PowerAction result = 0;
            for (int row=0;row<PowerKeys.Length;row++)
            {
                Keys key = PowerKeys[row];
                if (keys.IsKeyUp(key) || old.IsKeyDown(key) || (starting && key==Keys.B)) continue;
                result |= (PowerAction)kit.Actions(row);
            }
            return result;
        }

        static readonly Rectangle CombineTab = new(760,618,260,44);
        static readonly Rectangle SplitButton = new(541,618,198,44);
        bool combining;
        int ingredient = -1;
        Wallet Purse => redBuyer ? away : home;
        int Members(int id) => Buyer.Group(id).Members;
        bool SameGroup(int id) => ingredient >= 0 && Buyer.Group(ingredient).Includes(id);
        int Recipe(int id) => Members(ingredient) | Members(id);

        void ChooseStationItem(int id)
        {
            if (!combining)
            {
                Pick(id);
                return;
            }
            if (!Buyer.Owned[id]) return;
            if (ingredient<0 || SameGroup(id))
            {
                ingredient = ingredient<0 ? id : -1;
                return;
            }
            var pair = Recipe(id);
            bool paid = Purse.PaidMixes.Contains(pair);
            if (!paid && Coins<1) return;
            if (!Buyer.Combine(ingredient,id)) return;
            if (Purse.PaidMixes.Add(pair)) Purse.Spent++;
            ingredient=-1;
        }

        string CombineBadge(int id)
        {
            if (!Buyer.Owned[id]) return "locked";
            if (SameGroup(id)) return "first";
            int number = Buyer.MixNumber(id);
            if (ingredient>=0)
            {
                string price = Purse.PaidMixes.Contains(Recipe(id)) ? "own" : Coins>0 ? "buy" : "empty";
                return number==0 ? price : price+number;
            }
            return number==0 ? "pick" : "mix"+number;
        }

        string CombineHint()
        {
            if (Buyer.Owned.Count(x=>x)<2) return "need";
            if (ingredient>=0) return "next";
            return Buyer.Mixes.Count switch
            {
                0 => "start",
                1 => "ready",
                _ => "more"
            };
        }
    }
}

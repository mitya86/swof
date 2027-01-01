using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
sealed partial class Neon
{
    static (Vector2 pos,float height,float alpha,float tilt) FloatZ(float u)
    {
        float swell=MathF.Sin(u*MathF.PI*2);
        var pos=new Vector2(485+285*u+4*swell,468-238*u);
        float a=MathHelper.SmoothStep(0,1,Math.Min(u,1-u)*5);
        return (pos,30+52*u,a,.058f*swell);
    }
    void DrawSleep(double seconds)
    {
        for(int i=0;i<4;i++){
            float u=(float)((seconds/8.5+i/4d)%1);
            var (pos,height,alpha,tilt)=FloatZ(u);
            var tex=art["sleepZ"];
            batch.Draw(tex,pos,null,new Color(1f,1f,1f,alpha),tilt,new Vector2(tex.Width,tex.Height)*.5f,
                height/tex.Height,SpriteEffects.None,0);
        }
    }
    static void SleepChecks()
    {
        for(int i=0;i<=360;i++){
            float u=i/360f;
            var z=FloatZ(u);
            if(z.pos.X-z.height<410 || z.pos.X+z.height>870 ||
                z.pos.Y-.57f*z.height<172 || z.pos.Y+.57f*z.height>506 ||
                i>0 && z.pos.Y>=FloatZ((i-1)/360f).pos.Y)
                throw new Exception("Z path");
        }
        if(FloatZ(0).alpha!=0 || FloatZ(1).alpha!=0 || FloatZ(.5f).alpha!=1)
            throw new Exception("Z fade");
        Console.WriteLine("PASS Zs rise inside the panel and fade at both ends");
    }
}

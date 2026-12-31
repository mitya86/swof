using Microsoft.Xna.Framework;
sealed partial class Neon
{
    // Sample the drawing directly. Keep the hoist still and let the free end ripple.
    static int Ripple(float t,float u,int height) =>
        (int)MathF.Round(height*.056f*u*MathF.Sin(7*u-3.4f*t));
    void DrawFlag(int x,int y,int width,float t,bool blue=false)
    {
        int h=width*3/4, stem=width/24;
        var flag=art[blue?"lightningFlag":"racersFlag"];
        var pixel=art["bar"];
        // The original Lightning artwork includes a white margin around the blue trim.
        int insetX=blue?flag.Width*15/100:0, insetY=blue?flag.Height*3/100:0;
        int span=flag.Width-2*insetX;
        int pole=blue?x+width:x-stem;
        batch.Draw(pixel,new Rectangle(pole,y-6,stem+2,h*3/2+8),new Color(21,26,51));
        batch.Draw(pixel,new Rectangle(pole+1,y-5,stem,h*3/2+6),new Color(185,204,234));
        batch.Draw(pixel,new Rectangle(pole-1,y-8,stem+4,6),Color.Gold);
        for(int dx=0;dx<width;dx+=2){
            float u=(float)(blue?width-dx-2:dx)/width;
            int left=dx*span/width, right=(dx+2)*span/width;
            int dy=Ripple(t,u,h);
            float light=.945f+.055f*MathF.Cos(7*u-3.4f*t);
            var strip=new Rectangle(x+dx,y+dy,2,h);
            batch.Draw(pixel,strip,blue?Color.Blue:new Color(241,17,32));
            batch.Draw(flag,strip,
                new Rectangle(insetX+left,insetY,right-left,flag.Height-2*insetY),new Color(light,light,light,1f));
        }
    }
}

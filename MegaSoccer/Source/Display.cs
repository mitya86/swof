using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

sealed partial class Neon
{
    bool tabHeld;
    float initialRadius=151;

    void SetScreen(bool full)
    {
        var mode=GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;
        graphics.HardwareModeSwitch=false;
        graphics.PreferredBackBufferWidth=full ? mode.Width : 960;
        graphics.PreferredBackBufferHeight=full ? mode.Height : 540;
        graphics.IsFullScreen=full;
    }

    readonly record struct Layout(float Scale,float X,float Y)
    {
        public static Layout Fit(int width,int height)
        {
            float scale=Math.Min(Math.Max(1,width)/1280f,Math.Max(1,height)/720f);
            return new(scale,(width-1280*scale)/2,(height-720*scale)/2);
        }
        public Matrix Transform => Matrix.CreateScale(Scale)*Matrix.CreateTranslation(X,Y,0);
        public Point? Map(int x,int y)
        {
            float u=(x-X)/Scale,v=(y-Y)/Scale;
            return u>=0 && v>=0 && u<1280 && v<720 ? new Point((int)u,(int)v) : null;
        }
    }
    Layout Screen => Layout.Fit(GraphicsDevice.Viewport.Width,GraphicsDevice.Viewport.Height);

    static void DisplayChecks()
    {
        foreach(var (w,h) in new[]{(960,540),(1440,900),(1920,1080),(2560,1080),(1512,982),(2880,1800)}){
            var fit=Layout.Fit(w,h);
            if(fit.X < -.001f || fit.Y < -.001f || fit.Map(w/2,h/2)!=new Point(640,360))
                throw new Exception("Screen fit");
            foreach(var point in new[]{new Point(40,560),new Point(720,460),new Point(521,680),new Point(980,680)}){
                var p=Vector2.Transform(point.ToVector2(),fit.Transform);
                if(fit.Map((int)p.X,(int)p.Y) is not Point q || Math.Abs(point.X-q.X)>1 || Math.Abs(point.Y-q.Y)>1)
                    throw new Exception("Screen click");
            }
            if((fit.X>1 || fit.Y>1) && fit.Map(0,0)!=null)throw new Exception("Border click");
            Console.WriteLine($"PASS {w}x{h} screen and controls");
        }
    }
}

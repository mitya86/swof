using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
sealed partial class Neon
{
    // Trace the four seams on the original cover. Coordinates are local to
    // the two 352 x 288 regions. Both cloth grids start at the pole.
    sealed class TitleFlag
    {
        const int U=48,V=24;
        readonly VertexPositionColorTexture[] mesh=new VertexPositionColorTexture[(U+1)*(V+1)];
        readonly short[] triangles=new short[U*V*6];
        readonly bool blue;
        readonly Vector2[] cloth=new Vector2[(U+1)*(V+1)];
        static Vector2 Along(Vector2[] edge,float t){
            float x=t*(edge.Length-1);
            int k=Math.Min((int)x,edge.Length-2);
            return Vector2.Lerp(edge[k],edge[k+1],x-k);
        }
        public TitleFlag(bool lightning){
            blue=lightning;
            Vector2[] top=blue?
                [new(332,27),new(304,37),new(270,46),new(237,54),new(203,59),new(166,66),new(127,72),new(94,84),new(64,96)]:
                [new(80,64),new(110,76),new(139,94),new(170,99),new(193,113),new(226,114),new(257,129),new(291,134),new(320,145)];
            Vector2[] bottom=blue?
                [new(306,225),new(272,230),new(238,232),new(201,238),new(169,240),new(134,245),new(101,247),new(66,249),new(34,248)]:
                [new(42,238),new(75,236),new(116,246),new(155,241),new(193,254),new(221,252),new(250,247),new(278,250),new(299,260)];
            Vector2[] pole=blue?
                [top[0],new(325,76),new(319,126),new(314,177),bottom[0]]:
                [top[0],new(76,110),new(61,153),new(55,193),bottom[0]];
            Vector2[] fly=blue?
                [top[8],new(58,118),new(51,151),new(53,175),new(51,197),new(42,222),bottom[8]]:
                [top[8],new(312,162),new(308,179),new(308,192),new(304,218),new(298,246),bottom[8]];
            int n=0;
            for(int j=0;j<=V;j++)for(int i=0;i<=U;i++){
                float u=(float)i/U,v=(float)j/V;
                var a=Along(pole,v)-Vector2.Lerp(top[0],bottom[0],v);
                var b=Along(fly,v)-Vector2.Lerp(top[8],bottom[8],v);
                int k=j*(U+1)+i;
                var p=Vector2.Lerp(Along(top,u),Along(bottom,u),v)+Vector2.Lerp(a,b,u)+new Vector2(blue?1360:0,192);
                cloth[k]=p;
                mesh[k].TextureCoordinate=new Vector2(p.X/1774,p.Y/887);
                if(i==U||j==V)continue;
                triangles[n++]=(short)k;triangles[n++]=(short)(k+1);triangles[n++]=(short)(k+U+1);
                triangles[n++]=(short)(k+1);triangles[n++]=(short)(k+U+2);triangles[n++]=(short)(k+U+1);
            }
        }
        public void Wave(float time){
            float sign=blue?-1:1;
            float phase=time*(blue?3.1f:3.55f)+(blue?1.7f:0);
            for(int j=0;j<=V;j++)for(int i=0;i<=U;i++){
                int k=j*(U+1)+i;
                float u=(float)i/U,v=(float)j/V;
                float angle=9*u-phase+1.35f*v;
                float gust=MathF.Sin(angle)+.22f*MathF.Sin(2*angle+.8f*v);
                float depth=u*gust;
                // Keep the loose seams over the printed cloth, with the
                // shorter lower hem on the left clear of the player's boot.
                float vertical=(blue?10:8)*depth+u*(2*v-1)*(blue?14:11);
                if(!blue && v>.6f)vertical*=1-.7f*(v-.6f)/.4f;
                float horizontal=sign*u*(10+5*MathF.Sin(phase-2*u)+3*MathF.Cos(angle));
                var p=cloth[k]+new Vector2(horizontal,vertical);
                float shade=1-u*(.105f+.085f*MathF.Cos(angle)+.02f*MathF.Sin(2*angle));
                mesh[k].Position=new Vector3(p,0);
                mesh[k].Color=new Color(shade,shade,shade,1f);
            }
        }
        public void Draw(GraphicsDevice device){
            device.DrawUserIndexedPrimitives(PrimitiveType.TriangleList,mesh,0,mesh.Length,triangles,0,triangles.Length/3);
        }
        public void Check(){
            bool flutter=false;
            for(int t=0;t<180;t++){
                Wave(t/30f);
                for(int k=0;k<mesh.Length;k++){
                    var p=mesh[k].Position;
                    if(k%(U+1)==0 && p!=new Vector3(cloth[k],0))throw new Exception("Flag pole moved");
                    if(k%(U+1)==U && Math.Abs(p.Y-cloth[k].Y)>12)flutter=true;
                }
                for(int k=0;k<triangles.Length;k+=3){
                    var p=mesh[triangles[k]].Position;
                    var cross=Vector3.Cross(mesh[triangles[k+1]].Position-p,mesh[triangles[k+2]].Position-p);
                    if(cross.Z*(blue?-1:1)<=0)throw new Exception("Inverted flag triangle");
                }
            }
            if(!flutter)throw new Exception("Stationary flag");
            Console.WriteLine("PASS waving flag with fixed pole "+(blue?"Lightning":"Racers"));
        }
    }
    readonly TitleFlag racers=new(false),lightning=new(true);
    BasicEffect clothEffect;
    void DrawTitleFlags(float time){
        var layout=Screen;
        var view=GraphicsDevice.Viewport;
        clothEffect.World=Matrix.CreateScale(1280f/1774f,640f/887f,1)*layout.Transform;
        clothEffect.Projection=Matrix.CreateOrthographicOffCenter(0,view.Width,view.Height,0,-1,1);
        GraphicsDevice.RasterizerState=RasterizerState.CullNone;
        GraphicsDevice.DepthStencilState=DepthStencilState.None;
        GraphicsDevice.SamplerStates[0]=SamplerState.LinearClamp;
        racers.Wave(time);
        lightning.Wave(time);
        foreach(var pass in clothEffect.CurrentTechnique.Passes){
            pass.Apply();
            racers.Draw(GraphicsDevice);
            lightning.Draw(GraphicsDevice);
        }
    }
}

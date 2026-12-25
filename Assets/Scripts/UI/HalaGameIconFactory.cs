using UnityEngine;
using HalaManopoly.Foundation;

namespace HalaManopoly.UI
{
    /// <summary>Creates reusable, non-AI game artwork sprites at runtime.</summary>
    public static class HalaGameIconFactory
    {
        private const int N = 256;
        private static Sprite plate;
        public static Sprite CirclePlate()
        {
            if (plate != null) return plate;
            Texture2D t = NewTexture();
            for(int y=0;y<N;y++) for(int x=0;x<N;x++)
            {
                float d=Vector2.Distance(new Vector2(x,y),new Vector2(127.5f,127.5f));
                Color c=d<116?new Color(.075f,.068f,.06f,1):d<124?new Color(.78f,.57f,.27f,1):Color.clear;
                t.SetPixel(x,y,c);
            }
            t.Apply(); plate=Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),100); return plate;
        }
        public static Sprite Create(HalaGameId id)
        {
            Texture2D t=NewTexture();
            Color gold=new Color(.83f,.64f,.32f), ivory=new Color(.94f,.90f,.81f), orange=new Color(.55f,.25f,.12f);
            FillCircle(t,128,128,111,new Color(.12f,.105f,.09f));
            Ring(t,128,128,112,7,gold);
            if(id==HalaGameId.Manopoly)
            {
                FillRect(t,53,53,203,203,new Color(.17f,.15f,.13f));
                FillRect(t,61,61,195,195,gold);
                FillRect(t,70,70,186,186,new Color(.14f,.13f,.12f));
                for(int i=0;i<4;i++)
                {
                    FillRect(t,77+i*29,77,99+i*29,99,i%2==0?orange:gold);
                    FillRect(t,77+i*29,161,99+i*29,183,i%2==0?gold:orange);
                }
                FillRect(t,98,100,158,158,ivory);
                FillRect(t,104,106,152,152,new Color(.15f,.14f,.12f));
            }
            else if(id==HalaGameId.Domino)
            {
                FillRoundRect(t,91,38,165,218,ivory,13);
                FillRect(t,98,126,158,130,new Color(.2f,.18f,.16f));
                Pip(t,111,174); Pip(t,145,174); Pip(t,128,128); Pip(t,111,82); Pip(t,145,82);
            }
            else if(id==HalaGameId.Chess)
            {
                FillRect(t,72,52,184,75,gold);
                FillRect(t,91,75,165,91,ivory);
                FillRect(t,105,91,151,153,ivory);
                FillCircle(t,128,177,34,ivory);
                FillCircle(t,128,177,16,gold);
                FillRect(t,86,46,170,54,gold);
            }
            else
            {
                FillRoundRect(t,48,73,208,183,new Color(.25f,.17f,.12f),18);
                FillRoundRect(t,66,91,122,147,ivory,8);
                FillRoundRect(t,136,109,192,165,ivory,8);
                Pip(t,94,119); Pip(t,94,137); Pip(t,150,123); Pip(t,178,151);
            }
            t.Apply();
            return Sprite.Create(t,new Rect(0,0,N,N),new Vector2(.5f,.5f),100);
        }
        private static Texture2D NewTexture(){var t=new Texture2D(N,N,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Bilinear;return t;}
        private static void Pixel(Texture2D t,int x,int y,Color c){if(x>=0&&x<N&&y>=0&&y<N)t.SetPixel(x,y,c);}
        private static void FillRect(Texture2D t,int x0,int y0,int x1,int y1,Color c){for(int y=y0;y<=y1;y++)for(int x=x0;x<=x1;x++)Pixel(t,x,y,c);}
        private static void FillCircle(Texture2D t,int cx,int cy,int r,Color c){int rr=r*r;for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++)if(x*x+y*y<=rr)Pixel(t,cx+x,cy+y,c);}
        private static void Ring(Texture2D t,int cx,int cy,int r,int w,Color c){for(int y=-r;y<=r;y++)for(int x=-r;x<=r;x++){int d=x*x+y*y;if(d<=r*r&&d>=(r-w)*(r-w))Pixel(t,cx+x,cy+y,c);}}
        private static void Pip(Texture2D t,int x,int y){FillCircle(t,x,y,8,new Color(.15f,.14f,.12f));}
        private static void FillRoundRect(Texture2D t,int x0,int y0,int x1,int y1,Color c,int r){FillRect(t,x0+r,y0,x1-r,y1,c);FillRect(t,x0,y0+r,x1,y1-r,c);FillCircle(t,x0+r,y0+r,r,c);FillCircle(t,x1-r,y0+r,r,c);FillCircle(t,x0+r,y1-r,r,c);FillCircle(t,x1-r,y1-r,r,c);}
    }
}
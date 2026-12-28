using RetroRpg.Core.Game;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

internal static partial class RegionalDay
{
    internal static void WeatherLayer(Graphics g,UiImages images,string key,GameSession s,int t)=>
        WeatherArt.Draw(g,images,new(0,0,800,700),s.Weather.Town(key),t);

    // Küçük hareketler tezgâhın kendi koordinatlarında çizilir.
    internal static void Gesture(Graphics g,string key,int x,int y,int t,int start)
    {
        int lift=(int)(6*Math.Sin(t*.21));
        int beat=t%24;
        const int gold=0xffd277,white=0xf9eed1,iron=0x38252a;
        void Line(int color,int a,int b,int c,int d,int w=2)
        {
            using var pen=new Pen(Color.FromArgb(255,Color.FromArgb(color)),w);
            g.DrawLine(pen,x+a,y+b,x+c,y+d);
        }
        void Mark(int color,int a,int b,int w,int h)=>Box(g,color,x+a,y+b,w,h);
        switch(key)
        {
            case "windmill":
                Line(iron,-13,-5,1,-9-Math.Abs(lift)*2,3);
                Mark(0x75849f,-4,-14-Math.Abs(lift)*2,10,7);
                if(Math.Abs(lift)<3)for(int i=-2;i<=2;i++)Mark(gold,i*5,-13-i*i,2,3);
                break;
            case "citadel":
                Mark(0x962733,-12,-6,25,9);
                Line(gold,-12,-7,11,-7);
                Mark(white,lift,-11,3,7);
                break;
            case "birch":
                Line(0xffcd86,-8,0,6,-13+lift);
                Mark(0xf6d68d,4,-17+lift,6,6);
                Mark(0xe4b67c,beat-7,beat/2,3,2);
                break;
            case "amber":
                Line(0xfdaa56,-9,-3,8,-3,5);
                Mark(white,lift,-7,2,7);
                Mark(white,lift-2,-5,6,2);
                break;
            case "roots":
                for(int i=0;i<7;i++)Mark(i%2==0?0xc38643:gold,i*4-15,(int)(4*Math.Sin(i+t*.2)),5,4);
                break;
            case "reeds":
                Mark(0x87ceeb,lift-6,-10,11,5);
                Mark(0x488ea4,lift+5,-11,4,7);
                Mark(iron,lift-5,-9,2,2);
                break;
            case "port":
                Mark(white,-9,-9,17,12);
                Line(iron,lift,-5,lift+7,-17);
                Mark(0xb13621,3,-2,4,4);
                break;
            case "salt":
                Line(iron,0,-13,0,2);
                Line(gold,-12,-12+lift/2,12,-12-lift/2);
                for(int i=-1;i<=1;i+=2)Mark(white,i*11-4,-9-i*lift/2,8,4);
                break;
            case "slate":
                Line(iron,0,1,lift,-17,4);
                Mark(0xc44832,lift-3,-20,7,6);
                break;
            case "ash":
                Mark(0xf4dec1,-9,-6,18,8);
                for(int i=0;i<4;i++)Mark(i%2==0?0x29bca4:0xd64b1b,i*4-7,-9+lift/3,3,4);
                break;
            case "glacier":
                Line(0x744120,-12,-16,lift*2,12,3);
                Mark(0xc18a46,lift*2-5,10,12,6);
                for(int i=0;i<5;i++)Mark(white,lift*2+i*3,14-(i+beat)%7,2,2);
                break;
            case "frost":
                for(int i=0;i<3;i++)Mark(i==2?0xd4c4a4:0x92867e,i*2-8,5-i*6-(i==2?Math.Abs(lift):0),18-i*4,5);
                break;
            case "lantern":
                int dx=(int)(29*Math.Sin(t*.067)),dy=lift-28;
                Mark(gold,dx-5,dy,11,5);
                Line(0xe6a751,dx,dy,dx-9,dy+lift);
                Line(0xfbea9c,dx,dy,dx+8,dy+lift);
                break;
            case "weir":
                for(int i=-2;i<=2;i++)Line(0xc78d46,i*4,2,i*5,-12);
                Line(gold,-12,lift-6,11,lift-6);
                break;
            case "coral":
                Line(0xe9cc94,-11,-10,11,5);
                for(int i=0;i<=beat/8;i++)Mark(0x925436,i*6-7,i*4-8,5,5);
                break;
            case "bay":
                Mark(0xa6a7a5,-9,-6,19,10);
                Line(iron,lift,-13,lift-4,-3);
                Mark(white,lift-4,-4,3,2);
                break;
            case "aqueduct":
                Mark(0x965c42,-10,-11,20,7);
                Mark(0x96edff,3,beat-4,3,4);
                Line(0x71cee6,3-beat/3,19,3+beat/3,19);
                break;
        }
    }
}

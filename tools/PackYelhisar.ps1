# Dış fonu temizle, yerel çizimlerde pozlar arasında ayak ve kemer noktalarını hizala.
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Console,System.Drawing.Common,System.Drawing.Primitives,System.Private.Windows.Core,System.Private.Windows.GdiPlus -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
public static class ForgeArt {
 static Bitmap Read(string name,int bottom){
  using var src=new Bitmap("qa/yelhisar/acting/"+name+".png");
  var b=new Bitmap(320,416);
  for(int y=0;y<bottom;y++)
  for(int x=0;x<320;x++){
   var c=src.GetPixel(x,y);
   if(c.R>c.G+35 && c.B>c.G+25 && c.R>70 && c.B>c.R*.29)continue;
   if(y>bottom-14 && c.R>c.G*2 && c.B>c.G*2)continue;
   b.SetPixel(x,y,c);
  }
  return b;
 }
 static void Piece(Graphics g,Bitmap b,int x,int y,int w,int h,int dx,int dy,int dw,int dh){
  g.DrawImage(b,new Rectangle(dx,dy,dw,dh),x,y,w,h,GraphicsUnit.Pixel);
 }
 public static void Make(string name){
  string path="assets/final-production-v6/settlements/life/";
  if(name=="anvil"){
    using var metal=new Bitmap(path+"windmill-bench.png");
    for(int x=0;x<metal.Width;x++)for(int y=0;y<metal.Height;y++){
      if(y<52 || (x>=90 && x<126 && y<80-x*16/100))metal.SetPixel(x,y,Color.Transparent);
      else if(x>=92 && x<=118 && y<=72)metal.SetPixel(x,y,metal.GetPixel(x-27,y+4));
    }
    metal.Save(path+"forge-anvil.png",ImageFormat.Png);
    return;
  }
  if(name=="hammer"){
    using var h=Read("toran-angry",341);
    using var head=h.Clone(new Rectangle(83,218,27,36),PixelFormat.Format32bppArgb);
    head.Save(path+"forge-hammer.png",ImageFormat.Png);
    return;
  }
  bool smith=name.StartsWith("toran");
  using var b=new Bitmap(320,416);
  using var g=Graphics.FromImage(b);
  g.InterpolationMode=InterpolationMode.NearestNeighbor;
  g.PixelOffsetMode=PixelOffsetMode.Half;
  if(smith){
   using var body=Read("toran-angry",341);
   if(name=="toran-point"){
    using var arm=Read(name,340);
    Piece(g,arm,187,144,102,57,195,147,102,57);
    for(int y=152;y<253;y++)for(int x=204;x<244;x++)if(x>204+Math.Max(0,200-y)/10)body.SetPixel(x,y,Color.Transparent);
   }
   if(name=="toran-rest"){
    using var head=Read("toran-worry",340);
    for(int y=60;y<126;y++)for(int x=143;x<213;x++)body.SetPixel(x,y,Color.Transparent);
    Piece(g,head,143,75,60,55,146,69,62,62);
   }
   g.DrawImageUnscaled(body,0,0);
  } else {
   using var legs=Read("varesh-halt",379);
   Piece(g,legs,0,181,320,198,0,181,320,198);
   if(name=="varesh-halt")Piece(g,legs,0,0,320,181,0,0,320,181);
   else if(name=="varesh-plead"){
    using var upper=Read(name,378);
    Piece(g,upper,0,0,320,202,5,-11,296,193);
   } else {
    using var upper=Read("varesh-talk",371);
    Piece(g,upper,0,0,320,194,10,-6,292,188);
    Piece(g,upper,92,194,54,63,94,182,49,61);
   }
  }
  using var output=new Bitmap(160,208);
  using var d=Graphics.FromImage(output);
  d.InterpolationMode=InterpolationMode.NearestNeighbor;
  d.PixelOffsetMode=PixelOffsetMode.Half;
  d.DrawImage(b,new Rectangle(0,0,160,208),0,0,320,416,GraphicsUnit.Pixel);
  output.Save("assets/final-production-v6/settlements/life/forge-"+name+".png",ImageFormat.Png);
 }
}
"@
foreach($pose in 'anvil','hammer','toran-point','toran-rest','toran-angry','varesh-halt','varesh-plead','varesh-talk'){[ForgeArt]::Make($pose)}

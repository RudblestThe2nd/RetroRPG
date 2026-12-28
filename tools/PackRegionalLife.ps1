param([string]$Source="qa/region-life",[string]$Filter="*")
$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Console,System.Drawing.Common,System.Drawing.Primitives,System.Private.Windows.Core,System.Private.Windows.GdiPlus -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
public static class RegionalPack {
 static bool Key(Color c)=> c.R>125 && c.R>c.G+68 && c.B>c.G+37 && c.B>c.R*.29;
 public static void Pack(string src,string dest,string name,int[] cuts,int target){
  using var b=new Bitmap(src);
  int end=b.Height;
  bool room=name.EndsWith("-room") || name.EndsWith("-square"), walk=name.EndsWith("-local");
  // Dış silueti kenardan tara. Kapalı deliklerde yalnız fonla aynı tondaki pikselleri ayıkla.
  bool[,] bg=new bool[b.Width,b.Height];
  if(!room){
   var key=b.GetPixel(0,0);
   int[] queue=new int[b.Width*b.Height];
   int head=0,tail=0;
   void Visit(int x,int y){
    if(x<0||x>=b.Width||y<0||y>=b.Height||bg[x,y])return;
    if(!Key(b.GetPixel(x,y)))return;
    bg[x,y]=true;queue[tail++]=x+y*b.Width;
   }
   for(int x=0;x<b.Width;x++){Visit(x,0);Visit(x,b.Height-1);}
   for(int y=0;y<b.Height;y++){Visit(0,y);Visit(b.Width-1,y);}
   while(head<tail){
    int i=queue[head++],x=i%b.Width,y=i/b.Width;
    Visit(x-1,y);Visit(x+1,y);Visit(x,y-1);Visit(x,y+1);
   }
   for(int y=0;y<b.Height;y++)for(int x=0;x<b.Width;x++){
    if(bg[x,y])continue;
    var c=b.GetPixel(x,y);
    // Kapalı yapıların içinde fon bulunmaz. Diz üstündeki kırmızı kumaşı koru.
    if(name=="salt-house" || name=="lantern-house" ||
       ((name=="citadel-local" || name=="weir-local" || name=="ash-local") && y<b.Height*.77))continue;
    if(Key(c)&&Math.Abs(c.R-key.R)+Math.Abs(c.G-key.G)+Math.Abs(c.B-key.B)<50)Visit(x,y);
   }
   while(head<tail){
    int i=queue[head++],x=i%b.Width,y=i/b.Width;
    Visit(x-1,y);Visit(x+1,y);Visit(x,y-1);Visit(x,y+1);
   }
  }
  for(int z=0;z<cuts.Length-1;z++){
   int a=cuts[z], e=Math.Min(b.Width,cuts[z+1]),l=e,r=0,t=b.Height,d=0;
   if(room){
    l=0;r=e-1;t=0;d=b.Height-1;
    if(name=="windmill-square" && !src.Contains("alt-")){l=74;r=438;t=51;d=397;}
    if(name=="amber-room"){l=131;r=444;t=150;d=359;}
    if(name=="lantern-square" && src.Contains("fix-alt-")){l=98;r=413;d=275;}
   }
   else for(int y=0;y<end;y++)
   for(int x=a;x<e;x++){
    if(bg[x,y])continue;
    l=Math.Min(x,l);r=Math.Max(x,r);t=Math.Min(t,y);d=Math.Max(d,y);
   }

   if(walk){
    // Basılı yatay taban çizgisini ayakların altından al.
    int bottom=d;
    for(int y=bottom;y>t+(bottom-t)*.90;y--){
     int count=0;
     for(int x=l;x<=r;x++)if(!bg[x,y])count++;
     if(count>(r-l)*.86)d=y-1;
    }
    l=e;r=0;
    for(int y=t;y<=d;y++)for(int x=0;x<e;x++){
     if(bg[x,y])continue;
     l=Math.Min(x,l);r=Math.Max(x,r);
    }
   }
   if(l>=r||t>=d)throw new Exception(name+" missing frame "+z+$" bounds {l},{r},{t},{d}");
   int w=walk?(int)Math.Round(target*(r-l+1.0)/(d-t+1)):target;
   int h=room?(name.EndsWith("-room")?267:350):walk?target:(int)Math.Round(target*(d-t+1.0)/(r-l+1));
   using var result=new Bitmap(w,h,PixelFormat.Format32bppArgb);
   for(int y=0;y<h;y++)
   for(int x=0;x<w;x++){
    int rr=0,gg=0,bb=0,n=0;
    for(int j=0;j<3;j++)
    for(int i=0;i<3;i++){
     int sx=l+(int)((x+(i+.5)/3)*(r-l+1)/w),sy=t+(int)((y+(j+.5)/3)*(d-t+1)/h);
     if(bg[sx,sy])continue;
     var c=b.GetPixel(sx,sy);
     n++;rr+=c.R;gg+=c.G;bb+=c.B;
    }
    result.SetPixel(x,y,n>=5 ? Color.FromArgb(255,rr/n,gg/n,bb/n) : Color.FromArgb(0,0,0,0));
   }
   var file=System.IO.Path.Combine(dest,name+".png");
   result.Save(file,ImageFormat.Png);
   Console.WriteLine(name+" "+z+" "+w+"x"+h+" ["+l+","+r+"]");
  }
 }
}
"@
$dest=New-Item -ItemType Directory -Force assets/final-production-v6/settlements/life
foreach($file in Get-ChildItem $Source -Filter "$Filter.png"){
 $name=$file.BaseName
 if($name.StartsWith('fix-') -or $name.StartsWith('alt2-')){continue}
 if($name -notmatch '(-room|-square|-local|-house|-bench)$|^prop-'){continue}
 if($name.EndsWith('-square')){
   $other=Join-Path $Source ('alt-'+$name.Replace('-square','')+'.png')
   if(Test-Path $other){$file=Get-Item $other}
 }
 $fixed=Join-Path $Source ('fix-'+$file.Name)
 if(Test-Path $fixed){$file=Get-Item $fixed}
 $last=Join-Path $Source ('alt2-'+$name+'.png')
 if(Test-Path $last){$file=Get-Item $last}
 $size=if($name.EndsWith('-room') -or $name.EndsWith('-square')){400}elseif($name.EndsWith('-local')){152}elseif($name.StartsWith('prop-')){80}else{164}
 [RegionalPack]::Pack($file.FullName,$dest.FullName,$name,@(0,4096),$size)
}

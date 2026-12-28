param([string]$Source="qa/gf-life",[string]$Filter="*")
$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Console,System.Drawing.Common,System.Drawing.Primitives,System.Private.Windows.Core,System.Private.Windows.GdiPlus -TypeDefinition @"
using System;
using System.Drawing;
using System.Drawing.Imaging;
public static class VillageLifePack {
 static bool Key(Color c)=> c.R>118 && c.R>c.G+38 && c.B>c.G+23 && c.B>c.R*.29;
 public static void Pack(string src,string dest,string name,int[] cuts,int target){
  using var b=new Bitmap(src);
  int end=name=="weaver"?236:b.Height;
  bool room=name.StartsWith("room"), walk=cuts.Length>2;
  for(int z=0;z<cuts.Length-1;z++){
   int a=cuts[z], e=Math.Min(b.Width,cuts[z+1]),l=e,r=0,t=b.Height,d=0;
   if(room){l=0;r=e-1;t=0;d=b.Height-1;}
   else for(int y=0;y<end;y++)
   for(int x=a;x<e;x++){
    var c=b.GetPixel(x,y);
    if(Key(c))continue;
    l=Math.Min(x,l);r=Math.Max(x,r);t=Math.Min(t,y);d=Math.Max(d,y);
   }
   if(l>=r||t>=d)throw new Exception(name+" missing frame "+z);
   int w=walk?(int)Math.Round(target*(r-l+1.0)/(d-t+1)):target;
   int h=walk?target:(int)Math.Round(target*(d-t+1.0)/(r-l+1));
   using var result=new Bitmap(w,h,PixelFormat.Format32bppArgb);
   for(int y=0;y<h;y++)
   for(int x=0;x<w;x++){
    int rr=0,gg=0,bb=0,n=0;
    for(int j=0;j<3;j++)
    for(int i=0;i<3;i++){
     var c=b.GetPixel(l+(int)((x+(i+.5)/3)*(r-l+1)/w),t+(int)((y+(j+.5)/3)*(d-t+1)/h));
     if(!room && Key(c))continue;
     n++;rr+=c.R;gg+=c.G;bb+=c.B;
    }
    result.SetPixel(x,y,n>=5 ? Color.FromArgb(255,rr/n,gg/n,bb/n) : Color.FromArgb(0,0,0,0));
   }
   var file=System.IO.Path.Combine(dest,name+(walk?"-"+z:"")+".png");
   result.Save(file,ImageFormat.Png);
   Console.WriteLine(name+" "+z+" "+w+"x"+h+" ["+l+","+r+"]");
  }
 }
}
"@
$dest=New-Item -ItemType Directory -Force assets/final-production-v6/settlements/greenford/life
$frames=@{}
foreach($file in Get-ChildItem $Source -Filter "$Filter.png"){
 $name=$file.BaseName
 if($name -in "builder","home2","home4","room5"){continue}
 if($name -match '^(home[24]|room5)b$'){$name=$name.TrimEnd('b')}
 $cuts=0,208,416,624,832
 $size=48
 if($frames.ContainsKey($name)){$cuts=$frames[$name]}
 if($name -match '^(home|room|resident|pot|stall|poor|mason|smith)'){
   $cuts=0,4096
   $size=if($name.StartsWith('room')){400}elseif($name.StartsWith('resident')){145}elseif($name.StartsWith('home')){112}else{80}
 }
 [VillageLifePack]::Pack($file.FullName,$dest.FullName,$name,$cuts,$size)
}

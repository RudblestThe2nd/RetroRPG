param([string]$Source="qa/gf-local-v1")
$ErrorActionPreference="Stop"
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing.Common,System.Drawing.Primitives,System.Private.Windows.Core,System.Private.Windows.GdiPlus -TypeDefinition @"
using System;
using System.Drawing;
public static class VillageSprite {
 public static void Pack(string src,string dest,int w){
  using var raw=new Bitmap(src);
  using var b=new Bitmap(raw.Width,raw.Height,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
  using(var g=Graphics.FromImage(b))g.DrawImageUnscaled(raw,0,0);
  int l=b.Width,r=0,t=b.Height,d=0;
  for(int y=0;y<b.Height;y++)
  for(int x=0;x<b.Width;x++){
    var c=b.GetPixel(x,y);
    if(c.R>c.G+35 && c.B>c.G+24 && c.B>c.R*.29) {b.SetPixel(x,y,Color.Transparent);continue;}
    if(c.B>c.G+10 && c.R>c.G+18)b.SetPixel(x,y,Color.FromArgb(c.G,c.G,c.G));
    l=Math.Min(l,x);r=Math.Max(r,x);t=Math.Min(t,y);d=Math.Max(d,y);
  }
  if(l<2||t<2||r>=b.Width-2||d>=b.Height-2)throw new Exception("Check edges: "+src);
  int h=(int)Math.Round(w*(d-t+1.0)/(r-l+1));
  using var outp=new Bitmap(w,h,System.Drawing.Imaging.PixelFormat.Format32bppArgb);
  for(int y=0;y<h;y++)
  for(int x=0;x<w;x++){
    int rr=0,gg=0,bb=0,n=0;
    for(int j=0;j<3;j++)
    for(int i=0;i<3;i++){
     var c=b.GetPixel(l+(int)((x+(i+.5)/3)*(r-l+1)/w),t+(int)((y+(j+.5)/3)*(d-t+1)/h));
     if(c.A==0)continue;
     n++;rr+=c.R;gg+=c.G;bb+=c.B;
    }
    outp.SetPixel(x,y,n>=5 ? Color.FromArgb(255,rr/n,gg/n,bb/n) : Color.FromArgb(0,0,0,0));
  }
  outp.Save(dest,System.Drawing.Imaging.ImageFormat.Png);
  using var check=new Bitmap(dest);
  if(check.GetPixel(0,0).A!=0) throw new Exception("Alpha: "+dest);
 }
}
"@
$dest=New-Item -ItemType Directory -Force assets/final-production-v6/settlements/greenford
foreach($file in Get-ChildItem $Source -Filter '*.png'){
 if($file.BaseName -notmatch '^(base|tent|frame|wagon)2?$'){continue}
 $size=if($file.BaseName.StartsWith("wagon")){54}else{100}
 [VillageSprite]::Pack($file.FullName,(Join-Path $dest.FullName $file.Name),$size)
 $file.Name
}

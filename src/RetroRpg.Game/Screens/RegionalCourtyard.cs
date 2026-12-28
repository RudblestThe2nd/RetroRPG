using RetroRpg.Core.World;
using static RetroRpg.Game.Screens.GreenfordArt;

namespace RetroRpg.Game.Screens;

internal sealed partial class RegionalScreen
{
    private bool _courtyard;
    private SettlementState? _state;
    private Point[] _porterPath=[],_childPath=[];
    private RegionalCraft Craft=>RegionalCraft.All[_plan.Key];
    private string WorkFlag=>"craft:"+_plan.Key;
    private string? Made=>Session.Story.Flags.GetValueOrDefault(WorkFlag);
    private bool Evacuated=>RegionalLife.Evacuated(_plan.Key,Session);
    protected override bool HasCourtyard=>!_roadside && RegionalCraft.All.ContainsKey(_plan.Key);
    private Image? Art(string kind)=>kind=="house" && _plan==SettlementDrawings.RootsCamp
        ? Images.Get("assets/final-production-v6/settlements/greenford/tent2.png") : Images.Get(RegionalLife.Root+_plan.Key+"-"+kind+".png");
    // Ayak noktaları gerçek avlu zemininde. Özellikle rıhtım ve kar siperini açık bırak.
    private (int X,int Bottom,int Size,int TableX) YardLayout=>_plan.Key switch
    {
        "citadel"  =>(539,427,320,233),
        "windmill" =>(577,514,271,243),
        "birch"    =>(203,478,284,602),
        "amber"    =>(220,548,291,592),
        "roots"    =>(483,491,345,193),
        "reeds"    =>(206,568,249,623),
        "port"     =>(546,491,281,163),
        "salt"     =>(475,455,317,147),
        "slate"    =>(258,536,272,596),
        "lantern"  =>(552,557,248,203),
        "ash"      =>(549,496,328,202),
        "glacier"  =>(236,567,261,615),
        "frost"    =>(355,559,262,632),
        "weir"     =>(231,523,291,606),
        "coral"    =>(220,566,245,608),
        "bay"      =>(578,435,310,242),
        "aqueduct" =>(541,510,313,221),
        _=>throw new InvalidOperationException(_plan.Key)
    };
    private Rectangle House
    {
        get
        {
            var (x,bottom,size,_)=YardLayout;
            var img=Art("house");
            if(img==null) return new(x-size/2,bottom-size,size,size);
            float scale=size/(float)Math.Max(img.Width,img.Height);
            int w=(int)(img.Width*scale),h=(int)(img.Height*scale);
            return new(x-w/2,bottom-h,w,h);
        }
    }
    private Rectangle Stall=>new(YardLayout.TableX-55,461,110,96);
    private Point Hearth=>new((YardLayout.X+YardLayout.TableX)/2,535);

    public override void HandleKey(Keys key)
    {
        if(InDispute){base.HandleKey(key);return;}
        if(key==Keys.K && !Approaching && (!InMenu || _panel=="yard") && _openLocal!=null){_openLocal();return;}
        if(_panel==ForgePanel){base.HandleKey(key);return;}
        if(key==Keys.K && !Approaching && _plan.Key=="windmill" && _voices!=null && (!InMenu || _panel=="yard"))
        {
            OpenForge();
            return;
        }
        if(key==Keys.G && HasCourtyard && !Approaching)
        {
            if(!InMenu) NextHour();
            else if(_courtyard && _panel=="yard") WaitAtYard(1);
            return;
        }
        if (key==Keys.B && !Approaching && HasCourtyard && (!InMenu || _courtyard))
        {
            if(_courtyard) ShowVillage(); else OpenCourtyard();
            return;
        }
        base.HandleKey(key);
    }

    protected override void Back()
    {
        if(_panel==ForgePanel){CloseForge();return;}
        if (_courtyard && _panel!="yard") OpenCourtyard();
        else base.Back();
    }

    private void OpenCourtyard()
    {
        ResetTargets();
        _courtyard=true;
        _panel="yard";
        _state=Session.Living.Settlement(_plan.Key);
        // Usta öndeki yolda, taşıyıcı ocakla tezgâh arasında, çocuk kapının önünde.
        int side=Math.Sign(YardLayout.TableX-YardLayout.X);
        _porterPath=[new(Hearth.X+side*36,589),new(YardLayout.TableX-side*38,602)];
        _childPath=[new(YardLayout.X,576),new(Hearth.X-side*57,555)];
        _text=Evacuated ? "Avlu boşaltıldı. Aileler yüksek yamaçta bekliyor." :
            Night ? "Kepenkler kapalı. Sabah altıda yeniden açılır." :
            RegionalDay.Shift(_plan.Key,Session).Activity.TrimEnd('.')+". Usta için Halk menüsüne bak.";
        if(!Evacuated)
        {
            if(!Night)
                Silhouette(Art("house"),House,Craft.Title,()=>Workshop(false),"İçeri gir ve tezgâha bak.");
            Silhouette(StallImage(),Stall,"Pazar yeri",()=>YardNote(false),"Tezgâhı incele.");
            var p=Hearth;
            Target(new(p.X-54,p.Y-98,108,98),"Ortak ocak",()=>YardNote(true),"Ocak başındaki izleri incele.");
        }
        Target(new(32,721,213,55),"MEYDAN · B",ShowVillage,menu:true);
        if(!Evacuated)
            Target(new(267,721,266,55),Night?"SABAHA KADAR":"GECEYİ BEKLE",WaitAtYard,menu:true);
        Target(new(653,25,120,36),"G +1 Saat",()=>WaitAtYard(1),menu:true);
        Target(new(555,721,213,55),"HALK",()=>Host.ShowResidents(_plan.Key),menu:true);
        PreparePair();
        Invalidate();
    }

    private void WaitAtYard()=>WaitAtYard((Night?6:18)-Session.Hour);
    private void WaitAtYard(int duration)
    {
        Session.AdvanceHours(duration>0?duration:duration+24);
        Session.Living.Tick(_plan.Key);
        Host.Autosave();
        OpenCourtyard();
    }

    private void YardNote(bool hearth)
    {
        _text=hearth ? _state!.Morale switch
        {
            >=60=>"Avluda türküler söyleniyor. Kazanın dibinde bir kepçelik pay bırakmışlar.",
            <40=>"Külün üstünde tek bir tas izi var. Kimse ateşi beslememiş.",
            _=>"Kazanın yanında duran tahta kaşıklar bir sonraki sofrayı bekliyor."
        } : Night?"Tezgâh gece için örtülmüş." : _state!.Prosperity switch
        {
            >=60=>"İlk tezgâha sığmayan mallar için bir sergi daha açılmış.",
            <40=>"Boş kasalar ters çevrilmiş. Esnaf erkenden toplamış.",
            _=>"Sandıkların yarısı boşalmış. Satıcı akşam hesabını çıkarıyor."
        };
        Invalidate();
    }

    private void Workshop(bool justMade)
    {
        ResetTargets();
        _panel="craft";
        justMade|=Session.Story.Flags.GetValueOrDefault(WorkFlag+":day")==Session.Day.ToString();
        _text=Made switch
        {
            "first"=>justMade?Craft.FirstResult:Craft.FirstMemory,
            "second"=>justMade?Craft.SecondResult:Craft.SecondMemory,
            _=>Craft.Detail
        };
        if(Made==null)
        {
            Target(new(32,716,260,55),Craft.First,()=>Make("first"),menu:true);
            Target(new(300,716,260,55),Craft.Second,()=>Make("second"),menu:true);
        }
        Target(new(568,716,200,55),"AVLUYA DÖN",OpenCourtyard,menu:true);
        Invalidate();
    }

    private void Make(string decision)
    {
        if(Made!=null) return;
        Session.Story.SetFlag(WorkFlag,decision);
        Session.Story.SetFlag(WorkFlag+":day",Session.Day.ToString());
        Host.Autosave();
        Workshop(true);
    }

    private Image? StallImage()=>Night ? Images.Get(VillageLife.Root+"poor.png") : Art("bench");

    // Konturun kenarları PNG'nin dolu piksellerinden bir kez hesaplanır.
    private void Silhouette(Image? image,Rectangle rect,string label,Action enter,string hint)
    {
        if(image is not Bitmap b) return;
        float scale=Math.Min(rect.Width/(float)b.Width,rect.Height/(float)b.Height);
        int w=(int)(b.Width*scale),h=(int)(b.Height*scale);
        var area=new Rectangle(rect.X+(rect.Width-w)/2,rect.Y+(rect.Height-h)/2,w,h);
        List<Point> left=[],right=[];
        for(int y=0;y<b.Height;y+=2)
        {
            int l=0,r=b.Width-1;
            while(l<=r && b.GetPixel(l,y).A<128) l++;
            while(r>=l && b.GetPixel(r,y).A<128) r--;
            if(l>r) continue;
            left.Add(new(area.X+(int)(l*scale),area.Y+(int)(y*scale)));
            right.Add(new(area.X+(int)((r+1)*scale),area.Y+(int)(y*scale)));
        }
        right.Reverse();
        var button=Target(area,label,enter,hint,outline:[..left,..right]);
        button.HitTest=p=>area.Contains(p) && b.GetPixel((p.X-area.X)*b.Width/w,(p.Y-area.Y)*b.Height/h).A>=128;
    }

    private static void DrawProp(Graphics g,Image? image,Rectangle rect)
    {
        if(image==null) return;
        float scale=Math.Min(rect.Width/(float)image.Width,rect.Height/(float)image.Height);
        int radius=(int)(image.Width*scale*.43f);
        int baseY=rect.Y+rect.Height/2+(int)(image.Height*scale*.37f);
        using var brush=new SolidBrush(Color.FromArgb(78,30,12,25));
        g.FillEllipse(brush,rect.X+rect.Width/2-radius,baseY-radius/6,2*radius,radius/3);
        UiTheme.DrawImageFit(g,image,rect);
    }

    private void DrawCourtyard(Graphics g)
    {
        int t=PreviewTick??(int)(Environment.TickCount64/50%10000000);
        if(_panel=="craft")
        {
            UiTheme.DrawImage(g,Art("room"),new(0,0,800,534));

            DrawProp(g,Art("bench"),new(239,290,322,239));
            UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,529,800,271));
            UiTheme.DrawTextCentered(g,Craft.Title,UiTheme.Heading,UiTheme.Gold,new(32,548,736,42));
            UiTheme.DrawWrappedFit(g,_text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(43,602,714,102));
            return;
        }
        UiTheme.DrawImage(g,SeasonArt.Place(Images,RegionalLife.Root+_plan.Key+"-square.png",Session),new(0,0,800,700));
        var state=_state!;
        if(!Evacuated)
        {
            DrawProp(g,Art("house"),House);
            DrawProp(g,StallImage(),Stall);
            if(!Night && state.Prosperity>=60)
                UiTheme.DrawImageFit(g,Images.Get(VillageLife.Root+"stall.png",mirror:true),
                    new(YardLayout.TableX+(YardLayout.X>YardLayout.TableX?-117:38),437,83,78));
            if(!Night)
            {
                if(!PairActive)VillageLife.Walk(g,Images,_porterPath,t+15,RegionalDay.Neighbour(_plan.Key),RegionalLife.Height(_plan.Key)*5/4,1.25);
                if(state.Population>=65) VillageLife.Walk(g,Images,_childPath,t+272,"child",38,1.6);
                var shift=RegionalDay.Shift(_plan.Key,Session);
                if(!PairActive && !RegionalDay.Outside(_plan.Key,shift) && shift.Place is "blacksmith" or "08-07" or "06-03" or "05-09" or "07-12" or "06-13" or "08-09" or "05-06")
                {
                    int x=YardLayout.TableX;
                    VillageLife.At(g,Images,x-54,556,false,_plan.Key+"-local",RegionalLife.Height(_plan.Key)*3/2,0);
                    RegionalDay.Gesture(g,_plan.Key,x-28,513,t,shift.From);
                }
            }
        }
        if(Night) Box(g,0x071130,0,0,800,700,143);
        if(!Evacuated)
        {
            if(Night)
            {
                Glow(g,House.X+House.Width/2,House.Bottom-70,72);
                if(state.Security>=50) VillageLife.Walk(g,Images,YardPath,t,"gf-watch-local",57,1.4);
            }
            if(state.Morale>=40) VillageLife.Fire(g,Images,Hearth.X,Hearth.Y,t);
            else UiTheme.DrawImageFit(g,Images.Get(VillageLife.Root+"pot.png"),new(Hearth.X-35,Hearth.Y-65,70,65));
        }
        if(PairActive)DrawPair(g,true);
        RegionalArt.Particles(g,_plan,t,Night);
        RegionalDay.WeatherLayer(g,Images,_plan.Key,Session,t);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(10,9,780,68));
        UiTheme.DrawTextCentered(g,$"{Place}  ·  {Craft.Title}  ·  {Session.Hour:00}.00",UiTheme.Body,UiTheme.Gold,new(27,23,620,38));
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,622,800,178));
        if(_voices==null)
            UiTheme.DrawWrappedFit(g,Hint(_text),UiTheme.Body,UiTheme.Small,UiTheme.Text,new(42,642,716,71));
        else UiTheme.DrawTextCentered(g,Hint(_text),UiTheme.Small,UiTheme.Text,new(32,680,736,32));
    }

    internal Point WorkshopEntrance=>new(House.X+House.Width/2,House.Y+House.Height/2);

    private static readonly Point[] YardPath=[new(92,608),new(245,603),new(417,611),new(694,605)];
}

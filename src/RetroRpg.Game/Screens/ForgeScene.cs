using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class RegionalScreen
{
    const string ForgePanel="forge-dispute";
    private record Beat(bool Smith,string Pose,string Text);
    private Beat[] _beats=[];
    private int _beat;
    private long _since;
    private YelSpeech? _forgeVoice;
    private string _choice="";
    private bool _recall;
    private PixelButton? _continue;
    internal int? ForgeMs;
    internal YelSpeech? ForgeSpeech=>_forgeVoice;
    internal string ForgeStage=>_choice;
    private void OfferDispute()
    {
        if(_plan.Key!="windmill" || _voices==null)return;
        Target(_courtyard?new(276,631,248,48):new(270,610,260,48),
            Session.News.DisputeResult==""?"TARTIŞMA · K":"ÜÇÜNCÜ VURUŞ · K",OpenForge,menu:true);
    }

    private void OpenForge()
    {
        _panel=ForgePanel;
        _voices?.Dispose();
        _voices=null;
        ResetTargets();
        _actors.Clear();
        _recall=Session.News.DisputeResult!="";
        if(_recall){Resolution();return;}
        string known=StreetTalk.Condition(Session,"windmill",Master);
        string first=known switch
        {
            "first"=>"Bu tay deri avuçluğunu yedi, şimdi de ocağıma girdi. Tut şunu, Varesh!",
            "second"=>"Tayı mırıldanıp sakinleştiriyorsun ama her vuruşumda yine kaçıyor. Ben nasıl çalışacağım?",
            _=>"Varesh! Bu tayı neden yine örsün yanından geçiriyorsun? Bak, çekiçten korkuyor."
        };
        Speak("start",new(true,"point",first),
            new(false,"halt","Yuları çekmedim usta! Sen çekici indirince şahlandı."));
    }

    private void Speak(string choice,params Beat[] beats)
    {
        _choice=choice;
        _beats=beats;
        _beat=-1;
        NextBeat();
    }

    private void NextBeat()
    {
        _forgeVoice?.Dispose();
        var line=_beats[++_beat];
        _forgeVoice=line.Pose=="strike"?new(Host):new(Host,line.Smith?Master:Helper,line.Text);
        _since=Environment.TickCount64;
        _forgeVoice.Play();
        ResetTargets();
        int n=0;
        void Option(string caption,Action run)
        {
            var b=Target(new(70,605+58*n++,660,49),caption,run,menu:true);
            if(line.Pose=="strike")_continue=b;
        }
        if(_beat<_beats.Length-1)Option("DEVAM",()=>
        {
            if(line.Pose!="strike" || (ForgeMs??Environment.TickCount64-_since)>=2850)NextBeat();
        });
        else if(_choice=="start")
        {
            Option(Session.News.HeardRattle?"Zinciri göster":"Dinle",Session.News.HeardRattle?()=>Decide("chain"):Listen);
            Option("Araya gir",Intervene);
            Option("Uzaklaş",()=>Decide("leave"));
        }
        else if(_choice=="listen")
        {
            if(Session.News.ListenAtForge())Host.Autosave();
            Option("Zinciri göster",()=>Decide("chain"));
            Option("Araya gir",Intervene);
            Option("Uzaklaş",()=>Decide("leave"));
        }
        else if(_choice=="side")
        {
            Option("Toran haklı. Tayı öteki yoldan götür.",()=>Decide("toran"));
            Option("Varesh haklı. Tay geçerken dur, usta.",()=>Decide("varesh"));
            if(Session.Living.CanPressureDispute("windmill"))
                Option("Tehdit et veya dinle",()=>Speak("pressure",new Beat(false,"plead","Ne yapacaksın? Güç kullanınca tayın korkusu geçer mi?")));
            else Option("Önce ikisini de dinle",Listen);
        }
        else if(_choice=="pressure")
        {
            Option("Toran · "+Session.Living.Contest(Master).Label,()=>CompanionObjectionScreen.Ask(Host,Session,Conscience.Threat,()=>ForceForge(false)));
            Option("Varesh · "+Session.Living.Contest(Helper).Label,()=>CompanionObjectionScreen.Ask(Host,Session,Conscience.Threat,()=>ForceForge(true)));
            Option("Önce ikisini de dinle",Listen);
        }
        else if(_choice=="forced")
        {
            Option("DEVAM",()=>{if(Session.News.DisputeResult!="")Resolution();else Intervene();});
        }
        else Option(_courtyard?"AVLUYA DÖN":"MEYDANA DÖN",CloseForge);
        FocusTarget(0);
        Invalidate();
    }

    private void ForceForge(bool a)
    {
        var r=Session.Living.PressureDispute("windmill",a,new RetroRpg.Core.Combat.DiceRoller());
        if(r==null)return;
        Host.Autosave();
        Speak("forced",new Beat(!a,r.Passed?"plead":"angry",
            $"[Zar {r.Die.RawValue} · Gereken {r.Check.Minimum}+] "+
            (r.Passed?"Peki. Dediğin olsun.":"Tehdidine boyun eğmem.")));
    }

    private void Listen()=>Speak("listen",
        new(false,"talk","Üç kere vur, usta. Bu kez yuları ben tutacağım."),
        new(true,"strike","Son vuruştan sonra örsün dibindeki zincir taşa çarpıyor. Tay o anda irkiliyor."),
        new(false,"plead","İlk ikisinde kulakları bile oynamadı. Şimdi bak, nasıl gerildi."),
        new(true,"rest","Üçüne de aynı kuvvetle vurdum. Sen bir şey duydun mu?"));

    private void Intervene()=>Speak("side",
        new Beat(true,"point","Bütün gün yol gözleyemem. Sen söyle, hangimiz duracak?"));

    private void Decide(string choice)
    {
        if(Session.News.ResolveForge(choice))Host.Autosave();
        Resolution();
    }

    private void Resolution()
    {
        switch(Session.News.DisputeResult)
        {
            case "chain":
                Speak("result",new(true,"rest","Sen şu halkayı tut. Ben de altına bir parça deri sıkıştırayım."),
                    new(false,"talk","Bir, iki, üç… Usta, bak! Başını bile kaldırmadı."),
                    new(true,"angry","İyi. Şimdi de o deriyi yememesi için bir çare bulalım."));
                break;
            case "toran":
                Speak("result",new(false,"plead","Peki. Tarladan dolanırız. Çamuru da sen temizlersin artık."),
                    new(true,"rest","Fırçayı getir. Bir ayağını da ben temizlerim."));
                break;
            case "varesh":
                Speak("result",new(true,"angry","Demir soğursa bir daha körük basarsın, Varesh."),
                    new(false,"talk","Anlaştık. İki ıslık duyunca çekici bırak."));
                break;
            case "leave":
                Speak("result",new(false,"halt","Dur, usta. Ben sabah gün doğmadan geçiririm tayı."),
                    new(true,"rest","Öyleyse gün doğana kadar ben de körüğü yakmam."));
                break;
        }
    }

    private void CloseForge()
    {
        _forgeVoice?.Dispose();
        _forgeVoice=null;
        if(_courtyard)OpenCourtyard();else ShowVillage();
    }

    private void PaintForge(Graphics g)
    {
        var line=_beats[_beat];
        int ms=ForgeMs??(int)(Environment.TickCount64-_since);
        int jaw=_forgeVoice!.Jaw(ms);
        UiTheme.DrawImage(g,Art("room"),new(0,-53,800,518));
        UiTheme.Shade(g,new(0,-53,800,518),36);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(227,10,346,52));
        UiTheme.DrawTextCentered(g,"ÜÇÜNCÜ VURUŞ",UiTheme.Heading,UiTheme.Gold,new(232,15,336,40));
        void Actor(bool smith)
        {
            bool speaking=line.Smith==smith;
            string pose=speaking?line.Pose:smith?(_choice=="result"?"rest":"angry"):"talk";
            if(speaking && ms<110)pose=smith?"angry":"talk";
            if(ms>_forgeVoice.Duration+430 && pose is "point" or "halt")pose=smith?"angry":"talk";
            var actor=Images.Get(RegionalLife.Root+"forge-"+(smith?"toran-":"varesh-")+pose+".png")!;
            int x=smith?191:605,y=446;
            using var shade=new SolidBrush(Color.FromArgb(120,25,11,14));
            g.FillEllipse(shade,x-68,y-9,136,18);
            var state=g.Save();
            g.TranslateTransform(x,y);
            float scale=smith?2.54f:2;
            g.ScaleTransform(smith?scale:-scale,scale);
            g.TranslateTransform(-80,smith?-170:-189);
            // Ayakları sabit tut. Konuşan, kemerinden hafifçe öne eğilir.
            int belt=smith?101:94;
            var lower=new Rectangle(0,belt-2,160,210-belt);
            g.DrawImage(actor,lower,lower,GraphicsUnit.Pixel);
            double beat=ms/1000d;
            double emphasis=speaking?Math.Sin(Math.Min(1,beat/.68)*Math.PI):0;
            double nod=!speaking && ms>700 && ms<1360?Math.Sin((ms-700)*Math.PI/660):0;
            float lean=(float)(Math.Sin(beat*3.1+(smith?0:1.4))*.65 + nod*2.7 +
                (pose=="halt"?-4.0:pose=="point"?4.8:2.5)*emphasis);
            g.TranslateTransform(80,belt);
            g.RotateTransform(lean);
            g.TranslateTransform(-80,-belt);
            var torso=new Rectangle(0,0,160,belt+1);
            g.DrawImage(actor,torso,torso,GraphicsUnit.Pixel);
            ForgeExpression(g,actor,pose,speaking?jaw:0,ms+(smith?0:1120));
            g.Restore(state);
        }
        if(line.Pose=="strike")DrawStrikes(g,ms);
        else
        {
            Actor(true);Actor(false);
            DrawProp(g,Images.Get(RegionalLife.Root+"forge-anvil.png"),new(290,252,217,208));
        }
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,463,800,337));
        string name=line.Pose=="strike"?"Nal ocağı":line.Smith?"Toran · Nalbant":"Varesh · Seyis";
        UiTheme.DrawTextCentered(g,name,UiTheme.Heading,UiTheme.Gold,new(30,475,740,35));
        UiTheme.DrawWrappedFit(g,line.Pose=="strike" && ms<2850?"Dinliyorsun…":line.Text,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(53,514,694,72));
        if(line.Pose=="strike" && _continue!=null)_continue.Enabled=ms>=2850;
        if(line.Pose=="strike" && ms<2850)
        {
            GreenfordArt.Box(g,0xe4b65b,70,665,ms*660/2850,3);
        }
        if(_beat!=_beats.Length-1 || _choice!="result")return;
        string impact=_recall?"Bu karşılaşmayı hatırlıyorsun.":Session.News.DisputeResult switch
        {
            "chain"=>"İkisi de sana güveniyor. Yelhisar itibarı +2",
            "varesh"=>"Varesh’in güveni +2    Toran’ın güveni −1",
            "toran"=>"Toran’ın güveni +2    Varesh’in güveni −1",
            _=>"Kendi aralarında anlaştılar. İtibarın değişmedi."
        };
        UiTheme.DrawTextCentered(g,impact,UiTheme.Small,UiTheme.Gold,new(28,679,744,48));
        DrawBond(g,Master,Helper,733);
    }

    private void DrawStrikes(Graphics g,int ms)
    {
        var state=g.Save();
        g.SetClip(new Rectangle(0,63,800,400));
        UiTheme.Shade(g,new(0,60,800,410),110);
        int[] impacts=[450,1225,2050];
        int delta=ms-impacts.MinBy(at=>Math.Abs(ms-at));
        int shake=delta is >=0 and <100 ? (int)(3*Math.Sin(delta*.16)) : 0;
        var anvil=Images.Get(RegionalLife.Root+"forge-anvil.png")!;
        g.DrawImage(anvil,new Rectangle(191,209+shake,410,300),0,50,164,120,GraphicsUnit.Pixel);
        // Boşta kalan halka üçüncü darbenin ardından taşın kenarına çarpar.
        GreenfordArt.Box(g,0x443b3c,279,439,78,27);
        GreenfordArt.Box(g,0x9d8e76,286,437,68,6);
        for(int i=0;i<11;i++)
        {
            int age=ms-2090-i*28;
            double swing=age<0?0:Math.Sin(age*.013)*Math.Exp(-age/400d);
            int x=391-i*8+(int)(swing*i*1.6), y=303+i*12+shake+(int)(swing*i*2.7);
            int w=i%2==0?16:10;
            GreenfordArt.Box(g,0x251d21,x,y,w,19);
            GreenfordArt.Box(g,0xa0a4ad,x+2,y+2,w-4,15);
            GreenfordArt.Box(g,0x33262b,x+4,y+4,w-8,11);
            GreenfordArt.Box(g,0xf5c776,x+2,y+2,4,4);
        }
        var hand=g.Save();
        float down=(float)Math.Pow(Math.Clamp(1-Math.Max(0,Math.Abs(delta)-25)/355d,0,1),2);
        g.TranslateTransform(-34,285);
        g.RotateTransform(-32+22*down);
        using var iron=new Pen(Color.FromArgb(49,31,29),20);
        using var wood=new Pen(Color.FromArgb(153,89,43),12);
        g.DrawLine(iron,-55,0,455,0);
        g.DrawLine(wood,-55,0,455,0);
        g.TranslateTransform(454,0);
        g.RotateTransform(-11);
        g.ScaleTransform(-1,1);
        g.DrawImage(Images.Get(RegionalLife.Root+"forge-hammer.png")!,new Rectangle(-43,-54,81,108));
        g.Restore(hand);
        if(delta is >=0 and <220)
        {
            for(int i=0;i<9;i++)
            {
                double d=delta*.34;
                int x=414+(int)(Math.Cos(i*.77)*d*1.6);
                int y=242-(int)(d*(.8+Math.Abs(Math.Sin(i*2)))-d*d*.009);
                GreenfordArt.Box(g,i%2==0?0xffe6a3:0xf89336,x,y,5,5);
            }
        }
        g.Restore(state);
    }

    private static void ForgeExpression(Graphics g,Image image,string pose,int jaw,int ms)
    {
        var (ex,ey,mx,my,len)=pose switch
        {
            "rest"=>(88,54,90,59,6),
            "plead"=>(82,30,85,38,19),
            "halt"=>(82,31,82,40,22),
            "talk"=>(87,34,89,41,20),
            _=>(91,53,91,59,8)
        };
        if(ms%2780 is >=2370 and <2520)
        {
            g.DrawImage(image,new Rectangle(ex-2,ey-1,5,3),ex-2,ey-3,5,2,GraphicsUnit.Pixel);
            GreenfordArt.Box(g,0x211423,ex-2,ey,5,1);
        }
        if(pose is "point" or "angry" && ms%2780<2370)
        {
            GreenfordArt.Box(g,0x281013,ex-3,ey-3,4,1);
            GreenfordArt.Box(g,0x281013,ex+1,ey-2,3,1);
        }
        if(jaw==0)return;
        for(int i=0;i<len;i++)
        {
            int row=my+i*3/len,x=mx+i;
            int gap=1+(jaw-1)*i/(len-1);
            g.DrawImage(image,new Rectangle(x,row+gap,1,5),x,row,1,5,GraphicsUnit.Pixel);
            GreenfordArt.Box(g,0x260f14,x,row,1,gap);
            if(gap>1 && i<len-2)GreenfordArt.Box(g,0xaa4941,x,row+gap-1,1,1);
        }
    }
}

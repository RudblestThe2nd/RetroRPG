using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class GreenfordScreen : SettlementScreen
{
    private readonly VillageLocation _village = new("greenford","Yeşilgeçit");
    private readonly bool _closed;
    private readonly GreenfordStreet _street=new();
    protected override bool HasHourButton=>true;
    protected override string TimeHint=>$"{Session.Weather.DateText} · {Session.Hour:00}.00 · {(Session.Weather.Town("greenford") is var sky && sky!=Sky.Clear?sky.Name:Night?"Gece":"Açık")} · T +12 saat · B batı";
    private void NextHour()
    {
        Session.AdvanceHours(1);
        ShowVillage();
        Host.Autosave();
    }
    protected override string? TownKey => "greenford";
    protected override string Place => _village.Name;

    internal GreenfordScreen(MainGameForm host, GameSession session) : base(host,session)
    {
        _closed=FlourCartQuest.BakeryClosed(session);
        ShowVillage();
    }

    protected override void PrepareVillage()
    {
        _home=-1;
        _field?.Dispose();
        _field=null;
        foreach (var door in GreenfordArt.Doors)
        {
            if (door.Id=="02-10" && _closed)
                Building(door,()=>Message("Fırın kapalı. Son un arabası kaleye gitti."),"Fırın · Kapalı","Kepenkler kapalı. Bacadan duman çıkmıyor.",locked:true);
            else Building(door,()=>EnterDoor(door));
        }
        var plot = new SettlementDoor("west","Batı tarlası","Araziyi incele · B",
            (0,0),(278,0),(102,116),(0,56));
        Building(plot,OpenField,Settled ? "Yeni mahalle" : "Batı tarlası",
            Settled ? Session.Living.SettlementScene("greenford") : "Tarlaya git · B");
        var stall=new SettlementDoor("stall","Pazar tezgâhı","Satın al veya eşya sat.",
            (798,738),(837,697),(905,725),(912,787),(861,813),(800,786));
        Building(stall,()=>Host.ShowShop(_village,LocationService.Market));
        if(!Night && !GreenfordDay.Raining(Session) && Session.Living.Settlement("greenford").Prosperity>=53 && Session.Living.Stock("greenford","ration")>2)
            Building(new SettlementDoor("produce","Sebze tezgâhı","Taze ürünleri incele.",
                (716,776),(765,732),(811,773),(809,804),(761,821)),()=>Host.ShowShop(_village,LocationService.Market));
        Target(new(661,705,124,32),"G +1 SAAT",NextHour,"Bir saat bekle · G",menu:true);
        Menu(162,132,"PAZAR",()=>Host.ShowShop(_village,LocationService.Market));
        Menu(301,151,"ŞİFACI",()=>Clinic(LocationService.Healer));
        _street.Sync(Session,PreviewTick??Environment.TickCount64/50);
        PrepareActors(_street.Outside);
        if(!Night)OfferLocal(ShowVillage,false);
        if(Night)return;
        var meeting=Session.Living.Meetings().Where(m=>Session.TotalHours-m.Started<=1 &&
            _actors.ContainsKey(m.Job.From) && _actors.ContainsKey(m.Job.To)).OrderByDescending(m=>m.Started).FirstOrDefault();
        if(meeting!=null)
        {
            var j=meeting.Job;
            _voices=new(Host,Session,[new(j.From,j.Ask),new(j.To,meeting.State switch {
                "asked"=>"Dur, bir düşüneyim…","done" or "settled"=>j.Yes,_=>j.No})]);
            return;
        }
        var pairs=new[]{("emine","ciftci"),("tuccar","yolcu"),("sifaci","emine")};
        var available=pairs.Where(p=>_actors.ContainsKey(p.Item1) && _actors.ContainsKey(p.Item2)).ToArray();
        if(available.Length==0)return;
        var (a,b)=available[(Session.Day+Session.Hour/3)%available.Length];
        _voices=new(Host,Session,StreetTalk.Choose(Host,Session,"greenford",a,b));
    }

    private void EnterDoor(SettlementDoor door)
    {
        switch (door.Id)
        {
            case "01-01": case "01-02": Host.ShowInn(_village,door.Id=="01-02"); break;
            case "market": Host.ShowShop(_village,LocationService.Market); break;
            case "healer": Clinic(LocationService.Healer); break;
            case "02-11":
                Host.ShowMapAt(FlourCartQuest.Mill);
                break;
            default: Host.ShowRooms(door.Id); break;
        }
    }

    internal int? PreviewTick;
    internal int HomeIndex => _home;
    private string? _houseNote;
    private Bitmap? _field;
    private VillageLayer Stage => Session.Living.Layer("greenford");
    private bool Settled => Stage is >= VillageLayer.Camp and <= VillageLayer.Gardens;
    protected override bool InMenu => _field != null || base.InMenu;
    protected override bool TalkVisible => !InMenu && !Approaching && _voices != null;

    private void OpenField()
    {
        ResetTargets();
        _houseNote=null;
        _home=-1;
        _field??=VillageLayers.Field(Images,Settled ? Stage : VillageLayer.Unchanged);
        if(Settled)
        {
            string[] hints=["Kapı eşiği bir karış alçak.","Pencere değirmene bakıyor.",
                "Bir avuç tohum, avluda sıra sıra dizilmiş.","Taş duvarın dibinde küçük ayak izleri var.",
                "Kapının önünde iki çift tahta pabuç.","Evin önünden köy yolu geçiyor."];
            for(int i=0;i<6;i++)
            {
                var p=VillageLayers.Lots[i];
                string tip=Stage>=VillageLayer.Houses ? hints[i] : Session.Living.SettlementScene("greenford");
                var outline=VillageLayers.PlotOutline(Images,Stage,i);
                var bounds=new Rectangle(p.X-81,p.Y-144,162,144);
                string name=Stage switch
                {
                    VillageLayer.Camp=>"çadır", VillageLayer.Foundations=>"temel",
                    VillageLayer.Frames=>"inşaat", _=>"hane"
                };
                if(outline.Length>2)
                    bounds=Rectangle.FromLTRB(outline.Min(v=>v.X),outline.Min(v=>v.Y),outline.Max(v=>v.X)+1,p.Y);
                int index=i;
                bool built=Stage>=VillageLayer.Houses;
                var b=Target(bounds,built ? Families[i].Name+" · "+Families[i].Trade : $"{i+1}. {name}",()=>
                {
                    if(built) EnterHome(index);
                    else { _houseNote=tip; Invalidate(); }
                },tip,
                    outline:outline.Length>2 ? outline : null);
                if(outline.Length>2) b.HitTest=point=>
                {
                    if(!bounds.Contains(point)) return false;
                    using var path=new System.Drawing.Drawing2D.GraphicsPath();
                    path.AddPolygon(outline);
                    return path.IsVisible(point);
                };
            }
        }
        Target(new(562,730,215,52),"KÖYE DÖN",ShowVillage,menu:true);
        Invalidate();
    }

    protected override void Back()
    {
        if(_home>=0) OpenField(); else base.Back();
    }

    public override void HandleKey(Keys key)
    {
        if(InDispute){base.HandleKey(key);return;}
        if(key==Keys.K && !Approaching && (!InMenu) && _openLocal!=null){_openLocal();return;}
        if(key==Keys.G && !InMenu && !Approaching) { NextHour(); return; }
        if(key==Keys.B && !Approaching)
        {
            if (_field!=null) Back();
            else if (!InMenu) OpenField();
            return;
        }
        base.HandleKey(key);
    }

    protected override void PaintTown(Graphics g,long tick)
    {
        tick=PreviewTick??tick;
        if(_home>=0) return;
        if(_field==null)
        {
            int elapsed=Elapsed(PreviewTick);
            if(_voices!=null)_voices.Preview=PreviewTick.HasValue;
            var (voice,jaw)=TalkVisible?_voices!.At(elapsed):(null,0);
            _street.Actor=(id,x,y,h,left,d)=>
            {
                if(!_actors.ContainsKey(id))
                {
                    VillageLife.At(g,Images,x,y,left,"gf-"+id+"-local",h,d);
                    return;
                }
                var state=g.Save();
                g.ScaleTransform(32/25f,32/25f);
                PaintActor(g,id,x*25/32,y*25/32,h*25/32,left,d,elapsed,voice?.Speaker==id?jaw:0);
                g.Restore(state);
            };
            GreenfordArt.Draw(g,Images,Night,_closed,tick,Session,_street);
            _street.Actor=null;
            if(voice!=null)StreetVoices.Bubble(g,Images,voice,jaw,elapsed,22);
        }
        else
        {
            g.DrawImageUnscaled(_field,0,0);
            VillageLayers.Animate(g,Images,Settled ? Stage : VillageLayer.Unchanged,(int)(tick%10000000),Night);
            WeatherArt.Draw(g,Images,new(0,0,800,700),Session.Weather.Town("greenford"),(int)(tick%10000000));
        }
    }

    protected override void PaintMenu(Graphics g)
    {
        if(_home>=0) { PaintHome(g); return; }
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,699,800,101));
        UiTheme.DrawTextCentered(g,Settled?"Yeşilgeçit · Yeni mahalle":"Yeşilgeçit · Batı tarlası",
            UiTheme.Body,UiTheme.Gold,new(14,707,538,28));
        string text=Settled?Session.Living.SettlementScene("greenford"):"Nadasa bırakılan arazi, köy yolunun iki yanına uzanıyor.";
        UiTheme.DrawWrappedFit(g,Hint(_houseNote??text),UiTheme.Small,UiTheme.Small,UiTheme.Text,new(23,739,515,48));
    }

    protected override void Dispose(bool disposing)
    {
        if(disposing) _field?.Dispose();
        base.Dispose(disposing);
    }
}

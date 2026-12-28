using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

internal static class SettlementChecks
{
    internal static void Ledger(MainGameForm form,GameSession s,Action<string> shot)
    {
        s.PlaceAt(StoryCatalog.Greenford);
        s.Flags["world:hour"]="14";
        s.AdvanceHours(1);
        if(!s.Living.LedgerOffered)throw new InvalidOperationException("Tilda");
        ResidentsScreen Chat(string id)
        {
            form.ShowResidents("greenford",guest:StreetTalk.People[id]);
            return (ResidentsScreen)form.CurrentScreen!;
        }
        var view=Chat("ciftci");
        void Row(int index=0)=>view.PointerForQa(396,295+index*59,true);
        shot("01-offer");
        Row();shot("02-request");Row();shot("03-accepted");
        if(s.Living.LedgerStep!="inspect")throw new InvalidOperationException("Kabul");
        form.ShowJournal();
        shot("04-journal");
        form.ShowLocation(WorldLocationCatalog.FindAt(s.Map.Get(StoryCatalog.Greenford)!)!);
        form.ShowRooms("07-02");
        var room=(InvestigationScreen)form.CurrentScreen!;
        foreach(var k in new[]{Keys.D1,Keys.D2,Keys.D3})
        {
            room.HandleKey(k);
            shot("05-room-"+k);
        }
        room.HandleKey(Keys.Escape);
        view=Chat("tuccar");
        shot("06-merchant");
        Row();shot("07-persuasion");Row();
        view.TestDieMs=2000;
        shot("08-roll");
        view.PointerForQa(400,645,true);
        shot("09-signature");
        view=Chat("ciftci");
        Row();shot("10-decision");Row();shot("11-finish");
        if(s.Living.LedgerStatus!="completed")throw new InvalidOperationException("Çözüm");
        s.AdvanceHours(121);
        s.Player.Gold=300;
        foreach(var p in Partnership.All.Values)
        {
            void OpenPair(string id)
            {
                form.ShowResidents(p.Town,guest:Partnership.People[id]);
                view=(ResidentsScreen)form.CurrentScreen!;
            }
            OpenPair(p.A);
            Row();shot("12-"+p.Town+"-offer");Row();
            if(s.Living.Status(p.Id)!="active")throw new InvalidOperationException("Görev "+p.Town);
            OpenPair(p.B);
            Row();shot("13-"+p.Town+"-options");
            if(p.Town=="windmill")
            {
                Row(2);
                view.TestDieMs=2000;
                shot("14-threat");
            }
            else
            {
                Row(1);
                if(s.Living.PairTie(p)!="Ortak")throw new InvalidOperationException("Tezgâh "+p.Town);
            }
        }
        form.ShowResidents("roots");
        shot("15-roots");
        form.ShowPairShop("roots");
        shot("16-shop");
    }

    internal static void Disputes(MainGameForm form,GameSession s,Action<string> shot)
    {
        CheckVillageHelp(form,GameSession.FromSaveData(s.ToSaveData()),shot);
        foreach(string key in LocalDispute.All.Keys)
        {
            bool gf=key=="greenford";
            var tile=s.Map.Tiles.Values.First(x=>
            {
                var loc=WorldLocationCatalog.FindAt(x);
                return gf?loc?.LocationId==key:(loc==null || SettlementAtlas.IsNamed(loc)) && SettlementAtlas.Find(x,loc)?.Key==key;
            });
            s.PlaceAt(tile.Coordinate);
            s.Flags["world:hour"]="13";
            foreach(string path in new[]{"both","a","b","leave"})
            {
                var copy=GameSession.FromSaveData(s.ToSaveData());
                form.UseSessionForQa(copy);
                if(gf)form.ShowLocation(WorldLocationCatalog.FindAt(tile)!);
                else { form.ShowMap();form.CurrentScreen!.HandleKey(Keys.M);form.CurrentScreen!.HandleKey(Keys.B); }
                var view=(SettlementScreen)form.CurrentScreen!;
                string tag=key+"-"+path;
                if(path=="both")
                {
                    shot(key+"-entry");
                    view.PointerForQa(400,gf?720:651,true);
                }
                else view.HandleKey(Keys.K);
                if(!view.InDispute)throw new InvalidOperationException(tag+" giriş");
                int i=0;
                void Step(int button=0)
                {
                    shot(tag+"-"+i++);
                    view.PointerForQa(400,628+58*button,true);
                }
                Step();
                if(path=="both")
                {
                    if(key is "birch" or "citadel" or "coral" or "slate")
                    {
                        // Enter the pressure menu and take the nonviolent option past the protected NPC.
                        Step(1);Step(2);
                        shot(key+"-protected");
                        Step(1);
                    }
                    else Step();
                    Step();Step();Step();Step();
                }
                else if(path=="leave")Step(2);
                else {Step(1);Step(path=="a"?0:1);}
                Step();
                if(copy.News.LocalOutcome(key)!=path || view.InDispute || view is RegionalScreen {Panel:not "yard"})
                    throw new InvalidOperationException(tag+" dönüş");
                view.HandleKey(Keys.K);
                if(!view.InDispute)throw new InvalidOperationException(tag+" tekrar");
                shot(tag+"-recall");
                view.HandleKey(Keys.Escape);
                CheckDispatch(form,copy,key,shot);
            }
        }
    }

    private static void CheckVillageHelp(MainGameForm form,GameSession copy,Action<string> shot)
    {
        form.UseSessionForQa(copy);
        copy.Flags["world:hour"]="8";
        copy.AdvanceHours(7);
        void Log(string tag)
        {
            form.ShowResidents("greenford");
            var list=(ResidentsScreen)form.CurrentScreen!;
            shot(tag+"-people");
            list.PointerForQa(562,223,true);
            shot(tag+"-list");
            int i=0;
            foreach(var m in copy.Living.Meetings())
            {
                list.PointerForQa(380,295+59*i,true);
                shot(tag+"-row"+i++);
                list.PointerForQa(381,728,true);
            }
        }
        Log("village");
        copy.AdvanceHours(49);
        Log("village-later");
    }

    private static void CheckDispatch(MainGameForm form,GameSession s,string key,Action<string> shot)
    {
        string id=$"dispute-{key}-{s.News.DecisionFor(key)}";
        var item=NewsCatalog.Events[id];
        s.AdvanceHours(item.CanLearn.Max(x=>x.Arrival.MaxHours));
        foreach(var dest in item.CanLearn)
        {
            var person=StreetTalk.People[dest.NpcId];
            if(!s.News.Topics(dest.NpcId).Any(t=>t.Item.Id==id))throw new InvalidOperationException(id);
            form.ShowResidents(person.Person.Settlement,guest:person);
            var view=(ResidentsScreen)form.CurrentScreen!;
            view.PreviewMs=75;
            shot(id+"-"+dest.NpcId);
            if(id=="dispute-greenford-both")
            {
                view.PointerForQa(400,412,true);
                view.TestDieMs=650;
                shot("village-die-spin");
                view.TestDieMs=1950;
                shot("village-die-result");
                view.PointerForQa(400,642,true);
                shot("village-die-answer");
            }
        }
    }

    internal static void Forge(MainGameForm form,GameSession s,Action<string> shot,string folder)
    {
        s.PlaceAt(s.Map.Tiles.Values.Single(x=>WorldLocationCatalog.FindAt(x)?.LocationId=="windmill-fort").Coordinate);
        s.Flags["world:hour"]="12";
        var save=s.ToSaveData();
        bool film=Environment.GetEnvironmentVariable("RPG_FORGE_VIDEO")=="1";
        foreach(string branch in new[]{"chain","toran","varesh","leave"})
        {
            var copy=GameSession.FromSaveData(save);
            form.UseSessionForQa(copy);
            form.ShowMap();
            form.CurrentScreen!.HandleKey(Keys.M);
            var view=(RegionalScreen)form.CurrentScreen!;
            bool yard=branch=="toran";
            if(yard)view.HandleKey(Keys.B);
            view.PreviewTick=48;
            shot(branch+"-entry");
            view.PointerForQa(400,yard?650:633,true);
            if(view.Panel!="forge-dispute")throw new InvalidOperationException(branch+" giriş");
            var pcm=new List<short>();
            int frame=0,scene=0;
            void Step(int button=0)
            {
                view.ForgeMs=branch=="chain" && scene==3?3100:360;
                shot($"{branch}-{scene++:00}");
                if(film && branch=="chain")
                {
                    var voice=view.ForgeSpeech!;
                    int count=(voice.Duration+1050)/50;
                    pcm.AddRange(voice.Audio);
                    pcm.AddRange(new short[count*2205-voice.Audio.Length]);
                    for(int i=0;i<count;i++)
                    {
                        view.ForgeMs=i*50;
                        shot($"clip-{frame++:0000}");
                    }
                }
                if(branch=="chain" && scene==4)
                {
                    foreach(int at in new[]{380,455,2450}){view.ForgeMs=at;shot($"impact-{at}");}
                    view.ForgeMs=3100;
                    shot("impact-ready");
                }
                view.PointerForQa(400,628+button*58,true);
            }
            Step();
            if(branch=="chain")
            {
                Step();
                Step();Step();Step();
                if(!copy.News.HeardRattle)throw new InvalidOperationException("İpucu");
                Step();Step();Step();Step();
                if(film)File.WriteAllBytes(Path.Combine(folder,"forge.wav"),YelSpeech.Wav(pcm.ToArray()));
            }
            else
            {
                if(branch=="leave")Step(2);
                else { Step(1);Step(branch=="toran"?0:1); }
                Step();Step();
            }
            if(copy.News.DisputeResult!=branch || view.Panel!=(yard?"yard":null))
                throw new InvalidOperationException(branch+" dönüş");
            view.HandleKey(Keys.K);
            if(view.ForgeStage!="result")throw new InvalidOperationException("Karar tekrarı");
            view.HandleKey(Keys.Escape);
            CheckDispatch(form,copy,"windmill",shot);
        }
    }

    internal static void Street(MainGameForm form,GameSession s,Action<string> shot,string folder)
    {
        var seen=new HashSet<string>();
        var clicked=new HashSet<string>();
        var archive=StreetTalk.Read(form.GameDesignRoot);
        if(archive.Length!=91)throw new InvalidDataException("Sokak sohbeti dosyası okunamadı.");
        using(var canvas=new Bitmap(800,800))
        using(var g=Graphics.FromImage(canvas))
        {
            UiTheme.Prepare(g);
            foreach(var talk in archive)
            {
                UiTheme.ScreenName=talk.Id;
                using var voices=new StreetVoices(form,s,talk.Lines);
                foreach(var (start,voice) in voices.Cues)
                {
                    if(voice.Audio.Length==0 || !voice.Audio.Any(x=>x!=0) || voice.Jaw(50)==0)
                        throw new InvalidDataException(talk.Id+" ses");
                    StreetVoices.Bubble(g,form.Images,voice,voice.Jaw(50),start+50,22);
                }
            }
        }
        void Click(SettlementScreen screen,string id,string prefix)
        {
            var p=screen.ActorPoint(id);
            screen.PointerForQa(p.X,p.Y,false);
            screen.PointerForQa(p.X,p.Y,true);
            if(form.CurrentScreen is not ResidentsScreen chat)throw new InvalidOperationException(prefix+id);
            chat.PreviewMs=62;
            shot(prefix+id);
            if(chat.PreviewSpeech?.Speaker!=id || chat.PreviewSpeech.Audio.Length==0)
                throw new InvalidOperationException("Ses "+prefix+id);
            if(prefix=="talk-")File.WriteAllBytes(Path.Combine(folder,id+".wav"),YelSpeech.Wav(chat.PreviewSpeech.Audio));
            clicked.Add(id);
            chat.HandleKey(Keys.Escape);
        }
        foreach(var tile in s.Map.Tiles.Values)
        {
            var location=WorldLocationCatalog.FindAt(tile);
            if(location!=null && !SettlementAtlas.IsNamed(location))continue;
            var plan=SettlementAtlas.Find(tile,location);
            if(plan==null || !seen.Add(plan.Key))continue;
            s.PlaceAt(tile.Coordinate);
            foreach(int hour in new[]{12,13,9,16,17})
            {
                s.Flags["world:hour"]=hour.ToString();
                if(RegionalDay.Outside(plan.Key,RegionalDay.Shift(plan.Key,s)))break;
            }
            form.ShowMap();
            form.CurrentScreen!.HandleKey(Keys.M);
            foreach(bool yard in new[]{false,true})
            foreach(string role in new[]{"-yerli","-yoldas"})
            {
                var town=(RegionalScreen)form.CurrentScreen!;
                if(yard && town.Panel!="yard")town.HandleKey(Keys.B);
                var tag=(yard?"yard-":"street-")+plan.Key;
                town.PreviewTick=48;
                shot(tag);
                Click(town,plan.Key+role,yard?"work-":"talk-");
                if(form.CurrentScreen is not RegionalScreen back || (back.Panel=="yard")!=yard)throw new InvalidOperationException(tag);
            }
        }
        var gf=s.Map.Tiles.Values.Single(x=>WorldLocationCatalog.FindAt(x)?.LocationId=="greenford");
        s.PlaceAt(gf.Coordinate);
        foreach(string id in new[]{"ciftci","tuccar","yolcu","sifaci","emine","hanci"})
        {
            s.Flags["world:hour"]="13";
            var person=StreetTalk.People[id];
            form.ShowLocation(WorldLocationCatalog.FindAt(gf)!);
            var town=(GreenfordScreen)form.CurrentScreen!;
            town.PreviewTick=48;
            shot("street-greenford");
            if(person.Now(s).Place is "square" or "market")Click(town,id,"talk-");
            else
            {
                form.ShowResidents("greenford",guest:person);
                var chat=(ResidentsScreen)form.CurrentScreen!;
                chat.PreviewMs=62;
                shot("talk-"+id);
                if(chat.PreviewSpeech?.Speaker!=id)throw new InvalidOperationException(id);
                File.WriteAllBytes(Path.Combine(folder,id+".wav"),YelSpeech.Wav(chat.PreviewSpeech.Audio));
                clicked.Add(id);
            }
        }
        foreach(var choice in new[]{"first","second"})
        {
            var copy=GameSession.FromSaveData(s.ToSaveData());
            foreach(var key in seen)
            {
                copy.Story.SetFlag($"npc:{key}-yoldas:memory:{choice}");
                if(StreetTalk.Condition(copy,key,key+"-yerli")!="daily")throw new InvalidOperationException("Erken haber "+key);
            }
            copy.AdvanceHours(48);
            foreach(var key in seen)
                if(StreetTalk.Condition(copy,key,key+"-yerli")!=choice)throw new InvalidOperationException("Haber ulaşmadı "+key);
        }
        if(seen.Count!=17 || clicked.Count!=40)throw new InvalidOperationException($"{seen.Count} / {clicked.Count}");
        File.WriteAllText(Path.Combine(folder,"street-check.txt"),$"{clicked.Count} NPC, {seen.Count+1} towns, {StreetTalk.Read(form.GameDesignRoot).Length} external conversations");
    }

    internal static void Pair(MainGameForm form,GameSession s,Action<string> shot,string folder)
    {
        var tile=s.Map.Tiles.Values.Single(x=>WorldLocationCatalog.FindAt(x)?.LocationId=="windmill-fort");
        s.PlaceAt(tile.Coordinate);
        s.Flags["world:hour"]="12";
        form.ShowMap();
        form.CurrentScreen!.HandleKey(Keys.M);
        var town=(RegionalScreen)form.CurrentScreen!;
        var cues=town.Cues().ToArray();
        int frames=(cues.Last().Start+cues.Last().Voice.Duration)/50+32;
        var wav=new short[frames*2205];
        foreach(var cue in cues)cue.Voice.Audio.CopyTo(wav,cue.Start*441/10);
        File.WriteAllBytes(Path.Combine(folder,"pair.wav"),YelSpeech.Wav(wav));
        for(int i=0;i<frames;i++)
        {
            town.PreviewTick=i;
            shot($"frame-{i:D3}");
            if(i==10)
            {
                var point=town.PersonPoint(false);
                town.PointerForQa(point.X,point.Y,false);
            }
            if(i==33)town.PointerForQa(0,0,false);
        }
        foreach(bool yard in new[]{false,true})
        foreach(bool toran in new[]{true,false})
        {
            town=(RegionalScreen)form.CurrentScreen!;
            if(yard && town.Panel!="yard")town.HandleKey(Keys.B);
            string label=(yard?"yard":"town")+(toran?"-toran":"-varesh");
            town.PreviewTick=48;
            shot(label);
            var p=town.PersonPoint(toran);
            town.PointerForQa(p.X,p.Y,false);
            shot(label+"-hover");
            town.PointerForQa(p.X,p.Y,true);
            if(form.CurrentScreen is not ResidentsScreen screen)throw new InvalidOperationException(label);
            screen.PreviewMs=0;
            shot(label+"-talk");
            if(!yard && toran)
            {
                var clip=screen.PreviewSpeech!;
                File.WriteAllBytes(Path.Combine(folder,"talk.wav"),YelSpeech.Wav(clip.Audio));
                for(int f=0;f<clip.Duration/50+14;f++)
                {
                    screen.PreviewMs=f*50;
                    shot($"talk-{f:D3}");
                }
            }
            screen.HandleKey(Keys.Escape);
        }
    }

    private static void WalkingFrames(UiImages images,string town,string folder)
    {
        string actor=RegionalDay.Neighbour(town);
        var sprite=images.Get(RegionalLife.Root+actor+".png");
        if(sprite==null || sprite.Height!=152)throw new InvalidDataException(actor);
        using var sheet=new Bitmap(24*80,80);
        using(var g=Graphics.FromImage(sheet))
        {
            UiTheme.Prepare(g);
            int height=RegionalLife.Height(town)*5/4;
            double step=VillageLife.StepLength(actor,height);
            for(int i=0;i<24;i++)
                VillageLife.At(g,images,40+i*80,72,false,actor,height,step*i/24+.01);
        }
        sheet.Save(Path.Combine(folder,"walk-"+town+".png"),System.Drawing.Imaging.ImageFormat.Png);
    }

    internal static void Days(MainGameForm form,GameSession s,Action<string> shot,string folder)
    {
        var seen=new HashSet<string>();
        foreach(var tile in s.Map.Tiles.Values)
        {
            var location=WorldLocationCatalog.FindAt(tile);
            if(location!=null && !SettlementAtlas.IsNamed(location))continue;
            var plan=SettlementAtlas.Find(tile,location);
            if(plan==null || !seen.Add(plan.Key))continue;
            WalkingFrames(form.Images,plan.Key,folder);
            s.PlaceAt(tile.Coordinate);
            s.Flags["world:hour"]="0";
            s.Flags["world:day"]="1";
            form.ShowMap();
            form.CurrentScreen!.HandleKey(Keys.M);
            var town=(RegionalScreen)form.CurrentScreen!;
            bool captured=false;
            for(int i=0;i<35;i++)
            {
                if(i>0)town.HandleKey(Keys.G);
                if(s.Hour!=i%24)throw new InvalidOperationException(plan.Key+" saat "+i);
                var shift=RegionalDay.Shift(plan.Key,s);
                town.PreviewTick=75;
                if(i is 0 or 7 or 13 or 19 or 34)shot($"{plan.Key}-{i:00}");
                if(i==10)
                {
                    town.HandleKey(Keys.B);
                    town.PreviewTick=8;
                    shot("helper-"+plan.Key);
                    town.HandleKey(Keys.B);
                }
                if(i==34)
                {
                    town.HandleKey(Keys.B);
                    town.HandleKey(Keys.G);
                    if(s.Hour!=11)throw new InvalidOperationException(plan.Key+" avlu");
                    shot("yard-"+plan.Key);
                    town.HandleKey(Keys.B);
                }
                if(!captured && RegionalDay.Outside(plan.Key,shift))
                {
                    captured=true;
                    var life=RegionalDay.Towns[plan.Key];
                    int p=life.Stop;
                    int reach=Math.Min(p,plan.Walk.Length-1-p);
                    double d=0;
                    for(int j=p-reach;j<p;j++)
                    {
                        var delta=plan.Walk[j+1]-new Size(plan.Walk[j]);
                        d+=Math.Sqrt(delta.X*delta.X+delta.Y*delta.Y);
                    }
                    town.PreviewTick=(int)(d/life.Speed)+17;
                    shot("work-"+plan.Key);
                    int stop=(int)(d/life.Speed);
                    for(int f=0;f<80 && Environment.GetEnvironmentVariable("RPG_DAY_VIDEO")=="1";f++)
                    {
                        town.PreviewTick=Math.Max(0,stop-46)+f;
                        shot($"clip-{plan.Key}-{f:000}");
                    }
                }
            }
            if(!captured)throw new InvalidOperationException(plan.Key+" usta");
        }
        if(seen.Count!=17)throw new InvalidOperationException("Yerleşim sayısı "+seen.Count);
        foreach(var branch in new[]{"first","second"})
        {
            var copy=GameSession.FromSaveData(s.ToSaveData());
            foreach(var key in seen)copy.Story.SetFlag($"npc:{key}-yoldas:memory:{branch}");
            copy.AdvanceHours(24*20);
            foreach(var key in seen)
            {
                var view=new ResidentsScreen(form,copy,key,null,null){Size=new Size(800,800)};
                using(view)
                {
                    foreach(bool master in new[]{true,false})
                    {
                        view.RefreshForQa();
                        view.PointerForQa(310,master?290:410,true);
                        string name=$"news-{key}-{branch}-"+(master?"local":"remote");
                        UiTheme.ScreenName=name;
                        using var bitmap=new Bitmap(800,800);
                        view.DrawToBitmap(bitmap,new Rectangle(0,0,800,800));
                        bitmap.Save(Path.Combine(folder,name+".png"),System.Drawing.Imaging.ImageFormat.Png);
                        view.PointerForQa(310,290,true);
                        var id=key+(master?"-yerli":"-yoldas");
                        if(copy.News.Topics(id).Any(t=>t.Item.Type=="craft"))throw new InvalidOperationException(name);
                    }
                }
            }
        }
    }

    private static void CheckArtisan(MainGameForm form,GameSession s,ResidentsScreen residents,string town,Action<string> shot)
    {
        var job=ArtisanJob.All[town];
        var person=ResidentData.All.Single(p=>p.Person.NpcId==job.NpcId);
        int hour=s.Hour;
        string key="artisan:"+job.NpcId;
        if(person.Person.Settlement!=town || job.Choices.Length!=2) throw new InvalidDataException(town);
        s.Flags["world:hour"]=job.To.ToString();
        if(job.Available(s,person)) throw new InvalidOperationException(town+" vardiya sonu");
        s.Flags["world:hour"]=job.From.ToString();
        if(!job.Available(s,person)) throw new InvalidOperationException(town+" vardiya");
        for(int i=0;i<2;i++)
        {
            s.Story.Flags.Remove(key);
            s.Story.Flags.Remove(key+":day");
            residents.RefreshForQa();
            residents.PointerForQa(310,348,true);
            if(i==0) shot(town+"-artisan");
            // Birlikte çalışmak kişisel saygıyı bir kez yazar. Kararı silip yinelemek puan katmaz.
            int helped=s.Living.PersonStanding(job.NpcId).Respect;
            residents.PointerForQa(310,288+i*59,true);
            if(s.Living.PersonStanding(job.NpcId).Respect!=(i==0?helped+6:helped) || s.Living.TownStanding(town).Respect!=0)
                throw new InvalidOperationException(town+" ortak iş saygısı");
            var choice=job.Choices[i];
            var copy=GameSession.FromSaveData(form.Saves.Load());
            if(job.Done(copy)!=choice || job.Line(copy)!=choice.Result || job.Decide(copy,person,job.Choices[1-i]))
                throw new InvalidOperationException(town+" zanaat kararı");
            copy.AdvanceHours(24);
            if(job.Line(copy)!=choice.Revisit) throw new InvalidOperationException(town+" ertesi gün");
            shot(town+"-result-"+i);
            residents.HandleKey(Keys.Escape);
        }
        if(town=="ash")
        {
            s.Story.SetFlag("ash:ending","spill");
            if(!job.Available(s,person)) throw new InvalidOperationException("Tahliyede ebe");
            s.Story.Flags.Remove("ash:ending");
        }
        s.Flags["world:hour"]=hour.ToString();
        residents.RefreshForQa();
    }

    private static void CheckCourtyard(MainGameForm form,GameSession s,RegionalScreen screen,string key,Action<string> shot)
    {
        void Require(bool ok,string reason)
        {
            if(!ok) throw new InvalidOperationException(key+" "+reason);
        }
        var originalHour=s.Hour;
        s.Flags["world:hour"]="12";
        string flag="craft:"+key;
        foreach(string value in new[]{"first","second"})
        {
            s.Story.Flags.Remove(flag);
            if(value=="first") screen.HandleKey(Keys.B);
            else screen.PointerForQa(718,720,true);
            Require(screen.Panel=="yard","avluya giriş");
            if(value=="first") shot(key+"-yard");
            var p=screen.WorkshopEntrance;
            if(value=="first")
            {
                screen.PointerForQa(p.X,p.Y,true);
                Require(screen.Panel=="craft","kapı merkezi");
                shot(key+"-workshop");
            }
            else
            {
                screen.HandleKey(Keys.Right);
                screen.HandleKey(Keys.Enter);
                Require(screen.Panel=="craft","klavye ile giriş");
            }
            screen.PointerForQa(value=="first"?145:412,743,true);
            Require(GameSession.FromSaveData(form.Saves.Load()).Story.Flags.GetValueOrDefault(flag)==value,"iş kaydı");
            screen.HandleKey(Keys.Escape);
            Require(screen.Panel=="yard","avluya dönüş");
            screen.PointerForQa(p.X,p.Y,true);
            screen.PointerForQa(value=="first"?412:145,743,true);
            Require(s.Story.Flags.GetValueOrDefault(flag)==value,"karar tekrarı");
            screen.HandleKey(Keys.B);
            Require(screen.Panel==null,"meydana dönüş");
        }
        s.Flags["world:hour"]="22";
        screen.HandleKey(Keys.B);
        var door=screen.WorkshopEntrance;
        screen.PointerForQa(door.X,door.Y,true);
        Require(screen.Panel=="yard","gece kapısı");
        shot(key+"-evening");
        screen.HandleKey(Keys.Escape);
        s.Flags["world:hour"]=originalHour.ToString();
        foreach(var c in RegionalLife.Changes.Where(c=>c.Town==key))
        {
            bool temporary=c.Outcomes.Length==0;
            string field="living:"+c.Trigger+(temporary?":status":":outcome");
            string? before=s.Flags.GetValueOrDefault(field);
            s.Flags[field]=temporary?"active":c.Outcomes[0];
            Require(c.Active(s.Living),c.Art);
            shot(key+"-change-"+c.Art);
            if(before==null) s.Flags.Remove(field); else s.Flags[field]=before;
        }
        if(key=="weir")
        {
            s.Story.SetFlag("bell:closed");
            Require(RegionalLife.WheelStopped(s),"kapalı çark");
            s.Flags["living:living-idle-wheel:outcome"]="orhan-teaches";
            Require(!RegionalLife.WheelStopped(s),"çark açılmadı");
            s.Flags.Remove("living:living-idle-wheel:outcome");
            s.Story.Flags.Remove("bell:closed");
        }
        if(key=="ash")
        {
            s.Story.SetFlag("ash:ending","spill");
            shot("ash-spill");
            screen.HandleKey(Keys.B);
            screen.PointerForQa(door.X,door.Y,true);
            Require(screen.Panel=="yard","tahliye");
            shot("ash-empty");
            screen.HandleKey(Keys.Escape);
            s.Story.Flags.Remove("ash:ending");
        }
    }

    internal static void Run(MainGameForm form,GameSession session,Action<string> shot,string folder)
    {
        static void Check(bool ok,string reason)
        {
            if (!ok) throw new InvalidOperationException(reason);
        }

        int roadside=0,doors=0,rooms=0;
        var places=new Dictionary<string,HexTile>();
        foreach(var tile in session.Map.Tiles.Values)
        {
            var location=WorldLocationCatalog.FindAt(tile);
            var plan=SettlementAtlas.Find(tile,location);
            if (location is not null and not EyeTowerLocation && location.LocationId!="greenford")
            {
                Check(plan!=null,location.LocationId);
                var routes=SettlementAtlas.Destinations(plan!,location,null).Values.SelectMany(x=>x);
                foreach(var svc in location.Services) Check(routes.Contains(svc.ToString()),location.Name+" "+svc);
                if (!SettlementAtlas.IsNamed(location)) { roadside++; continue; }
            }
            if (plan!=null) places.Add(plan.Key,tile);
        }
        Check(places.Count==SettlementDrawings.All.Count,"Eksik yerleşim "+places.Count);
        foreach (var (key,tile) in places)
        {
            session.PlaceAt(tile.Coordinate);
            var location=WorldLocationCatalog.FindAt(tile);
            var plan=SettlementDrawings.All[key];
            var site=RoomAtlas.Sites.FirstOrDefault(x=>x.Hex==tile.Coordinate);
            var groups=SettlementAtlas.Destinations(plan,location,site);
            if (site!=null)
            foreach(var room in site.Rooms)
            {
                Check(groups.Values.Count(g=>g.Contains(room.Id))==1,key+" kayıp oda "+room.Id);
                rooms++;
            }

            // Çatıların şeffaf köşelerinde iki bina aynı tıklamayı sahiplenmemeli.
            var occupied=new bool[800,700];
            foreach(var door in plan.Doors)
            {
                var b=door.Bounds;
                Check(new Rectangle(0,0,800,700).Contains(b),key+" "+door.Name);
                Check(groups[door].Length==door.Actions.Length,key+" eylem "+door.Name);
                for(int y=b.Top;y<b.Bottom;y++)
                for(int x=b.Left;x<b.Right;x++)
                    if(door.Contains(new(x,y)))
                    {
                        if(occupied[x,y]) throw new InvalidOperationException($"{key} {door.Name} {x} {y}");
                        occupied[x,y]=true;
                    }
            }

            void Open()
            {
                form.ShowMap();
                form.CurrentScreen!.HandleKey(Keys.M);
                Check(form.CurrentScreen is RegionalScreen v && v.MapKey==key,key+" giriş");
            }
            Open();
            var town=(RegionalScreen)form.CurrentScreen!;
            if(key=="frost" || key=="citadel")
                Check(plan.Doors.Where(d=>d.Id is "01-04" or "WarRoom Dungeon 01-05")
                    .All(d=>town.Available(d).All(a=>Enum.TryParse<LocationService>(a,out _))),"Gizlilik");
            town.HandleKey(Keys.N);
            var residents=(ResidentsScreen)form.CurrentScreen!;
            CheckArtisan(form,session,residents,key,shot);
            residents.PointerForQa(310,410,true);
            Check(session.Story.HasFlag("npc:"+key+"-yoldas:seen"),key+" yardımcı");
            shot(key+"-helper-talk");
            residents.PointerForQa(310,410,true);
            shot(key+"-helper-choice");
            residents.HandleKey(Keys.Escape);
            residents.PointerForQa(320,290,true);
            shot(key+"-resident");
            residents.HandleKey(Keys.Escape);
            residents.HandleKey(Keys.Escape);
            town=(RegionalScreen)form.CurrentScreen!;
            Check(town.MapKey==key,key+" sohbet dönüşü");
            shot(key);
            CheckCourtyard(form,session,town,key,shot);
            town.HandleKey(Keys.T);
            shot(key+"-night");
            town.HandleKey(Keys.T);
            town.PointerForQa(221,759,true);
            Check(town.Panel!=null,key+" yöre");
            shot(key+"-tale");
            town.PointerForQa(396,312,true);
            Check(session.Story.HasFlag("custom:"+key),key+" gelenek");
            shot(key+"-custom");
            town.HandleKey(Keys.Escape);
            town.PointerForQa(672,760,true);
            Check(form.CurrentScreen is InvestigationScreen,key+" rota");
            if (key=="citadel")
            {
                for (int page=0;page<5;page++)
                {
                    shot($"routes-{page+1}");
                    form.CurrentScreen!.HandleKey(Keys.PageDown);
                }
            }
            form.CurrentScreen!.HandleKey(Keys.Escape);
            Check(form.CurrentScreen==town,key+" dönüş");
        }

        var saved=GameSession.FromSaveData(form.Saves.Load());
        Check(places.Keys.All(k=>saved.Story.HasFlag("custom:"+k)),"Yöre anıları yüklenmedi");
        Check(places.Keys.All(k=>saved.Story.Flags.GetValueOrDefault("craft:"+k)=="second"),"Avlu anıları yüklenmedi");
        session.Story.SetFlag("archive:source","archive");
        // Gizli hikâyenin bütün yerleri bilinen bir dünya.
        foreach(int number in Enumerable.Range(2,9)) session.Story.SetFlag("echo:heard:"+number);
        session.Story.SetFlag("echo:path");
        session.Story.SetFlag("room:03-11:1");
        foreach (var (key,tile) in places)
        {
            session.PlaceAt(tile.Coordinate);
            var plan=SettlementDrawings.All[key];
            var location=WorldLocationCatalog.FindAt(tile);
            int i=0;
            foreach (var door in plan.Doors)
            {
                form.ShowMap();
                if (location!=null) form.ShowLocation(location); else form.ShowRooms();
                var town=(RegionalScreen)form.CurrentScreen!;
                var p=door.Inside();
                town.PointerForQa(p.X,p.Y,false);
                shot($"{key}-door-{++i}");
                town.PointerForQa(p.X,p.Y,true);
                Check(town.Approaching,key+" tıklanmadı "+door.Name);
                town.FinishApproach();
                if(door.Actions.Length>1)
                {
                    Check(town.Panel!=null,key+" seçenekler");
                    shot($"{key}-menu-{i}");
                    town.HandleKey(Keys.Right);
                    town.HandleKey(Keys.Enter);
                }
                string id=door.Actions[0];
                if (id=="Inn") Check(form.CurrentScreen is InnScreen,key+" han");
                else if (id is "Blacksmith" or "Market") Check(form.CurrentScreen is ShopScreen,key+" ticaret");
                else if (id is "Barracks" or "WarRoom") Check(form.CurrentScreen is GuardDialogueScreen,key+" muhafız");
                else if (id is "pier" or "cage" or "hall" or "cistern") Check(form.CurrentScreen is MapScreen,key+" yol");
                else if (char.IsDigit(id[0]))
                    Check(form.CurrentScreen is InvestigationScreen view && view.RoomId==id,key+" "+id);
                if(form.CurrentScreen is InvestigationScreen room)
                {
                    room.HandleKey(Keys.Escape);
                    Check(form.CurrentScreen==town && town.Panel==null,key+" binadan dönüş");
                }
                Check(session.CurrentHex==tile.Coordinate,"Işınlandı");
                doors++;
            }
        }
        File.WriteAllText(Path.Combine(folder,"towns.txt"),$"{places.Count} merkez, {doors} hedef, {rooms} oda, {roadside} yol yerleşimi");
    }
}

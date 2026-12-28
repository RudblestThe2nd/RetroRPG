using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Tests;

// --mastery-sim: her silah ailesini aynı karakter, aynı düşman ve aynı tohumlarla karşılaştırır.
// Saldırı, teknik, düşman sırası ve ustalık puanı oyunun kendi sınıflarından gelir. İksir, sınıf gücü ve kaçış yoktur.
internal static class MasteryReport
{
    internal enum Play { Basic, Arts }
    internal sealed record Row(double Wins,double Turns,double Dpt,double Hit,double Crit,double Taken,double Control,double Arts,double Points);
    internal sealed record Foe(string Name,int Level,Func<EnemyNpc[]> Create);

    private static int Threads=>Math.Max(1,Environment.ProcessorCount/2);
    private static readonly EnemyCatalog Enemies=EnemyCatalog.Load(Path.Combine("Content","definitions","enemies-v1.json"));
    private static EnemyNpc Make(string biome,string id)=>EnemyCatalog.Create(Enemies.Enemies.First(x=>x.Id==id && x.Biome.ToString()==biome));
    private static EnemyNpc Shooter(string biome,string id) { var x=Make(biome,id); x.Weapon=new Weapon("light-crossbow","Arbalet",0,0,x.DamageDie); return x; }
    private static EnemyNpc Boss(string id) { var s=new GameSession(Hero(6)); return ((CombatStoryEvent)StoryCatalog.Find(id)!).CreateEnemy(s); }

    internal static readonly Foe[] Foes=
    [
        new("Yol Kesen (haydut)",3,()=>[Make("Plains","highway-bandit")]),
        new("Bozulmuş Şövalye (zırhlı, kalkanlı)",2,()=>[Make("Corrupted","corrupted-knight")]),
        new("Toz İskeleti (kalkanlı)",3,()=>[Make("Desert","dust-skeleton")]),
        new("Kurt (hayvan)",1,()=>[Make("Forest","wolf")]),
        new("Taş Golem (iri, zırhlı, siper alan)",5,()=>[Make("Underground","stone-golem")]),
        new("Gölge Tarikatçısı (büyücü)",3,()=>[Make("Corrupted","shadow-cultist")]),
        new("Üçlü grup (2 ön, 1 arbaletçi)",6,()=>[Make("Forest","wolf"),Make("Forest","dire-boar"),Shooter("Forest","bandit-scout")]),
        new("Göz Piskoposu (baş düşman)",5,()=>[Boss("eye-bishop-fight")])
    ];

    // Bütün aileler aynı savaşçıyla ölçülür. Yalnız eldeki silah ve ustalık değişir.
    internal static PlayerCharacter Hero(int level)
    {
        var stats=new CharacterStats { Strength=13,Dexterity=13,Constitution=12,Intelligence=13,Wisdom=13,Charisma=13 };
        var p=new PlayerCharacter("Gezgin",Gender.Female,RaceCatalog.Find("human"),ClassCatalog.FindSubclass("champion"),BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()),stats);
        p.RestoreProgression(level,0,-1);
        p.Heal(p.MaxHealth);
        var vest=new Armor("Dolgulu Yelek",15,4,1,EquipmentSlot.Torso);
        p.Equipment.Equip(vest,vest.Slot);
        return p;
    }
    internal static void Arm(PlayerCharacter p,WeaponFamily family,MasteryRank rank)
    {
        if(ItemCatalog.StartingWeapons.FirstOrDefault(x=>x.AssetId==family.Id) is { } w)p.Equipment.Equip(w,w.Slot);
        p.Mastery.Add(family,WeaponMastery.Thresholds[(int)rank]);
    }

    internal sealed class Tally { public int Wins,Turns,Swings,Hits,Crits,Damage,Taken,Control,Arts,Actions,Points; }

    internal static Row Measure(WeaponFamily family,MasteryRank rank,Play play,Foe foe,int samples,int? level=null,Action<PlayerCharacter>? prepare=null)
    {
        var t=new Tally();
        for(int i=0;i<samples;i++)
        {
            var p=Hero(level ?? foe.Level);
            Arm(p,family,rank);
            prepare?.Invoke(p);
            Fight(p,foe.Create(),play,new Random(7919*i+31),t);
        }
        double P(double a,double b)=>b==0?0:Math.Round(100*a/b,1);
        double A(double a,double b)=>b==0?0:Math.Round(a/b,2);
        return new(P(t.Wins,samples),A(t.Turns,samples),A(t.Damage,t.Turns),P(t.Hits,t.Swings),P(t.Crits,t.Swings),A(t.Taken,samples),P(t.Control,t.Turns),P(t.Arts,t.Actions),A(t.Points,samples));
    }

    private static double Average(AttackForecast f,int health)
    {
        double Mean(bool critical)
        {
            int sum=0;
            for(int die=1;die<=f.DamageDie;die++)
                sum+=Math.Min(health,Math.Max(1,((critical?2*die:die)+f.DamageBonus)/(f.Halved?2:1)));
            return (double)sum/f.DamageDie;
        }
        int criticals=21-f.CriticalFrom,hits=21-f.Needed;
        return (criticals*Mean(true)+(hits-criticals)*Mean(false))/20;
    }

    // Tek savaş. Oyuncu her tur beklenen değeri en yüksek seçeneği alır.
    internal static bool Fight(PlayerCharacter p,EnemyNpc[] foes,Play play,Random random,Tally t)
    {
        var combat=new CombatService(new DiceRoller(random));
        var arts=new BattleArts(p,combat);
        var intents=foes.ToDictionary(x=>x,x=>x.Behavior.Choose(x,p,1));
        var gone=new HashSet<EnemyNpc>();
        bool Here(EnemyNpc x)=>x.IsAlive && !gone.Contains(x);
        bool Rear(EnemyNpc x)=>foes.Length>1 && x==foes[^1];
        bool Ranged()=>p.EquippedWeapon?.Technique is RangedTechnique;
        bool Reach(EnemyNpc x)=>Ranged() || !Rear(x) || !foes.Any(y=>Here(y) && !Rear(y));
        int start=p.Health;
        for(int turn=1;turn<120 && p.IsAlive && foes.Any(Here);turn++)
        {
            t.Turns++;
            var targets=foes.Where(x=>Here(x) && Reach(x)).ToArray();
            BattleSpot Spot(EnemyNpc x)=>new(turn,foes.Count(Here),Rear(x)) { Reachable=targets.Length,MeleeThreat=foes.Any(y=>Here(y) && !y.AttacksFromRange) };
            double Threat(EnemyNpc x)
            {
                var f=CombatService.Forecast(x,p,0,x.DamageDie);
                return f.HitChance*(f.Lowest+f.Highest)/2;
            }
            var best=(Value:double.MinValue,Target:targets[0],Move:arts.Basics[0]);
            void Offer(double value,EnemyNpc x,AttackMove move) { if(value>best.Value)best=(value,x,move); }
            foreach(var x in targets)
            {
                double plain=arts.Basics.Max(m=>Average(arts.Preview(m,x,Spot(x)),x.Health));
                double focus=1-x.Health/100.0; // Yaralı düşmanı bitir.
                foreach(var m in arts.Basics)Offer(Average(arts.Preview(m,x,Spot(x)),x.Health)*focus,x,m);
                if(play==Play.Basic)continue;
                foreach(var a in arts.Techniques)
                {
                    if(arts.Block(a,x,Spot(x))!=null)continue;
                    var move=arts.MoveOf(a);
                    var f=arts.Preview(move,x,Spot(x));
                    double hit=f.HitChance,value=Average(f,x.Health),threat=Threat(x),left=Math.Max(0,x.Health-value);
                    if(left<2)hit*=.4;
                    value+=a.Id switch
                    {
                        "quick-cut"=>hit*(arts.Rank>=MasteryRank.Skilled?3:.4),
                        "armor-crush"=>hit*.2*plain,
                        "shield-break"=>hit*.1*plain,
                        "stunning-blow"=>hit*(x.IsBoss?.1*threat:threat),
                        "rapier-disarm" or "grapple-disarm"=>hit*2*(.35*threat),
                        "off-balance"=>hit*(.15*threat+.12*plain+(arts.Rank>=MasteryRank.Skilled?.8:0)),
                        "pinning-shot"=>hit*2*.12*threat,
                        "great-cleave"=>-.1*foes.Where(Here).Sum(Threat),
                        _=>0
                    };
                    if(a.Kind==TechniqueKind.Aim && !arts.Aimed(x))value/=2;
                    if(a.Kind==TechniqueKind.Sweep)value=targets.Sum(y=>Average(arts.Preview(move,y,Spot(y)),y.Health));
                    if(a.Kind==TechniqueKind.Counter)
                    {
                        // AC +2 ile en az bir yakın düşmanın ıskalama olasılığı.
                        double none=1;
                        foreach(var y in foes.Where(y=>Here(y) && !y.AttacksFromRange))none*=Math.Clamp(CombatService.Forecast(y,p,0,4).HitChance-.1,0,1);
                        value=(1-none)*value+.1*foes.Where(Here).Sum(Threat);
                    }
                    Offer(value*focus,x,move);
                }
            }
            void Swing(StrikeResult? result)
            {
                if(result==null)throw new InvalidOperationException("Geçersiz vuruş seçildi.");
                t.Swings++;
                if(result.Roll.IsHit)t.Hits++;
                if(result.Roll.IsHit && result.Roll.IsCritical)t.Crits++;
                t.Damage+=result.Lost;
                if(result.Effects.Any(e=>e is StunEffect or DisarmedEffect or OffBalanceEffect or PinnedEffect))t.Control++;
            }
            t.Actions++;
            if(best.Move.Technique is { } used)
            {
                t.Arts++;
                bool aiming=used.Kind==TechniqueKind.Aim && !arts.Aimed(best.Target);
                if(!arts.Use(used,best.Target,Spot(best.Target)))throw new InvalidOperationException(used.Id+" kapalıyken seçildi.");
                if(used.Kind==TechniqueKind.Sweep)foreach(var x in targets)Swing(arts.Strike(best.Move,x,Spot(x)));
                else if(used.Kind!=TechniqueKind.Counter && !aiming)Swing(arts.Strike(best.Move,best.Target,Spot(best.Target)));
            }
            else Swing(arts.Strike(best.Move,best.Target,Spot(best.Target)));

            foreach(var x in foes)
            {
                if(!Here(x) || !p.IsAlive)continue;
                var (step,_)=EnemyTurns.Begin(x,intents[x]);
                if(step==EnemyStep.Flees) { gone.Add(x); continue; }
                if(step==EnemyStep.Falls)continue;
                if(step==EnemyStep.Strikes)
                {
                    var (roll,_)=EnemyTurns.Strike(x,p,intents[x],combat);
                    if(arts.Counter(x,roll) is { } riposte)Swing(arts.Strike(riposte,x,new(turn,foes.Count(Here))));
                }
                intents[x]=x.Behavior.Choose(x,p,turn+1);
            }
            p.DefenseBonus=0;
            arts.EndRound();
            while(p.IsAlive && p.StatusEffects.AdvanceTurn(p).Any(x=>x.SkipsTurn))
            {
                turn++; t.Turns++;
                foreach(var x in foes.Where(Here).ToArray())
                    if(p.IsAlive && EnemyTurns.Begin(x,intents[x]).Step==EnemyStep.Strikes)EnemyTurns.Strike(x,p,intents[x],combat);
            }
        }
        bool won=p.IsAlive;
        t.Taken+=start-p.Health;
        if(won)
        {
            t.Wins++;
            t.Points+=arts.Practice.Finish(p,foes.Any(x=>!x.IsAlive)).Sum(x=>x.Points);
        }
        return won;
    }

    // Kariyer: haritadaki sıradan karşılaşmalar tek silahla. Kaçıncı savaşta hangi seviyeye ulaşılıyor?
    internal static (int Battles,int Level)[] Career(WeaponFamily family,int seed)
    {
        var random=new Random(seed);
        var p=Hero(1);
        Arm(p,family,MasteryRank.Novice);
        var marks=new List<(int,int)>();
        for(int battle=1;battle<=400 && marks.Count<4;battle++)
        {
            string tier=p.Level<3?"common":p.Level<6?"uncommon":"elite";
            var pool=Enemies.Enemies.Where(x=>x.Tier==tier && x.Biome!=Biome.Corrupted).ToArray();
            int count=p.Level<3?1:random.Next(3)==0?1:p.Level<5?2:random.Next(2)+2;
            var foes=Enumerable.Range(0,count).Select(_=>EnemyCatalog.Create(pool[random.Next(pool.Length)])).ToArray();
            p.Heal(999); p.Injuries.Clear(); p.StatusEffects.Clear();
            var before=p.Mastery.Rank(family);
            if(!Fight(p,foes,Play.Arts,random,new Tally())) { p.RestoreState(p.MaxHealth,0); continue; }
            p.AddExperience(foes.Where(x=>!x.IsAlive).Sum(x=>x.RewardExperience));
            for(var r=before;r<p.Mastery.Rank(family);r++)marks.Add((battle,p.Level));
        }
        return marks.ToArray();
    }

    public static IEnumerable<string> Lines(int samples=1000)
    {
        static string N(double x)=>x.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);
        yield return "aile,ustalik,oyun,dusman,seviye,kazanma,tur,tur_basi_hasar,isabet,kritik,alinan_hasar,kontrol_orani,teknik_orani,puan";
        var modes=new (MasteryRank Rank,Play Play)[]{(MasteryRank.Novice,Play.Basic),(MasteryRank.Apprentice,Play.Arts),(MasteryRank.Skilled,Play.Arts),(MasteryRank.Expert,Play.Arts),(MasteryRank.Grandmaster,Play.Basic),(MasteryRank.Grandmaster,Play.Arts)};
        var cases=(from foe in Foes from family in WeaponFamilyCatalog.All from m in modes select (foe,family,m.Rank,m.Play)).ToArray();
        // Her satır kendi tohumuyla çalışır. Aynı anda koşmaları sonucu değiştirmez.
        var rows=cases.AsParallel().AsOrdered().WithDegreeOfParallelism(Threads).Select(x=>Measure(x.family,x.Rank,x.Play,x.foe,samples)).ToArray();
        for(int i=0;i<cases.Length;i++)
        {
            var (foe,family,rank,play)=cases[i];
            var r=rows[i];
            yield return string.Join(",",family.Name,WeaponMastery.RankName(rank),play==Play.Basic?"temel":"teknikli",foe.Name.Replace(","," /"),foe.Level,N(r.Wins),N(r.Turns),N(r.Dpt),N(r.Hit),N(r.Crit),N(r.Taken),N(r.Control),N(r.Arts),N(r.Points));
        }
        yield return "";
        yield return "aile,cirak_savas,deneyimli_savas,usta_savas,buyuk_usta_savas,buyuk_usta_karakter_seviyesi";
        foreach(var family in WeaponFamilyCatalog.All)
        {
            var runs=Enumerable.Range(1,40).AsParallel().AsOrdered().WithDegreeOfParallelism(Threads).Select(seed=>Career(family,seed)).Where(x=>x.Length==4).ToArray();
            yield return family.Name+","+string.Join(",",Enumerable.Range(0,4).Select(i=>N(runs.Average(x=>x[i].Battles))))+","+N(runs.Average(x=>x[3].Level));
        }
    }
}

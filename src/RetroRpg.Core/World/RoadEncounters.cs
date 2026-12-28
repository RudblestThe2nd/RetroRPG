using System.Numerics;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.World;

public enum RoadMeeting { None, Hunter, Enemies }
// Caught: baskın yenir. Avoided: görünmeden geçilir. Spotted: doğal 20, pusuyu önce oyuncu görür.
public enum RoadOutcome { Caught, Avoided, Spotted }

// Yolda karşılaşma çıkıp çıkmayacağının tek kuralı. Ekran yalnız sonucu gösterir.
// Zarlar dünyanın tohumundan ve oyun saatinden çıkar. Aynı saatte aynı sonuç gelir,
// bu yüzden rotayı iptal etmek ya da kaydı yeniden yüklemek yeni zar vermez.
public sealed class RoadEncounters(GameSession s)
{
    public const int Gap = 18;          // iki karşılaşma arasındaki en az oyun saati
    public const int ShortTrip = 12;    // bundan kısa yolculukta en çok bir karşılaşma olur
    public const int SafeHexes = 2;     // yerleşimlerin ve adı olan durakların sakin çevresi
    public const int Chance = 15;       // tehlikeli bir altıgene girilen saatte, yüzde
    public const int Dc = 10;

    // Kayıttaki sayılar: son karşılaşmanın saati, bitmemiş yolculuğun karşılaşma sayısı,
    // yarıda durunca kullanılmadan kalan dolanma saati.
    private const string LastKey = "road:last", MetKey = "road:met", CreditKey = "road:credit";
    private int Read(string key, int missing) => int.TryParse(s.Flags.GetValueOrDefault(key), out int value) ? value : missing;
    private void Write(string key, int value)
    {
        if (value == 0) s.Flags.Remove(key);
        else s.Flags[key] = value.ToString();
    }

    private int _limit = 1;
    // Kampta hareketli geçen gece de aradan sayılır. Baskından çıkan yolcu sabah yeniden pusuya düşmez.
    private int LastHour => Math.Max(Read(LastKey, -Gap), Read("camp:last", -Gap));
    public int Met => Read(MetKey, 0);

    // Yola çıkış. Yarıda bırakılan yolculuk yeniden başlatılınca karşılaşma sayısı kaldığı yerden sürer.
    // Dönen sayı, süreli işlere eklenecek dolanma saatidir.
    public int SetOut(TravelPlan plan)
    {
        _resume = null;
        _limit = plan.Hours < ShortTrip ? 1 : 2;
        int credit = Read(CreditKey, 0);
        Write(CreditKey, Math.Max(0, credit - plan.Around));
        return Math.Max(0, plan.Around - credit);
    }

    // Oyuncu yolda durdu. Yürünmeyen dolanma saatleri ayrılır, yeniden yola çıkınca ikinci kez eklenmez.
    public void Stop(int goal) => Write(CreditKey, Read(CreditKey, 0) + RoutePlanner.Plan(s, goal).Around);

    // Hedefe varınca yolculuk kapanır, sonraki yolculuk sıfırdan sayar.
    public void Arrive() => s.Flags.Remove(MetKey);

    // Yeni bir altıgene girilince sorulur. Karşılaşma çıkarsa saati ve sayısı hemen yazılır.
    public RoadMeeting Enter(int node, bool end)
    {
        if (!Allowed(node)) return RoadMeeting.None;
        var meeting = !end && s.Justice.MeetHunter() ? RoadMeeting.Hunter
            : s.Map.Get(s.CurrentHex) is { IsDangerous: true, IsForcedCombat: false } && Draw("yol", 100) < Chance ? RoadMeeting.Enemies
            : RoadMeeting.None;
        if (meeting == RoadMeeting.None) return meeting;
        s.Flags[LastKey] = s.TotalHours.ToString();
        Write(MetKey, Met + 1);
        return meeting;
    }

    private bool Allowed(int node) =>
        s.TotalHours - LastHour >= Gap && Met < _limit && !RoadNetwork.World.OnWater(node) && !NearStop(node);

    // Yol haritada nereden geçiyorsa oradan ölçülür. Hikâye hücresi haritada başka yerde duran duraklar da doğru çalışır.
    public bool NearStop(int node)
    {
        RoadNetwork roads = RoadNetwork.World;
        HexCoordinate here = HexAt(roads[node]);
        return roads.Places(s.Map).Any(place => HexAt(roads[place]).DistanceTo(here) <= SafeHexes || Steps(roads[place], roads[node]) <= SafeHexes + .5f);
    }
    // Altıgen sınırına denk gelen nokta durağın dibinde bile üç altıgen uzakta sayılabiliyor. Bu yüzden gerçek uzaklığa da bakılır.
    private static float Steps(Vector2 a, Vector2 b) => ((a - b) / new Vector2(48, 66)).Length();
    private static HexCoordinate HexAt(Vector2 point)
    {
        int row = (int)Math.Round((point.Y - 1023) / 66);
        return new((int)Math.Round((point.X - RoadNetwork.Width / 2f) / 48 - row / 2f), row);
    }

    // d20 + Bilgelik + iz sürme − sis. Doğal 1 hep yakalanır, doğal 20 pusuyu önce görür.
    public D20Roll Roll() => new(Draw("zar", 20) + 1, Bonuses.Sum(x => x.Value));
    public (string Name, int Value)[] Bonuses => new (string Name, int Value)[]
    {
        ("Bilgelik", CharacterStats.Modifier(s.Player.Stats.Wisdom)), ("İz sürme", s.Factions.TrackBonus), (s.Weather.Here.Name, -s.Weather.Here.Scout)
    }.Where(x => x.Value != 0).ToArray();
    public static RoadOutcome Outcome(D20Roll roll) => roll.IsNaturalTwenty ? RoadOutcome.Spotted
        : !roll.IsNaturalOne && roll.Total >= Dc ? RoadOutcome.Avoided : RoadOutcome.Caught;

    // Savaşa ya da avcıya bölünen yolculuk. Kayda girmez: yüklenen oyunda piyon kendiliğinden yürümez.
    private (int Goal, int Node, int Hour, bool Rough)? _resume;
    public void Interrupt(int goal, bool rough) => _resume = (goal, s.RoadNode, s.TotalHours, rough);
    // Oyuncu hâlâ yolun kesildiği yerdeyse yolculuğun hedefini bir kez verir.
    public (int Goal, bool Rough)? TakeResume()
    {
        var waiting = _resume;
        _resume = null;
        return waiting is { } trip && trip.Node == s.RoadNode && trip.Hour == s.TotalHours ? (trip.Goal, trip.Rough) : null;
    }

    private int Draw(string key, int range)
    {
        uint h = 2166136261;
        foreach (char c in $"{s.Flags.GetValueOrDefault("social:seed")}{key}{s.TotalHours}") h = unchecked((h ^ c) * 16777619);
        // Ardışık saatler benzer sonuç vermesin diye son bir karıştırma.
        h = unchecked((h ^ h >> 15) * 2246822519);
        h ^= h >> 13;
        return (int)(h % range);
    }
}

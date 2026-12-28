using RetroRpg.Core.Common;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.World;

public enum Season { Spring, Summer, Autumn, Winter }

// Haritanın kendi havası olan bölgeleri. Maden ağızları ve mor bölge havadan etkilenmez.
public enum Climate { None, Plains, Wetland, Coast, Desert, North, Pines, Ash }

// Bir hava durumunun bütün sayıları. Yol, kamp, savaş ve ekranlar bu tek tanımı okur.
public sealed record Sky(string Id, string Name)
{
    public bool Severe { get; init; }     // Bölgenin zayıf yolunu kapatır, insanları içeri alır.
    public bool Wet { get; init; }
    public bool Cold { get; init; }       // Ateşsiz uyku yarı dinlendirir.
    public int Slow { get; init; }        // Her üç bölgeden kaçında yol bir saat uzar.
    public int Fire { get; init; }        // Kamp ateşi zarına eklenen zorluk.
    public int Ranged { get; init; }      // Uzaktan saldırıda isabet kaybı. İki taraf için de geçerlidir.
    public int Melee { get; init; }       // Yakın saldırıda isabet kaybı. İki taraf için de geçerlidir.
    public int Flee { get; init; }        // Kaçış zarına eklenen değer.
    public int Scout { get; init; }       // Haritada pusuyu sezme zarından düşen değer.

    // Göz yarasıyla görüş kaybı toplanmaz, ağır olan geçer.
    public int Toll(bool ranged, int eyePenalty = 0) => ranged ? Math.Max(0, Ranged - eyePenalty) : Melee;

    // Savaş penceresinde ve denetimde gösterilen kısa özet.
    public string BattleText
    {
        get
        {
            var parts = new List<string>();
            if (Ranged > 0) parts.Add($"uzak −{Ranged}");
            if (Melee > 0) parts.Add($"yakın −{Melee}");
            if (Flee != 0) parts.Add($"kaçış {(Flee > 0 ? "+" : "−")}{Math.Abs(Flee)}");
            return string.Join(", ", parts);
        }
    }

    public static readonly Sky Clear = new("clear", "Açık");
    public static readonly Sky Rain = new("rain", "Yağmur") { Wet = true, Slow = 1, Fire = 2, Ranged = 1 };
    public static readonly Sky Downpour = new("downpour", "Sağanak") { Severe = true, Wet = true, Slow = 2, Fire = 4, Ranged = 2, Flee = -1 };
    public static readonly Sky Mud = new("mud", "Çamur") { Slow = 1, Flee = -1 };
    public static readonly Sky Fog = new("fog", "Sis") { Ranged = 2, Flee = 2, Scout = 2 };
    public static readonly Sky Gale = new("gale", "Sert rüzgâr") { Severe = true, Slow = 1, Fire = 3, Ranged = 2 };
    public static readonly Sky Snow = new("snow", "Kar") { Cold = true, Slow = 1, Fire = 2, Ranged = 1, Flee = -1 };
    public static readonly Sky Blizzard = new("blizzard", "Tipi") { Severe = true, Cold = true, Slow = 2, Fire = 4, Ranged = 3, Melee = 1, Flee = -2 };
    public static readonly Sky Sandstorm = new("sandstorm", "Kum fırtınası") { Severe = true, Slow = 2, Fire = 3, Ranged = 3, Melee = 1, Flee = -1 };
    public static readonly Sky Heat = new("heat", "Sıcak dalgası") { Slow = 1, Flee = -1 };
    public static readonly Sky Ash = new("ash", "Kül yağışı") { Slow = 1, Ranged = 1 };
    public static IReadOnlyList<Sky> All { get; } = [Clear, Rain, Downpour, Mud, Fog, Gale, Snow, Blizzard, Sandstorm, Heat, Ash];
}

// Ağır havanın kapatabildiği yol kesimi. Hepsinin yürünebilir bir dolanması vardır.
public sealed record WeatherRoad(RoadSection Section, Climate Climate, Sky Closing, string Reason);

// Oyun takvimi ve bölge havası. Aynı kayıt, bölge ve saat dilimi hep aynı sonucu verir.
// Hava kaydedilmez, kaydın sabit tohumundan hesaplanır. Bilgisayarın tarihi kullanılmaz.
public sealed class WorldWeather(GameSession session)
{
    public const int SeasonDays = 14, YearDays = 4 * SeasonDays, BlockHours = 6;
    // Buz mevsimin üçüncü günü tutar. Son yarım günde kimse geçide giremez, girmiş olan rahatça çıkar.
    public const int FreezeDay = 3, ThawHours = 12;

    // Ekran denetimleri ve havadan önce yazılmış testler sakin bir ilkbaharda koşar. Oyun bu değeri değiştirmez.
    public static bool Still { get; set; }
    // Denetimde istenen havayı kurar. null dönerse oyunun kendi havası geçer.
    public Func<Climate, int, Sky?>? Script { get; set; }

    private readonly Dictionary<(Climate, int), Sky> _known = [];
    private string? _seed;

    // Birinci mevsim gününün oyun günü. Yeni oyunda 1, havadan önce yazılmış kayıtta yüklendiği gündür.
    public int StartDay { get; private set; } = 1;
    internal void Restore(string? saved, int today)
    {
        StartDay = int.TryParse(saved, out int day) && day >= 1 && day <= today ? day : today;
        _known.Clear();
    }

    // ---- Takvim ----
    private int HoursIn(int hour) => Math.Max(0, hour - (StartDay - 1) * 24);
    public Season SeasonAt(int hour) => Still && Script is null ? Season.Spring : (Season)(HoursIn(hour) / 24 / SeasonDays % 4);
    public static int DayInSeason(int hoursIn) => hoursIn / 24 % SeasonDays + 1;
    public Season Now => SeasonAt(session.TotalHours);
    public int Today => DayInSeason(HoursIn(session.TotalHours));
    private int HoursToSeasonEnd(int hour) => SeasonDays * 24 - HoursIn(hour) % (SeasonDays * 24);
    public string DateText => $"{Name(Now)} {Today}";
    public static string Name(Season season) => season switch
    { Season.Spring => "İlkbahar", Season.Summer => "Yaz", Season.Autumn => "Sonbahar", _ => "Kış" };

    // ---- Bölge ----
    // Harita taslağındaki (1672 × 941) yerler. Her hücre en yakın noktanın iklimini alır, sınırda hava titremez.
    private static readonly (Climate Climate, int X, int Y)[] Anchors =
    [
        (Climate.North, 960, 60), (Climate.North, 1130, 130), (Climate.North, 1250, 90), (Climate.North, 1080, 250), (Climate.North, 1040, 325), (Climate.North, 1230, 250), (Climate.North, 910, 95), (Climate.North, 915, 175), (Climate.North, 915, 250), (Climate.North, 880, 305),
        (Climate.Pines, 1420, 120), (Climate.Pines, 1540, 90), (Climate.Pines, 1560, 180), (Climate.Pines, 1470, 170),
        (Climate.Plains, 900, 420), (Climate.Plains, 1030, 430), (Climate.Plains, 1160, 400), (Climate.Plains, 1290, 330), (Climate.Plains, 1450, 300), (Climate.Plains, 1560, 300), (Climate.Plains, 1500, 420), (Climate.Plains, 850, 480), (Climate.Plains, 1300, 440),
        (Climate.Ash, 480, 60), (Climate.Ash, 620, 60), (Climate.Ash, 760, 90), (Climate.Ash, 835, 130), (Climate.Ash, 450, 160), (Climate.Ash, 600, 165),
        (Climate.None, 120, 60), (Climate.None, 260, 90), (Climate.None, 170, 180), (Climate.None, 110, 260), (Climate.None, 270, 240), (Climate.None, 330, 290), (Climate.None, 520, 300),
        (Climate.None, 650, 240), (Climate.None, 720, 260), (Climate.None, 820, 250), (Climate.None, 720, 330), (Climate.None, 855, 200), (Climate.None, 850, 235),
        (Climate.Wetland, 120, 400), (Climate.Wetland, 320, 352), (Climate.Wetland, 260, 400), (Climate.Wetland, 440, 400), (Climate.Wetland, 570, 410), (Climate.Wetland, 660, 440), (Climate.Wetland, 150, 560), (Climate.Wetland, 260, 560), (Climate.Wetland, 420, 520),
        (Climate.Wetland, 560, 560), (Climate.Wetland, 700, 500), (Climate.Wetland, 150, 780), (Climate.Wetland, 300, 780), (Climate.Wetland, 400, 650), (Climate.Wetland, 570, 660),
        (Climate.Coast, 720, 620), (Climate.Coast, 900, 600), (Climate.Coast, 850, 700), (Climate.Coast, 640, 760), (Climate.Coast, 760, 830), (Climate.Coast, 1000, 740), (Climate.Coast, 1100, 810), (Climate.Coast, 1250, 760), (Climate.Coast, 1120, 720), (Climate.Coast, 1295, 885),
        (Climate.Desert, 1000, 510), (Climate.Desert, 1335, 755), (Climate.Desert, 1120, 500), (Climate.Desert, 1250, 490), (Climate.Desert, 1330, 580), (Climate.Desert, 1100, 640), (Climate.Desert, 1260, 640), (Climate.Desert, 1500, 490), (Climate.Desert, 1550, 620),
        (Climate.Desert, 1450, 740), (Climate.Desert, 1400, 890), (Climate.Desert, 1580, 830)
    ];
    private static readonly Dictionary<HexCoordinate, Climate> Zones = [];
    public static Climate ClimateOf(HexCoordinate hex)
    {
        lock (Zones)
        {
            if (Zones.TryGetValue(hex, out var climate)) return climate;
            float x = (RoadNetwork.Width / 2f + 48 * (hex.Q + hex.R / 2f)) * 1672 / RoadNetwork.Width, y = (1023 + 66 * hex.R) * 941f / RoadNetwork.Height;
            return Zones[hex] = ClimateNear(x, y);
        }
    }
    // Harita taslağındaki bir noktanın iklimi. Mevsim boyaması ve hava aynı sınırları kullanır.
    public static Climate ClimateNear(float x, float y) => Anchors.MinBy(a => (a.X - x) * (a.X - x) + (a.Y - y) * (a.Y - y)).Climate;
    public static string Name(Climate climate) => climate switch
    {
        Climate.Plains => "Ova", Climate.Wetland => "Sazlık ve orman", Climate.Coast => "Kıyı", Climate.Desert => "Çöl",
        Climate.North => "Buzul", Climate.Pines => "Çam geçidi", Climate.Ash => "Kül Yaylası", _ => "Kapalı yol"
    };
    private static readonly Dictionary<string, Climate> Towns = new()
    {
        ["greenford"] = Climate.Plains, ["citadel"] = Climate.Plains, ["windmill"] = Climate.Plains, ["birch"] = Climate.Wetland, ["weir"] = Climate.Wetland,
        ["reeds"] = Climate.Wetland, ["roots"] = Climate.Wetland, ["port"] = Climate.Coast, ["coral"] = Climate.Coast, ["bay"] = Climate.Coast,
        ["amber"] = Climate.Desert, ["salt"] = Climate.Desert, ["aqueduct"] = Climate.Desert, ["glacier"] = Climate.North, ["frost"] = Climate.Pines, ["ash"] = Climate.Ash
    };
    // Maden yerleşimleri (Arduvaz ve Fenerli Maden) listede yoktur, yer altında hava işlemez.
    public static Climate ClimateOf(string town) => Towns.GetValueOrDefault(town);

    // ---- Hava ----
    // Yüzde olasılıklar. Kalan pay açık havadır. Sıcak dalgası yalnız öğle diliminde çıkar.
    private static (Sky Sky, int Chance)[] Odds(Climate climate, Season season) => (climate, season) switch
    {
        (Climate.Plains, Season.Spring) => [(Sky.Rain, 22), (Sky.Downpour, 8), (Sky.Fog, 6)],
        (Climate.Plains, Season.Summer) => [(Sky.Rain, 10), (Sky.Downpour, 4), (Sky.Heat, 25)],
        (Climate.Plains, Season.Autumn) => [(Sky.Rain, 24), (Sky.Downpour, 12), (Sky.Fog, 14)],
        (Climate.Plains, _) => [(Sky.Snow, 28), (Sky.Fog, 12), (Sky.Downpour, 4)],
        (Climate.Wetland, Season.Spring) => [(Sky.Rain, 24), (Sky.Downpour, 10), (Sky.Fog, 14)],
        (Climate.Wetland, Season.Summer) => [(Sky.Rain, 14), (Sky.Downpour, 6), (Sky.Fog, 8), (Sky.Heat, 15)],
        (Climate.Wetland, Season.Autumn) => [(Sky.Rain, 22), (Sky.Downpour, 13), (Sky.Fog, 20)],
        (Climate.Wetland, _) => [(Sky.Rain, 14), (Sky.Snow, 12), (Sky.Fog, 24)],
        (Climate.Coast, Season.Spring) => [(Sky.Rain, 14), (Sky.Gale, 8), (Sky.Fog, 12)],
        (Climate.Coast, Season.Summer) => [(Sky.Rain, 8), (Sky.Gale, 5), (Sky.Heat, 18)],
        (Climate.Coast, Season.Autumn) => [(Sky.Rain, 18), (Sky.Gale, 14), (Sky.Fog, 12)],
        (Climate.Coast, _) => [(Sky.Rain, 18), (Sky.Gale, 18), (Sky.Fog, 14)],
        (Climate.Desert, Season.Spring) => [(Sky.Sandstorm, 10), (Sky.Heat, 25)],
        (Climate.Desert, Season.Summer) => [(Sky.Sandstorm, 14), (Sky.Heat, 80)],
        (Climate.Desert, Season.Autumn) => [(Sky.Sandstorm, 12), (Sky.Rain, 4), (Sky.Heat, 20)],
        (Climate.Desert, _) => [(Sky.Sandstorm, 8), (Sky.Rain, 8), (Sky.Fog, 4)],
        (Climate.North, Season.Spring) => [(Sky.Snow, 26), (Sky.Blizzard, 8), (Sky.Fog, 8)],
        (Climate.North, Season.Summer) => [(Sky.Rain, 12), (Sky.Snow, 6), (Sky.Fog, 10)],
        (Climate.North, Season.Autumn) => [(Sky.Snow, 28), (Sky.Blizzard, 12), (Sky.Fog, 10)],
        (Climate.North, _) => [(Sky.Snow, 32), (Sky.Blizzard, 26)],
        (Climate.Pines, Season.Spring) => [(Sky.Rain, 14), (Sky.Snow, 14), (Sky.Blizzard, 3), (Sky.Fog, 10)],
        (Climate.Pines, Season.Summer) => [(Sky.Rain, 16), (Sky.Fog, 10)],
        (Climate.Pines, Season.Autumn) => [(Sky.Rain, 14), (Sky.Snow, 14), (Sky.Blizzard, 7), (Sky.Fog, 14)],
        (Climate.Pines, _) => [(Sky.Snow, 32), (Sky.Blizzard, 20)],
        (Climate.Ash, _) => [(Sky.Ash, 28)],
        _ => []
    };

    private int Draw(string key, int range)
    {
        uint h = 2166136261;
        foreach (char c in _seed + "hava" + key) h = unchecked((h ^ c) * 16777619);
        // Ardışık dilimler benzer başlamasın diye son bir karıştırma.
        h = unchecked((h ^ h >> 15) * 2246822519); h ^= h >> 13;
        return (int)(h % range);
    }

    private Sky Raw(Climate climate, int block)
    {
        int draw = Draw($"{climate}{block}", 100);
        foreach (var (sky, chance) in Odds(climate, SeasonAt(block * BlockHours)))
        {
            if (draw < chance) return sky == Sky.Heat && block % 4 != 2 ? Sky.Clear : sky;
            draw -= chance;
        }
        return Sky.Clear;
    }

    public Sky In(Climate climate, int hour)
    {
        if (climate == Climate.None) return Sky.Clear;
        if (Script?.Invoke(climate, hour) is { } told) return told;
        if (Still) return Sky.Clear;
        // İlk gün her yer açıktır. Tohumu henüz atılmamış kayıt da bu güne denk gelir.
        if (HoursIn(hour) < 24 || !session.Flags.TryGetValue("social:seed", out string? seed)) return Sky.Clear;
        if (seed != _seed) { _known.Clear(); _seed = seed; }
        int block = hour / BlockHours;
        if (_known.TryGetValue((climate, block), out var known)) return known;
        Sky sky = Raw(climate, block), before = Raw(climate, block - 1);
        // Ağır hava en çok iki dilim sürer. Beklemek her zaman gerçek bir seçenektir.
        if (sky.Severe && before.Severe && Raw(climate, block - 2).Severe)
            sky = sky == Sky.Downpour ? Sky.Rain : sky == Sky.Blizzard ? Sky.Snow : Sky.Clear;
        if (sky == Sky.Clear && before == Sky.Downpour) sky = Sky.Mud;
        return _known[(climate, block)] = sky;
    }

    public Sky At(HexCoordinate hex, int hour) => In(ClimateOf(hex), hour);
    public Sky Town(string key) => In(ClimateOf(key), session.TotalHours);
    // Bir bölgede kampa ve savaşa işleyen hava. Maden kovuğunda ve mor bölgede dışarısı işlemez.
    public Sky Over(HexTile tile) => tile.Biome is Biome.Underground or Biome.Corrupted ? Sky.Clear : At(tile.Coordinate, session.TotalHours);
    public Sky Here => session.Map.Get(session.CurrentHex) is { } tile ? Over(tile) : Sky.Clear;

    // Bu hava kaç saat daha sürer? Çok uzun süren sakin havada üst sınır döner.
    public int HoursLeft(Climate climate, int hour)
    {
        Sky now = In(climate, hour);
        int left = 1;
        while (left < 48 && In(climate, hour + left) == now) left++;
        return left;
    }

    // ---- Yol ----
    public static IReadOnlyList<WeatherRoad> Weak { get; } =
    [
        new(RoadSection.SnowSlope, Climate.North, Sky.Blizzard, "Tipi dağ eteğini kapattı"),
        new(RoadSection.PineRiver, Climate.Pines, Sky.Blizzard, "Tipi ırmak boyunu kapattı"),
        new(RoadSection.FieldRoad, Climate.Plains, Sky.Downpour, "Sağanak tarla yolunu bastı"),
        new(RoadSection.MarshFalls, Climate.Wetland, Sky.Downpour, "Sağanak şelale geçidini taşırdı"),
        new(RoadSection.DuneRoad, Climate.Desert, Sky.Sandstorm, "Kum fırtınası kervan yolunu örttü"),
        new(RoadSection.CoastRoad, Climate.Coast, Sky.Gale, "Sert rüzgâr dalgayı kıyı yoluna atıyor")
    ];
    public static WeatherRoad? WeakRoad(RoadSection section) => Weak.FirstOrDefault(x => x.Section == section);

    public bool Closes(RoadSection section, int hour) => section == RoadSection.FrozenFall ? !IceHolds(hour)
        : WeakRoad(section) is { } road && In(road.Climate, hour) == road.Closing;

    // Donmuş şelale yalnız kışın geçittir.
    public bool IceHolds(int hour) => SeasonAt(hour) == Season.Winter && DayInSeason(HoursIn(hour)) >= FreezeDay && HoursToSeasonEnd(hour) > ThawHours;
    public int IceHours => IceHolds(session.TotalHours) ? HoursToSeasonEnd(session.TotalHours) - ThawHours : 0;

    public string IceText => IceHours > 2 * 24 ? $"{IceHours / 24} gün" : $"{IceHours} saat";

    // Hava bu bölgeye girişi bir saat uzatır mı? Hesap bölgenin yerine bağlıdır, rota önizlemesi ile yürüyüş aynı sonucu verir.
    public bool Slows(HexCoordinate hex, int hour) => ((hex.Q + 2 * hex.R) % 3 + 3) % 3 < At(hex, hour).Slow;

    // ---- Pazar ----
    // Yalnız yiyecek oynar. Hasat eken köylerde ucuzlatır, kış herkeste, en çok kuzeyde pahalandırır.
    public int PriceShift(string town, string category) => category != "food" ? 0 : (Now, ClimateOf(town)) switch
    {
        (Season.Autumn, Climate.Plains or Climate.Wetland) => -25,
        (Season.Winter, Climate.North or Climate.Pines) => 30,
        (Season.Winter, _) => 10,
        _ => 0
    };
    public int StockShift(string town, string category) => PriceShift(town, category) < 0 ? 3 : 0;
    public string PriceNote(string town, string category) => PriceShift(town, category) switch
    { 0 => "", < 0 => "Hasat bol, yiyecek ucuz.", _ => "Kış, yiyecek pahalı." };
}

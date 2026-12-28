using System.Text.Json;
using RetroRpg.Core.Characters;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// Etkin kutsama. Deed: hangi davranışın karşılığı. Mark: söz verildiği andaki sayı, sözün tutulup tutulmadığı buradan okunur.
public sealed record FaithVow(string God, string Deed, int From, int Until, int Mark, bool Done = false);
// Bozulan sözün gölgesi. Süresi dolunca, kefaretle ya da inanç bırakılınca kalkar.
public sealed record FaithShadow(string God, int Until);

// Günlükteki tek satır: tutulacak söz ya da ödenecek kefaret.
public sealed class FaithRecord(string id, string title, string description, QuestObjective objective) : Quest(id, title, description, [objective])
{
    public override string KindName => "SÖZ";
}

// Tanrılar ve inanç. Bütün durum “faith:” bayraklarındadır, puan tutulmaz.
// Oyuncu bir tapınakta kendi yaptığı bir şeyi anlatır, süreli tek bir kutsama alır ve karşılığında söz verir.
// İnanç seçmemek her yerde geçerlidir. Tanrılar hiçbir kararı değiştirmez, yalnız rüyada ve küçük işaretlerde görünür.
public static partial class Faith
{
    public const int CalmHours = 24, ShadowHours = 48;
    private const string GodKey = "faith:god", VowKey = "faith:vow", ShadowKey = "faith:shadow", NewsKey = "faith:news";

    public static FaithGod Find(string id) => All.Single(x => x.Id == id);
    private static int Now(GameSession s) => s.TotalHours;
    private static int Number(GameSession s, string key) => int.TryParse(s.Flags.GetValueOrDefault(key), out int value) ? value : 0;
    private static T? Read<T>(GameSession s, string key) where T : class => s.Flags.TryGetValue(key, out string? raw) ? JsonSerializer.Deserialize<T>(raw) : null;
    private static void Write<T>(GameSession s, string key, T value) => s.Flags[key] = JsonSerializer.Serialize(value);

    // ---- Durum ----
    // Son söz verilen tanrı ya da boş metin. Kutsama bitince de inanç sürer.
    public static string Current(GameSession s) => s.Flags.GetValueOrDefault(GodKey, "");
    public static FaithVow? Vow(GameSession s) => Read<FaithVow>(s, VowKey);
    public static FaithShadow? Shadow(GameSession s) => Read<FaithShadow>(s, ShadowKey);
    public static bool Owes(GameSession s, string god) => s.Flags.ContainsKey("faith:debt:" + god);
    public static int Kept(GameSession s, string god) => Number(s, "faith:kept:" + god);
    public static int Broke(GameSession s, string god) => Number(s, "faith:broke:" + god);
    public static bool Visited(GameSession s, string god) => s.Flags.ContainsKey("faith:visit:" + god);
    public static int VisitCount(GameSession s) => All.Count(x => Visited(s, x.Id));
    // Tapınakta okumuş ya da tapınağın yanında büyümüş biri sekizinin yerini baştan bilir.
    public static bool Schooled(GameSession s) => s.Player.Background.Id == "temple-student" ||
        s.Player.Background.Choices.Any(x => x.Id is "origin-temple" or "education-temple");
    public static bool Knows(GameSession s, string god) => Schooled(s) || Visited(s, god) || s.Flags.ContainsKey("faith:hint:" + god);
    public static void Learn(GameSession s, string god) => s.Flags["faith:hint:" + god] = "1";
    public static void Visit(GameSession s, string god) => s.Flags.TryAdd("faith:visit:" + god, Now(s).ToString());

    // ---- Söz ----
    // Yeni söz eskisinin yerine geçer. Başka bir tanrıya verilen söz eski kutsamayı da gölgesini de götürür, eski tapınaktaki borç orada kalır.
    public static bool CanSwear(GameSession s, string god) => !Owes(s, god) && Vow(s)?.God != god;
    public static bool Swear(GameSession s, string god, string deed)
    {
        if (!CanSwear(s, god) || !Stories(s, god).Any(x => x.Id == deed && Open(s, x, god))) return false;
        var info = Find(god);
        s.Flags["faith:told:" + deed] = god;
        s.Flags.Remove("faith:paid:" + deed);
        s.Flags.Remove(ShadowKey);
        s.Flags[GodKey] = god;
        Write(s, VowKey, new FaithVow(god, deed, Now(s), Now(s) + info.Hours, info.Count(s)));
        Refresh(s);
        return true;
    }

    // İnancı bırakmak ne ceza ne ödüldür. Kutsama ve gölge kalkar, suç, itibar ve anlatılmış davranışlar olduğu gibi kalır.
    public static void Leave(GameSession s)
    {
        foreach (string key in new[] { GodKey, VowKey, ShadowKey }) s.Flags.Remove(key);
        Refresh(s);
    }

    // Kefaret. Bozulan sözün borcunu kapatır ya da ağır bir davranışı anlatılabilir hâle getirir.
    public static bool Atone(GameSession s, string god, string deed = "")
    {
        bool owes = Owes(s, god);
        if (!owes && !Stories(s, god).Any(x => x.Id == deed && !Open(s, x, god))) return false;
        if (owes)
        {
            s.Flags.Remove("faith:debt:" + god);
            if (Shadow(s)?.God == god) s.Flags.Remove(ShadowKey);
        }
        else s.Flags["faith:paid:" + deed] = "1";
        Refresh(s);
        s.AdvanceHours(Find(god).LaborHours);
        return true;
    }

    // Saat ilerleyince bir kez bakılır. Ekran açmak ya da kayıt yüklemek sözü ne tutar ne bozar.
    internal static void Tick(GameSession s)
    {
        if (Vow(s) is { } vow)
        {
            var god = Find(vow.God);
            int count = god.Count(s) - vow.Mark;
            if (god.Needs == 0 && count > 0) Break(s, vow);
            else
            {
                if (god.Needs > 0 && !vow.Done && count >= god.Needs) Write(s, VowKey, vow = vow with { Done = true });
                if (Now(s) >= vow.Until)
                {
                    if (god.Needs > 0 && !vow.Done) Break(s, vow);
                    else Keep(s, vow);
                }
            }
        }
        if (Shadow(s) is { } shadow && Now(s) >= shadow.Until)
        {
            s.Flags.Remove(ShadowKey);
            s.Flags[NewsKey] = $"{Find(shadow.God).Shadow} kalktı.";
        }
        Refresh(s);
    }

    private static void Keep(GameSession s, FaithVow vow)
    {
        s.Flags.Remove(VowKey);
        s.Flags["faith:kept:" + vow.God] = (Kept(s, vow.God) + 1).ToString();
        s.Flags[NewsKey] = $"Sözünü tuttun. {Find(vow.God).Favor} sona erdi.";
    }

    private static void Break(GameSession s, FaithVow vow)
    {
        var god = Find(vow.God);
        s.Flags.Remove(VowKey);
        s.Flags["faith:broke:" + vow.God] = (Broke(s, vow.God) + 1).ToString();
        s.Flags["faith:debt:" + vow.God] = Now(s).ToString();
        if (god.Shadow != "") Write(s, ShadowKey, new FaithShadow(god.Id, Now(s) + ShadowHours));
        s.Flags[NewsKey] = $"Verdiğin söz bozuldu. {god.Favor} kalktı, günlüğüne bak.";
    }

    // Haritada bir kez okunan kısa haber.
    public static string TakeNews(GameSession s) => s.Flags.Remove(NewsKey, out string? text) ? text : "";

    // ---- Etkiler. Önizleme ile gerçek hesap aynı yöntemi okur ----
    public static bool Blessed(GameSession s, string god, int? hour = null) => Vow(s) is { } vow && vow.God == god && (hour ?? Now(s)) < vow.Until;
    private static bool Shadowed(GameSession s, string god) => Shadow(s) is { } shadow && shadow.God == god && Now(s) < shadow.Until;

    // Zarlara ve savaşa giden tek sayı. Oyuncunun üstüne yazılır, böylece her zar ve her önizleme onu kendiliğinden görür.
    internal static void Refresh(GameSession s)
    {
        string blessed = Vow(s) is { } vow && Now(s) < vow.Until ? vow.God : "", dark = Shadow(s) is { } shadow && Now(s) < shadow.Until ? shadow.God : "";
        s.Player.Favor = (blessed, dark) switch
        {
            ("aharon", _) => new(BackgroundStat.Charisma, 2), ("vaelith", _) => new(BackgroundStat.Intelligence, 2),
            ("morveth", _) => new(BackgroundStat.Dexterity, 2), ("tharok", _) => new(null, 1),
            (_, "aharon") => new(BackgroundStat.Charisma, -1), (_, "morveth") => new(BackgroundStat.Dexterity, -1), (_, "tharok") => new(null, -1),
            _ => null
        };
    }

    public static int SleepHours(GameSession s) => Blessed(s, "chronar") ? -2 : 0;
    public static int WoundHours(GameSession s, int wakesAt) => Blessed(s, "nymera", wakesAt) ? 12 : 0;
    public static bool SmoothRoad(GameSession s, int hour) => Blessed(s, "eryndra", hour);
    public static bool Calm(GameSession s) => Blessed(s, "nymera") || Number(s, "faith:calm") > Now(s);
    // Sylvaera’nın kutsaması hayvanı uzak tutar, küskün toprak yaklaştırır. Zaten hayvan gelmeyecek yeri değiştirmez.
    public static int Beasts(GameSession s, int chance) => chance == 0 || Blessed(s, "sylvaera") ? 0 : chance + (Shadowed(s, "sylvaera") ? 6 : 0);

    private static void Soothe(GameSession s, int hours) => s.Flags["faith:calm"] = Math.Max(Number(s, "faith:calm"), Now(s) + hours).ToString();

    // Kampın bildirdiği iki davranış. İkisinin de kendi kaydı yoktu.
    internal static void Watched(GameSession s) => s.Flags["faith:watched"] = (Number(s, "faith:watched") + 1).ToString();
    internal static void Refused(GameSession s) => s.Flags["faith:refused"] = (Number(s, "faith:refused") + 1).ToString();

    // ---- Ekranlarda okunanlar ----
    public static string TimeLeft(GameSession s, int until) => $"{Math.Max(1, until - Now(s))} saat kaldı";
    public static string EndsAt(GameSession s, int until) =>
        $"{WorldWeather.Name(s.Weather.SeasonAt(until))} {WorldWeather.DayInSeason(Math.Max(0, until - (s.Weather.StartDay - 1) * 24))}, {until % 24:00}.00";
    public static string Source(GameSession s, FaithVow vow) => $"{Find(vow.God).Place}. {Title(vow.Deed)}.";
    public static string VowState(GameSession s, FaithVow vow)
    {
        var god = Find(vow.God);
        if (god.Needs == 0) return "Söz sürüyor.";
        if (vow.Done) return "Sözün yerine geldi.";
        return god.Needs == 1 ? "Daha yerine gelmedi." : $"{Math.Clamp(god.Count(s) - vow.Mark, 0, god.Needs)}/{god.Needs}";
    }

    public static IEnumerable<Quest> JournalQuests(GameSession s)
    {
        if (Vow(s) is { } vow)
        {
            var god = Find(vow.God);
            var q = new FaithRecord("faith-vow", $"{god.Name} · {god.Favor}", $"{god.Gift}. Kaynağı: {Source(s, vow)}",
                new("vow", TimeLeft(s, vow.Until), $"“{god.Vow}” {VowState(s, vow)} {god.How}", null));
            q.Start();
            yield return q;
        }
        foreach (var god in All.Where(x => Owes(s, x.Id)))
        {
            string shadow = Shadowed(s, god.Id) ? $"{god.Shadow}: {god.ShadowText}, {TimeLeft(s, Shadow(s)!.Until)}. Kefaret onu hemen kaldırır." : "Üstünde bir gölge yok, kapı sana açık.";
            var q = new FaithRecord("faith-debt-" + god.Id, god.Name + " · Bozulan söz", $"{god.Broken} {shadow}",
                new("labor", god.Place, $"{god.Place}: {god.Labor}, {god.LaborHours} saat. Aceleye gerek yok, bu borç büyümez.", god.Hex));
            q.Start();
            yield return q;
        }
    }

    // Finalden sonra gösterilecek tek kısa paragraf. Hiçbir tapınağa uğramamış oyuncuda boştur.
    public static string Epilogue(GameSession s)
    {
        if (Current(s) is { Length: > 0 } id)
        {
            var god = Find(id);
            if (id == "chronar" && Owes(s, id) && s.Story.Flags.GetValueOrDefault("post:ending") == "avalanche")
                return "İpsiz çanın altında kum saati yan yatmış duruyor. Osmund kimseye düzelttirmiyor. “Yarım kalan onun” diyor.";
            return Owes(s, id) ? god.EndDebt : Kept(s, id) > 0 ? god.EndKept : god.EndNew;
        }
        return VisitCount(s) switch
        {
            0 => "",
            8 => "Sekiz tapınağın sekizine de uğradın, hiçbirinin sözü sende kalmadı. Sekizinde de bardağın rafta, kimse kaldırmamış.",
            _ when All.Any(x => Kept(s, x.Id) + Broke(s, x.Id) > 0) => "Bir zamanlar söz verdiğin tapınağın önünden hâlâ geçiyorsun. İçeri girmiyorsun, selamı da eksik etmiyorsun.",
            _ => "Tapınaklara uğradın, oturdun, dinledin, söz vermeden kalktın. Rahipler seni hâlâ iyi anıyor. Biri “en az yalan söyleyen ziyaretçimizdi” demiş."
        };
    }

    // Yüklenen kayıtta yalnız zarlara giden sayı yeniden kurulur, hiçbir söz yeniden değerlendirilmez.
    internal static void Restore(GameSession s) => Refresh(s);
}

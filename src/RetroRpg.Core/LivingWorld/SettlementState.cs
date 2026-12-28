using System.Text.Json;

namespace RetroRpg.Core.World;

public record SettlementState(int Prosperity, int Security, int Population, int Morale)
{
    internal SettlementState Plus(SettlementState other) =>
        new(Prosperity + other.Prosperity, Security + other.Security,
            Population + other.Population, Morale + other.Morale);

    internal SettlementState Bounded() => new(Math.Clamp(Prosperity, 0, 100),
        Math.Clamp(Security, 0, 100), Math.Clamp(Population, 0, 100), Math.Clamp(Morale, 0, 100));
}

internal sealed class SettlementRules
{
    internal static readonly SettlementRules Current = ReadEmbedded();
    internal readonly Dictionary<string, SettlementState> Initial = [];
    internal readonly Dictionary<(string Quest, string Outcome, string Town), SettlementState> Changes = [];

    static SettlementRules ReadEmbedded()
    {
        using var stream = typeof(SettlementRules).Assembly.GetManifestResourceStream("SettlementRules.json")!;
        return new SettlementRules(JsonSerializer.Deserialize<JsonElement>(stream), LivingCatalog.Default);
    }

    internal SettlementRules(JsonElement root, LivingCatalog catalog)
    {
        if (root.Num("schemaVersion") != 1) throw new InvalidDataException("Yerleşim sürümü");
        SettlementState Values(JsonElement row, int min, int max)
        {
            if (!catalog.Towns.ContainsKey(row.Str("settlementKey")))
                throw new InvalidDataException(row.Str("settlementKey"));
            int Read(string key)
            {
                int n = row.GetProperty(key).GetInt32();
                return n >= min && n <= max ? n : throw new InvalidDataException(key);
            }
            return new(Read("prosperity"), Read("security"), Read("population"), Read("morale"));
        }
        foreach (var t in root.List("towns"))
            Initial.Add(t.Str("settlementKey"), Values(t, 0, 100));
        if (Initial.Count != catalog.Towns.Count) throw new InvalidDataException("Eksik yerleşim");

        HashSet<(string, string)> seen = [];
        foreach (var o in root.List("outcomes"))
        {
            string q = o.Str("questId"), end = o.Str("outcomeId");
            if (!seen.Add((q, end)) || !catalog.Quests.GetValueOrDefault(q).Find("outcomes", end).Exists())
                throw new InvalidDataException(q + "/" + end);
            foreach (var delta in o.GetProperty("changes").EnumerateArray())
                Changes.Add((q, end, delta.Str("settlementKey")), Values(delta, -15, 15));
        }
        if (seen.Count != catalog.Quests.Values.Sum(q => q.List("outcomes").Count()))
            throw new InvalidDataException("Eksik yerleşim sonucu");
    }
}

public enum VillageLayer { Unchanged, Arrivals, Camp, Foundations, Frames, Houses, Gardens, Bakery, Departures, Waiting }

public sealed partial class LivingWorld
{
    // Kayıttaki tekil sonuçlardan hesapla. Ekranı tekrar açmak puan kazandırmaz.
    public SettlementState Settlement(string town)
    {
        var rules = SettlementRules.Current;
        var state = rules.Initial[town];
        foreach (var quest in db.Quests.Keys)
            if (rules.Changes.TryGetValue((quest, Outcome(quest), town), out var change))
                state = state.Plus(change);
        return state.Plus(s.World.SettlementChange(town)).Plus(s.Factions.SettlementChange(town)).Bounded();
    }

    public VillageLayer Layer(string town)
    {
        if (town != "greenford") return VillageLayer.Unchanged;
        const string quest = "living-upper-road-families";
        int days = Math.Max(0, Now - Number(quest + ":finished", Now)) / 24;
        return Outcome(quest) switch
        {
            "fallow-settled" => days switch
            {
                < 3 => VillageLayer.Camp, < 7 => VillageLayer.Foundations,
                < 14 => VillageLayer.Frames, < 21 => VillageLayer.Houses, _ => VillageLayer.Gardens
            },
            "oven-row" => VillageLayer.Bakery,
            "wagons-ready" => VillageLayer.Departures,
            "on-the-list" when Outcome("living-upper-road-arrivals") == "scattered" => VillageLayer.Unchanged,
            "on-the-list" => VillageLayer.Waiting,
            _ => Status("living-upper-road-arrivals") == "active" ? VillageLayer.Arrivals : VillageLayer.Unchanged
        };
    }

    public string SettlementScene(string town) => s.World.SettlementScene(town) is { Length: > 0 } changed ? changed : Layer(town) switch
    {
        VillageLayer.Camp => "Tarlada çadırlar kuruldu. Aileler kereste topluyor.",
        VillageLayer.Foundations => "Altı evin temeli atıldı. İlk direkler ayakta.",
        VillageLayer.Frames => "Evlerin duvarları yükseliyor. Çatılar henüz açık.",
        VillageLayer.Houses => "Altı ev tamamlandı. Birinin kapısı biraz alçak.",
        VillageLayer.Gardens => "Altı evin önünde bahçeler, çitler ve asılı çamaşırlar var.",
        VillageLayer.Bakery => "Aileler fırının çevresine yerleşti.",
        VillageLayer.Departures => "Beş araba yola çıktı. Altısı hanın avlusunda.",
        VillageLayer.Unchanged when town=="greenford" && Outcome("living-upper-road-families")=="on-the-list" &&
            Outcome("living-upper-road-arrivals")=="scattered" => "Aileler köylere dağıldı. Hanın avlusu boşaldı.",
        VillageLayer.Waiting => "Aileler iskân listesinde. Arabalar hâlâ avluda.",
        VillageLayer.Arrivals => "Han avlusunda yeni gelen aileler bekliyor.",
        _ => ""
    };
}

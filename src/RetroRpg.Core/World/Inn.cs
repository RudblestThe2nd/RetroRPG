using RetroRpg.Core.Characters;
using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

// İlanlar görevlerin kendi başlama şartlarını kullanır. Okumak, görevi kabul etmekten ayrıdır.
public sealed class Inn(GameSession session, string locationId)
{
    public const int Price = 3;
    private static readonly string[] Notices =
    [
        BellQuest.Offer, "mine-notice", "ash-letter", "post-notice",
        "pine-notice", "lamp-notice", "ford-notice"
    ];

    private string Key(string name) => $"inn:{locationId}:{name}";
    public bool IsGreenford => locationId == "greenford";
    public StoryEvent? Conversation => StoryDirector.EventAtInn(session, locationId);
    public int RoomPrice => session.Living.RoomPrice(locationId);
    public bool BakerHere => IsGreenford && FlourCartQuest.BakerWaiting(session);
    public bool HasFood => IsGreenford && !session.Flags.ContainsKey(Key("ration"));
    public const int Difficulty = 10;
    public int Perception => WorldEncounter.CheckBonus(session.Player, BackgroundStat.Wisdom);
    public bool Searched => session.Flags.ContainsKey(Key("hearth"));
    public bool Found => session.Flags.GetValueOrDefault(Key("hearth")) == "found";
    public bool HeardRumor => session.Flags.ContainsKey(Key("rumor"));

    public IEnumerable<StoryEvent> AvailableNotices()
    {
        if (!IsGreenford) yield break;
        foreach (string id in Notices)
            if (StoryCatalog.Find(id) is StoryEvent notice && notice.CanTrigger(session))
                yield return notice;
    }

    public bool WasRead(string id) => session.Flags.ContainsKey(Key("read:" + id));

    public bool MarkRead(string id) =>
        AvailableNotices().Any(n => n.Id == id) && session.Flags.TryAdd(Key("read:" + id), "1");

    public D20Roll? SearchHearth(IDiceRoller dice)
    {
        if (!HasFood || Searched) return null;
        var roll = dice.RollD20(Perception);
        session.Flags[Key("hearth")] = SkillCheckStoryEvent.Succeeds(roll,Difficulty) ? "found" : "missed";
        return roll;
    }

    public bool AskAboutHearth()
    {
        if (!HasFood || !Searched || Found) return false;
        session.Flags[Key("hearth")] = "found";
        return true;
    }

    public bool TakeFood()
    {
        if (!HasFood || !Found) return false;
        session.Player.Inventory.Add(new Consumable("Yol Azığı", 4, .4, 3));
        session.Flags[Key("ration")] = "taken";
        return true;
    }

    public bool Rest()
    {
        if (session.Player.Gold < RoomPrice) return false;
        session.Player.Gold -= RoomPrice;
        if(IsGreenford) session.Flags.Remove("social:inn-until");
        session.AdvanceHours(8);
        BellQuest.Rest(session);
        session.Player.Heal(session.Player.MaxHealth);
        session.Player.Injuries.Rest();
        session.Companions.Rest(wellFed: true);
        return true;
    }

    public string Listen()
    {
        if (HeardRumor) return "Konuşma dağıldı. Masada şimdi zar sesleri var.";
        session.Flags[Key("rumor")] = "heard";
        session.Flags[$"knowledge:inn:{locationId}"] = "1";
        if (HasFood) return "“Yolun uzunsa ocağın yanına bak. Dün gece biri fazladan bir çıkın bırakmış.”";
        return locationId switch
        {
            "greenford" => "“Marta’nın un çuvallarını bilirim. Her birinin ağzını kızıl iple bağlar.”",
            "birch-ford-village" => "“Köprüde nöbet mi tutacaksın? Bileğine iki kat bez sar. Bir katı deliyor.”",
            _ => "“Kaleye mi gidiyorsun? Kışlaya girmek için muhafıza derdini anlatman gerek.”"
        };
    }
}

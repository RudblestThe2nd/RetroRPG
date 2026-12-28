using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Core.Story;

// Y11’in kararı. Ressamın kim olduğu müzik kutusu tamamlanınca anlaşılır. Üç yol da finalleri değiştirmez.
public static class PainterVisit
{
    public const string Told = "echo:told", Whole = "whole", Records = "records";
    private static readonly StoryScene School = StoryScene.Image(Dragons.Art + "ressam.png");
    public static string Result(GameSession s) => s.Story.Flags.GetValueOrDefault(Told, "");

    public static StoryEvent[] Events() =>
    [
        new DialogueStoryEvent("echo-painter", "Hâlâ bekleyen imparator", School,
            ["Çocuklar evlerine dağıldı. Elenor Aelthir fırçalarını yıkıyor. “Ona yirmi yıl bekle dedim” diyor, sana bakmadan. “Aynı akşam evini bastılar. Acele etseydim o sofra yerinde dururdu.” Marcus’un defteri çantanda."],
            [
                new("whole", "Bütün defteri göster", "Son sayfayı üç kez okudu. “Cevabımı beklememiş” dedi. “Karar çoktan verilmiş.” Sabaha kadar sustu. Ertesi gün tahtaya iki ad yazdı, altına da şunu: “Tarih dersi. Kapı herkese açık.”",
                    [new FlagConsequence(Told, Whole), new ReputationConsequence("Elenor", 25)]),
                new("records", "Yalnız askerî kayıtları ver", "Sayfaları saydı, eksik olanın yerini hemen buldu. Yine de sormadı. “Hazır olunca söylersin.” İki arşiv ertesi hafta okula birer araştırmacı yolladı.",
                    [new FlagConsequence(Told, Records), new ReputationConsequence("Elenor", 10)]),
                new("silent", "Şimdi söyleme", "Müzik kutusunu rafa koydu, kapağını açık bıraktı. “Bir şey diyecektin.” “Yok” dedin. “Yarın da buradayım” dedi. “Yarınlardan yana zenginim.”", [new Wait()])
            ])
        { Trigger = StoryTrigger.Search(BirchFord.Bridge), CanPostpone = true, OneShot = false,
          Requirement = s => Echoes.Heard(s.Story, 11) && Result(s) == "" && s.Story.Flags.GetValueOrDefault("echo:wait") != s.Day.ToString() }
    ];

    // Susan oyuncu ertesi gün yeniden konuşabilir.
    private sealed class Wait : StoryConsequence
    {
        public override void Apply(GameSession s) => s.Story.SetFlag("echo:wait", s.Day.ToString());
    }
}

// Odalardaki noktaların o an ne söylediği. Sıra: yeni iz, söylenti, açık görev, sonradan anlam kazanan yer.
public static class RoomNotes
{
    public sealed record Note(string Text, string Found = "");

    // Yankıdan sonra aynı noktaya dönen oyuncu başka bir şey görür.
    private static readonly (string Room, string Point, Func<GameSession, bool> When, string Text)[] Later =
    [
        ("03-13", "Alçak tabure", s => PainterVisit.Result(s) == PainterVisit.Whole, "Taburede iki çocuk oturuyor. Tahtada “Enver” ile “Gorak” yazıyor. Biri soruyor: “Peki hangisi kötüydü?” Ressam tebeşiri çocuğa uzatıyor."),
        ("03-13", "Kitaplık", s => PainterVisit.Result(s) == PainterVisit.Records, "Rafta boş bırakılmış bir yer var. Etiketinde yalnız “eksik sayfa” yazıyor. Tozunu birileri her gün alıyor."),
        ("03-13", "Alçak tabure", s => Echoes.Heard(s.Story, 11), "Müzik kutusu artık rafta. Taburenin altındaki yarım at resmine biri bacak çizmiş."),
        ("01-05", "Harita masası", s => Echoes.Heard(s.Story, 10), "Sınır, bir soba başında çizildiği yerden hiç oynamamış. Çizen iki adamı da artık tanıyorum."),
        ("08-06", "Kitap sehpası", s => Echoes.Heard(s.Story, 10), "Aynı haritanın kopyası. Sınır, bir soba başında çizildiği yerden hiç oynamamış."),
        ("03-08", "Örs", s => Echoes.Heard(s.Story, 10), "Burada nal döven adam her sabah örsün başına aynı geceden gelirmiş. Komşuları onu yalnızca çalışkan sanmış."),
        ("01-04", "Pencere", s => Echoes.Heard(s.Story, 6), "Marcus ile Helena yan yana yatıyor. Biri yazmış, öteki de yazılanı yıllarca çekmecede saklamış."),
        ("01-04", "Yemek masası", s => Echoes.Heard(s.Story, 7), "Oluk son satırda derinleşiyor. Gorak orada uzun süre durmuş."),
        ("03-10", "Meclis kürsüsü", s => Echoes.Heard(s.Story, 8), "Tutanaktan sonraki iki boş sayfayı kimse yırtmamış. Kâtip onun döneceğini sanmış."),
        ("09-01", "Dördüncü taş", s => Echoes.Heard(s.Story, 10), "Gümüş oyuğunda duruyor. Alacaklısı da borçlusu da belli."),
        ("09-01", "Dördüncü taş", s => Echoes.Heard(s.Story, 8), "Enver Aldren · 1409–1469. Oyuktaki gümüşün izi, krokideki işaretin aynısı."),
        ("09-01", "Üç eski taş", s => Echoes.Heard(s.Story, 6), "Evelyn. Adrian. Lilia. En küçüğünün önündeki otlara bugüne kadar kimse basmamış."),
        ("03-12", "Katlı bez", s => Echoes.Heard(s.Story, 10), "Kutuyu bulduğun yere koydun. Defteri kapattın. Çadırın ipi gerilip gevşiyor."),
        ("05-06", "Kum tezgâhı", s => s.Story.HasFlag("dragon:kharzeth:free"), "Ustalar yeni bir cam dökmüş. Üstünde bir general, iki kardeş, bir aşçı ve adını bilmeyen bir çocuk için beş boş satır var."),
        ("06-18", "Anlaşma masası", s => s.Story.HasFlag("dragon:vhorag:deal"), "Banka defterinin arkasına yeni bir satır eklenmiş: “Tavan payı ödendi. Bu kış da okundu.”"),
        ("05-10", "Korkuluk", s => s.Story.HasFlag("dragon:seralyth:child"), "Bu gecenin karşısına dört çentik atılmış. Dördüncüsü ötekilerden derin.")
    ];

    // Yeni bir şey öğrenildiyse Found dolar ve ekran bunu bildirir. Olağan yazı geçerliyse null.
    public static Note? Read(GameSession s, string room, string point)
    {
        if (Echoes.At(s, room, point) is { } clue)
        {
            // İki iz aynı noktadaysa önce bulunmayan okunur.
            return new(clue.Text, Echoes.Collect(s, clue) ? clue.Title : "");
        }
        if (Echoes.Waits(s, room, point) is { } waits) return new(waits);
        if (Dragons.At(s, room, point) is { } rumor && !Dragons.Heard(s.Story, rumor))
        {
            Dragons.Hear(s, rumor);
            return new(rumor.Text, "Bir ejderha izi");
        }
        if (ThirdVerse.Note(s, room, point) is { } verse) return new(verse);
        if (FathersHouse.Note(s, room, point) is { } house) return new(house);
        if (Faith.Note(s, room, point) is { } shrine) return shrine;
        foreach (var later in Later)
            if (later.Room == room && later.Point == point && later.When(s)) return new(later.Text);
        return Dragons.At(s, room, point) is { } known ? new(known.Text) : null;
    }
}

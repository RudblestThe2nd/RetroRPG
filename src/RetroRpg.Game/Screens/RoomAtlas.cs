using RetroRpg.Core.Common;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed record ExploreRoom(string Id, string Name, string File)
{
    public string Image => "assets/final-production-v6/rooms/" + File;
    public InspectPoint[] Points { get; } = RoomDetails.For(Id);
    public bool Found(StoryProgress story, int index) => story.HasFlag($"room:{Id}:{index}");
    public int Count(StoryProgress story) => Enumerable.Range(0, Points.Length).Count(i => Found(story,i));

    // Sadece ilk ipucunu bulan oyuncuya bir sonraki gizli adres gösterilir.
    public bool Open(StoryProgress story) => Id switch
    {
        "01-05" => story.Flags.GetValueOrDefault("archive:source") == "archive",
        // Geçmişin Yankıları: gizli yerler sırası gelince bilinir. Tutanağın saklandığı salon mektuptan sonra anlam kazanır.
        "01-04" => Echoes.Heard(story, 5),
        "03-10" => Echoes.Heard(story, 7),
        "09-01" => Echoes.Heard(story, 8) || story.HasFlag("echo:grave"),
        "03-11" => Echoes.PathOpen(story),
        "03-12" => Echoes.PathOpen(story) && story.HasFlag("room:03-11:1"),
        "03-05" => story.HasCompleted("tower-archive"),
        "03-06" => story.HasCompleted("tower-prison"),
        "03-07" => story.HasCompleted("fate-lens-chamber"),
        "04-04" or "04-05" or "04-06" => story.HasCompleted("bell-cross"),
        "06-02" => story.Flags.GetValueOrDefault(RootsQuest.Ending) != RootsQuest.Burn,
        // Fen’in evi iki sonda da yok. Eşyaları ailenin yanında, şifahane açık kalır.
        "06-01" => story.Flags.GetValueOrDefault(RootsQuest.Ending) is not (RootsQuest.Burn or RootsQuest.Boats),
        "06-04" or "06-05" => story.Flags.GetValueOrDefault(RootsQuest.Ending) != RootsQuest.Boats,
        "06-16" => story.Flags.GetValueOrDefault(FathersHouse.Ending) != FathersHouse.Burnt,
        _ => true
    };
}

internal sealed record RoomSite(HexCoordinate Hex, string Name, ExploreRoom[] Rooms);

internal static class RoomAtlas
{
    private static HexCoordinate Region(string id) => FrontierRegion.All.Single(r => r.Id == id).Center;

    public static readonly RoomSite[] Sites =
    [
        new(StoryCatalog.Greenford, "Yeşilgeçit", [
            new("02-10", "Marta’nın fırını", "02/firin-bg.png"),
            new("07-01", "Çiftçi evi", "07/ciftci-bg.png"),
            new("07-02", "Tüccar ambarı", "07/bugday-bg.png"),
            new("08-18", "Yadigâr sahibinin evi", "08/arin-bg.png")
        ]),
        new(FlourCartQuest.Mill, "Eski değirmen", [
            new("02-11", "Eski değirmenin ambarı", "02/ambar-bg.png")
        ]),
        new(StoryCatalog.Redburg, "Kızılburç", [
            new("01-05", "Yol arşivi ve harita masası", "01/arsiv-bg.png"),
            new("07-09", "Konak salonu", "07/konak-bg.png"),
            new("07-11", "Eski çocuk odası", "07/cocuk-bg.png"),
            new("07-12", "Mahalle mutfağı", "07/mutfak-bg.png"),
            new("07-14", "Bahçeye açılan geçit", "07/bahce-bg.png"),
            new("08-01", "Konukevi", "08/konukevi-bg.png"),
            new("08-05", "Çocukların geçidi", "08/tebesir-bg.png"),
            new("08-06", "Okuma odası", "08/kitap-bg.png"),
            new("08-11", "Akademi dersliği", "08/akademi-bg.png"),
            new("08-12", "Araştırma odası", "08/arastirma-bg.png"),
            new("08-13", "Eski elçilik", "08/elci-bg.png")
        ]),
        new(StoryCatalog.SkySite, "Gök Taşı", [
            new("03-02", "Eski maden tüneli", "03/gok-bg.png")
        ]),
        new(StoryCatalog.SunSite, "Güneş Taşı", [
            new("03-03", "Gözlemevi", "03/gunes-bg.png")
        ]),
        new(HexMap.EyeTower, "Kule", [
            new("03-05", "Vaelor’un arşivi", "03/vaelor-bg.png"),
            new("03-06", "Unutulanlar Hapishanesi", "03/hucre-bg.png"),
            new("03-07", "Kader Merceği Odası", "03/mercek-bg.png")
        ]),
        new(Region("windmill-steppe"), "Yelhisar ve ova", [
            new("03-08", "Eski demirhane", "03/ors-bg.png"),
            new("03-09", "Şehir sicili", "03/sicil-bg.png"),
            new("06-14", "Mezat ve kuşatma masası", "06/maket-bg.png"),
            new("07-03", "Sökülen atölye", "07/usta-bg.png"),
            new("07-07", "Yedinci Alay yemekhanesi", "07/yoklama-bg.png"),
            new("07-08", "Üçüncü kat sürgüsü", "07/surgu-bg.png"),
            new("07-15", "Dördüncü mavi çadır", "07/mavi-bg.png"),
            new("08-02", "Yelhisar karakolu", "08/karakol-bg.png"),
            new("08-10", "Kuşatma sınıfı", "08/ders-bg.png")
        ]),
        new(FrostpinePass.Ridge, "Ayazçam Geçidi", [
            new("05-12", "Bekçinin kulübesi", "05/kizak-bg.png"),
            new("01-04", "Voss ailesinin evi", "01/voss-bg.png"),
            new("08-17", "Mira’nın sığınağı", "08/mira-bg.png")
        ]),
        // Mezarlığa erken gelen de taşları görür, ne aradığını sonra öğrenir.
        new(Echoes.GraveHex, "Aldren Mezarlığı", [
            new("09-01", "Dört taş", "09/mezarlik-bg.png")
        ]),
        new(Echoes.CaveHex, "Saklı Mağara", [
            new("03-11", "Karın altındaki mağara", "03/magara-bg.png"),
            new("03-12", "Eski çadır", "03/cadir-bg.png")
        ]),
        new(SlateMines.Entrance, "Arduvaz ve Kharad", [
            new("03-10", "Dokuz Klan salonu", "03/klan-bg.png"),
            new("06-16", "İki ailenin evi", "06/boy-bg.png"),
            new("06-18", "Anlaşma mahzeni", "06/khardum-bg.png")
        ]),
        new(SlateMines.Cage, "Güney Vinci", [
            new("05-01", "Vinç kuyusu", "05/vinc-bg.png")
        ]),
        new(SlateMines.Rails, "Ray Makası", [
            new("05-02", "Ray makası", "05/makas-bg.png")
        ]),
        new(SlateMines.Cistern, "Sarnıç", [
            new("05-03", "Yankılı sarnıç", "05/sarnic-bg.png")
        ]),
        new(SlateMines.Hall, "Çan Salonu", [
            new("05-04", "Vardiya çanları salonu", "05/salon-bg.png")
        ]),
        new(BellQuest.Mill, "Saz Bentleri", [
            new("01-06", "Alden’in değirmeni", "01/orhan-bg.png"),
            new("04-01", "Tomas’ın evi", "04/tomas-bg.png"),
            new("04-02", "Milo’nun aile mutfağı", "04/milo-bg.png"),
            new("04-03", "Bent kontrol kulübesi", "04/bent-bg.png"),
            new("08-14", "Tedavi çadırı ve kayık", "08/kayik-bg.png")
        ]),
        new(BellQuest.Pier, "Küçük İskele", [
            new("04-04", "Çancının evi", "04/canci-bg.png"),
            new("04-05", "Su altındaki atölye", "04/batik-bg.png"),
            new("04-06", "Kule sahanlığı", "04/merdiven-bg.png")
        ]),
        new(AshHighlands.Bank, "Kül Yaylası", [
            new("05-06", "Cam ocağı", "05/kiln-bg.png"),
            new("05-07", "Vinç kulesi", "05/halat-bg.png"),
            new("05-08", "Tahliye edilen okul", "05/kulsinif-bg.png")
        ]),
        new(GlacierMonastery.Gate, "Buzul Manastırı", [
            new("01-03", "Posta odası", "01/posta-bg.png"),
            new("05-09", "Bram’ın fırını", "05/rifki-bg.png"),
            new("05-10", "Edrik’in çan kulesi", "05/cem-bg.png"),
            new("08-03", "Şifa revakı", "08/revak-bg.png")
        ]),
        new(LanternSpur.Gate, "Fenerli Maden", [
            new("05-13", "Işık dağıtım galerisi", "05/ayna-bg.png"),
            new("05-14", "Yeraltı meydanı", "05/saat-bg.png"),
            new("05-15", "Saymanlık, Fennik’in bürosu", "05/seyfi-bg.png"),
            new("05-16", "Kristal Ana’nın yuvası", "05/yuva-bg.png"),
            new("08-07", "Oyuncakçı atölyesi", "08/oyuncak-bg.png")
        ]),
        new(BirchFord.Bridge, "Akhuş Geçidi", [
            new("05-17", "Köprüdeki mühür masası", "05/muhur-bg.png"),
            new("08-04", "Oyuk ağaç sığınağı", "08/oyuk-bg.png"),
            new("03-13", "Ressamın okulu", "03/okul-bg.png")
        ]),
        new(Region("mangrove-delta"), "Kökiskele", [
            new("06-01", "Fen’in yürüyen evi", "06/fen-bg.png"),
            new("06-02", "Batıdaki oyma evler", "06/oyma-bg.png"),
            new("06-03", "İlk Kök’ün içi", "06/kok-bg.png"),
            new("06-04", "Fenerin altındaki kabartma", "06/feneralti-bg.png"),
            new("06-05", "Eski sarnıç kapısı", "06/sudepo-bg.png")
        ]),
        new(Region("coral-crossing"), "Mercan Köprüleri", [
            new("06-07", "Kaptanın kamarası", "06/kamara-bg.png"),
            new("06-08", "Yük kayıt bürosu", "06/liman-bg.png")
        ]),
        new(Region("lantern-bay"), "Fener Koyu", [
            new("06-10", "Fener makine katı", "06/koyfener-bg.png"),
            new("08-09", "Kayıp isimler şapeli", "08/sapel-bg.png")
        ]),
        new(Region("amber-oasis"), "Kehribar Vahası", [
            new("06-09", "Duruşma salonu", "06/mahkeme-bg.png"),
            new("06-11", "Aşağı mahallenin evi", "06/suevi-bg.png"),
            new("07-05", "Mühürlü ilaç deposu", "07/depo-bg.png"),
            new("07-06", "Kervan yazıhanesi", "07/yazihane-bg.png")
        ]),
        new(Region("red-aqueduct"), "Kızıl Su Kemeri", [
            new("06-13", "Dağıtım odası", "06/vana-bg.png")
        ])
    ];

    public static ExploreRoom Get(string id) => Sites.SelectMany(s => s.Rooms).Single(r => r.Id == id);

    // Kapılar ve bulgular yalnızca aynı duraktaysa doğrudan geçiş verir.
    // Yankı zincirindeki yerler yalnız o yankı duyulduktan sonra yön gösterir.
    public static string? LeadsTo(string room, int point, StoryProgress story) => (room,point) switch
    {
        ("01-05",0) or ("08-06",0) when Echoes.Heard(story,4) => "03-08", ("03-08",0) when Echoes.Heard(story,4) => "03-09", ("03-09",0) => "01-04",
        ("01-04",1) => "03-10", ("03-10",0) when Echoes.Heard(story,8) => "09-01", ("03-11",1) => "03-12",
        ("01-06",1) => "04-03", ("04-04",0) => "04-05", ("04-06",2) => "04-04",
        ("02-10",1) => "02-11", ("07-09",1) => "07-11", ("07-09",0) => "07-12",
        ("07-12",2) => "07-14", ("07-06",2) => "07-05", ("07-07",2) => "07-08",
        ("06-01",1) => "06-02", ("06-03",0) => "06-04", ("08-11",1) => "08-12",
        ("05-15",1) => "05-14", ("05-13",0) => "05-14", ("05-13",1) => "05-15",
        _ => null
    };

    public static string? ForEvent(string id) => id switch
    {
        "post-arrival" or "post-desk" or "post-receipt" or "post-letter" => "01-03",
        "redburg-archive" => "01-05",
        "bell-mill" or "bell-wife" or "bell-lock" or "bell-apprentice" => "01-06",
        "flour-bread" or "flour-shutters" => "02-10",
        "flour-mill" => "02-11",
        "waystone-sky-activation" => "03-02",
        "waystone-sun-activation" => "03-03",
        "tower-archive" => "03-05",
        "tower-prison" => "03-06",
        "fate-lens-chamber" or "vaelor-second-form" => "03-07",
        "bell-chair" or "bell-home" or "bell-game" => "04-01",
        "bell-reply" => "04-02",
        "kok-house" or "kok-boots" => "06-01",
        "kok-order" or "kok-relief" => "06-04",
        "kok-elarion" or "kok-grove" or "kok-copy" => "06-03",
        "bell-record" => "04-03",
        "bell-prepare" => "04-04",
        "bell-smith" => "04-05",
        "bell-landing" or "bell-memory" or "bell-choice" => "04-06",
        "mine-winch" => "05-01", "mine-switch" => "05-02", "mine-song" => "05-03",
        "mine-hall" or "mine-bells" => "05-04",
        AshHighlands.Kiln => "05-06", AshHighlands.Tower => "05-07", AshHighlands.School => "05-08",
        GlacierMonastery.Baker => "05-09", GlacierMonastery.Ringer => "05-10",
        "pine-guard" or "pine-arrival" => "05-12",
        "echo-painter" => "03-13",
        "verse-captain" or "verse-learn" => "06-10", "verse-count" => "06-08", "verse-ask" => "06-07",
        "house-door" or "house-door-known" or "house-talk" or "house-verdict" or "house-reason" => "06-16",
        "dragon-vhorag" => "06-18",
        "lamp-arrival" => "05-13", LanternSpur.Square => "05-14",
        LanternSpur.Office => "05-15", LanternSpur.Nest => "05-16",
        "ford-arrival" or "ford-verdict" or BirchFord.Cheese or BirchFord.Boots or BirchFord.Coffin or BirchFord.Baron => "05-17",
        _ => null
    };
}

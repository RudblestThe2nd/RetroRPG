using System.Diagnostics;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;
using RetroRpg.Core.Story;
using RetroRpg.Core.World;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --sounds: her hava, yer sesi ve müziğin kaydı var mı, hangi ekranda ne kadar duyulur, gece gündüz ayrılıyor mu,
// döngü ve geçişler gerçek çalarda (sessiz) çalışıyor mu?
internal static class SoundChecks
{
    // Bu sesler hava karardıktan sonra hiçbir yerde duyulmaz.
    private static readonly string[] Daylight = ["forest", "plains", "swamp", "tropical", "village", "village-morning", "rooster", "smith", "mill", "harbor"];
    private static readonly string[] SummerNight = ["crickets", "frogs"];

    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Ses: " + reason); }

    private static void Wait(double seconds, Func<bool> done, Func<string> reason)
    {
        var clock = Stopwatch.StartNew();
        while (!done()) { Check(clock.Elapsed.TotalSeconds < seconds, reason()); Application.DoEvents(); Thread.Sleep(15); }
    }

    internal static void Run(MainGameForm form, Func<GameSession> fresh, string folder)
    {
        WorldWeather.Still = false;
        var lines = new List<string>();
        string weather = Path.Combine(form.GameDesignRoot, GameWeatherSound.Folder), places = Path.Combine(form.GameDesignRoot, GameAmbience.Folder), music = Path.Combine(form.GameDesignRoot, GameMusic.Folder);
        string[] skies = Sky.All.Select(GameWeatherSound.TrackOf).Where(x => x != "").ToArray();
        Files(weather, skies.Concat(GameWeatherSound.Thunders));
        string[] tracks = Places(fresh(), lines);
        Files(places, tracks);
        string[] songs = Enum.GetValues<MusicTrack>().Select(GameMusic.FileOf).ToArray();
        Files(music, songs);
        Songs(fresh(), lines);
        Screens(form, fresh());
        Loops(weather, skies, lines);
        Loops(places, tracks, lines);
        Loops(music, songs, lines, 1.5);
        Resumes(music, lines);
        Changes(weather, places, lines);
        File.WriteAllLines(Path.Combine(folder, "sounds.txt"), lines);
    }

    // Her kaydın dosyası ve kaynağı vardır, klasörde kullanılmayan kayıt yoktur.
    private static void Files(string root, IEnumerable<string> tracks)
    {
        string credits = File.ReadAllText(Path.Combine(root, "KAYNAKLAR.txt"));
        foreach (string track in tracks)
        {
            Check(new FileInfo(Path.Combine(root, track + ".mp3")) is { Exists: true, Length: > 50_000 }, track + " kaydı yok");
            Check(credits.Contains(track + ".mp3"), track + " kaynağı yazılmamış");
        }
        var extra = Directory.GetFiles(root, "*.mp3").Select(Path.GetFileNameWithoutExtension).Except(tracks).ToArray();
        Check(extra.Length == 0, "kullanılmayan kayıt: " + string.Join(", ", extra));
    }

    // Bütün bölge ve yerleşimlerin 24 saati, kış ve öteki mevsimler.
    private static string[] Places(GameSession s, List<string> lines)
    {
        string[] towns = [.. s.Map.Tiles.Keys.Select(s.Living.TownAt).Where(x => x != "").Distinct()];
        Check(towns.Length == 18, towns.Length + " yerleşim");
        var used = new HashSet<string>();
        foreach (bool winter in new[] { false, true })
        {
            lines.Add(winter ? "KIŞ (kıyı ve çöl dışında)" : "İLKBAHAR, YAZ, SONBAHAR");
            // Kıyıda ve çölde kış sesi değiştirmez.
            foreach (string town in towns.Where(x => !winter || WorldWeather.ClimateOf(x) is not (Climate.Coast or Climate.Desert))) Day(town, hour => PlaceSounds.Town(town, hour, winter, false));
            foreach (var biome in Enum.GetValues<Biome>()) Day(biome.ToString(), hour => PlaceSounds.Wild(biome, hour, winter));
            Day("Durmuş çark", hour => PlaceSounds.Town("weir", hour, winter, true));
            void Day(string place, Func<int, string> at)
            {
                var day = Enumerable.Range(0, 24).Select(at).ToArray();
                for (int hour = 0; hour < 24; hour++)
                {
                    Check(day[hour] != "", $"{place} saat {hour} sessiz");
                    Check(hour is >= 6 and < 18 || !Daylight.Contains(day[hour]), $"{place} saat {hour}: gece gündüz sesi {day[hour]}");
                    Check(hour is < 6 or >= 18 || !SummerNight.Contains(day[hour]), $"{place} saat {hour}: gündüz gece sesi {day[hour]}");
                    Check(!winter || !SummerNight.Contains(day[hour]), $"{place} saat {hour}: kışın {day[hour]}");
                }
                used.UnionWith(day);
                lines.Add($"  {place,-12} " + string.Join("  ", Enumerable.Range(0, 24).Where(h => h == 0 || day[h] != day[h - 1]).Select(h => $"{h:00}.00 {day[h]}")));
            }
        }
        for (int hour = 0; hour < 24; hour++) used.Add(PlaceSounds.Inn(hour));
        return [.. used.Order()];
    }

    private static void Songs(GameSession s, List<string> lines)
    {
        var towns = s.Map.Tiles.Keys.Select(s.Living.TownAt).Where(x => x != "").Distinct().Select(x => (Place: x, Song: GameMusic.FileOf(GameMusic.ForTown(x))));
        var wild = Enum.GetValues<Biome>().Select(x => (Place: x.ToString(), Song: GameMusic.FileOf(GameMusic.ForBiome(x))));
        lines.Add("MÜZİK");
        foreach (var group in towns.Concat(wild).GroupBy(x => x.Song)) lines.Add($"  {group.Key,-12} " + string.Join(", ", group.Select(x => x.Place)));
    }

    // Savaştan haritaya dönünce müzik baştan başlamaz, kaldığı yerden sürer.
    private static void Resumes(string root, List<string> lines)
    {
        string song = "journey";
        using var layer = new SoundLayer(root, overlap: 1.5, resume: _ => true);
        using var clock = new System.Windows.Forms.Timer { Interval = 100 };
        clock.Tick += (_, _) => layer.Step(song, 1, 1);
        layer.MuteForQa();
        clock.Start();
        Wait(10, () => layer.PlayingForQa == 1 && layer.Level >= 1, () => "yolculuk müziği başlamadı");
        layer.SeekForQa(layer.SecondsForQa - 60);
        Wait(3, () => layer.AtForQa >= 60, () => "müzik ilerlemedi");
        song = "battle";
        Wait(10, () => layer.Track == "battle" && layer.PlayingForQa == 1 && layer.Level >= 1, () => "savaş müziği başlamadı");
        Check(layer.AtForQa < 20, "savaş müziği baştan başlamadı");
        song = "journey";
        Wait(10, () => layer.Track == "journey" && layer.PlayingForQa == 1 && layer.AtForQa is > 59 and < 80, () => $"yolculuk müziği kaldığı yerden sürmedi: {layer.AtForQa:0}");
        lines.Add("Savaştan dönünce yolculuk müziği kaldığı yerden sürüyor.");
    }

    // Hangi ekranda ne duyulur?
    private static void Screens(MainGameForm form, GameSession s)
    {
        StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
        s.Story.ActiveNodeId = null;
        s.Weather.Script = (_, _) => Sky.Downpour;
        form.UseSessionForQa(s);
        void To(int hour) => s.AdvanceHours((hour - s.Hour + 24) % 24);
        void Hears(string where, Sky sky, double air, string track, double share)
        {
            Check(form.HeardWeather() == (sky, air), $"{where}: {form.HeardWeather()}");
            Check(form.HeardPlace() == (track, share), $"{where}: {form.HeardPlace()}");
        }
        To(8);
        s.PlaceAt(StoryCatalog.Greenford);
        var village = WorldLocationCatalog.FindAt(s.Map.Get(s.CurrentHex)!)!;
        form.ShowMap(); Hears("harita", Sky.Downpour, 1, "plains", 1);
        form.ShowInventory(); Hears("envanter", Sky.Downpour, .5, "plains", .5);
        form.ShowLocation(village); Hears("köyde sabah", Sky.Downpour, 1, "village-morning", 1);
        To(12); Hears("köyde öğle", Sky.Downpour, 1, "village", 1);
        To(20); Hears("köyde akşam", Sky.Downpour, 1, "country-night", 1);
        form.ShowShop(new TownLocation("greenford", "Yeşilgeçit"), LocationService.Market); Hears("dükkân", Sky.Downpour, .35, "country-night", .35);
        form.ShowInn(village); Hears("han", Sky.Downpour, .35, "tavern", 1);
        To(3); Hears("handa gece", Sky.Downpour, .35, "campfire", 1);
        form.ShowMap(); Hears("haritada gece", Sky.Downpour, 1, "crickets", 1);
        s.PlaceAt(s.Map.Tiles.Keys.First(hex => s.Living.TownAt(hex) == "amber"));
        form.ShowLocation(WorldLocationCatalog.FindAt(s.Map.Get(s.CurrentHex)!)!); Hears("çarşıda gece", Sky.Downpour, 1, "country-night", 1);
        To(12); Hears("çarşıda öğle", Sky.Downpour, 1, "bazaar", 1);
        To(19); Hears("çarşıda akşam", Sky.Downpour, 1, "bazaar-evening", 1);
        form.ShowCamp(); Hears("kamp", Sky.Downpour, 1, s.Camp.Lit ? "campfire" : "desert", 1);
        To(12);
        form.ShowCombat(s.Map.Tiles.Values.First(t => t.Biome == Biome.Forest && !t.IsLocked && WorldWeather.ClimateOf(t.Coordinate) == Climate.Wetland)); Hears("savaş", Sky.Downpour, .8, "forest", .6);
        form.ShowCombat(s.Map.Tiles.Values.First(t => t.Biome == Biome.Underground)); Hears("maden", Sky.Clear, .8, "cave", .6);
        form.ShowMainMenu(); Hears("menü", Sky.Clear, 0, "", 0);
    }

    // Kayıtlar onar onar, sessiz çalınır: açılır, sonunda iki çalar üst üste biner, sonra yine tek çalar kalır.
    private static void Loops(string root, string[] tracks, List<string> lines, double overlap = 3)
    {
        foreach (var group in tracks.Chunk(10))
        {
            var layers = group.Select(track => (Track: track, Layer: new SoundLayer(root, overlap: overlap))).ToArray();
            using var clock = new System.Windows.Forms.Timer { Interval = 100 };
            clock.Tick += (_, _) => { foreach (var (track, layer) in layers) layer.Step(track, 1, 1); };
            foreach (var (_, layer) in layers) layer.MuteForQa();
            string Late(int playing) => string.Join(", ", layers.Where(x => x.Layer.PlayingForQa != playing).Select(x => x.Track));
            clock.Start();
            Wait(15, () => layers.All(x => x.Layer.Level >= 1 && x.Layer.PlayingForQa == 1), () => Late(1) + " başlamadı");
            int wait = 0;
            foreach (var (track, layer) in layers)
            {
                Check(layer.SecondsForQa > 30, $"{track}: {layer.SecondsForQa:0} saniye");
                lines.Add($"{track,-16} {layer.SecondsForQa,5:0.0} sn · döngü üst üste biniyor");
                // Oyundaki gibi parçalar birer birer bitsin, on dosya aynı anda açılmasın.
                layer.SeekForQa(overlap + 1 + .6 * wait++);
            }
            // Her kayıt kendi geçişinde bir an iki çaları birden duyurmalı.
            var met = new HashSet<string>();
            Wait(overlap + 10, () =>
            {
                met.UnionWith(layers.Where(x => x.Layer.PlayingForQa == 2).Select(x => x.Track));
                return met.Count == layers.Length;
            }, () => string.Join(", ", group.Except(met)) + " döngüde boşluk bıraktı");
            Wait(8, () => layers.All(x => x.Layer.PlayingForQa == 1), () => Late(1) + " eski kaydı bırakmadı");
            clock.Stop();
            foreach (var (_, layer) in layers) layer.Dispose();
        }
    }

    // Hava başlayınca yerin sesi geri çekilir, dinince geri gelir. Akşam ezanından sonra çarşı sürer.
    private static void Changes(string weather, string places, List<string> lines)
    {
        (Sky, double) air = (Sky.Clear, 0);
        (string, double) place = ("bazaar-evening", 1);
        using var ground = new GameAmbience(places, false, () => place);
        double heard = -1;
        using var sky = new GameWeatherSound(weather, false, () => air, x => { heard = x; ground.MakeRoom(x); });
        ground.Layer.MuteForQa();
        sky.MuteForQa();
        Wait(10, () => ground.Layer.Level >= 1 && ground.Layer.PlayingForQa == 1, () => "akşam çarşısı başlamadı");
        double clear = ground.Layer.VolumeForQa;
        ground.Layer.SeekForQa(3.6);
        Wait(8, () => ground.Layer.FileForQa == "bazaar" && ground.Layer.PlayingForQa == 1, () => "ezandan sonra çarşı sürmedi");
        air = (Sky.Downpour, 1);
        Wait(10, () => sky.Layer.Track == "downpour" && heard >= 1, () => "yağmur başlamadı");
        Wait(1, () => ground.Layer.VolumeForQa < clear * .3, () => "yağmurda yerin sesi geri çekilmedi");
        air = (Sky.Clear, 0);
        Wait(4, () => sky.Layer.Track == "" && sky.Layer.PlayingForQa == 0 && heard == 0, () => "hava dinince ses susmadı");
        place = ("country-night", .35);
        Wait(8, () => ground.Layer.Track == "country-night" && ground.Layer.PlayingForQa == 1 && ground.Layer.Heard is > .34 and < .36, () => "gece sesi gelmedi");
        place = ("", 0);
        Wait(4, () => ground.Layer.Track == "" && ground.Layer.PlayingForQa == 0, () => "yerin sesi susmadı");
        lines.Add("Yağmurda yerin sesi geri çekiliyor, ezandan sonra çarşı sürüyor, gece sesi yumuşak geliyor.");
    }
}

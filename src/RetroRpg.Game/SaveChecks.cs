using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Story;
using RetroRpg.Game.Screens;

namespace RetroRpg.Game;

// --saves: kayıt yerleri, yükleme ekranı, bozuk kayıt, yedek, silme ve bütün yerler doluyken yeni oyun.
internal static class SaveChecks
{
    private static void Check(bool ok, string reason) { if (!ok) throw new InvalidOperationException("Kayıt: " + reason); }

    internal static void Run(MainGameForm form, Action<string> shot)
    {
        GameSession Make(string name, string race, string subclass, Gender gender, int level, string town, int hours)
        {
            var player = new PlayerCharacter(name, gender, RaceCatalog.Find(race), ClassCatalog.FindSubclass(subclass), BackgroundCatalog.Create(BackgroundCatalog.DefaultPath()), new CharacterStats());
            var s = new GameSession(player) { PortraitIndex = level + 1 };
            StoryDirector.Finish(s, StoryCatalog.Find(StoryCatalog.PrologueId)!);
            s.Story.ActiveNodeId = null;
            player.RestoreProgression(level, 0, -1);
            s.AdvanceHours(hours);
            s.PlaceAt(s.Map.Tiles.Keys.First(x => s.Living.TownAt(x) == town));
            return s;
        }
        void Press(string text)
        {
            var button = form.CurrentScreen!.ButtonsForQa.FirstOrDefault(x => x.Text == text);
            Check(button is not null, $"{form.CurrentScreen.GetType().Name} ekranında “{text}” yok");
            button!.OnClick();
        }
        string FileOf(string slot, string kind = "") => Path.Combine(form.Saves.SaveDirectory, slot + kind + ".json");

        // İlk açılış: yüklenecek oyun yok.
        form.ShowMainMenu();
        Check(!form.CurrentScreen!.ButtonsForQa.Any(x => x.Text is "DEVAM ET" or "OYUN YÜKLE"), "kayıt yokken yükleme açık");
        shot("00-menu-bos");

        // Her yeni oyun kendi yerine gider.
        form.StartGame(Make("Neyra", "elf", "hunter", Gender.Female, 4, "amber", 300));
        form.StartGame(Make("Bronn", "dwarf", "champion", Gender.Male, 2, "glacier", 900));
        form.StartGame(Make("Sora", "drow", "evocation", Gender.Female, 6, "port", 60));
        Check(form.Saves.Current == "slot-3" && form.Saves.Load("slot-1").Character.Name == "Neyra" && form.Saves.Load("slot-2").Character.Name == "Bronn", "yeni oyun eskisinin üstüne yazdı");

        // Haritadan menüye dönünce son hâl kaydolur. DEVAM ET son oynananı açar.
        form.Session!.Player.Gold = 777;
        form.ShowMainMenu();
        Check(form.Saves.Load("slot-3").Character.Gold == 777, "menüye dönerken kaydedilmedi");
        Press("DEVAM ET");
        Check(form.Session!.Player.Name == "Sora" && form.Session.Player.Gold == 777 && form.CurrentScreen is MapScreen, "DEVAM ET yanlış oyunu açtı");
        form.ShowMainMenu();
        Press("OYUN YÜKLE");
        shot("01-yukle");

        // Seçilen oyun açılır, bundan sonraki kayıtlar onun yerine gider.
        var list = form.CurrentScreen!;
        list.HandleKey(Keys.Up);
        list.HandleKey(Keys.Up);
        list.HandleKey(Keys.Enter);
        Check(form.Session!.Player.Name == "Neyra" && form.Saves.Current == "slot-1", "seçilen oyun açılmadı");
        form.Session.Player.Gold = 55;
        form.Autosave();
        Check(form.Saves.Load("slot-1").Character.Gold == 55 && form.Saves.Load("slot-3").Character.Gold == 777, "kayıt yanlış yere yazıldı");

        // Yedek, oyunun ilk açılıştaki hâlidir.
        form.ShowSaves(newGame: false);
        ((SaveSlotsScreen)form.CurrentScreen!).SelectForQa("slot-1");
        Press("YEDEĞİ AÇ");
        shot("02-yedek-sorusu");
        Press("YEDEĞİ AÇ");
        Check(form.Session!.Player.Name == "Neyra" && form.Session.Player.Gold != 55 && form.Saves.Load("slot-1").Character.Gold == 55, "yedek açılmadı ya da kaydı hemen bozdu");

        // Bozuk kayıt oyunu çökertmez, bir önceki hâli açılır. İkisi de bozuksa ekranda yazar.
        File.WriteAllText(FileOf("slot-3"), "{ bozuk");
        form.OpenGame("slot-3");
        Check(form.Session!.Player.Name == "Sora", "önceki kayıt açılmadı");
        File.WriteAllText(FileOf("slot-2"), new string('\0', 300));
        File.WriteAllText(FileOf("slot-2", ".onceki"), "");
        form.ShowSaves(newGame: false);
        ((SaveSlotsScreen)form.CurrentScreen!).SelectForQa("slot-2");
        shot("03-bozuk");
        Check(!form.CurrentScreen.ButtonsForQa.Any(x => x.Text == "YÜKLE"), "bozuk kayıt yüklenebilir görünüyor");

        // Silme önce sorar. Vazgeçince bir şey olmaz.
        Press("SİL");
        shot("04-sil-sorusu");
        form.CurrentScreen.HandleKey(Keys.Escape);
        Check(form.Saves.Exists("slot-2"), "vazgeçince silindi");
        Press("SİL");
        Press("SİL");
        Check(!form.Saves.Exists("slot-2") && form.Saves.Exists("slot-1") && form.Saves.Exists("slot-3") && form.CurrentScreen is SaveSlotsScreen, "silme yanlış çalıştı");

        // Bütün yerler dolu: yeni oyun yer sorar, eski oyun yenisi başlayana kadar durur.
        form.StartGame(Make("Tilda", "halfling", "life-cleric", Gender.Female, 1, "greenford", 0));
        form.StartGame(Make("Grum", "half-orc", "totem-warrior", Gender.Male, 9, "ash", 1200));
        form.StartGame(Make("Ulla", "human", "champion", Gender.Female, 3, "birch", 700));
        Check(form.Saves.FirstEmpty() is null, "beş oyun beş yer doldurmadı");
        form.ShowMainMenu();
        Press("YENİ OYUN");
        Check(form.CurrentScreen is SaveSlotsScreen, "dolu yerler sorulmadı");
        shot("05-yer-sec");
        string victim = form.Saves.Latest()!, name = form.Saves.Load(victim).Character.Name;
        Press("BU YERDE YENİ OYUN");
        shot("06-yer-sorusu");
        Press("DEVAM ET");
        Check(form.CurrentScreen is CharacterCreationScreen && form.Saves.Load(victim).Character.Name == name, "eski oyun erken silindi");
        form.StartGame(Make("Yeni", "gnome", "hunter", Gender.Male, 1, "greenford", 0));
        Check(form.Saves.Current == victim && form.Saves.Load(victim).Character.Name == "Yeni" && File.Exists(FileOf(victim, ".silinen")), "yeni oyun seçilen yere geçmedi");

        // Son savaştan kaçış yoktur. Az canla ve gücü bitmiş kaydedilen oyun burada kilitlenmemeli, savaşın ortası kayda geçmemeli.
        form.OpenGame("slot-3");
        var last = form.Session!;
        last.Story.MarkCompleted("vaelor-second-form");
        last.Story.VaelorState = VaelorState.FirstVictory;
        last.Story.ActiveNodeId = "vaelor-final-fight";
        last.Player.RestoreState(1, 40);
        last.Player.Injuries.Hurt(BodyPart.Ribs, true, "deneme");
        while (last.Player.TrySpendPowerPoint()) { }
        form.Autosave();
        for (int attempt = 0; attempt < 2; attempt++)
        {
            form.OpenGame("slot-3");
            var hero = form.Session!.Player;
            Check(form.CurrentScreen is CombatScreen && hero.Health == hero.MaxHealth && hero.PowerPoints == hero.MaxPowerPoints && !hero.Injuries.Any, "son savaşa yaralı girildi");
            var saved = File.ReadAllBytes(FileOf("slot-3"));
            var fight = (CombatScreen)form.CurrentScreen;
            fight.SettleForQa();
            fight.UsePowerForQa();
            fight.SettleForQa();
            Check(hero.PowerPoints < hero.MaxPowerPoints, "sınıf gücü kullanılamadı");
            Check(File.ReadAllBytes(FileOf("slot-3")).AsSpan().SequenceEqual(saved), "hikâye savaşının ortası kaydoldu");
            form.ShowDeath("Vaelor");
            Press("KAYDI YÜKLE");
            Check(form.CurrentScreen is CombatScreen && form.Session!.Player.Health == form.Session.Player.MaxHealth, "yenilen oyuncu son savaşa yeniden giremedi");
        }

        // Ölünce yüklenen, açık oyunun kendi kaydıdır.
        form.OpenGame("slot-1");
        form.ShowDeath("deneme");
        Press("KAYDI YÜKLE");
        Check(form.Session!.Player.Name == "Neyra" && form.CurrentScreen is MapScreen, "ölünce başka oyun yüklendi");
    }
}

using RetroRpg.Core.Game;
using RetroRpg.Core.Persistence;

namespace RetroRpg.Tests;

internal static partial class Program
{
    private static void SaveTests()
    {
        Run("Kayıt: her oyun kendi yerinde", () => InSaves(saves =>
        {
            Assert(saves.FirstEmpty() == "slot-1" && saves.Latest() is null && !saves.Exists("slot-1"), "Boş klasörde kayıt görünmemeli.");
            Put(saves, "slot-1", "Neyra", 100);
            saves.Current = saves.FirstEmpty()!;
            Put(saves, null, "Orhan", 50);
            Assert(saves.Current == "slot-2" && saves.Load("slot-1").Character.Name == "Neyra" && saves.Load().Character.Name == "Orhan", "Oyunlar birbirine karıştı.");
            File.SetLastWriteTimeUtc(Path.Combine(saves.SaveDirectory, "slot-2.json"), DateTime.UtcNow.AddMinutes(-5));
            Assert(saves.Latest() == "slot-1", "DEVAM ET son oynanan oyunu açmalı.");
            foreach (string slot in SaveGameService.Slots) Put(saves, slot, "Dolu", 1);
            Assert(saves.FirstEmpty() is null, "Dolu yerler boş görünmemeli.");
        }));
        Run("Kayıt: yarım kalan yazma eski kaydı bozmaz", () => InSaves(saves =>
        {
            Put(saves, "slot-1", "Neyra", 100);
            Put(saves, "slot-1", "Neyra", 200);
            // Elektrik yazma sürerken gitti: taslak yarım, kayıt sağlam.
            File.WriteAllText(Path.Combine(saves.SaveDirectory, "slot-1.json.tmp"), "{ \"Version\": 5, \"Chara");
            Assert(saves.Load("slot-1").Character.Gold == 200, "Yarım taslak kaydı etkiledi.");
            Put(saves, "slot-1", "Neyra", 300);
            Assert(saves.Load("slot-1").Character.Gold == 300 && !File.Exists(Path.Combine(saves.SaveDirectory, "slot-1.json.tmp")), "Sonraki kayıt taslağı temizlemeli.");
        }));
        Run("Kayıt: bozulan dosya yerine bir önceki açılır", () => InSaves(saves =>
        {
            Put(saves, "slot-1", "Neyra", 100);
            Put(saves, "slot-1", "Neyra", 200);
            string path = Path.Combine(saves.SaveDirectory, "slot-1.json"), previous = Path.Combine(saves.SaveDirectory, "slot-1.onceki.json");
            foreach (string broken in new[] { "", new string('\0', 400), "{ \"Version\": 5,", "null", "{}" })
            {
                File.WriteAllText(path, broken);
                Assert(saves.Load("slot-1").Character.Gold == 100, "Önceki kayıt açılmadı: " + broken.Length);
            }
            File.Delete(path);
            Assert(saves.Exists("slot-1") && saves.Load("slot-1").Character.Gold == 100, "Kayıt kaybolunca önceki açılmalı.");
            // Kurtarılan oyun yeniden kaydolabilir.
            Put(saves, "slot-1", "Neyra", 150);
            Assert(saves.Load("slot-1").Character.Gold == 150, "Kurtarılan oyun kaydedilemedi.");
            File.WriteAllText(path, "bozuk");
            File.WriteAllText(previous, "bozuk");
            try { saves.Load("slot-1"); Assert(false, "İkisi de bozukken hata vermeli."); }
            catch (InvalidDataException) { }
        }));
        Run("Kayıt: yedek geride kalan hâli tutar", () => InSaves(saves =>
        {
            GameSaveData At(int gold, double hours) => Data("Neyra", gold) with { SavedAt = new DateTimeOffset(2026, 12, 25, 8, 0, 0, TimeSpan.Zero).AddHours(hours) };
            void Open(GameSaveData data) { saves.Save(data, "slot-1"); saves.KeepBackup("slot-1", saves.Load("slot-1")); }
            Assert(!saves.HasBackup("slot-1"), "Yedek kendiliğinden doğmamalı.");
            Open(At(100, 0));
            Assert(saves.LoadBackup("slot-1").Character.Gold == 100, "İlk açılışta yedek alınmalı.");
            Open(At(200, .5));
            Assert(saves.LoadBackup("slot-1").Character.Gold == 100, "Yarım saat sonra yedek eski hâlde kalmalı.");
            Open(At(300, 1.2));
            Assert(saves.LoadBackup("slot-1").Character.Gold == 300, "Bir saati geçince yedek yenilenmeli.");
            File.WriteAllText(Path.Combine(saves.SaveDirectory, "slot-1.yedek.json"), "bozuk");
            Open(At(400, 1.3));
            Assert(saves.LoadBackup("slot-1").Character.Gold == 400, "Bozuk yedek onarılmalı.");
        }));
        Run("Kayıt: silinen oyunun son hâli dosyada kalır", () => InSaves(saves =>
        {
            Put(saves, "slot-1", "Neyra", 100);
            Put(saves, "slot-2", "Orhan", 50);
            Put(saves, "slot-2", "Orhan", 60);
            saves.KeepBackup("slot-2", saves.Load("slot-2"));
            saves.Delete("slot-2");
            Assert(!saves.Exists("slot-2") && !saves.HasBackup("slot-2") && saves.FirstEmpty() == "slot-2" && saves.Exists("slot-1"), "Silinen yer boşalmalı, öteki kalmalı.");
            Assert(File.ReadAllText(Path.Combine(saves.SaveDirectory, "slot-2.silinen.json")).Contains("Orhan"), "Silinen oyunun son hâli saklanmalı.");
        }));

        static GameSaveData Data(string name, int gold)
        {
            var player = Player(name);
            player.Gold = gold;
            return new GameSession(player).ToSaveData();
        }
        static void Put(SaveGameService saves, string? slot, string name, int gold) => saves.Save(Data(name, gold), slot);
        static void InSaves(Action<SaveGameService> test)
        {
            string directory = Path.Combine(Path.GetTempPath(), "retro-rpg-test-" + Guid.NewGuid().ToString("N"));
            try { test(new SaveGameService(directory)); }
            finally { if (Directory.Exists(directory)) Directory.Delete(directory, true); }
        }
    }
}

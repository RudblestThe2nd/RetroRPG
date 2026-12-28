using RetroRpg.Core.Game;
using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

// Kamp ekranının yoldaşlara açılan küçük bağları: ateşin başındakiler, ortak konuşma ve nöbet.
internal static class CompanionCamp
{
    // Oturan kişiye tıklamak söyleyeceği varsa onu dinletir, yoksa ne yaptığını gösterir.
    internal static void Targets(MainGameForm host, GameSession s, Action<Rectangle, string, Action, string> target)
    {
        if (s.Camp.OnWater) return;
        var around = s.Companions.Fellowship;
        for (int i = 0; i < around.Count; i++)
        {
            var c = around[i];
            var talk = CompanionScenes.Tonight(s, c.Id);
            target(CompanionArt.Seat(s, i), c.Name, () => { if (talk is null) host.ShowCompanions(); else Listen(host, s, talk); },
                talk is null ? CompanionScenes.Idle(s, c.Id) : $"{c.Name} sana bir şey söylemek istiyor.");
        }
        if (CompanionScenes.Tonight(s, "") is { } both) target(Between, "İkisini dinle", () => Listen(host, s, both), "Edda ile Yurien konuşuyor.");
    }
    private static readonly Rectangle Between = new(330, 330, 130, 100);

    private static void Listen(MainGameForm host, GameSession s, CampTalk talk) =>
        host.Cover(new CompanionSceneScreen(host, s, talk.Scene, () =>
        {
            CompanionScenes.Finish(s, talk.Scene);
            host.Autosave();
            host.Uncover();
        }, host.Uncover));

    // Nöbeti yoldaş tutarsa sen kesintisiz uyursun, o yarım dinlenir.
    internal static IEnumerable<(LawAct, Action)> Watches(GameSession s, Action confirm) => s.Companions.Fellowship.Select(c =>
        (new LawAct("watch-" + c.Id, $"Nöbeti {c.Name} tutsun · {Camp.RestHours} saat uyursun, baskına hazırsın. Kendisi yarı dinlenir."), (Action)(() => { s.Companions.Watcher = c; confirm(); })));

    internal static string? WatchText(GameSession s) => s.Companions.Watcher is not { } c ? null
        : c.Id == CompanionCatalog.Edda ? "Edda çekicini dizine koydu. “Sen uyu, nöbet bende.” Baskın gelirse önce o görür." : "Yurien ateşin yanındaki kütüğe oturdu. “Siz uyuyun. Hasta başında beklemeye alışkınım.” Baskın gelirse önce o görür.";
}

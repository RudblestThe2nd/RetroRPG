using System.Text.Json;
using RetroRpg.Core.Assets;

namespace RetroRpg.Core.Persistence;

// Her oyunun kendi kayıt yeri vardır. KAYDET ve otomatik kayıt hep açık oyunun yerine (Current) yazar.
// Bir yerin dosyaları: slot-1.json kayıt, slot-1.onceki.json ondan bir önceki kayıt,
// slot-1.yedek.json oyuncunun dönebileceği daha eski hâl, slot-1.silinen.json son silinen oyun.
public sealed class SaveGameService(string saveDirectory)
{
    public static IReadOnlyList<string> Slots { get; } = ["slot-1", "slot-2", "slot-3", "slot-4", "slot-5"];
    // Yedek, kayıttan en az bu kadar geride kalınca yenilenir.
    public static readonly TimeSpan BackupAge = TimeSpan.FromHours(1);

    public string SaveDirectory { get; } = Path.GetFullPath(saveDirectory);
    public string Current { get; set; } = Slots[0];

    private string PathOf(string slot, string kind = "") => Path.Combine(SaveDirectory, SafeSlot(slot) + kind + ".json");
    private string Previous(string slot) => PathOf(slot, ".onceki");
    private string Backup(string slot) => PathOf(slot, ".yedek");

    public bool Exists(string slot) => File.Exists(PathOf(slot)) || File.Exists(Previous(slot));
    public bool HasBackup(string slot) => File.Exists(Backup(slot));
    public string? FirstEmpty() => Slots.FirstOrDefault(x => !Exists(x));
    // En son oynanan oyun.
    public string? Latest() => Slots.Where(Exists).MaxBy(x => new[] { PathOf(x), Previous(x) }.Where(File.Exists).Max(File.GetLastWriteTimeUtc));

    public string Save(GameSaveData data, string? slot = null)
    {
        slot ??= Current;
        Directory.CreateDirectory(SaveDirectory);
        string path = PathOf(slot), draft = path + ".tmp";
        PreserveOlderVersion(path, SafeSlot(slot), data.Version);
        // Kayıt önce yanına yazılır. Diske indiği kesinleşince eskisinin yerine geçer, yarım kalan yazma eski kaydı bozamaz.
        using (var file = new FileStream(draft, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            JsonSerializer.Serialize(file, data, JsonOptions.Default);
            file.Flush(flushToDisk: true);
        }
        for (int attempt = 1; ; attempt++)
        {
            try
            {
                if (File.Exists(path)) File.Replace(draft, path, Previous(slot), ignoreMetadataErrors: true);
                else File.Move(draft, path);
                return path;
            }
            // Virüs tarayıcısı dosyayı bir an tutabilir.
            catch (Exception e) when (attempt < 4 && e is IOException or UnauthorizedAccessException) { Thread.Sleep(40 * attempt); }
        }
    }

    // Eski sürüm kayıt dosyası üzerine yazılmadan önce bir kez yedeklenir; eski dosya hiç değiştirilmez.
    private void PreserveOlderVersion(string path, string slot, int newVersion)
    {
        if (!File.Exists(path)) return;
        int oldVersion;
        try
        {
            using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
            oldVersion = document.RootElement.TryGetProperty("Version", out JsonElement version) ? version.GetInt32() : 1;
        }
        catch (JsonException) { return; }
        string backup = Path.Combine(SaveDirectory, $"{slot}.v{oldVersion}-backup.json");
        if (oldVersion < newVersion && !File.Exists(backup)) File.Copy(path, backup);
    }

    // Kayıt bozuksa ya da yoksa bir önceki kayıt açılır.
    public GameSaveData Load(string? slot = null)
    {
        slot ??= Current;
        if (!Exists(slot)) throw new FileNotFoundException("Kayıt bulunamadı.", PathOf(slot));
        if (!File.Exists(PathOf(slot))) return Read(Previous(slot));
        try { return Read(PathOf(slot)); }
        catch (InvalidDataException) when (File.Exists(Previous(slot))) { return Read(Previous(slot)); }
    }

    public GameSaveData LoadBackup(string slot) => Read(Backup(slot));

    // Oyun açılırken çağrılır. Yedek yoksa ya da çok geride kaldıysa bugünkü kayıt yedeğe kopyalanır.
    public void KeepBackup(string slot, GameSaveData opened)
    {
        if (!File.Exists(PathOf(slot))) return;
        if (HasBackup(slot))
        {
            try { if (opened.SavedAt - LoadBackup(slot).SavedAt < BackupAge) return; }
            catch (InvalidDataException) { } // Bozuk yedeğin yerine sağlamı yazılır.
        }
        File.WriteAllText(Backup(slot), JsonSerializer.Serialize(opened, JsonOptions.Default));
    }

    // Silinen oyunun son hâli bir dosyada kalır. Yanlışlıkla silinirse elle geri alınabilir.
    public void Delete(string slot)
    {
        string last = File.Exists(PathOf(slot)) ? PathOf(slot) : Previous(slot);
        if (File.Exists(last)) File.Move(last, PathOf(slot, ".silinen"), overwrite: true);
        File.Delete(Previous(slot));
        File.Delete(Backup(slot));
    }

    private static GameSaveData Read(string path)
    {
        try
        {
            if (JsonSerializer.Deserialize<GameSaveData>(File.ReadAllText(path), JsonOptions.Default) is { Character: not null, Flags: not null, DiscoveredHexes: not null } save) return save;
        }
        catch (JsonException) { }
        throw new InvalidDataException("Kayıt dosyası bozuk, okunamadı.");
    }

    private static string SafeSlot(string slot) => string.Concat(slot.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_'));
}

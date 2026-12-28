using RetroRpg.Core.Combat;
using RetroRpg.Core.Game;

namespace RetroRpg.Core.Story;

// Aynalar iki sütun ve üç sırada. 0 eğimi /, 1 eğimi tersidir.
// Güneş kuyuya yalnız öğleyin vurur. O arada altı çevirme hakkı vardır, yetmezse ertesi öğle beklenir.
public sealed class MirrorBoard : StoryEvent
{
    public const string Initial = "110000";
    public const int Noon = 12, Turns = 6, HintPrice = 2;
    public static readonly string[] Targets = [LanternSpur.Square, LanternSpur.Office, LanternSpur.Nest];

    public MirrorBoard() : base("lamp-board","Günışığı düzeneği",StoryScene.Image($"{LanternSpur.Folder}/board.png"),[])
    {
        OneShot = false;
        Requirement = s => s.Story.IsActive(LanternSpur.Main) && s.Story.HasFlag("lamp:met")
            && !s.Story.HasFlag("lamp:target") && !s.Story.HasFlag("lamp:end") && Targets.Any(s.Story.IsActive);
        ResumeAt = LanternSpur.Gate;
        Next = ["lamp-burned", ..Targets];
    }

    public static string Setting(GameSession s) => s.Story.Flags.GetValueOrDefault("lamp:mirrors") ?? Initial;
    private static int Used(GameSession s) => int.TryParse(s.Story.Flags.GetValueOrDefault("lamp:turns"), out int used) ? used : 0;
    public static int Left(GameSession s) => s.Hour == Noon ? Math.Max(0, Turns - Used(s)) : 0;
    // Bugünkü ışık hedefe ulaşmadan bittiyse ertesi öğle beklenir.
    public static bool MustWait(GameSession s) => s.Hour != Noon || Left(s) == 0 && !Reaches(s);
    public static bool Reaches(GameSession s) => Trace(Setting(s)).Target is string id && s.Story.IsActive(id);

    public static string Rotate(string setting,int index)
    {
        char[] mirrors = setting.ToCharArray();
        mirrors[index] = mirrors[index]=='0' ? '1' : '0';
        return new string(mirrors);
    }

    public static LightPath Trace(string setting)
    {
        // Işık soldan, orta sıraya girer. Her aynada yatay ve dikey yön yer değiştirir.
        int x = 0, y = 1, dx = 1, dy = 0;
        var path = new LightPath();
        while (x >= 0 && x < 2 && y >= 0 && y < 3)
        {
            int index = 2*y+x;
            path.Mirrors.Add(index);
            int sign = setting[index]=='0' ? -1 : 1;
            (dx,dy) = (dy*sign,dx*sign);
            x += dx;
            y += dy;
        }
        path.Exit = (x,y);
        path.Target = (x,y) switch
        {
            (1,-1) => LanternSpur.Square,
            (2,1) => LanternSpur.Office,
            (1,3) => LanternSpur.Nest,
            _ => null
        };
        return path;
    }

    // Her adımda yalnızca bir ayna önerir. Tamamlanmış kapıları hedeflemez.
    public static int Hint(GameSession s)
    {
        string setting = Setting(s);
        int fewest = 7, hint = -1;
        for (int i=0; i<64; i++)
        {
            string candidate = Convert.ToString(i,2).PadLeft(6,'0');
            if (Trace(candidate).Target is not string target || !s.Story.IsActive(target)) continue;
            int changes = 0, first = -1;
            for (int j=0; j<6; j++)
            {
                if (setting[j]==candidate[j]) continue;
                if (first < 0) first = j;
                changes++;
            }
            if (changes >= fewest) continue;
            fewest = changes;
            hint = first;
        }
        return hint;
    }

    public override StoryOutcome Resolve(GameSession s,StoryChoice choice,D20Roll? roll)
    {
        if (!CanTrigger(s)) throw new InvalidOperationException("Düzenek kapalı.");
        if (choice.Id == "wait")
        {
            s.Story.Flags.Remove("lamp:turns");
            s.AdvanceHours(s.Hour == Noon ? 24 : (Noon - s.Hour + 24) % 24);
            return new(true,"Ertesi öğle güneş yine kuyunun kenarına vurdu.",[],null);
        }
        if (choice.Id == "shine")
        {
            string? target = Trace(Setting(s)).Target;
            if (s.Hour != Noon || target is null || !s.Story.IsActive(target))
                return new(false,"Işık henüz sıradaki kapıya ulaşmadı.",[],null);
            s.Story.SetFlag("lamp:target",target);
            return new(true,"",[],null);
        }
        // Nixie yukarı tırmanıp doğru aynayı kendi çevirir, bu iki çevirmelik vakit alır.
        bool nixie = choice.Id == "nixie";
        int price = nixie ? HintPrice : 1, index = nixie ? Hint(s) : int.TryParse(choice.Id,out int n) ? n : -1;
        if (index is < 0 or >= 6) throw new InvalidOperationException("Geçersiz ayna.");
        if (Left(s) < price) return new(false,"Güneş kuyudan geçiyor, bugünlük vakit kalmadı.",[],null);
        s.Story.SetFlag("lamp:turns",(Used(s)+price).ToString());
        s.Story.SetFlag("lamp:mirrors",Rotate(Setting(s),index));
        return new(true,"",[],null);
    }
}

public sealed class LightPath
{
    public List<int> Mirrors { get; } = [];
    public (int X,int Y) Exit { get; set; }
    public string? Target { get; set; }
}

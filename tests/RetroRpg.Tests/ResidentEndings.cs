using RetroRpg.Core.World;

namespace RetroRpg.Tests;

internal static partial class Program
{
    // Sohbet koşullarında adı geçen her görev sonu gerçekten vardır ve o son yaşanınca selam değişir.
    private static void ResidentEndings()
    {
        var quests = LivingCatalog.Default.Quests;
        foreach (var person in ResidentData.All)
        {
            var keys = person.Talk.Entries.SelectMany(e => e.When)
                .Concat(person.Talk.Nodes.SelectMany(n => n.Choices).SelectMany(c => c.When))
                .Select(k => k.TrimStart('!')).Where(k => k.StartsWith("done:") || k.StartsWith("end:")).Distinct();
            foreach (string key in keys)
            {
                var part = key.Split(':');
                Assert(quests.TryGetValue("living-" + part[1], out var q), person.Person.NpcId + " bilinmeyen görev " + key);
                Assert(part[0] == "done" || q.List("outcomes").Any(o => o.Id() == part[2]), person.Person.NpcId + " bilinmeyen son " + key);
            }
            foreach (var entry in person.Talk.Entries.Where(e => e.When.Any(k => k.StartsWith("end:"))))
            {
                var part = entry.When.First(k => k.StartsWith("end:")).Split(':');
                var s = PrologueDoneSession();
                string id = "living:living-" + part[1] + ":outcome";
                foreach (string k in entry.When.Where(k => k.StartsWith("memory:")))
                    s.Story.SetFlag("npc:" + person.Person.NpcId + ":" + k);
                s.Flags[id] = part[2];
                Assert(person.Matches(s, [string.Join(':', part), "done:" + part[1]]), "Son tanınmadı " + entry.Node);
                Assert(new ResidentTalk(s, person).Current!.Id == entry.Node, person.Person.NpcId + " selamı değişmedi: " + entry.Node);
                s.Flags[id] = "abandoned";
                Assert(!person.Matches(s, ["done:" + part[1]]), "Bırakılan iş bitti sayıldı " + entry.Node);
            }
        }
    }
}

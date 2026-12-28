using System.Text.Json;
using System.Text.RegularExpressions;

namespace RetroRpg.Core.Persistence;

// Only authored display text is migrated. Never rewrite NPC IDs, player names or save keys.
internal static class LegacyNpcNames
{
    private static readonly Dictionary<string,string> Names=Read();
    private static readonly Regex MatchName=new(@"\b(?:"+string.Join("|",
        Names.Keys.OrderByDescending(x=>x.Length).Select(x=>Regex.Escape(x).Replace("'","['’]")))+@")\b",
        RegexOptions.CultureInvariant);

    private static Dictionary<string,string> Read()
    {
        using var file=typeof(LegacyNpcNames).Assembly.GetManifestResourceStream("LegacyNpcNames.json")!;
        return JsonSerializer.Deserialize<Dictionary<string,string>>(file)!;
    }

    internal static string Update(string text)=>MatchName.Replace(text,m=>
    {
        if(m.Value=="İpek" && text.AsSpan(m.Index+m.Length).StartsWith(" hattı"))return m.Value;
        if(m.Value=="Sarp" && text.AsSpan(m.Index+m.Length).StartsWith(" kayalık"))return m.Value;
        string result=Names[m.Value.Replace('’','\'')];
        return m.Value.Contains('’')?result.Replace('\'','’'):result;
    });
}

namespace RetroRpg.Core.World;

// Çözüm ve ipucu, diğer sosyal kararlarla aynı kayıt sözlüğünde tutulur.
public sealed partial class SocialNews
{
    const string DisputeKey="social:windmill:third-blow";
    public string DisputeResult=>Flags.GetValueOrDefault(DisputeKey,"");
    public bool HeardRattle=>Flags.ContainsKey(DisputeKey+":clue");
    public bool ListenAtForge()
    {
        if(DisputeResult!="" || HeardRattle)return false;
        Flags[DisputeKey+":clue"]="1";
        return true;
    }

    public bool ResolveForge(string choice)
    {
        if(DisputeResult!="")return false;
        const string smith="windmill-yerli",groom="windmill-yoldas";
        switch(choice)
        {
            case "toran":
                Modify(smith,new(2,1,0));
                Modify(groom,new(-1,0,0));
                break;
            case "varesh":
                Modify(groom,new(2,1,0));
                Modify(smith,new(-1,0,0));
                break;
            case "chain" when HeardRattle:
                Modify(smith,new(2,1,0));
                Modify(groom,new(2,1,0));
                _s.Living.ChangeReputation("windmill",2);
                _s.Living.RecordPeace("dispute:windmill","windmill","Üçüncü vuruş",8,smith,groom);
                break;
            case "leave":break;
            default:return false;
        }
        Flags[DisputeKey]=choice;
        Sync();
        return true;
    }
}

namespace RetroRpg.Game.Screens;

// Yüz noktaları çizimin yatay merkezine göre 60 piksel genişliğinde bir şeritte ölçüldü.
internal record ResidentProfile(string Bank,double Pitch,double Tempo,int Eye,int Ey,int Mouth,int My)
{
    internal static string Sprite(string id)=>id.EndsWith("-yerli")?id[..^6]+"-local":
        id.EndsWith("-yoldas")?"neighbor-"+id[..^7]+"-local":"gf-"+id+"-local";
    internal static readonly Dictionary<string,ResidentProfile> All=new()
    {
        ["amber-yerli"]=new("voice1",1.32,1.06,41,12,43,20),
        ["amber-yoldas"]=new("voice5",1.14,1.08,34,21,35,32),
        ["aqueduct-yerli"]=new("voice3",0.96,0.93,43,12,44,19),
        ["aqueduct-yoldas"]=new("voice3",0.89,0.92,45,14,46,26),
        ["ash-yerli"]=new("varesh",0.83,0.88,38,18,38,25),
        ["ash-yoldas"]=new("voice16",0.97,1.15,41,23,39,30),
        ["bay-yerli"]=new("voice1",0.84,0.76,41,17,47,26),
        ["bay-yoldas"]=new("toran",0.78,0.85,43,17,50,25),
        ["birch-yerli"]=new("voice20",1.22,1.14,40,17,40,23),
        ["birch-yoldas"]=new("voice1",1.19,1.13,37,18,38,26),
        ["ciftci"]=new("varesh",0.96,1.04,38,18,38,24),
        ["citadel-yerli"]=new("voice16",1.41,1.18,41,14,41,20),
        ["citadel-yoldas"]=new("varesh",1.02,1.04,46,10,46,19),
        ["coral-yerli"]=new("voice20",1.36,1.23,42,17,43,23),
        ["coral-yoldas"]=new("voice20",1.08,0.96,36,13,35,19),
        ["emine"]=new("voice5",1.34,0.96,42,14,43,20),
        ["frost-yerli"]=new("toran",0.89,0.81,45,19,44,29),
        ["frost-yoldas"]=new("voice3",0.81,0.89,39,15,41,24),
        ["glacier-yerli"]=new("voice5",1.49,0.86,37,15,38,22),
        ["glacier-yoldas"]=new("voice5",1.24,1.18,37,17,37,23),
        ["hanci"]=new("toran",0.97,0.94,41,36,30,46),
        ["lantern-yerli"]=new("varesh",1.07,1.29,49,24,42,40),
        ["lantern-yoldas"]=new("voice1",1.27,1.22,42,19,46,32),
        ["port-yerli"]=new("voice1",1.49,1.08,40,14,40,19),
        ["port-yoldas"]=new("voice16",1.04,1.12,39,13,40,19),
        ["reeds-yerli"]=new("voice3",1.03,1.27,39,13,40,19),
        ["reeds-yoldas"]=new("voice20",1.11,1.01,44,13,45,19),
        ["roots-yerli"]=new("varesh",1.13,1.13,44,15,45,20),
        ["roots-yoldas"]=new("voice3",1.02,0.92,36,13,36,19),
        ["salt-yerli"]=new("voice20",1.08,1.01,41,21,41,27),
        ["salt-yoldas"]=new("varesh",1.07,1.1,46,27,45,32),
        ["sifaci"]=new("voice5",1.16,0.83,36,13,37,19),
        ["slate-yerli"]=new("voice16",1.08,1.07,35,15,35,22),
        ["slate-yoldas"]=new("toran",0.91,1.16,36,11,37,19),
        ["tuccar"]=new("voice3",1.17,1.19,42,13,42,22),
        ["weir-yerli"]=new("voice5",1.25,1.03,41,13,42,19),
        ["weir-yoldas"]=new("voice5",0.96,1.01,47,15,47,22),
        ["windmill-yerli"]=new("toran",0.82,1,47,14,50,21),
        ["windmill-yoldas"]=new("varesh",0.94,1,40,16,44,20),
        ["yolcu"]=new("voice16",0.94,0.89,41,15,41,21),
    };
}

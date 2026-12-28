using RetroRpg.Core.Game;
using RetroRpg.Core.Story;

namespace RetroRpg.Core.World;

public static class GreenfordDay
{
    // Köyün havası bölgenin takviminden gelir. Kayıt yeniden açıldığında aynı saatte aynıdır.
    public static bool Raining(GameSession s) => s.Weather.Town("greenford").Wet;
    public static bool Baking(GameSession s)=>FlourCartQuest.BreadAvailable(s) && s.Hour is >=4 and <17;
    public static bool Selling(GameSession s)=>FlourCartQuest.BreadAvailable(s) && s.Hour is >=6 and <18;
}

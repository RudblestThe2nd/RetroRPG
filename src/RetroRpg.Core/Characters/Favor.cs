namespace RetroRpg.Core.Characters;

// Kutsamanın ya da gölgesinin zara eklediği tek sayı. Stat doluysa o niteliğin zarları, boşsa savaşta isabet.
// Kimin verdiğini ve ne zaman biteceğini Faith bilir, burada yalnız sonuç durur.
public sealed record Favor(BackgroundStat? Stat, int Amount);

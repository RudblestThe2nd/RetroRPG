namespace RetroRpg.Game.Screens;

// Bir kez yaşanan yerel gelenek. Hikâye görevlerini veya hizmet izinlerini değiştirmez.
internal sealed record SettlementCustom(string Action,string Result)
{
    internal static SettlementCustom For(string key) => key switch
    {
        "citadel" => new("Çocukların yarışına hakem ol",
            "İki çocuk aynı anda omuzlara çıkıyor. Birine Enver’in, ötekine Gorak’ın kazandığını söyleyince itiraz ediyorlar. “Biz heykellerle yarışmıyoruz ki!”"),
        "windmill" => new("Çırağın nalını kapıya as",
            "Çırak eğri nalı düzeltmene izin vermiyor. “Böyle kalsın. Atın sol ayağını biraz sürüdüğünü yoksa nasıl hatırlarım?”"),
        "birch" => new("Bir dalın ucunu kaşık gibi oy",
            "Sapı fazla kısa kesiyorsun. Hancı kaşığı senden alıp en alt sıraya asıyor. “Bunlar da yolu kısa sürenler.”"),
        "amber" => new("Boş tası ters çevir",
            "Sıradaki kadın başıyla selam veriyor. İki çocuğu uyuyakalmış. Tas ters durduğu sürece onları uyandırması gerekmeyecek."),
        "roots" => new("Ev sahibinden düğümü öğren",
            "İki ilmek atıyorsun. Fen ipi bir kez çekip tamamını çözüyor. “Böyle olmalı. Su yükselince ip bıçak aramandan hızlı davranır.”"),
        "reeds" => new("Üç kısa, bir uzun vur",
            "Sisin içinden bir kayık yanaşıyor. Kayıkçı boş sırayı gösteriyor. Arkandan gelen yaşlı adam ilk defa bugün gülümsüyor."),
        "port" => new("Çırağın ilk çivisini tut",
            "Tokmak bir kez iniyor. Çırak çividen önce eline bakıyor. Sonra çivi başına bir yıldız çiziyor. Limana döndüğünde kendi payını tanıyacak."),
        "salt" => new("Yol için bir tas su dök",
            "Kuyucu tasına iki tuz tanesi bırakıyor. “Birini dilinin altına koy. Ötekini yanında yürüyen unutkan için sakla.”"),
        "slate" => new("Taş duvara bir kez vur",
            "Önce tek vuruş. Bekliyorsun. İçeriden baston sesi, bir kahkaha, ardından iki tok vuruş geliyor. Kapıcı “Beklemeyi bilen sözünü de tartar” diyor."),
        "ash" => new("Cam ustasının körüğünü tut",
            "Körüğe asıldığında boncuğun içinde iki kabarcık beliriyor. Usta gülüyor. “İkizlere gidecek olanı da bulduk.”"),
        "glacier" => new("Eski mektubun sonunu dinle",
            "“Sana gönderdiğim eldivenin solunu burada unuttun sanmıştım. Meğer iki sağ örmüşüm.” Keşişler son satırı hep bir ağızdan okuyor."),
        "frost" => new("Sobaya bir kütük bırak",
            "Odunun altındaki ince yazıyı fark ediyorsun. “Gelecek olana.” Aynısını bir sonraki kütüğe kazıyıp kapıyı örtüyorsun."),
        "lantern" => new("Çocuğun oyuncağına bak",
            "Kırık dişlinin arasından iplik çıkıyor. Çocuk hemen bir makarayı ters takıyor. Tahta kuş, kanadını ilk kez kendi başına katlıyor."),
        "weir" => new("Korkuluğa iki kez vur",
            "Karşı kıyıdan iki vuruş geliyor. Sonra biraz öteden iki tane daha. Bent boyunca birbirini görmeyen kayıkçılar sırayla selamını alıyor."),
        "coral" => new("İskeledeki son ipi tut",
            "Bir dalgıç suyun yüzüne çıkıyor. Düğümü kendi elleriyle çözüyor. Halat boşalınca iskeledeki insanlar da nihayet evlerine dağılıyor."),
        "bay" => new("Boş levhaları temizle",
            "Şapelin bekçisi bezini alıp sadece kenarları siliyor. “Ortadaki tuzu bırak. Kazıyacağımız adı önce parmağımla oraya yazarım.”"),
        "aqueduct" => new("İki defteri karşılaştır",
            "Bir kova eksik. Çocuklardan biri fenerini kapıyor, diğeri yalağın altındaki taze patileri gösteriyor. Bu gece kaçağın dört ayağı var."),
        _ => throw new ArgumentOutOfRangeException(nameof(key))
    };
}

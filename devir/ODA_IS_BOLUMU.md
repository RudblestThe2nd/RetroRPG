# Oda etkileşimi • tamamlanmış iş bölümü

Görev sonuçlandı. 41 odada 123 inceleme noktası eklendi. 07-07 ve 07-09 metinleri gözden geçirildi. Aşağıdaki ilk görevlendirme yalnızca kayıt amaçlıdır. Güncel durum DEVIR.md içinde.

Önce devir/DEVIR.md oku. Kullanıcı 81 onaylı fonun handaki gibi etkileşimli olmasını istiyor. Ana geliştirici ekranı, kayıt, harita, görev bağlantıları, 01–05 grupları ve testlerle ilgileniyor.

## Claude'un kod görevi
Yalnız src/RetroRpg.Game/Screens/RegionalDetails.cs dosyasını oluştur. Başka dosya değiştirme. 06, 07 ve 08 gruplarından assets/final-production-v6/rooms altında bulunan 41 odanın her birini işle. Kimlik eşlemesi documents/oda-atlasi/odalar.csv içinde Önerilen dosya sütununda. Final listesi D:\gorsel_ciktilar\RetroRPG\v4_final\MEKANLAR.csv. Resimlerin 400x270 eşleniklerini v4_final/kaynak altında gözle incele. Her mekâna kendi görseline doğru konumlanmış 3 (en az 2) farklı tıklanabilir nesne ekle. Kısa, doğal Türkçe, mekânın öyküsüne özgü gözlem ve ipuçları yaz. Görev başlamış, eşya alınmış gibi bilgi verme, sürprizleri açıklama, ekranda olmayan şeyi işaretleme. Kopya metin kullanma.

Aşağıdaki sözleşmeyle sadece RegionalDetails sınıfını yaz. InspectPoint tanımını ana geliştirici sağlıyor. Bu örnekteki konumlar temsili. x,y sol üst, genişlik ve yükseklik tamamı 400x270 kaynak koordinatında. Dikdörtgenler çakışmasın, resmin içinde kalsın. Başlık 18 karaktere, anlatım 125 karaktere kadar.
```cs
namespace RetroRpg.Game.Screens;
internal static class RegionalDetails
{
    internal static InspectPoint[] For(string id) => id switch
    {
        "06-01" => [
            new("Döküm soba", "Ocağın demiri hâlâ sıcak. Ön ayağın altında iki eski takoz duruyor.", 32, 144, 90, 60),
            new("Kök", "Tahta aralarından yeşil filizler çıkmış.", 250, 140, 80, 60)
        ],
        _ => []
    };
}
```
İşini veri, koordinat ve yazım açısından denetle. Derleme, dağıtım, sürüm kontrolü, ekran testi ana geliştiricide. İş bitince dosya, oda ve nokta sayısını, varsa özel durumları bildir. Kod dışında değişiklik yapma.

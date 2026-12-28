namespace RetroRpg.Game.Screens;

internal sealed partial class GreenfordScreen
{
    private sealed record Household(string Name,string Trade,string Object,string Hello,string Question,
        string Answer,string Detail,string Return);
    private static readonly Household[] Families=[
        new("Odelia","Sepetçi","Eşiği incele",
            "Başını eğ, evladım. Dün hancı kapıdan geçerken şapkasını burada bıraktı. Kendi de fark etmedi.",
            "Kapı neden alçak?",
            "Eski evin eşiğini arabaya ben yükledim. Boyu yetmedi. Torren yenisini kesmek istedi. Ben de baltasını sakladım.",
            "Kirişin iç yüzünde on dokuz çentik var. Bazılarının yanında aynı el yazısı hâlâ okunuyor.",
            "Şapkanı çıkarmayı öğrenmişsin. Vark hâlâ öğrenemedi."),
        new("Vessa","Dokumacı","Kumaşa bak",
            "Bir ucundan tutar mısın? Rüzgâr bu bezi her kaptığında öbür sokaktan bir çocuk getiriyor.",
            "Kime dokuyorsun?",
            "Yola çıkan beş aileye. Her birine bir karış mavi bez. Hangi pazara düşerlerse düşsünler, tezgâhlarını uzaktan tanırız.",
            "Kenarına beş küçük teker işlenmiş. Sonuncusunun bir teli eksik.",
            "İlk parça yola çıktı. Şimdi cevap bekliyoruz."),
        new("Torren","Marangoz","Tezgâha bak",
            "Kapı mı sıkıştı? Önce menteşeyi yağla. Sonra gel, çay içeriz.",
            "İlk evi sen mi yaptın?",
            "Evet. Odelia o eski tahtayı bana başımın üstünde taşıttı. Bir de eğri duruyor diye iki kere söktürdü.",
            "Talaşların arasında küçük bir tahta ördek ve yarısı oyulmuş bir tekerlek var.",
            "Bugün baltayı buldum. Kendi yaptığım sandıktan çıktı."),
        new("Mirelle","Otacı","Otları incele",
            "Pencereyi açık bırak. Yayladan getirdiğim otlar burada iki güne kalmadan küfleniyor.",
            "Burada ne yetişiyor?",
            "Yolun kenarındaki sarı çiçeği gördün mü? Yaylada bir avuç bulmak için yarım gün tırmanırdım. Burada tavuklar yiyor.",
            "Bir demet sarı çiçeğin sapları tek tek gagalanmış.",
            "Tavuklarla anlaştık. Alt sırayı onlara bıraktım."),
        new("Brinna","Çivici","Çivileri say",
            "Şu keseye dikkat. Onu tek elle kaldırabilen son adam iki haftadır sol eliyle yemek yiyor.",
            "Çiviler nereye gidecek?",
            "Beş arabaya birer yedek teker verdik. Kasnak çivilerini unutmuşuz. Limana gitmeden yetişirler umarım.",
            "Küçük çiviler beş eşit öbeğe ayrılmış. Her birinin altında bir parça mavi bez var.",
            "Artan çivilerle çocuklara salıncak yapacağız. Zinciri sen bulursan ilk sen binersin."),
        new("Corvin","Balıkçı","Ağı incele",
            "Yaylada balık tutmayı kim öğretti diyeceksin. Kimse. Şimdilik ağ örmeyi biliyorum.",
            "İlk avın nasıldı?",
            "Bir çizme, iki kaşık, bir de tahta ördek. Ördeği geri saldım. Yavruları vardır.",
            "Ağın en büyük yırtığı renkli bir ayakkabı bağıyla onarılmış.",
            "Ördek yine geldi. Bu kez yanında iki tane daha vardı.")
    ];

    private int _home=-1;
    private string _line="";
    private void EnterHome(int i)
    {
        _home=i;
        var h=Families[i];
        string key="greenford:family:"+i;
        _line=Session.Flags.ContainsKey(key)?h.Return:h.Hello;
        ResetTargets();
        Target(new(30,648,462,56),h.Question,()=>
        {
            _line=i==2 && Session.Flags.ContainsKey("greenford:family:0")
                ? "Baltamı nereye koyduğunu da söyledi mi? O kirişteki çentikleri gördün mü? On dokuz çocuğun boyu. Birini kessem beni köye sokmazdı."
                : h.Answer;
            if(Session.Flags.TryAdd(key,"1")) Host.Autosave();
            Invalidate();
        },menu:true);
        Target(new(504,648,266,56),h.Object,()=>{ _line=h.Detail; Invalidate(); },menu:true);
        Target(new(239,720,322,55),"MAHALLEYE DÖN",OpenField,menu:true);
        Invalidate();
    }

    private void PaintHome(Graphics g)
    {
        var h=Families[_home];
        var room=Images.Get(VillageLife.Root+"room"+_home+".png");
        // Aynı en-boy oranı, odanın ışıklarına göre farklı kadraj.
        var crop=_home switch
        {
            0=>new Rectangle(38,33,324,185),
            1=>new Rectangle(21,32,358,204),
            2=>new Rectangle(39,60,322,184),
            _=>new Rectangle(24,41,352,201)
        };
        if(room!=null) g.DrawImage(room,new Rectangle(0,0,800,457),crop,GraphicsUnit.Pixel);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(15,13,310,52));
        UiTheme.DrawTextCentered(g,"Batı Mahallesi  ·  "+(_home+1)+". ev",UiTheme.Body,UiTheme.Gold,new(25,21,290,36));
        if(Night) UiTheme.Shade(g,new(0,0,800,545),60);
        UiTheme.DrawPanel(g,Images,PanelStyle.GoldFrame,new(0,455,800,345));
        if(Images.Get(VillageLife.Root+"resident"+_home+".png") is Image portrait)
        {
            int height=Math.Min(242,181*portrait.Height/portrait.Width);
            int width=height*portrait.Width/portrait.Height;
            g.DrawImage(portrait,117-width/2,626-height,width,height);
        }
        UiTheme.DrawTextCentered(g,h.Name+"  ·  "+h.Trade,UiTheme.Heading,UiTheme.Gold,new(222,475,540,40));
        UiTheme.DrawWrappedFit(g,_line,UiTheme.Body,UiTheme.Small,UiTheme.Text,new(224,523,535,102));
    }
}

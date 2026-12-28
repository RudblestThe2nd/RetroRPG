using RetroRpg.Core.World;

namespace RetroRpg.Game.Screens;

internal sealed partial class ResidentsScreen
{
    private void AddLedgerChoice(List<(string,Action)> choices,string id)
    {
        var world=_session.Living;
        if(id=="ciftci" && world.LedgerOffered)
            choices.Add(("Yeni görev · "+LivingWorld.LedgerTitle,OfferLedger));
        if(id=="tuccar" && world.LedgerStep=="merchant")
            choices.Add(("Defterdeki dokuz çuvalı sor",MerchantLedger));
        if(id=="ciftci" && world.LedgerStep=="report")
            choices.Add(("On Sekiz Avuç · Hesabı göster",ReturnLedger));
        if(id=="ciftci" && world.LedgerStep is "inspect" or "merchant")
            choices.Add(("On Sekiz Avuç · Ne arıyorduk?",()=>LedgerLine(world.LedgerStep=="inspect"?
                "Ambarda üç şeye bak. Çuvalları bağladığım kırmızı ip, kâtibin masasındaki defter ve terazi.":"Kanıtlar tamam. Şimdi Tovin’e sor. Defteri babası tutmuştu, yazısını en iyi o tanır.",[])));
    }

    private void LedgerLine(string line,List<(string,Action)> options)
    {
        _result=LivingWorld.LedgerTitle;
        _newsText=_spokenNews=line;
        _page=0;
        ShowChoices(options,"SOHBETE DÖN",ReturnLocal);
    }

    private void OfferLedger()
    {
        var world=_session.Living;
        string why=world.LedgerMethod switch
        {
            "public"=>"Tovin eski hesapları açacağını ilan etti ama benim hasadımdan söz etmedi.",
            "private"=>"Tovin eski farkları gizlice ödüyormuş. Bana ne kadar borcu olduğunu kimse söylemedi.",
            _=>"Yıllardır hasadımı Tovin’in ambarına bırakırım ve her yıl beklediğimden az un alırım."
        };
        LedgerLine(why+" Geçen hasatta dokuz çuval bıraktım. İpime her çuval için bir düğüm attım. Ambara gidip defterle karşılaştırır mısın? Hakkım çıkarsa sana da pay veririm.",
            [("Hesabını araştırayım.",()=>
            {
                if(!world.AcceptLedger())return;
                Host.Autosave();
                LedgerLine("Tüccarın ambarına git. Kırmızı ipimi, kâtibin masasındaki defteri ve teraziyi incele. Üçünü de görmeden Tovin’e bir şey söyleme.",[]);
            })]);
    }

    private void MerchantLedger()
    {
        var world=_session.Living;
        var check=world.LedgerCheck;
        string reason=world.LedgerMethod switch
        {
            "public"=>"Meydanda bütün hesapları açacağıma söz verdim. Bu da onlardan biri.",
            "private"=>"Farkları ödemeye en çok kaybedenden başladım. Tilda’ya daha sıra gelmemişti.",
            _=>"Fark edince teraziyi düzelttim ama eski borçları nasıl ödeyeceğimi bilemedim, kimseye de söyleyemedim."
        };
        LedgerLine("Bu babamın yazısı. Her çuvaldan iki avuç düşmüş. Dokuz çuvalda on sekiz avuç eder. "+reason,
            [($"İkna {check.Minimum}+ · Hatayı kabul et, imzala.",()=>
            {
                var roll=world.AskLedgerSignature(true,_dice);
                if(roll==null)return;
                Host.Autosave();
                StartNewsDie(roll,roll.Passed?"Haklısın, ver kalemi. Borcu kabul ettiğimi babamın satırının altına yazıyorum. Bunu Tilda’ya götür.":
                    "Yazının babamın olduğunu söylerim ama altına imza atamam. Bütün köy kapıma gelir. Kopyasını al, Tilda’ya götür.",true);
            }),
            .. LedgerPressure(),
            ("İmza istemem. Sayfanın kopyasını Tilda’ya götüreceğim.",()=>
            {
                world.AskLedgerSignature(false,_dice);
                Host.Autosave();
                LedgerLine("Al, kopyala. Kenardaki notu da yaz. Beni korumak için eksik bırakma.",[]);
            })]);
    }

    private IEnumerable<(string,Action)> LedgerPressure()
    {
        var world=_session.Living;
        if(world.CanPressureLedger)
            yield return (world.Contest("tuccar").Label+" · İmzala!",()=>CompanionObjectionScreen.Ask(Host,_session,Conscience.Threat,()=>
            {
                var roll=world.PressureLedger(_dice);
                if(roll==null)return;
                Host.Autosave();
                StartNewsDie(roll,roll.Passed?"Tamam, imzaladım. Ama bana bunu zorla attırdığını unutmam.":"Elini çek. Hesabı konuşuruz ama beni korkutarak imza alamazsın.");
            }));
    }

    private void ReturnLedger()
    {
        var world=_session.Living;
        var options=new List<(string,Action)>();
        if(world.LedgerMethod!="private")options.Add(("Tovin bütün eski tartıları köyün önünde denetletsin.",()=>Finish("public")));
        if(world.LedgerMethod!="public")options.Add(("Tovin herkese farkını sessizce, tek tek ödesin.",()=>Finish("private")));
        LedgerLine(world.LedgerSignature=="signed"?"Tovin kendi imzasıyla kabul etmiş. Demek deli değilmişim, her yıl on sekiz avucum eksikmiş. Şimdi ne yapsın istersin?":
            "İmzalamamış ama ipimdeki düğümler de defterdeki not da ortada. Dokuz çuvalda on sekiz avucum eksik. Şimdi ne yapsın istersin?",options);
        void Finish(string method)
        {
            if(!world.SettleLedger(method))return;
            Host.Autosave();
            LedgerLine(method=="public"?"On sekiz avucumu geri aldım. Şimdi sıra ötekilerde. Bütün eski tartılara meydanda bakacağız, terazinin başında ben duracağım. Bu da senin payın.":
                "On sekiz avucumu geri aldım. Tovin öteki evlere de tek tek gidecek. Babasının adını meydanda konuşturmadığın için sana teşekkür etti. Bu da senin payın.",[]);
            _result=$"Görev tamamlandı  ·  +{(world.LedgerSignature=="signed"?8:5)} altın  ·  Yerel itibar +{(method=="public"?3:1)}";
        }
    }
}

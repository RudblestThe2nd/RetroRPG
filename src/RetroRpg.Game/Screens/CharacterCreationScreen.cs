using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Game;
using RetroRpg.Core.Items;

namespace RetroRpg.Game.Screens;

// Önce ırk seçilir, portreler o ırka göre gelir. Kimlik ve sınıftan sonra geçmiş yedi ayrı seçimle kurulur.
internal sealed class CharacterCreationScreen : CreationScreen
{
    private readonly List<(PixelButton Button,string Image,string Label)> _cards=[];
    private readonly CharacterCreationDraft? _previous;
    private static readonly System.Globalization.CultureInfo Turkish = new("tr-TR");

    private int _step;
    private string _name = "Gezgin";
    private bool _nameEdited;
    private Gender _gender = Gender.Female;
    private int _portrait = 1;
    private CharacterRace _race = RaceCatalog.All[0];
    private CharacterClass _mainClass = ClassCatalog.Find("fighter");
    private CharacterClass _subclass = ClassCatalog.SubclassesOf("fighter")[0];
    private readonly Dictionary<BackgroundStage, BackgroundStageChoice> _backgroundSelections =
        BackgroundCatalog.DefaultPath().ToDictionary(x => x.Stage);

    internal const int RaceStep = 0, IdentityStep = 1, ClassStep = 2, FirstBackgroundStep = 3;
    private static int LastStep => FirstBackgroundStep + BackgroundCatalog.Stages.Count - 1;
    private CharacterBackground Background => BackgroundCatalog.Create(_backgroundSelections.Values);

    public CharacterCreationScreen(MainGameForm host, CharacterCreationDraft? draft = null) : base(host)
    {
        _previous=draft;
        if (draft is not null)
        {
            _name = draft.Name;
            _nameEdited = true;
            _gender = draft.Gender;
            _portrait = draft.PortraitIndex;
            _race = draft.Race;
            _mainClass = ClassCatalog.Find(draft.CharacterClass.Id);
            _subclass = draft.CharacterClass;
            _backgroundSelections.Clear();
            foreach (BackgroundStageChoice choice in draft.BackgroundChoices) _backgroundSelections[choice.Stage] = choice;
            _step = LastStep;
        }
        BuildButtons();
    }

    private BackgroundStage Stage => BackgroundCatalog.Stages[_step-FirstBackgroundStep];

    internal void PortraitsForQa(CharacterRace race, Gender gender)
    {
        _race=race;
        _gender=gender;
        _portrait=race.Id=="human" && gender==Gender.Male ? 7 : 1;
        _step=IdentityStep;
        BuildButtons();
    }

    private int FaceCount => CharacterArt.CountFor(_race.Id,_gender);

    private void BuildButtons()
    {
        if (_portrait > FaceCount) _portrait = 1;
        ClearButtons();
        _cards.Clear();
        BackButton = AddButton(new PixelButton(CreationLayout.Back,_step==0 ? "ANA MENÜ" : "GERİ",()=>GoTo(_step-1)) { Skin=PixelButton.Medium });
        NextButton = AddButton(new PixelButton(CreationLayout.Next,_step==LastStep ? "PUAN DAĞIT" : "İLERİ",Advance) { Skin=PixelButton.Confirm });
        switch (_step)
        {
            case IdentityStep:
                AddButton(new PixelButton(CreationLayout.Name,"",()=>{_name=""; _nameEdited=true; Invalidate();}));
                foreach(var gender in new[]{Gender.Female,Gender.Male})
                {
                    bool woman=gender==Gender.Female;
                    AddButton(new PixelButton(new(woman?316:526,171,199,50),woman?"KADIN":"ERKEK",()=>{_gender=gender;BuildButtons();})
                        { Skin=PixelButton.Medium,Selected=_gender==gender });
                }
                for(int i=1;i<=FaceCount;i++)
                {
                    int number=i;
                    Card(i-1,CharacterArt.PortraitPath(_race.Id,_gender,i),"",_portrait==i,()=>_portrait=number);
                }
                AddButton(new PixelButton(new(421,593,199,50),"PORTRE",()=>
                {
                    _portrait=_portrait%FaceCount+1;
                    BuildButtons();
                }){ Skin=PixelButton.Medium });
                break;
            case RaceStep:
                foreach(var race in RaceCatalog.All)
                    Card(_cards.Count,$"ui/assets/icons/races/race-{race.Id}_normal.png",race.DisplayName,_race.Id==race.Id,()=>_race=race);
                break;
            case ClassStep:
                foreach(var c in ClassCatalog.All)
                    Card(_cards.Count,$"ui/assets/icons/classes/class-{c.Id}_normal.png",c.DisplayName,_mainClass.Id==c.Id,()=>
                    {
                        if(_mainClass.Id==c.Id) return;
                        _mainClass=c;
                        _subclass=ClassCatalog.SubclassesOf(c.Id)[0];
                    });
                int x=316;
                foreach(var sub in ClassCatalog.SubclassesOf(_mainClass.Id))
                {
                    AddButton(new PixelButton(new(x,516,199,54),sub.SubclassName,()=>{_subclass=sub; BuildButtons();})
                        { Font=UiTheme.Small,Skin=PixelButton.Medium,Selected=sub.SubclassId==_subclass.SubclassId });
                    x+=210;
                }
                break;
            default:
                foreach(var choice in BackgroundCatalog.OptionsFor(Stage))
                    Card(_cards.Count,$"assets/final-production-v5/ui/icons/background/{StageFolder(Stage)}/{choice.Id}-v1.png",
                        choice.DisplayName,_backgroundSelections[Stage].Id==choice.Id,()=>_backgroundSelections[Stage]=choice);
                break;
        }
        Invalidate();
    }

    private void Card(int index,string image,string label,bool selected,Action select)
    {
        Rectangle area=_step switch
        {
            IdentityStep when index == 12 => new(316,556,96,98),
            IdentityStep=>new(316+index%4*104,236+index/4*107,96,98),
            RaceStep or ClassStep=>new(315+index%4*105,166+index/4*105,97,96),
            _=>new(316+index%2*210,169+index/2*103,199,94)
        };
        var button=AddButton(new PixelButton(area,"",()=>{select();BuildButtons();}){Skin=PixelButton.Medium,Selected=selected});
        _cards.Add((button,image,label));
    }

    private void Advance()
    {
        if (_step==LastStep) ContinueToAttributes();
        else GoTo(_step+1);
    }

    private void GoTo(int step)
    {
        if (step < 0)
        {
            Host.ShowMainMenu();
            return;
        }
        _step = step;
        BuildButtons();
    }

    private CharacterCreationDraft CreateDraft()
    {
        var draft=new CharacterCreationDraft(_name,_gender,_race,_subclass,Background.Choices,_portrait);
        if (_previous!=null)
            for(int i=0;i<6;i++)
                for(int n=0;n<_previous.AssignedPoints[i];n++) draft.Adjust(i,1);
        return draft;
    }

    private void ContinueToAttributes() => Host.ShowAttributeAllocation(CreateDraft());

    internal void CheckSelections(Action<string> capture)
    {
        _name = "Şükrü Özgür Eren";
        foreach (var race in RaceCatalog.All)
        {
            _race = race;
            GoTo(RaceStep);
            capture("race-" + race.Id);
        }
        foreach (var type in ClassCatalog.Subclasses)
        {
            _mainClass = ClassCatalog.Find(type.Id);
            _subclass = type;
            GoTo(ClassStep);
            capture("class-" + type.SubclassId);
        }
        for (int step = FirstBackgroundStep; step <= LastStep; step++)
        {
            GoTo(step);
            foreach (var card in _cards.ToArray())
            {
                card.Button.OnClick();
                capture(_backgroundSelections[Stage].Id);
            }
        }
    }

    private static string StageFolder(BackgroundStage stage) => stage switch
    {
        BackgroundStage.Origin => "origin",
        BackgroundStage.Family => "family",
        BackgroundStage.Childhood => "childhood",
        BackgroundStage.Education => "education",
        BackgroundStage.Profession => "profession",
        BackgroundStage.TurningPoint => "turning-point",
        _ => "goal"
    };

    public override void HandleKey(Keys key)
    {
        base.HandleKey(key);
        if (key == Keys.Back && _step == IdentityStep && _name.Length > 0)
        {
            _nameEdited = true;
            _name = _name[..^1];
            Invalidate();
        }
    }

    public override void HandleChar(char character)
    {
        if (_step != IdentityStep || _name.Length >= 16 || (!char.IsLetterOrDigit(character) && character != ' ')) return;
        if (!_nameEdited)
        {
            _name = "";
            _nameEdited = true;
        }
        _name += character;
        Invalidate();
    }

    protected override void Draw(Graphics g)
    {
        string title=_step switch {RaceStep=>"IRK SEÇİMİ",IdentityStep=>"KARAKTER KİMLİĞİ",ClassStep=>"SINIF VE ALT SINIF",
            _=>$"GEÇMİŞ · {BackgroundCatalog.StageName(Stage).ToUpper(Turkish)}"};
        var player=CreationLayout.Preview(CreateDraft());
        CreationLayout.Frame(g,Images,title,_step,player,_portrait,_step==IdentityStep ? _name+"_" : null);
        if(_step==IdentityStep)
            Line(g,$"Portre {_portrait} / {FaceCount}",558,30,UiTheme.Body,UiTheme.Gold);
        if(_step==RaceStep)
        {
            var bonus=new CharacterStats();
            _race.ApplyBonuses(bonus);
            var stats=new[]{("Güç",bonus.Strength),("Çeviklik",bonus.Dexterity),("Dayanıklılık",bonus.Constitution),
                ("Zekâ",bonus.Intelligence),("Bilgelik",bonus.Wisdom),("Karizma",bonus.Charisma)};
            Line(g,_race.DisplayName,500,40,UiTheme.Title,UiTheme.Gold);
            Line(g,string.Join("  ·  ",stats.Where(x=>x.Item2!=10).Select(x=>$"{x.Item1} +{x.Item2-10}")),545,48,UiTheme.Body,UiTheme.Success);
            Line(g,$"Hareket  {_race.Movement}  ·  {_race.BodyType switch {"short"=>"Kısa","large"=>"İri","slim"=>"İnce","broad"=>"Geniş",_=>"Orta"}} beden",606,37,UiTheme.Body,UiTheme.Text);
        }
        if(_step==ClassStep)
        {
            var power=RetroRpg.Core.Combat.ClassPowerCatalog.For(_subclass);
            var weapon=player.EquippedWeapon!;
            Line(g,"ALT SINIF",477,36,UiTheme.Small,UiTheme.Gold);
            Line(g,$"{power.Name}  ·  {weapon.Name} d{weapon.DamageDie}{player.DamageBonus:+#;-#;''}",576,29,UiTheme.Small,UiTheme.Gold);
            Line(g,power.Description,604,52,UiTheme.Small,UiTheme.Text);
        }
        if(_step>=FirstBackgroundStep)
        {
            var choice=_backgroundSelections[Stage];
            Line(g,choice.DisplayName,488,39,UiTheme.Heading,UiTheme.Gold);
            Line(g,choice.Description,527,70,UiTheme.Body,UiTheme.Text);
            Line(g,choice.EffectText,603,42,UiTheme.Body,UiTheme.Success);
        }
    }

    private static void Line(Graphics g,string value,int y,int height,Font font,Color color) =>
        UiTheme.DrawWrappedCentered(g,value,font,color,new(315,y,412,height));

    protected override void DrawFace(Graphics g, PixelButton target)
    {
        base.DrawFace(g, target);
        foreach(var (button,path,label) in _cards)
        {
            if (button != target) continue;
            var box=button.Bounds;
            var picture=Images.Get(path);
            if(_step==IdentityStep) UiTheme.DrawImageFit(g,picture,Rectangle.Inflate(box,-6,-6),trimEdges:true);
            else
            {
                bool wide=_step>=FirstBackgroundStep;
                var icon=wide ? new Rectangle(box.X+8,box.Y+15,60,64) : new Rectangle(box.X+19,box.Y+5,59,58);
                var caption=wide ? new Rectangle(box.X+69,box.Y+4,124,86) : new Rectangle(box.X+2,box.Y+62,93,30);
                UiTheme.DrawImageFit(g,picture,icon,trimEdges:!wide);
                UiTheme.DrawWrappedCentered(g,label,UiTheme.Small,button.Selected?CreationLayout.Ivory:UiTheme.Text,caption);
            }
            if(button.Selected)
            {
                using var pen=new Pen(UiTheme.Gold,2);
                g.DrawRectangle(pen,Rectangle.Inflate(box,-2,-2));
                int x=box.Right-10,y=box.Top+10;
                g.FillPolygon(Brushes.Gold,new Point[]{new(x,y-6),new(x+6,y),new(x,y+6),new(x-6,y)});
            }
        }
    }
}

using RetroRpg.Core.Characters;
using RetroRpg.Core.Common;
using RetroRpg.Core.Items;

namespace RetroRpg.Game;

internal static class FighterChecks
{
    internal static void Run(string folder)
    {
        Directory.CreateDirectory(folder);
        var root = GameDesignRootLocator.Locate();
        var faces = Directory.GetFiles(Path.Combine(root,"characters","portraits-v2"),"*-01.png").Order().ToArray();
        if (faces.Length != 22) throw new InvalidDataException("Beklenen gövde sayısı 22.");
        int count = 0;
        var seen = new HashSet<string>();
        foreach (var first in faces)
        {
            string body = Path.GetFileNameWithoutExtension(first)[..^3];
            int separator = body.LastIndexOf('-');
            var gender = Enum.Parse<Gender>(body[(separator+1)..],true);
            int total = CharacterArt.CountFor(body[..separator],gender);
            using var sheet = new Bitmap(6*128,((total+5)/6)*128);
            using var g = Graphics.FromImage(sheet);
            g.Clear(Color.FromArgb(95,102,125));
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
            for (int i=0;i<total;i++)
            {
                var look = new FighterLook(body[..separator],gender,i+1,0,"greatsword",MasteryRank.Novice);
                using var face = new Bitmap(Path.Combine(root,look.Face));
                using var sprite = PortraitFighter.Render(face,look,FighterPose.For(look,FighterMove.Ready));
                using var bytes = new MemoryStream();
                sprite.Save(bytes,System.Drawing.Imaging.ImageFormat.Png);
                if (!seen.Add(Convert.ToBase64String(bytes.ToArray()))) throw new InvalidDataException(look.Face);
                g.DrawImage(sprite,new Rectangle(i%6*128,i/6*128,128,128));
                count++;
            }
            sheet.Save(Path.Combine(folder,body+".png"));
        }
        using var sample = new Bitmap(Enum.GetValues<FighterMove>().Length*128,WeaponFamilyCatalog.All.Count*128);
        using var canvas = Graphics.FromImage(sample);
        canvas.Clear(Color.FromArgb(95,102,125));
        canvas.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        canvas.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        int n=0;
        foreach(var family in WeaponFamilyCatalog.All)
        {
            var look = new FighterLook("human",Gender.Male,7,n%4,family==WeaponFamilyCatalog.Unarmed?"":family.Id,MasteryRank.Grandmaster);
            var strikes = new HashSet<GripPose>();
            foreach (var rank in Enum.GetValues<MasteryRank>())
            {
                var trained = look with { Skill = rank };
                var contact = FighterPose.For(trained, FighterPose.Attack(5,rank));
                if (!strikes.Add(contact.Grip) || FighterPose.Attack(11,rank)!=FighterMove.Ready)
                    throw new InvalidDataException(family.Id);
            }
            using var face = new Bitmap(Path.Combine(root,look.Face));
            foreach(var move in Enum.GetValues<FighterMove>())
            {
                var pose=FighterPose.For(look,move);
                using var sprite=PortraitFighter.Render(face,look,pose);
                if(sprite.GetPixel(pose.Grip.X,pose.Grip.Y).A<128) throw new InvalidDataException(move.ToString());
                canvas.DrawImage(sprite,new Rectangle((int)move*128,n*128,128,128));
            }
            n++;
        }
        sample.Save(Path.Combine(folder,"poses.png"));
        File.WriteAllText(Path.Combine(folder,"report.txt"),$"{count} farklı savaşçı, {n} silah ailesi.");
    }
}

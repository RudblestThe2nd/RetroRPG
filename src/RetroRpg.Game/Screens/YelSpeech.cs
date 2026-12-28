using System.Media;
using System.Text;
using System.Text.RegularExpressions;

namespace RetroRpg.Game.Screens;

internal sealed class YelSpeech : IDisposable
{
    internal const int Rate=44100;
    readonly List<(int Start,int Length)> beats=[];
    readonly SoundPlayer? player;
    internal short[] Audio { get; }
    internal int Duration=>(int)(Audio.Length*1000L/Rate);
    internal string Speaker { get; }
    internal string Text { get; }

    internal YelSpeech(MainGameForm host)
    {
        Speaker="";
        Text="";
        var data=File.ReadAllBytes(Path.Combine(host.GameDesignRoot,"assets/final-production-v6/audio/forge.s16"));
        Audio=new short[data.Length/2];
        Buffer.BlockCopy(data,0,Audio,0,data.Length);
        if(!CombatAudio.SuppressPlayback && CombatAudio.Enabled)
            player=new SoundPlayer(new MemoryStream(Wav(Audio,CombatAudio.Volume)));
    }

    internal YelSpeech(MainGameForm host,string speaker,string text)
    {
        Speaker=speaker;
        var profile=ResidentProfile.All[speaker];
        bool toran=speaker=="windmill-yerli";
        Text=text;
        string file=profile.Bank;
        using var bank=new BinaryReader(File.OpenRead(Path.Combine(host.GameDesignRoot,"assets/final-production-v6/audio",file+".pcm")));
        List<short[]> notes=[];
        while(bank.BaseStream.Position<bank.BaseStream.Length)
        {
            int n=bank.ReadInt32();
            var samples=new short[n];
            Buffer.BlockCopy(bank.ReadBytes(2*n),0,samples,0,n*2);
            notes.Add(samples);
        }
        int time=45,index=0;
        var random=new Random(text.Length*17+text.FirstOrDefault());
        List<short> pcm=[];
        foreach(Match match in Regex.Matches(text,@"\S+"))
        {
            string word=match.Value;
            int letters=word.Count(char.IsLetter);
            int count=Math.Max(1,(int)Math.Round(letters*(toran?.62:.51)));
            int duration=(int)((65+letters*(toran?57:47))/profile.Tempo*(.9+random.NextDouble()*.2));
            for(int i=0;i<count;i++)
            {
                short[] note=notes[index++%notes.Count];
                double speed=profile.Pitch*(.945+.11*random.NextDouble());
                if(i==count-1)speed*=word[^1] switch{'?'=>1.18,'.'=>.87,_=>1};
                int at=time+duration*i/count;
                int length=Math.Min((int)((note.Length-1)/speed),Rate*(duration/count-3)/1000);
                if(length<=0)continue;
                beats.Add((at,length*1000/Rate));
                while(pcm.Count<at*(long)Rate/1000)pcm.Add(0);
                for(int j=0;j<length;j++)
                {
                    double pos=j*speed;
                    int k=(int)pos;
                    double amp=Math.Min(1,Math.Min(j/48d,(length-j)/180d));
                    pcm.Add((short)((note[k]+(note[k+1]-note[k])*(pos-k))*amp));
                }
            }
            time+=duration+(word[^1] switch {','=>145,'.' or '?' or '!'=>290,'…'=>410,_=>35});
        }
        Audio=pcm.ToArray();
        if(!CombatAudio.SuppressPlayback && CombatAudio.Enabled)
            player=new SoundPlayer(new MemoryStream(Wav(Audio,CombatAudio.Volume)));
    }

    internal static byte[] Wav(short[] audio,int volume=100)
    {
        using var data=new MemoryStream();
        using var w=new BinaryWriter(data,Encoding.ASCII,true);
        w.Write("RIFF"u8);w.Write(36+audio.Length*2);w.Write("WAVEfmt "u8);w.Write(16);
        w.Write((short)1);w.Write((short)1);w.Write(Rate);w.Write(Rate*2);w.Write((short)2);
        w.Write((short)16);w.Write("data"u8);w.Write(audio.Length*2);
        foreach(short value in audio)w.Write((short)(value*volume/100));
        return data.ToArray();
    }
    internal int Jaw(int ms)
    {
        foreach(var b in beats)
        {
            if(ms<b.Start)break;
            int age=ms-b.Start;
            if(age<b.Length)return age<b.Length*.7?3:1;
        }
        return 0;
    }
    internal void Play()=>player?.Play();
    internal void Stop()=>player?.Stop();
    public void Dispose()
    {
        player?.Stop();
        player?.Stream?.Dispose();
        player?.Dispose();
    }
}

// Profil çizimlerinin kendi piksel koordinatlarında göz kapağı ve alt çene.
internal static class YelFace
{
    internal static void Draw(Graphics g,UiImages images,string id,bool left,Rectangle bounds,int jaw,int ms,bool close)
    {
        var face=ResidentProfile.All[id];
        bool keeper=id=="hanci", goggles=id.StartsWith("lantern-");
        bool dragon=id.StartsWith("windmill-") || id.StartsWith("bay-");
        var image=images.Get(keeper?"characters/runtime-v1/half-orc/male/idle/south/00.png":
            RegionalLife.Root+ResidentProfile.Sprite(id)+".png")!;
        int offset=(image.Width-60)/2;
        int eye=offset+face.Eye, mouth=offset+face.Mouth;
        int size=keeper?56:goggles?54:Math.Min(42,image.Width);
        var src=close?new Rectangle(Math.Clamp((eye+mouth)/2-size/2-3,0,image.Width-size),keeper?9:0,size,size):
            new Rectangle(0,0,image.Width,image.Height);
        var state=g.Save();
        g.TranslateTransform(left?bounds.Right:bounds.Left,bounds.Top);
        g.ScaleTransform((left?-1:1)*bounds.Width/(float)src.Width,bounds.Height/(float)src.Height);
        g.TranslateTransform(-src.X,-src.Y);
        g.DrawImage(image,src,src,GraphicsUnit.Pixel);
        void Blink(int x)
        {
            g.DrawImage(image,new Rectangle(x-2,face.Ey-1,5,3),x-2,face.Ey+2,5,1,GraphicsUnit.Pixel);
            GreenfordArt.Box(g,0x23151a,x-2,face.Ey,5,1);
        }
        if(ms%3100 is >=2740 and <2860 && !goggles)
        {
            Blink(eye);
            if(keeper)Blink(offset+25);
        }
        if(jaw>0)
        {
            int length=dragon?10:keeper?12:5;
            for(int i=0;i<length;i++)
            {
                int x=mouth-length/2+i;
                int row=face.My+(dragon?i*4/length-2:0);
                int gap=keeper?Math.Min(jaw,Math.Min(i+1,length-i)):1+(jaw-1)*i/(length-1);
                int height=dragon?4:2;
                g.DrawImage(image,new Rectangle(x,row+gap,1,height),x,row,1,height,GraphicsUnit.Pixel);
                GreenfordArt.Box(g,0x260f14,x,row,1,gap);
                if(gap>1 && i<length-1)GreenfordArt.Box(g,0xaf4941,x,row+gap-1,1,1);
            }
        }
        g.Restore(state);
    }
}

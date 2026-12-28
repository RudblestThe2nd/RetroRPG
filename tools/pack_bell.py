"""Build the in-game 24 fps reels from the approved animation sources, not the QA montage."""
import json, sys, zlib, subprocess
from pathlib import Path
import numpy as np
root = Path(__file__).resolve().parents[1]
sys.path.insert(0,str(root/'qa/Suyun-Altindaki-Can/kaynak'))
import scenes as film
dest = root/'assets/final-production-v6/story/cinematics/saz-bentleri/v2'
dest.mkdir(exist_ok=True, parents=True)
choice = film.scene(2, 0)
film.bell(0)
choice.save(dest/'can-choice.png')
for key in list(film.cuts) + ['02']:
    if key=='02':
        film.m.angles = np.cumsum([-film.m.rpm(n)*.048 for n in range(288)])
        count, lines = 288, [(156,245,'Kadın sesi',film.FULL)]
        wav = film.pilot/'mix.wav'
    else:
        _,count,lines,_ = film.cuts[key]
        wav = film.here/('Can-'+key+'.wav')
    ranges = [('09a',0,68),('09b',68,count)] if key=='09' else [(key,0,count)]
    for name,start,end in ranges:
        prefix = dest/('can-'+name)
        subs = []
        for a,b,who,text,*silent in lines:
            times = [a]*len(text) if silent else [a+delta+max(0,i-(len(part)-len(part.lstrip())))
                for delta,part,_,_ in film.beats(who,text) for i in range(len(part))]
            subs.append(dict(Start=a,End=b,Speaker=who,Text=text,Letters=times))
        prefix.with_suffix('.json').write_text(json.dumps(dict(Frames=end-start,Subtitles=subs),ensure_ascii=False),encoding='utf8')
        compressor=zlib.compressobj(3)
        previous=np.zeros((270,400,4),dtype='uint8')
        with prefix.with_suffix('.zlib').open('wb') as f:
            for n in range(start,end):
                im = film.m.render(n) if key=='02' else film.render(key,n)
                current=np.asarray(im.convert('RGBA'))[:,:,[2,1,0,3]]
                f.write(compressor.compress(np.bitwise_xor(current,previous).tobytes()))
                previous=current
            f.write(compressor.flush())
            im.save(prefix.with_suffix('.png'))
        subprocess.run(['ffmpeg','-v','error','-y','-i',str(wav),'-ss',str(start/24),'-t',str((end-start)/24),
                        '-b:a','160k',str(prefix.with_suffix('.mp3'))],check=True)
        print(name, end-start, prefix.with_suffix('.zlib').stat().st_size,flush=True)


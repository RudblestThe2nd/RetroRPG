# Bas dusman karelerini kaynak sayfadan tam govde sinirlariyla yeniden keser.
# Eski 256'lik izgara figurlerin ustune oturmuyordu: govde kesiliyor, komsu figur kareye giriyordu.
# Kullanim: powershell -File tools\boss_kesim.ps1    Ciktisi: characters\boss-sprites-v2
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @"
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging; using System.Linq; using System.Runtime.InteropServices;
public static class BossKesim
{
    static int w, h; static int[] px, id; static List<int[]> parts; static List<int> bodies, silinen;
    // Asanin gecti serit: kaynak resimdeki koseleri.
    static readonly Point[] Asa = { new Point(810,822), new Point(847,830), new Point(884,903), new Point(921,958), new Point(914,984), new Point(897,975), new Point(864,918), new Point(810,866) };
    static bool Icinde(int x, int y) { bool ic = false; for (int i = 0, j = Asa.Length - 1; i < Asa.Length; j = i++) if ((Asa[i].Y > y) != (Asa[j].Y > y) && x < (Asa[j].X - Asa[i].X) * (y - Asa[i].Y) / (double)(Asa[j].Y - Asa[i].Y) + Asa[i].X) ic = !ic; return ic; }
    // altin: bu dikdortgendeki altin renkli pikseller komsu figurun asasidir. Ayrilir, govdedeki yeri komsu renkle dolar.
    public static void Oku(string path, Rectangle altin)
    {
        using (var b = new Bitmap(path))
        {
            w = b.Width; h = b.Height; px = new int[w * h];
            var d = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(d.Scan0, px, 0, px.Length); b.UnlockBits(d);
        }
        silinen = new List<int>();
        for (int y = altin.Top; y < altin.Bottom; y++) for (int x = altin.Left; x < altin.Right; x++)
        {
            int i = y * w + x, R = px[i] >> 16 & 255, G = px[i] >> 8 & 255, B = px[i] & 255;
            if (((px[i] >> 24) & 255) > 0 && (R >= G && G >= B && R - B > 26 || Icinde(x, y))) { px[i] = 0; silinen.Add(i); }
        }
        // Ust uste duran iki leviathan karesi tek satirda birbirine degiyor.
        if (altin.IsEmpty) for (int y = 741; y < 744; y++) for (int x = 915; x < 1235; x++) px[y * w + x] = 0;
        id = new int[px.Length]; parts = new List<int[]>(); parts.Add(new int[5]); var q = new Queue<int>();
        for (int s = 0; s < px.Length; s++)
        {
            if (id[s] != 0 || ((px[s] >> 24) & 255) <= 40) continue;
            int no = parts.Count, c = 0, l = w, t = h, r = 0, o = 0; id[s] = no; q.Enqueue(s);
            while (q.Count > 0)
            {
                int i = q.Dequeue(), x = i % w, y = i / w; c++; l = Math.Min(l, x); r = Math.Max(r, x); t = Math.Min(t, y); o = Math.Max(o, y);
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                    int n = ny * w + nx; if (id[n] != 0 || ((px[n] >> 24) & 255) <= 40) continue; id[n] = no; q.Enqueue(n);
                }
            }
            parts.Add(new[] { c, l, t, r, o });
        }
        bodies = Enumerable.Range(1, parts.Count - 1).Where(k => parts[k][0] > 9000).ToList();
        // Kopuk goz, buz ve kivilcim en yakin govdenindir.
        var owner = new int[parts.Count]; foreach (int k in bodies) owner[k] = k;
        var near = new int[px.Length]; var best = new int[px.Length]; for (int i = 0; i < best.Length; i++) { best[i] = int.MaxValue; if (id[i] != 0 && owner[id[i]] != 0) { near[i] = id[i]; best[i] = 0; q.Enqueue(i); } }
        while (q.Count > 0)
        {
            int i = q.Dequeue(), x = i % w, y = i / w;
            for (int k = 0; k < 4; k++) { int nx = x + (k == 0 ? 1 : k == 1 ? -1 : 0), ny = y + (k == 2 ? 1 : k == 3 ? -1 : 0); if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue; int n = ny * w + nx; if (best[n] <= best[i] + 1) continue; best[n] = best[i] + 1; near[n] = near[i]; q.Enqueue(n); }
        }
        var first = new int[parts.Count]; for (int i = px.Length - 1; i >= 0; i--) if (id[i] != 0 && (first[id[i]] == 0 || best[i] < best[first[id[i]]])) first[id[i]] = i;
        for (int k = 1; k < owner.Length; k++) if (owner[k] == 0 && best[first[k]] < 60) owner[k] = near[first[k]];
        for (int i = 0; i < id.Length; i++) id[i] = id[i] == 0 ? 0 : owner[id[i]];
        for (int i = 0; i < px.Length; i++) if (id[i] == 0 && ((px[i] >> 24) & 255) > 0 && best[i] <= 1) id[i] = near[i]; // Yumusak kenar
    }
    public static string Kes(int sx, int sy, string file)
    {
        int no = id[sy * w + sx]; if (no == 0) { for (int r = 1; r < 40 && no == 0; r++) for (int a = 0; a < 32 && no == 0; a++) no = id[(sy + (int)(r * Math.Sin(a * .2))) * w + sx + (int)(r * Math.Cos(a * .2))]; }
        var dolgu = new List<int>(); var renk = new List<int>(); var sirali = silinen.OrderBy(z => z).ToArray();
        foreach (int i in silinen) { int sol = 0, sag = 0; for (int k = 1; k < 34 && sol == 0; k++) if (id[i - k] == no && px[i - k] != 0) sol = i - k; for (int k = 1; k < 34 && sag == 0; k++) if (id[i + k] == no && px[i + k] != 0) sag = i + k; if (sol != 0 && sag != 0) { int doku = i + 21; dolgu.Add(i); renk.Add(id[doku] == no && px[doku] != 0 && Array.BinarySearch(sirali, doku) < 0 ? px[doku] : px[i - sol < sag - i ? sol : sag]); } }
        for (int k = 0; k < dolgu.Count; k++) { px[dolgu[k]] = renk[k]; id[dolgu[k]] = no; }
        int l = w, t = h, rr = 0, o = 0; for (int i = 0; i < id.Length; i++) if (id[i] == no) { int x = i % w, y = i / w; l = Math.Min(l, x); rr = Math.Max(rr, x); t = Math.Min(t, y); o = Math.Max(o, y); }
        int fw = rr - l + 1, fh = o - t + 1, side = Math.Max(256, Math.Max(fw + 4, fh * 256 / 240 + 2)), left = (side - fw) / 2, top = side * 240 / 256 - fh;
        if (top < 0) top = 0;
        var result = new int[side * side]; for (int y = 0; y < fh; y++) for (int x = 0; x < fw; x++) { int i = (t + y) * w + l + x; if (id[i] == no) result[(top + y) * side + left + x] = px[i]; }
        using (var b = new Bitmap(side, side, PixelFormat.Format32bppArgb)) { var d = b.LockBits(new Rectangle(0, 0, side, side), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb); Marshal.Copy(result, 0, d.Scan0, result.Length); b.UnlockBits(d); b.Save(file, ImageFormat.Png); }
        return System.IO.Path.GetFileName(file) + " " + fw + "x" + fh + " tuval " + side + (l == 0 || rr == w - 1 || t == 0 || o == h - 1 ? " KAYNAK KENARINDA" : "");
    }
}
"@
$out = "$root\characters\boss-sprites-v2"; New-Item -ItemType Directory -Force -Path $out | Out-Null
$cuts = @{
  'a' = @(@('mountain-stormclaw-matriarch',1190,150,1190,390), @('snow-white-maw-titan',980,650,960,900))
  'b' = @(@('tropical-blood-orchid-queen',140,170,130,390), @('underground-crystal-broodmother',1065,130,1070,360), @('plains-warband-khan',1370,150,1380,370),
          @('volcanic-heart-of-caldera-titan',460,600,450,900), @('corrupted-eye-bishop',770,160,770,370), @('underground-deepstone-leviathan',1040,640,1050,900))
}
foreach ($group in 'a','b') {
  $altin = if ($group -eq 'a') { New-Object Drawing.Rectangle 818,776,118,232 } else { [Drawing.Rectangle]::Empty }
  [BossKesim]::Oku("$root\characters\boss-sprites-v1\source\imagegen\boss-pack-group-$group-source-v1.png", $altin)
  foreach ($c in $cuts[$group]) { [BossKesim]::Kes($c[1], $c[2], "$out\$($c[0])-idle-v1.png"); [BossKesim]::Kes($c[3], $c[4], "$out\$($c[0])-attack-v1.png") }
}

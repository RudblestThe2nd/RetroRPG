// Sokak sohbetlerinin denetimi. Yalnızca okur, hiçbir dosyaya yazmaz.
// Çalıştırma: node Content/StreetDraft/dogrula.mjs
import { readFileSync, existsSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";

const here = dirname(fileURLToPath(import.meta.url));
const content = join(here, "..");
const read = (...p) => JSON.parse(readFileSync(join(content, ...p), "utf8"));
const lower = s => s.toLocaleLowerCase("tr");
const plain = s => lower(s).replace(/[^\p{L}\p{N}]+/gu, " ").trim();

const REGIONS = ["windmill", "citadel", "birch", "amber", "roots", "reeds", "port", "salt", "slate",
  "ash", "glacier", "frost", "lantern", "weir", "coral", "bay", "aqueduct"];
const GREENFORD = [["emine", "ciftci"], ["tuccar", "yolcu"], ["sifaci", "emine"]];
const key = pair => [...pair].sort().join("+");
const LIMIT = 48;

// Profillerde sır olarak geçen konular. Sohbetler oyuncu sırrı öğrenmeden de duyulur.
const SECRETS = {
  windmill: ["drazek", "boncuk", "çivi", "nal"], citadel: ["oswin", "akçe", "cep", "cebi", "arşın", "eksik"],
  birch: ["tobbel", "hilda", "zımpara"], amber: ["odette", "abla", "kâğıt", "ince çekiç", "körük"],
  roots: ["rowan", "elrin", "gece"], reeds: ["seliane", "yüzme", "binme", "korku"],
  port: ["sairen", "baba", "geri çevir", "mürekkep"], salt: ["şişe", "nar", "kervan gelmedi"],
  slate: ["borun", "dagna", "öksür", "kısalt"], ash: ["vessara", "rhava", "mavi", "yere düş"],
  glacier: ["zarek", "sis", "burada", "sayım"], frost: ["haldor", "ozan", "uydur", "gelen yok"],
  lantern: ["tilly", "tahta kuş", "ince diş", "zayıf"], weir: ["samur", "paşazade", "milo", "canavar"],
  coral: ["sevral", "kardeş", "vaeris", "hatıra", "üçüncü iskele", "yastık"], bay: ["sareth", "kharos", "thessa", "yanlış"],
  aqueduct: ["grimvek", "armut", "buhar", "çatlak", "kaçak"],
  greenford: ["tess", "greta", "veresiye", "çentik", "sıra tahta", "terazi", "kethri", "ezgi", "ninni", "mektup"]
};
// Günlük sohbette saat, mekân ve değişken dünya durumu bildiren sözler.
const TIED = ["bu sabah", "sabah", "akşam", "öğle", "bu gece", "gece", "bugün", "şafak", "burada", "şurada",
  "han", "hanın", "meydan", "pazar", "çark", "tahliye", "lav", "duman", "fırın", "ekmek kokusu", "un", "köprü yıkıl"];
// Günlük sohbet, yoldaş kararı verilmemişken de verilmişken de duyulur.
const PENDING = {
  windmill: ["eldiven", "avuçluk", "ninni", "mırıl"], citadel: ["acemi", "askı", "şerit", "solak"], birch: ["çörek", "gelin", "düğün"],
  amber: ["kardeş", "iki tas"], roots: ["çırak", "renkli"], reeds: ["düdük", "deden", "nota"], port: ["martı", "sicil", "rota"],
  salt: ["küçük ölçü", "sondan", "arkadaki"], slate: ["pervaz", "çentik", "kask"], ash: ["ikiz", "boncuk", "beşik"],
  glacier: ["eldiven", "odun", "çam"], frost: ["kız", "halka", "balta"], lantern: ["pirinç kuş", "tünek", "mandal"],
  weir: ["davul", "vuruş", "yılan balığı"], coral: ["kandil", "pencere", "denizana"], bay: ["siper", "lamba", "yelken"],
  aqueduct: ["suluk", "köpek", "ölçücü", "kaz"], greenford: []
};
const FALLBACK_TOPICS = [["windmill", /nal/]]; // Pilot nal şakası yeniden kullanılmaz.

const starts = (text, words) => {
  const t = " " + plain(text.replace(/’/g, "")) + " "; // Akhuş’un tek sözcüktür, “un” değil
  return words.filter(w => w.length <= 3 ? t.includes(" " + w + " ") : t.includes(" " + w));
};

const people = {};
for (const id of [...REGIONS.flatMap(t => [t + "-yerli", t + "-yoldas"]), ...new Set(GREENFORD.flat())])
  people[id] = read("NPCs", id + ".json");
const relays = read("Social", "09-NEIGHBOURS.json").relays;
const decisions = {};
for (const town of REGIONS) {
  const found = {};
  for (const node of read("Dialogues", town + "-yoldas.json").nodes)
    for (const c of node.choices) if (c.success?.remember) found[c.success.remember] = c.text;
  decisions[town] = found;
}
const spoken = new Map();
for (const id of Object.keys(people))
  for (const node of read("Dialogues", id + ".json").nodes) spoken.set(plain(node.dialogue), node.dialogue);

const names = new Set();
for (const p of Object.values(people)) {
  p.name.split(" ").forEach(n => names.add(n));
  for (const r of p.relationships ?? []) (r.name ?? "").split(" ").forEach(n => names.add(n));
}
["Akhuş", "Batık", "Ba", "Kraliçe", "Çakıl"].forEach(n => names.add(n));

function check(talks) {
  const errors = [], ids = new Set(), texts = new Map(), count = {};
  const bad = (t, m) => errors.push(`${t?.id ?? "?"}: ${m}`);
  if (!Array.isArray(talks)) return ["Kök dizi değil"];
  if (talks.length !== 91) errors.push(`Toplam 91 değil: ${talks.length}`);
  for (const t of talks) {
    if (Object.keys(t ?? {}).sort().join() !== "id,lines,town,when") { bad(t, "alanlar sözleşmeye uymuyor"); continue; }
    if (![...REGIONS, "greenford"].includes(t.town)) { bad(t, "bilinmeyen yerleşim " + t.town); continue; }
    if (!/^[a-z0-9]+(-[a-z0-9]+)*$/.test(t.id)) bad(t, "id biçimi");
    if (!t.id.startsWith(t.town + "-")) bad(t, "id yerleşimle başlamıyor");
    if (ids.has(t.id)) bad(t, "id yineleniyor"); ids.add(t.id);
    if (!["daily", "first", "second"].includes(t.when)) bad(t, "tür " + t.when);
    if (!Array.isArray(t.lines) || t.lines.length < 2 || t.lines.length > 5) { bad(t, "replik sayısı"); continue; }
    let previous = null, valid = true;
    for (const l of t.lines) {
      if (Object.keys(l ?? {}).sort().join() !== "npc,text") { bad(t, "replik alanları"); valid = false; continue; }
      if (typeof l.text !== "string" || !l.text.trim()) { bad(t, "boş metin"); valid = false; continue; }
      if (l.text !== l.text.trim() || /\s{2}/.test(l.text)) bad(t, "fazla boşluk");
      if (l.text.length > LIMIT) bad(t, `${l.text.length} karakter: ${l.text}`);
      if (!/[.!?…]$/.test(l.text) && !/[.!?…]”$/.test(l.text)) bad(t, "noktalama: " + l.text);
      if (/["'*()[\]—–]/.test(l.text)) bad(t, "yasak işaret: " + l.text);
      if (!people[l.npc]) bad(t, "bilinmeyen kişi " + l.npc);
      else if (people[l.npc].settlement !== t.town) bad(t, l.npc + " bu yerleşimden değil");
      if (previous === l.npc) bad(t, "sıra değişmiyor"); previous = l.npc;
      const p = plain(l.text);
      if (spoken.has(p)) bad(t, "mevcut diyalogla aynı: " + l.text);
      if (texts.has(p) && p.split(" ").length > 1) bad(t, `replik ${texts.get(p)} ile aynı: ${l.text}`);
      texts.set(p, t.id);
      for (const s of starts(l.text, SECRETS[t.town])) bad(t, `sır sözcüğü “${s}”: ${l.text}`);
      if (t.when === "daily") {
        for (const s of starts(l.text, TIED)) bad(t, `saat, mekân ya da durum “${s}”: ${l.text}`);
        for (const s of starts(l.text, PENDING[t.town])) bad(t, `karar konusu “${s}”: ${l.text}`);
      }
      for (const [town, topic] of FALLBACK_TOPICS) if (t.town === town && topic.test(plain(l.text))) bad(t, "pilot şaka: " + l.text);
      // Cümle başında olmayan büyük harfli sözcük, tanınan bir ad olmalı.
      for (const m of l.text.matchAll(/(?<=[\p{Ll},’] )\p{Lu}\p{L}+/gu)) if (!names.has(m[0])) bad(t, "tanınmayan ad " + m[0]);
    }
    if (!valid) continue;
    const pair = [...new Set(t.lines.map(l => l.npc))];
    if (pair.length !== 2) { bad(t, "iki konuşmacı yok"); continue; }
    if (t.town === "greenford") {
      if (t.when !== "daily") bad(t, "Yeşilgeçit yalnız daily olur");
      if (!GREENFORD.some(p => key(p) === key(pair))) bad(t, "tanımsız çift " + key(pair));
    } else if (key(pair) !== key([t.town + "-yerli", t.town + "-yoldas"])) bad(t, "tanımsız çift " + key(pair));
    const slot = t.town === "greenford" ? key(pair) : t.town;
    (count[slot] ??= { daily: 0, first: 0, second: 0 })[t.when]++;
  }
  for (const town of REGIONS) {
    const c = count[town] ?? {};
    if (c.daily !== 3 || c.first !== 1 || c.second !== 1) errors.push(`${town}: dağılım ${JSON.stringify(c)}`);
  }
  for (const p of GREENFORD) if (count[key(p)]?.daily !== 2) errors.push(`greenford ${key(p)}: 2 daily yok`);
  return errors;
}

const file = join(here, "talks.json");
const raw = readFileSync(file);
const errors = [];
if (raw[0] === 0xef && raw[1] === 0xbb) errors.push("Dosyada BOM var");
let text = "";
try { text = new TextDecoder("utf-8", { fatal: true }).decode(raw); } catch { errors.push("Geçerli UTF-8 değil"); }
const talks = JSON.parse(text);
errors.push(...check(talks));
for (const town of REGIONS) for (const c of ["first", "second"]) {
  if (!decisions[town][c]) errors.push(`${town}: ${c} kararı diyalog dosyasında yok`);
  if (!relays.find(r => r.town === town)?.[c]?.local) errors.push(`${town}: ${c} haberi 09-NEIGHBOURS.json içinde yok`);
}

// Bilerek bozulmuş kopyalar. Her biri beklenen hata iletisini vermeli.
const find = (d, id) => d.find(t => t.id === id);
const breaks = {
  "eksik kayıt": ["Toplam 91", d => { d.pop(); }],
  "yinelenen id": ["id yineleniyor", d => { d[1].id = d[0].id; }],
  "Türkçe harfli id": ["id biçimi", d => { d[0].id = "windmill-üç"; }],
  "fazla alan": ["alanlar sözleşme", d => { d[0].note = "x"; }],
  "replikte fazla alan": ["replik alanları", d => { d[0].lines[0].mood = "x"; }],
  "bilinmeyen tür": ["tür weekly", d => { d[0].when = "weekly"; }],
  "49 karakter": ["49 karakter", d => { d[0].lines[0].text = "a".repeat(48) + "."; }],
  "boş metin": ["boş metin", d => { d[0].lines[0].text = "  "; }],
  "tek replik": ["replik sayısı", d => { d[0].lines.length = 1; }],
  "altı replik": ["replik sayısı", d => { d[0].lines.push(...structuredClone(d[0].lines.slice(0, 2))); }],
  "aynı kişi arka arkaya": ["sıra değişmiyor", d => { d[0].lines[1].npc = d[0].lines[0].npc; }],
  "başka yerleşimden kişi": ["bu yerleşimden değil", d => { d[0].lines[0].npc = "citadel-yoldas"; }],
  "uydurma kişi": ["bilinmeyen kişi", d => { d[0].lines[0].npc = "windmill-kuzen"; }],
  "bilinmeyen yerleşim": ["bilinmeyen yerleşim", d => { d[0].town = "yelhisar"; }],
  "yanlış tür dağılımı": ["dağılım", d => { d.find(t => t.when === "first").when = "daily"; }],
  "Yeşilgeçit’te karar": ["yalnız daily", d => { d.find(t => t.town === "greenford").when = "first"; }],
  "Yeşilgeçit’te yanlış çift": ["tanımsız çift", d => { const t = d.find(x => x.town === "greenford"); t.lines.forEach((l, i) => l.npc = i % 2 ? "tuccar" : "emine"); }],
  "yinelenen replik": ["ile aynı", d => { d[1].lines[0].text = d[0].lines[0].text; }],
  "mevcut diyalogdan alıntı": ["mevcut diyalogla aynı", d => { d[0].lines[0].text = [...spoken.values()].find(s => s.length <= LIMIT); }],
  "sır": ["sır sözcüğü", d => { find(d, "coral-islak-el").lines[0].text = "Vaeris ipi tutuyor."; }],
  "günlükte saat": ["saat, mekân", d => { d[0].lines[0].text = "Bu sabah geç kaldın."; }],
  "günlükte karar konusu": ["karar konusu", d => { find(d, "frost-islak-tanik").lines[0].text = "Halka cebimde duruyor."; }],
  "pilot nal şakası": ["pilot şaka", d => { d[0].lines[0].text = "Usta, nal eğri."; }],
  "yeni ad": ["tanınmayan ad", d => { d[0].lines[0].text = "Demin Zorlu geldi, seni sordu."; }],
};
let caught = 0;
for (const [name, [expected, fn]] of Object.entries(breaks)) {
  const copy = structuredClone(talks); fn(copy);
  if (check(copy).some(e => e.includes(expected))) caught++; else errors.push("Bozuk örnek yakalanmadı: " + name);
}

const by = w => talks.filter(t => t.when === w).length;
const lines = talks.flatMap(t => t.lines);
console.log(`Kayıt            ${talks.length}/91`);
console.log(`Yerleşim         ${new Set(talks.map(t => t.town)).size}/18`);
console.log(`Tür              daily ${by("daily")}/57, first ${by("first")}/17, second ${by("second")}/17`);
console.log(`Eşsiz id         ${new Set(talks.map(t => t.id)).size}/91`);
console.log(`Replik           ${lines.length}, en uzunu ${Math.max(...lines.map(l => l.text.length))}/${LIMIT} karakter`);
console.log(`Konuşmacı        ${new Set(lines.map(l => l.npc)).size}/39 gerçek kişi`);
console.log(`Karar kaynağı    ${REGIONS.reduce((n, t) => n + ["first", "second"].filter(c => decisions[t][c] && relays.find(r => r.town === t)?.[c]).length, 0)}/34`);
console.log(`Bozuk örnek      ${caught}/${Object.keys(breaks).length} yakalandı`);
if (errors.length) { console.log("\nHATALAR"); errors.forEach(e => console.log(" - " + e)); }
console.log(errors.length ? `\nSONUÇ: KALDI, ${errors.length} hata` : "\nSONUÇ: GEÇTİ, 0 hata");
process.exit(errors.length ? 1 : 0);

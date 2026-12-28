// Zanaat avlusu taslağının denetimi. Yalnız okur, hiçbir dosyayı değiştirmez.
// Kullanım: node Content/RegionalDraft/dogrula.mjs
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "..", "..");
const text = f => new TextDecoder("utf-8", { fatal: true }).decode(fs.readFileSync(f));
const cache = new Map();
const file = f => {
  if (!cache.has(f)) cache.set(f, fs.existsSync(path.join(root, f)) ? text(path.join(root, f)) : null);
  return cache.get(f);
};
const json = f => JSON.parse(file(f));

const TOWNS = json("Content/LivingWorld/06-ECONOMY.json").settlements.map(s => s.settlementKey).filter(k => k !== "greenford");
const FIELDS = ["settlementKey", "npcId", "observation", "choices", "sources"];
const CHOICE = ["id", "label", "result", "revisit"];
// Üst sınırlar avlu panelinde oyunun yazı tipiyle yapılan ölçümden gelir. Bkz. RAPOR.md
const LIMIT = { observation: 230, label: 22, result: 230, revisit: 150 };
// Avlunun açık olduğu saatler (RegionalCourtyard.cs, Night).
const OPEN = [6, 18];

// Konuşmalarda kazanılması gereken sırlar ve görev sonuçları. Avlu metninde geçemez.
const SECRETS = {
  windmill: /drazek|boncuk|dördüncü çivi|eğri/i, citadel: /cep|astar|akçe|eksik/i, birch: /tobbel|hilda|solak|sol el/i,
  amber: /odette|abla|çekici|çırak/i, roots: /rowan|elrin|geçiş ücreti|taşkın|acı kök/i,
  reeds: /yüzme|kayığa bin|kesik ağ|tuzsuz|islen/i, port: /sairen|baba|ret/i, salt: /şişe|on ikinci|pınar|kabuk/i,
  slate: /mektup|bordro|maaş|merdiven/i, ash: /ikiz|boncuk|lav|patla|okul|ocak|ev(?:in|de|ler)/i,
  glacier: /zarek|sis|iskemle|ad çalış/i, frost: /defter|yalan|ziyaretçi|haldor|lamba|geçit açık|geçit kapalı/i,
  lantern: /tilly|kuş|dişi zayıf|fiş/i, weir: /samur|paşazade|alden|tomas|milo|dursun|çark|değirmen|un /i,
  coral: /sevral|üçüncü iskele|vaeris|hatıra|sandalye/i, bay: /kharos|sareth|thessa|harf|yağ(?:ı|ın)?(?!\p{L})|şamandıra/iu,
  aqueduct: /kaçak|sızıntı|armut|dört yüz|buhar|grimvek|eksik kova/i
};
// Cümle ortasında büyük harfle geçebilecek, oyunda zaten bulunan adlar.
const NAMES = new Set(["Agnes", "Toran", "Merrin", "Sabine", "Liora", "Erlin", "Cora", "Vashar", "Zorka", "Ivara",
  "Kethri", "Bram", "Borga", "Brindle", "Nell", "Neyra", "Rhogar", "Dorna", "Çakıl"]);

const same = (o, keys) => o && typeof o === "object" && JSON.stringify(Object.keys(o).sort()) === JSON.stringify([...keys].sort());

export function check(crafts) {
  const bad = [], err = m => bad.push(m);
  if (!Array.isArray(crafts)) return ["kök bir dizi değil"];
  if (crafts.length !== 17) err(`17 kayıt yerine ${crafts.length}`);
  const towns = new Set(), texts = new Map();
  let choices = 0;

  const line = (where, field, value) => {
    if (typeof value !== "string" || !value.trim()) return err(`${where}: ${field} boş`);
    if (value !== value.trim() || /\s{2}|[\n\r\t]/.test(value)) err(`${where}: ${field} fazladan boşluk`);
    if (value.length > LIMIT[field]) err(`${where}: ${field} uzun (${value.length})`);
    if (/TODO|TBD|lorem|\uFFFD|[{}<>]/i.test(value)) err(`${where}: ${field} taslak kalıntısı`);
    if (texts.has(value)) err(`${where}: ${field}, ${texts.get(value)} ile aynı`);
    texts.set(value, where);
    if (field !== "label" && !/[.!?…”]$/.test(value)) err(`${where}: ${field} yarım bitiyor`);
    if ((value.match(/“/g) ?? []).length !== (value.match(/”/g) ?? []).length) err(`${where}: ${field} tırnak kapanmıyor`);
  };

  for (const c of crafts) {
    const key = c?.settlementKey, where = String(key);
    if (!same(c, FIELDS)) err(`${where}: alanlar`);
    if (!TOWNS.includes(key)) { err(`bilinmeyen yerleşim ${key}`); continue; }
    if (towns.has(key)) err(`yinelenen yerleşim ${key}`);
    towns.add(key);

    const profile = file(`Content/NPCs/${c.npcId}.json`) && json(`Content/NPCs/${c.npcId}.json`);
    if (!profile) err(`${where}: NPC yok ${c.npcId}`);
    else if (profile.npcId !== c.npcId || profile.settlement !== key) err(`${where}: ${c.npcId} buranın yerlisi değil`);
    else if (!String(c.observation).includes(profile.name.split(" ")[0])) err(`${where}: gözlemde ${profile.name} geçmiyor`);

    line(where, "observation", c.observation);
    if (!Array.isArray(c.choices) || c.choices.length !== 2) err(`${where}: iki seçim yok`);
    const ids = new Set();
    for (const o of c.choices ?? []) {
      choices++;
      const at = `${where}/${o?.id}`;
      if (!same(o, CHOICE)) err(`${at}: alanlar`);
      if (!/^[a-z]+(-[a-z]+)*$/.test(o?.id ?? "")) err(`${at}: kimlik biçimi`);
      if (ids.has(o?.id)) err(`${at}: yinelenen kimlik`);
      ids.add(o?.id);
      for (const f of ["label", "result", "revisit"]) line(at, f, o?.[f]);
    }

    const all = [c.observation, ...(c.choices ?? []).flatMap(o => [o?.label, o?.result, o?.revisit])].filter(x => typeof x === "string");
    for (const t of all) {
      const hit = t.match(SECRETS[key]);
      if (hit) err(`${where}: sır veya görev sonucu sözcüğü “${hit[0]}”`);
      // Cümle başı sayılmayan büyük harfli sözcükler tanınan bir ad olmalı.
      for (const m of t.matchAll(/(?<=[\p{L},] )\p{Lu}\p{Ll}+/gu))
        if (!NAMES.has(m[0])) err(`${where}: tanınmayan ad ${m[0]}`);
    }

    if (!Array.isArray(c.sources) || !c.sources.length) { err(`${where}: kaynak yok`); continue; }
    let slot = 0, node = 0;
    for (const s of c.sources) {
      if (typeof s !== "string" || !s.trim()) { err(`${where}: boş kaynak`); continue; }
      const [f, anchor] = s.split("#");
      if (file(f) === null) { err(`${where}: kaynak dosya yok ${f}`); continue; }
      if (f.startsWith("Content/Schedules/")) {
        const [, a, b, place] = anchor?.match(/^(\d+)-(\d+):(.+)$/) ?? [];
        const found = json(f).plans.some(p => p.slots.some(x => x.from === +a && x.to === +b && x.place === place));
        if (!found) err(`${where}: programda yok ${anchor}`);
        else if (+a >= OPEN[1] || +b <= OPEN[0]) err(`${where}: ${anchor} avlu saatlerinin dışında`);
        slot++;
      } else if (f.startsWith("Content/Dialogues/")) {
        if (!json(f).nodes.some(n => n.id === anchor)) err(`${where}: konuşma düğümü yok ${anchor}`);
        node++;
      } else if (anchor && f.endsWith(".md")) {
        if (!file(f).split(/\r?\n/).some(l => l.replace(/^#+\s*/, "").trim() === anchor && l.startsWith("#"))) err(`${where}: başlık yok ${anchor}`);
      } else if (anchor && !file(f).includes(anchor)) err(`${where}: ${f} içinde ${anchor} yok`);
      if (/^Content\/(NPCs|Schedules|Dialogues)\//.test(f) && !f.endsWith(`/${c.npcId}.json`)) err(`${where}: başka NPC kaynağı ${f}`);
    }
    if (!slot || !node || !c.sources.includes(`Content/NPCs/${c.npcId}.json`)) err(`${where}: profil, program veya konuşma kaynağı eksik`);
  }
  for (const k of TOWNS) if (!towns.has(k)) err(`eksik yerleşim ${k}`);
  if (choices !== 34) err(`34 seçim yerine ${choices}`);
  return bad;
}

// Denetimin kendisi de sınanır. Her örnek bilerek bozulur ve yakalanması beklenir.
const BROKEN = {
  "kayıt eksik": d => d.pop(),
  "yinelenen yerleşim": d => { d[1] = structuredClone(d[0]); },
  "Yeşilgeçit eklenmiş": d => { d[0].settlementKey = "greenford"; },
  "olmayan NPC": d => { d[2].npcId = "birch-yerlisi"; },
  "başka köyün NPC'si": d => { d[2].npcId = "roots-yerli"; },
  "üçüncü seçim": d => d[3].choices.push({ ...d[3].choices[0], id: "third" }),
  "tek seçim": d => d[3].choices.pop(),
  "yinelenen seçim kimliği": d => { d[4].choices[1].id = d[4].choices[0].id; },
  "boş gözlem": d => { d[5].observation = "   "; },
  "boş sonuç": d => { d[5].choices[0].result = ""; },
  "boş dönüş sözü": d => { d[5].choices[1].revisit = " "; },
  "eksik alan": d => { delete d[6].choices[0].label; },
  "fazla alan": d => { d[6].reward = 5; },
  "aynı metin iki yerde": d => { d[7].choices[1].result = d[7].choices[0].result; },
  "sır açılıyor": d => { d.find(x => x.settlementKey === "weir").observation += " Samur."; },
  "yeni kişi adı": d => { d[8].choices[0].result = "Taşı kaldırıp Kemal ile taşıyorsun."; },
  "panele sığmayan metin": d => { d[8].observation += " Taş ağır.".repeat(20); },
  "olmayan kaynak": d => { d[9].sources.push("devir/YOK.md"); },
  "programda olmayan saat": d => { d[10].sources[1] = d[10].sources[1].replace(/#.*/, "#7-9:square"); },
  "gece saati": d => { const x = d.find(y => y.settlementKey === "slate"); x.sources[1] = "Content/Schedules/slate-yerli.json#18-24:06-16"; },
  "olmayan konuşma": d => { d[11].sources[2] = d[11].sources[2].replace(/#.*/, "#yok"); }
};

let crafts;
try { crafts = JSON.parse(text(path.join(here, "crafts.json"))); }
catch (e) { console.error("crafts.json okunamadı: " + e.message); process.exit(1); }
const errors = check(crafts);
const missed = Object.entries(BROKEN).filter(([, f]) => { const d = structuredClone(crafts); f(d); return !check(d).length; }).map(([n]) => n);

console.log(`Yerleşim: ${new Set(crafts.map(c => c.settlementKey)).size}/17`);
console.log(`Seçim: ${crafts.flatMap(c => c.choices ?? []).length}/34`);
console.log(`Gerçek NPC eşleşmesi: ${crafts.filter(c => file(`Content/NPCs/${c.npcId}.json`)).length}/17`);
console.log(`Bozuk örnek yakalandı: ${Object.keys(BROKEN).length - missed.length}/${Object.keys(BROKEN).length}`);
for (const e of errors) console.log("HATA  " + e);
for (const m of missed) console.log("KAÇTI " + m);
console.log(errors.length || missed.length ? "SONUÇ: BAŞARISIZ" : "SONUÇ: GEÇTİ, 0 hata");
process.exit(errors.length || missed.length ? 1 : 0);

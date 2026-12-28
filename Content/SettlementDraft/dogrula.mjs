// Yerleşim taslağının denetimi. Yalnız okur, hiçbir dosyayı değiştirmez.
// Kullanım: node Content/SettlementDraft/dogrula.mjs
import fs from "node:fs";
import path from "node:path";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(here, "..", "..");
const text = f => new TextDecoder("utf-8", { fatal: true }).decode(fs.readFileSync(f));
const living = f => JSON.parse(text(path.join(root, "Content", "LivingWorld", f)));

const quests = living("03-DYNAMIC_QUESTS.json").quests;
const events = new Set(living("04-WORLD_EVENTS.json").events.map(e => e.id));
const townKeys = living("06-ECONOMY.json").settlements.map(s => s.settlementKey);
const questById = new Map(quests.map(q => [q.id, q]));
const FIELDS = ["prosperity", "security", "population", "morale"];
const COLUMNS = "assetId,settlementKey,trigger,stage,layer,sourceWidth,sourceHeight,frames,fps,anchor,prompt,negativePrompt,qa";
const PILOT = { "fallow-settled": [3, 0, 8, 5], "oven-row": [4, 0, 6, 3], "wagons-ready": [0, 0, 2, 2], "on-the-list": [0, 0, 0, -3], abandoned: null };

const same = (o, keys) => JSON.stringify(Object.keys(o).sort()) === JSON.stringify([...keys].sort());

export function checkRules(rules) {
  const bad = [], warn = [];
  const err = m => bad.push(m);
  if (!same(rules, ["schemaVersion", "towns", "outcomes"])) err("kök alanlar");
  if (rules.schemaVersion !== 1) err("schemaVersion");
  const values = (row, min, max, where) => {
    if (!same(row, ["settlementKey", ...FIELDS])) err(`${where}: alanlar`);
    if (!townKeys.includes(row.settlementKey)) err(`${where}: bilinmeyen yerleşim ${row.settlementKey}`);
    for (const f of FIELDS)
      if (!Number.isInteger(row[f]) || row[f] < min || row[f] > max) err(`${where}: ${f}=${row[f]}`);
  };
  const seenTown = new Set();
  for (const t of rules.towns) {
    values(t, 0, 100, `başlangıç ${t.settlementKey}`);
    if (seenTown.has(t.settlementKey)) err(`yinelenen yerleşim ${t.settlementKey}`);
    seenTown.add(t.settlementKey);
    for (const f of FIELDS) if (t[f] < 35 || t[f] > 70) warn.push(`istisna başlangıç: ${t.settlementKey} ${f}=${t[f]}`);
  }
  for (const k of townKeys) if (!seenTown.has(k)) err(`eksik yerleşim ${k}`);

  const seen = new Set();
  for (const o of rules.outcomes) {
    const id = `${o.questId}/${o.outcomeId}`;
    if (!same(o, ["questId", "outcomeId", "changes", "reason"])) err(`${id}: alanlar`);
    if (seen.has(id)) err(`yinelenen sonuç ${id}`);
    seen.add(id);
    const quest = questById.get(o.questId), real = quest?.outcomes.find(x => x.id === o.outcomeId);
    if (!real) { err(`bilinmeyen sonuç ${id}`); continue; }
    if (typeof o.reason !== "string" || !o.reason.trim()) err(`${id}: reason boş`);
    const inRow = new Set();
    for (const c of o.changes) {
      values(c, -15, 15, id);
      if (inRow.has(c.settlementKey)) err(`${id}: ${c.settlementKey} iki kez`);
      inRow.add(c.settlementKey);
      if (FIELDS.every(f => c[f] === 0)) err(`${id}: ${c.settlementKey} etkisiz satır`);
      if (quest.size === "side" && FIELDS.some(f => Math.abs(c[f]) > 6)) warn.push(`küçük görevde 6 üstü değişim: ${id} ${c.settlementKey}`);
    }
    if (["abandoned", "expired"].includes(real.result) && o.changes.length) err(`${id}: iptal veya süre dolması ceza veriyor`);
  }
  for (const q of quests) for (const o of q.outcomes) if (!seen.has(`${q.id}/${o.id}`)) err(`eksik sonuç ${q.id}/${o.id}`);

  for (const [end, want] of Object.entries(PILOT)) {
    const o = rules.outcomes.find(x => x.questId === "living-upper-road-families" && x.outcomeId === end);
    const got = o?.changes.map(c => [c.settlementKey, ...FIELDS.map(f => c[f])]);
    if (JSON.stringify(got) !== JSON.stringify(want ? [["greenford", ...want]] : [])) err(`pilot dal ${end}`);
  }
  return { bad, warn };
}

// Her görevden en çok bir sonuç gerçekleşir. Uçlar bütün görevlerin en iyi ve en kötü toplamıdır.
export function extremes(rules) {
  return rules.towns.map(t => {
    const low = FIELDS.map(f => t[f]), high = [...low];
    for (const q of quests) {
      const rows = rules.outcomes.filter(o => o.questId === q.id).map(o => o.changes.find(c => c.settlementKey === t.settlementKey));
      FIELDS.forEach((f, i) => {
        const v = rows.map(c => c?.[f] ?? 0);
        low[i] += Math.min(...v); high[i] += Math.max(...v);
      });
    }
    return { key: t.settlementKey, start: FIELDS.map(f => t[f]), low, high };
  });
}

export function parseCsv(s) {
  const rows = [[]]; let cell = "", quoted = false;
  for (let i = 0; i < s.length; i++) {
    const c = s[i];
    if (quoted) {
      if (c === '"' && s[i + 1] === '"') { cell += '"'; i++; }
      else if (c === '"') quoted = false;
      else cell += c;
    } else if (c === '"' && cell === "") quoted = true;
    else if (c === '"') throw new Error("tırnak kaçışı");
    else if (c === ",") { rows.at(-1).push(cell); cell = ""; }
    else if (c === "\n") { rows.at(-1).push(cell.replace(/\r$/, "")); cell = ""; rows.push([]); }
    else cell += c;
  }
  if (quoted) throw new Error("kapanmayan tırnak");
  if (cell || rows.at(-1).length) rows.at(-1).push(cell); else rows.pop();
  return rows;
}

function checkTrigger(t) {
  return t.split(/ OR | AND /).every(p => {
    let m;
    if ((m = /^quest:([^=]+)=(.+)$/.exec(p))) {
      const ends = questById.get(m[1])?.outcomes.map(o => o.id);
      return !!ends && m[2].split("|").every(e => ends.includes(e));
    }
    if ((m = /^event:(.+)$/.exec(p))) return events.has(m[1]);
    if ((m = /^state:(\w+)(>=|<=)start[+-]\d+$/.exec(p))) return FIELDS.includes(m[1]);
    return /^days>=\d+$/.test(p) || p === "time:night";
  });
}

export function checkCsv(source) {
  const bad = [], [head, ...rows] = parseCsv(source), seen = new Set();
  if (head.join(",") !== COLUMNS) bad.push("CSV başlıkları");
  for (const r of rows) {
    const id = r[0];
    if (r.length !== 13) { bad.push(`${id}: ${r.length} kolon`); continue; }
    if (r.some(c => !c.trim())) bad.push(`${id}: boş hücre`);
    if (!/^[a-z0-9-]+$/.test(id) || seen.has(id)) bad.push(`${id}: kimlik`);
    seen.add(id);
    if (!townKeys.includes(r[1])) bad.push(`${id}: yerleşim ${r[1]}`);
    if (!checkTrigger(r[2])) bad.push(`${id}: tetik ${r[2]}`);
    const [w, h, frames, fps] = r.slice(5, 9).map(Number);
    if (![w, h, frames].every(n => Number.isInteger(n) && n > 0) || !Number.isInteger(fps)) bad.push(`${id}: ölçü`);
    if (frames > 1 ? !(fps > 0 && 20 % fps === 0) : fps !== 0) bad.push(`${id}: hız ${fps}`);
    const a = /^(bottom-center|top-center|top-left|center);map(1024|512):(\d+),(\d+);est$/.exec(r[9]);
    if (!a) { bad.push(`${id}: anchor`); continue; }
    if ((a[2] === "1024") !== (r[1] === "greenford")) bad.push(`${id}: harita ölçüsü`);
    if (+a[3] > +a[2] || +a[4] > (a[2] === "1024" ? 896 : 448)) bad.push(`${id}: harita dışında`);
    if (!/background/.test(r[10]) || !/text, letters/.test(r[11])) bad.push(`${id}: üretim tarifi`);
    if (/[çğışöüİĞŞÇÖÜ]/.test(r[10] + r[11])) bad.push(`${id}: tarif İngilizce değil`);
  }
  for (const d of [0, 3, 7, 14, 21])
    if (!rows.some(r => r[1] === "greenford" && r[3] === `day-${d}`)) bad.push(`tarla günü ${d} yok`);
  return { bad, rows };
}

function selfTest(rules, csv) {
  const broken = (name, change) => {
    const copy = structuredClone(rules); change(copy);
    return [name, checkRules(copy).bad.length > 0];
  };
  const first = r => r.outcomes.find(o => o.changes.length).changes[0];
  const pilot = r => r.outcomes.find(o => o.outcomeId === "on-the-list");
  const csvBroken = (name, s) => { try { return [name, checkCsv(s).bad.length > 0]; } catch { return [name, true]; } };
  return [
    broken("eksik sonuç", r => r.outcomes.pop()),
    broken("yinelenen sonuç", r => r.outcomes.push(r.outcomes[0])),
    broken("eksik yerleşim", r => r.towns.pop()),
    broken("yinelenen yerleşim", r => r.towns.push(r.towns[0])),
    broken("başlangıç 101", r => { r.towns[0].morale = 101; }),
    broken("başlangıç -1", r => { r.towns[0].security = -1; }),
    broken("değişim 16", r => { first(r).morale = 16; }),
    broken("değişim -16", r => { first(r).morale = -16; }),
    broken("kesirli değer", r => { first(r).morale = 1.5; }),
    broken("eksik alan", r => { delete first(r).population; }),
    broken("bilinmeyen yerleşim", r => { first(r).settlementKey = "nowhere"; }),
    broken("bilinmeyen sonuç", r => { r.outcomes[0].outcomeId = "nothing"; }),
    broken("aynı yerleşim iki kez", r => { const o = r.outcomes.find(x => x.changes.length); o.changes.push(o.changes[0]); }),
    broken("boş gerekçe", r => { r.outcomes[0].reason = " "; }),
    broken("vazgeçmeye ceza", r => { r.outcomes.find(o => o.outcomeId === "abandoned").changes = pilot(r).changes; }),
    broken("pilot dal farkı", r => { pilot(r).changes[0].morale = -2; }),
    csvBroken("CSV başlığı", csv.replace("assetId", "id")),
    csvBroken("CSV yerleşimi", csv.replace(",greenford,", ",nowhere,")),
    csvBroken("CSV tetiği", csv.replace("=on-the-list", "=nothing")),
    csvBroken("CSV kolon sayısı", csv.trimEnd() + ",fazla\r\n")
  ];
}

const rules = JSON.parse(text(path.join(here, "settlement-rules.json")));
const csv = text(path.join(here, "local-prompts.csv"));
const { bad, warn } = checkRules(rules), sheet = checkCsv(csv);
const limits = extremes(rules);
const over = limits.filter(l => l.low.some(v => v < 0) || l.high.some(v => v > 100));
const tests = selfTest(rules, csv);
const empty = rules.outcomes.filter(o => !o.changes.length);
const kind = o => questById.get(o.questId)?.outcomes.find(x => x.id === o.outcomeId)?.result;

console.log(`Yerleşim: ${rules.towns.length}/${townKeys.length}`);
console.log(`Görev: ${quests.length}, sonuç: ${rules.outcomes.length}/${quests.reduce((n, q) => n + q.outcomes.length, 0)}`);
console.log(`Etkili: ${rules.outcomes.length - empty.length}, etkisiz: ${empty.length} (vazgeçme ${empty.filter(o => kind(o) === "abandoned").length}, süre dolması ${empty.filter(o => kind(o) === "expired").length}, diğer ${empty.filter(o => !["abandoned", "expired"].includes(kind(o))).length})`);
console.log(`CSV: ${sheet.rows.length} kayıt, ${sheet.rows.filter(r => +r[7] > 1).length} hareketli, ${new Set(sheet.rows.map(r => r[1])).size} yerleşim`);
console.log("\nErişilebilir aralık (en düşük < başlangıç < en yüksek): refah | güvenlik | nüfus | memnuniyet");
for (const l of limits) console.log(`  ${l.key.padEnd(10)} ${l.start.map((s, i) => `${l.low[i]}<${s}<${l.high[i]}`).join(" | ")}`);
console.log(`0–100 dışına taşan toplam: ${over.length}`);
console.log(`\nBozuk örnek denemesi: ${tests.filter(t => t[1]).length}/${tests.length} yakalandı`);
for (const w of warn) console.log(`UYARI ${w}`);
const errors = [...bad, ...sheet.bad, ...tests.filter(t => !t[1]).map(t => `yakalanmadı: ${t[0]}`), ...over.map(l => `sınır taşması ${l.key}`)];
for (const e of errors) console.log(`HATA ${e}`);
console.log(errors.length ? `SONUÇ: ${errors.length} hata` : "SONUÇ: 0 hata");
process.exitCode = errors.length ? 1 : 0;

const fs=require('node:fs'), path=require('node:path'), ok=require('node:assert/strict')
const root=process.argv[2]||path.join(__dirname,'ornek')
const roster=Object.fromEntries('emine hanci ciftci tuccar sifaci yolcu'.split(' ').map(id=>[id,'greenford']))
for(const s of 'windmill citadel birch amber roots reeds port salt slate ash glacier frost lantern weir coral bay aqueduct'.split(' ')) roster[s+'-yerli']=s
const dirs=['NPCs','Dialogues','Schedules']
const files=dirs.map(k=>fs.readdirSync(path.join(root,k)).filter(x=>x.endsWith('.json')).sort())
ok(files[0].length,'JSON yok')
for(const a of files) ok.deepEqual(a,files[0],'Üç klasör eşleşmeli')
if(process.argv.includes('--full')) ok.deepEqual(files[0],Object.keys(roster).map(x=>x+'.json').sort())
const key=x=>typeof x==='string'&&/^[a-z0-9]+(-[a-z0-9]+)*$/.test(x)
const str=x=>typeof x==='string'&&x.trim().length>0
let count=0
for(const file of files[0]){
const id=file.slice(0,-5)
try{
ok(Object.hasOwn(roster,id))
const [npc,d,s]=dirs.map(k=>{
 const a=JSON.parse(fs.readFileSync(path.join(root,k,file),'utf8').replace(/^\uFEFF/,''))
 ok(a.version===1&&a.npcId===id,k+' kimlik/sürüm')
 return a
})
ok(npc.settlement===roster[id],'yerleşim')
ok('human elf dwarf halfling gnome half-elf drow half-orc tiefling dragonborn githyanki'.split(' ').includes(npc.race),'halk')
for(const f of ['name','job','goal','secret','voice','knowledge']) ok(str(npc[f]),f)
ok(npc.sources.length&&npc.sources.every(str))
ok(npc.relationships.length>=2&&npc.relationships.every(r=>str(r.name)&&str(r.note)&&(r.npcId===null||Object.hasOwn(roster,r.npcId)&&r.npcId!==id)),'ilişkiler')
const written=new Set(), read=new Set()
function when(w){
 ok(Array.isArray(w))
 for(const item of w){
  const k=item.replace(/^!/,'')
  if(k.startsWith('memory:')&&key(k.slice(7))) read.add(k.slice(7))
  else ok(['seen','flour:bread','flour:sponsor','flour:waiting','flour:closed','flour:active'].includes(k),item)
 }
}
for(const list of [s.plans,d.entries]){
 ok(list.length)
 list.forEach((v,i)=>{when(v.when);ok((v.when.length===0)===(i===list.length-1),'varsayılan sıra')})
}
for(const p of s.plans){
 let t=0
 for(const a of p.slots){
  ok(a.from===t&&Number.isInteger(a.to)&&a.to>t&&key(a.place)&&str(a.activity),'saat/konum')
  t=a.to
 }
 ok(t===24,'gün eksik')
}
const edges=new Map()
for(const n of d.nodes){
 ok(key(n.id)&&!edges.has(n.id)&&str(n.dialogue),'düğüm '+n.id)
 const targets=[]
 edges.set(n.id,targets)
 ok(n.choices.some(c=>c.when.length===0),'koşulsuz seçenek eksik')
 for(const c of n.choices){
  when(c.when);ok(str(c.text))
  if(c.check===null) ok(c.failure===null)
  else ok(c.failure&&['str','dex','con','int','wis','cha'].includes(c.check.stat)&&Number.isInteger(c.check.dc),'zar')
  for(const a of c.check?[c.success,c.failure]:[c.success]){
   targets.push(a.next)
   if(a.remember!==null){ok(key(a.remember));written.add(a.remember)}
   if(a.action!==null) ok(id==='emine'&&a.next===null&&((a.action==='offer_flour'&&c.when.includes('flour:waiting'))||(a.action==='open_bakery'&&c.when.includes('flour:bread'))),'eylem')
  }
 }
}
for(const k of read) ok(written.has(k),'yazılmayan hafıza '+k)
const reach=new Set(d.entries.map(a=>a.node)),exit=new Set([null])
for(const k of reach){
 ok(edges.has(k),'hedef yok '+k)
 for(const t of edges.get(k)) if(t!==null) reach.add(t)
}
for(let i=0;i<edges.size;i++) for(const [k,v] of edges) if(v.some(t=>exit.has(t))) exit.add(k)
for(const k of edges.keys()) ok(reach.has(k)&&exit.has(k),'ulaşılamayan veya çıkışsız '+k)
count+=edges.size
}catch(e){console.error(file,e.message);process.exit(1)}
}
console.log(files[0].length+' NPC, '+count+' düğüm, '+files[0].length*3+' JSON kontrol edildi.')


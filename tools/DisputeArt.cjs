// Run from the repository root with the local Elusarca server running.
const fs=require("node:fs");
const clues={
greenford:"a split sack of white flour with a trail of fine flour on a wooden bakery floor, a sunbeam, rye bread",
birch:"two pale birch wood spoons and a steaming bowl of berry soup on a cottage table, birch forest window",
citadel:"a thick blue military wool coat sleeve with red thread and round brass buttons on the tailor bench, scissors",
salt:"sacks of salt beside a wet hemp rope on a caravan wagon, orange desert sunset",
amber:"two hammered copper bowls, one nested inside the other, sunlight, red sandstone courtyard",
port:"a dark wood rowboat with a green painted stripe tied to a wooden pier, turquoise water and mooring rope",
roots:"a heavy braided rope knotted around a huge living tree trunk supporting a rope bridge in a lush swamp",
reeds:"a reed fish basket with shiny silver fish on a wet dock, puddles on wooden planks, marsh reeds",
slate:"old iron mine cart wheel on dusty rails, red cloth caught near the wheel, dark blue cave, amber mine lantern",
lantern:"a clockwork brass songbird with an ornate winding key and delicate bronze wings on a gnome workshop table",
ash:"a hand blown amber glass bottle with tiny bubbles in the glass, a folded cloth on a volcanic stone workbench, orange glow",
glacier:"snowy stone steps with a wooden broom leading into a mountain monastery, snow blowing over the steps, blue winter light",
frost:"a cairn of stacked grey rocks on a snowy mountain pass, red cloth ribbon tied around it, blue mountains",
weir:"a handmade wicker eel trap basket with a narrow mouth woven of golden reeds on a rustic wooden table, marsh village",
coral:"a coil of thick rope with knots and a coral pink seashell on a wooden dock over clear tropical sea water",
bay:"a glowing brass lantern with a soot darkened glass pane on a coastal lighthouse windowsill, a rocky bay at dusk",
aqueduct:"a wooden measuring stick standing down in a shallow stone water channel, sediment, arched aqueduct in distance"
};
(async()=>{
const folder="qa/disputes";fs.mkdirSync(folder,{recursive:true});
for(const [i,[id,object]] of Object.entries(clues).entries()){
 const file=folder+"/"+id;
 if(fs.existsSync(file+".png"))continue;
 const config=JSON.parse(fs.readFileSync("qa/regional-citizens/neighbor-windmill-local.json","utf8").replace(/^\uFEFF/,""));
 Object.assign(config,{width:448,height:256,seed:82602+i,prompt:"16 bit pixel art adventure game cutscene, full bleed close up of "+object+". Enormous central foreground object in sharp focus. Medieval fantasy, rich hand pixelled texture, bold dark contours, warm highlights, cool shadows. No characters.",negative_prompt:"portrait, people, letters, text, interface, border, photo, smooth, blurry, collage, frame, black bars, watermark"});
 const url="http://127.0.0.1:8077/sdcpp/v1/";
 const res=await fetch(url+"img_gen",{method:"POST",headers:{"Content-Type":"application/json"},body:JSON.stringify(config)});
 if(!res.ok)throw Error(await res.text());
 const job=await res.json();
 for(let t=0;t<600;t++){
  await new Promise(resolve=>setTimeout(resolve,1000));
  const result=await (await fetch(url+"jobs/"+job.id)).json();
  if(result.status=="failed")throw Error(id);
  if(result.status=="completed"){
   fs.writeFileSync(file+".png",Buffer.from(result.result.images[0].b64_json,"base64"));
   console.log(id);break;
  }
 }
 if(!fs.existsSync(file+".png"))throw Error("Timeout "+id);
}
})().catch(err=>{console.error(err);process.exitCode=1});

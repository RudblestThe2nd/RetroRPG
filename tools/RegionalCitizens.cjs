// node tools/RegionalCitizens.cjs [--render]  (run from project root)
const fs = require("node:fs");
const path = require("node:path");
const out = "qa/regional-citizens";
const server = "http://127.0.0.1:8077/sdcpp/v1/";
const characters = {
  windmill:"bronze scaled dragonborn stable groom, blue tabard, coiled rein on belt",
  citadel:"medieval castle steward with dark beard wearing scarlet wool tunic, leather belt pouch, linen coif, brown boots and a roll of dyed cloth strapped to his leather pack",
  birch:"small curly haired halfling cook with ochre vest, flour dusted apron and red kerchief",
  amber:"human copper apprentice, dark curls under turquoise wrapped cap, amber sash, polished bowl",
  roots:"silver haired woodland elf rope braider in dark green with coiled vine at hip",
  reeds:"medieval woodland elven fisher with pale human face and silver braid, violet tunic, wicker fishing creel at belt, leather boots",
  port:"medieval half elf harbor pilot with curly hair, pointed ears, sea green linen tunic, cream blouse, rolled map in brown leather belt, medieval boots",
  salt:"russet tiefling caravan drover, swept ivory horns, cream headwrap, striped sash, pack of salt",
  slate:"burly medieval half-orc messenger, olive green skin, short black hair, small lower tusks, brown leather jerkin over grey shirt, leather messenger bag at belt",
  ash:"tiefling glass artisan in burgundy, small horns, obsidian apron, amber glass beads",
  glacier:"slender Githyanki monastery novice, long pointed ears and narrow angular face, yellow ochre skin, black topknot, flowing white and blue winter monk tunic, leather belt",
  frost:"stocky dwarf mountain guide, auburn braids, fur-lined deep blue coat, climbing rope",
  lantern:"short gnome tinkerer, copper goggles, cobalt vest, brass key on belt",
  weir:"human eel fisher in rust linen, rolled trousers, green willow wicker pack",
  coral:"drow dock recorder with dark violet skin, white braid, teal vest, rope knots on belt",
  bay:"blue scaled dragonborn lighthouse keeper in ivory tunic, oil lantern on belt",
  aqueduct:"broad dwarf water registrar with red sandstone tunic, copper gauge, rolled records"
};
async function render(name,body) {
  const request = async (endpoint,options) => {
    const response=await fetch(server+endpoint,{...options,signal:AbortSignal.timeout(60000)});
    if(!response.ok)throw Error(response.status+" "+(await response.text()).slice(0,200));
    return response.json();
  };
  const {id}=await request("img_gen",{method:"POST",headers:{"Content-Type":"application/json"},body});
  for(let i=0;i<600;i++){
    await new Promise(resolve=>setTimeout(resolve,1100));
    const job=await request("jobs/"+id);
    if(job.status==="failed")throw Error(name+" failed");
    if(job.status==="completed"){
      const png=Buffer.from(job.result.images[0].b64_json,"base64");
      if(png.toString("ascii",1,4)!=="PNG")throw Error("Invalid PNG");
      fs.writeFileSync(name+".png",png);
      return;
    }
  }
  throw Error(name+" timed out");
}
(async()=>{
  fs.mkdirSync(out,{recursive:true});
  for(const [index,[town,description]] of Object.entries(characters).entries()){
    const selected=process.argv.find(a=>a.startsWith("--town="))?.slice(7);
    if(selected && town!==selected)continue;
    const name=path.join(out,"neighbor-"+town+"-local");
    const body=JSON.stringify({
      model:{recipe:"z-image-turbo",models:{diffusion_model:"diffusion_models/z_image_turbo-Q8_0.gguf",llm:"text_encoders/Qwen3-4B-Q8_0.gguf",vae:"vae/flux1_ae.safetensors"}},
      lora:[{path:"elusarca-pixel-art.safetensors",multiplier:1}],
      sample_params:{sample_steps:12,guidance:{txt_cfg:2}},
      seed:({citadel:173841,reeds:173845,port:173846,slate:173848,glacier:173850})[town]??171840+index,width:320,height:416,output_format:"png",
      prompt:"Pixel art, one isolated full body pixel sprite of a "+description+", strict side profile facing right, neutral upright walking pose, detailed face, boots fully visible, empty hands. Single object, centered with generous margin. Pure bright magenta #ff00ff flat background edge to edge, no cast shadow. Hand pixelled 16 bit dark fantasy RPG art, chunky pixel clusters, hard edges, dark outlines and golden highlights.",
      negative_prompt:"text, letters, photoreal, blurred, cropped, watermark, grid, border, landscape, grass, ground, horizon, floor, multiple views"
    },null,2);
    if(fs.existsSync(name+".png"))continue;
    fs.writeFileSync(name+".json",body);
    if(process.argv.includes("--render") && !fs.existsSync(name+".png")) await render(name,body);
  }
  console.log("Üretim kuyruğu tamamlandı.");
})().catch(err=>{console.error(err.message);process.exitCode=1;});

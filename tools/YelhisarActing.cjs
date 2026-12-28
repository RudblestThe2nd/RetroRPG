const fs=require('fs'),server="http://127.0.0.1:8077/sdcpp/v1/";
const code=fs.readFileSync("tools/RegionalCitizens.cjs","utf8");
eval(code.slice(code.indexOf("async function render"),code.indexOf("(async()=>"))+';global.draw=render;');
(async()=>{
let i=0;
for(const [id,pose,power] of [
["toran-angry","furious scowl, snarling open mouth baring ivory teeth, leaning forward, raising his free fist and holding a short iron hammer in the other hand",.68],
["varesh-surprise","shocked, startled wide eyes and open mouth, leaning back, both hands held up in front of his chest, palms facing forward, defensive gesture",.71],
["toran-worry","sad tired expression looking down, bowed head, both arms folded across chest",.62],
["varesh-smile","happy playful grin, smiling with visible teeth, gesturing with one arm stretched out pointing his finger to the right",.68],
["toran-laugh","laughing mouth open showing teeth, cheerful eyes, free hand on his belly, holds his small hammer down",.65],
["varesh-fear","afraid, teeth clenched, shoulders raised, clutching his hands together near his chest, leaning back",.64]
]){
const smith=id.startsWith("toran"),file=smith?"qa/region-life/windmill-local":"qa/regional-citizens/neighbor-windmill-local";
const body=JSON.parse(fs.readFileSync("qa/regional-citizens/neighbor-windmill-local.json","utf8").replace(/^\uFEFF/,""));
body.init_image=fs.readFileSync(file+".png").toString("base64");
body.strength=power;body.seed=62801+i++;
body.prompt="Pixel art, one isolated full body pixel sprite of a "+(smith?"stocky bronze scaled dragonborn blacksmith wearing cobalt blue leather apron with silver buckle, brown trousers dark boots, short horns":"slender bronze scaled dragonborn horse groom with long horns, bright blue scarf across his chest, sleeveless navy blue tunic, gold square belt buckle, dark trousers, bare clawed feet")+", "+pose+", strict side profile facing right, exactly two arms. Boots fully visible. Centered with margin. Solid bright magenta background edge to edge, no shadow. Hand pixelled 16 bit dark fantasy RPG art, chunky pixels, dark outlines and golden highlights.";
const dest="qa/yelhisar/acting/"+id;
if(!fs.existsSync(dest+".png"))await draw(dest,JSON.stringify(body));console.log(id)
}})()

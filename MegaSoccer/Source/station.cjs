const {createCanvas}=require(process.env.HOME+'/.cache/codex-runtimes/codex-primary-runtime/dependencies/node/node_modules/@napi-rs/canvas')
const fs=require('fs'),navy='#09172d',ice='#edfbff',gold='#ffdc4a',aqua='#49f5df',muted='#abc7e4'
let c,g
function start(w,h){c=createCanvas(w,h);g=c.getContext('2d')}
function save(name){fs.writeFileSync('Art/'+name+'.png',c.toBuffer('image/png'))}
function box(x,y,w,h,r,f,s){g.beginPath();g.roundRect(x,y,w,h,r);g.fillStyle=f;g.fill();if(s){g.lineWidth=3;g.strokeStyle=s;g.stroke()}}
function label(t,x,y,size,col=ice,align='center'){g.fillStyle=col;g.font='bold '+size+'px Arial';g.textAlign=align;g.textBaseline='middle';g.fillText(t,x,y)}
function bolt(x,y,k){g.save();g.translate(x,y);g.scale(k,k);g.beginPath();g.moveTo(7,-24);for(let p of [[-17,4],[-3,4],[-8,24],[17,-6],[3,-6]])g.lineTo(...p);g.fillStyle=gold;g.fill();g.restore()}
for(let pad of [false,true]){
start(76,116);box(3,7,70,103,12,navy,aqua);box(9,13,58,53,9,'#1c385e');bolt(38,40,.87);label('POWER',38,78,16);label(pad?'RS':'Q',38,98,18,aqua);save('powerDoor'+Number(pad))
}
const names=['Rocket Dash','Long Dash','Quick Dash','Meteor Shot','Rapid Fire','Corner Shot','Giant Gloves','Long Save','Quick Save','Silky Feet','Quick Feet','Turbo Feet','Long Reach','Fast Tackle','Fuel Tackle']
const desc=['Run extra fast','Dash twice as long','Dash again in 2 seconds','Blast a faster shot','Fire again in 2.5 seconds','Aim for a corner of the goal','Catch farther away','Guard for 3.5 seconds','Save again in 2.5 seconds','Dodge for 4.5 seconds','Dribble again in 4 seconds','Run 25% faster while dodging','Tackle 35% farther','Tackle again in 2.5 seconds','Refill dribble with a tackle']
const colors=[aqua,'#ffb54b','#99eeac','#dbabff',gold]
for(let mode of [0,1]){
let keys=mode?['RT','X','LB','RB','Y']:['Z','X','C','V','B']
for(let mix of [false,true]){
start(1226,632);box(3,3,1220,626,30,navy,'#47719d')
bolt(51,49,1);label(mix?'COMBINING STATION':'ABILITY STATION',87,50,36,ice,'left')
box(1001,22,190,52,18,'#263348');label('COINS',1062,49,22,gold)
if(!mix)label('Buy powers here. Mixed buttons keep their mix until you split it.',36,98,20,muted,'left')
for(let i=0;i<5;i++){
let y=167+89*i;box(32,y-39,137,78,14,'#182d48')
label(keys[i],100,y-12,29,colors[i]);label(['SPEED','FIRE SHOT','SUPER SAVE','DRIBBLE','TACKLE'][i],100,y+16,16,ice)
}
label(mode?'D-pad   Move       X   Pick       RS   Back':'Arrows   Move       X   Pick       Q   Back',36,597,21,ice,'left')
box(1013,574,179,44,15,aqua);label('PLAY',1103,598,22,navy)
box(733,574,260,44,14,gold)
label((mode?'Y   ':'G   ')+(mix?'POWER SHOP':'COMBINE'),863,598,21,navy)
if(mix){box(514,574,198,44,14,'#304862');label(mode?'B   SPLIT':'U   SPLIT',613,598,20)}
save((mix?'combine':'station')+mode)
}
for(let i=0;i<15;i++){
let row=Math.floor(i/3)
start(238,40);box(1,1,236,38,8,navy,gold);label(keys[row],28,21,20,gold);label(names[i],135,12,17,ice);save('mixBase'+mode+'_'+i)
if(!mode){start(170,18);label('+ '+names[i],85,9,16,colors[row]);save('mixExtra'+i)}
for(let small of [0,1]){
start(small?120:238,small?34:41)
box(1,1,c.width-2,c.height-2,9,navy,colors[row]);label(keys[row]+' '+names[i],c.width/2,c.height/2+1,small?12:22,colors[row]);save('slot'+mode+small+i)
}
}}
for(let i=0;i<15;i++){
start(325,78);box(0,0,325,78,13,'#193252');label(names[i],17,25,24,colors[Math.floor(i/3)],'left');label(desc[i],17,54,18,ice,'left');save('ability'+i)
}
for(let [name,title,col] of [['linked','MIXED',gold],['first','FIRST',gold],['locked','LOCKED',muted],['pick','PICK',aqua],['buy','1 COIN',gold],['own','FREE',aqua],['on','ON','#94ff92'],['empty','NEED 1','#ff98a2']]){
start(80,29);box(0,0,80,29,10,col);label(title,40,15,16,navy);save('cost'+name)
}
start(335,88);box(2,2,331,84,16,navy,gold);save('selection')
for(let i=0;i<2;i++){start(270,41);label(i?'RACERS FC':'LIGHTNING FC',135,21,24,i?'#ff8799':aqua);save('buyer'+i)}

for(let [id,text] of Object.entries({
need:'Buy two different powers in the Power Shop first. Mixing them costs 1 more coin.',
start:'Pick any two powers you own, even ones you swapped out. A new mix costs 1 coin.',
next:'Pick your second power. Old mixes are free. Pick the first power again to cancel.',
ready:'Mixed! Use either button in the match. Pick a new pair or split this one for free.'
})){start(1160,40);label(text,580,20,22,id=='ready'?gold:ice);save('hint'+id)}
const palette=[gold,aqua,'#c3abff','#ff9aaf','#a4f683','#8cd4ff','#ffb071']
for(let i=1;i<=7;i++){
let color=palette[i-1]
start(80,29);box(0,0,80,29,9,color);label('MIX '+i,40,16,17,navy);save('costmix'+i)
for(let [cost,t] of [['buy','1 COIN'],['empty','NEED 1'],['own','FREE']]){
start(80,29);box(0,0,80,29,8,color);box(3,3,21,23,6,navy);label(i,14,15,15,color);label(t,51,15,13,navy);save('cost'+cost+i)
}
start(48,28);box(0,0,48,28,8,color);label(i,24,15,21,navy);save('mixTag'+i)
}
for(let pad of [0,1])for(let i=0;i<5;i++){
let key=(pad?['RT','X','LB','RB','Y']:['Z','X','C','V','B'])[i]
start(238,40);box(1,1,236,38,8,navy,colors[i]);label(key,32,21,21,colors[i]);label('MIX',66,21,14);save('mixRow'+pad+i)
}
for(let [id,text] of Object.entries({
next:'Pick a different mix or power. Pick the same mix again to cancel.',
ready:'Your mix is on! Pick two other powers to make another mix, or add one to this mix.',
more:'Mix your mixes! Pick one card from each mix. Each new mix costs 1 coin.'
})){start(1160,40);label(text,580,20,22,gold);save('hint'+id)}

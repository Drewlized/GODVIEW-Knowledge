// Original diagrams for the GODVIEW guides. Run from any directory.
const fs = require('fs'), path = require('path');
const out = path.resolve(__dirname, '..', 'visuals', 'topics');
fs.mkdirSync(out, {recursive:true});
const topics = {
  capture: ['Screen capture', ['Capture','Frame','Consumer'], ['Selected display','Pixels + time + bounds','Newest valid frame']],
  tracking: ['Visual tracking', ['Detect','Track','Reacquire'], ['Locate a target','Update its position','Refresh after loss']],
  speech: ['Speech recognition', ['Audio','Partial','Final'], ['Input segments','Early transcript','Confirmed turn']],
  voice: ['Voice interaction', ['Listen','Respond','Interrupt'], ['Detect a turn','Play incremental audio','Stop and revise']],
  hands: ['Hand landmarks', ['Observe','Estimate','Interpret'], ['Camera frame','Landmark positions','Gesture with confidence']],
  interaction: ['Desktop interaction', ['Observe','Act','Verify'], ['Current target','Bounded input','Read the result']],
  ui: ['Interface feedback', ['State','Display','Control'], ['Listening or acting','Visible progress','Pause or correct']],
  models: ['Model inference', ['Input','Model','Output'], ['Text or image','Selected runtime','Result and timing']],
  gpu: ['Compute placement', ['Estimate','Place','Measure'], ['Weights + context','Supported device','Memory and latency']],
  providers: ['Model providers', ['Request','Adapter','Provider'], ['Typed input','Common contract','Local or cloud']],
  planning: ['Task planning', ['Goal','Next step','Evidence'], ['User intent','Choose one action','Replan if changed']],
  memory: ['Context retrieval', ['Store','Retrieve','Use'], ['Source + time','Relevant items','Bounded context']],
  languages: ['Language boundaries', ['Caller','Contract','Runtime'], ['Windows app','Typed messages','Model worker']],
  windows: ['Windows displays', ['Window','Geometry','Target'], ['Current monitor','DPI and origin','Mapped point']],
  performance: ['Response timing', ['First cue','First output','Completion'], ['Start measurement','Measure delay','Verify task result']],
  evaluation: ['Evaluation', ['Baseline','Candidate','Compare'], ['Fixed task set','Same conditions','Quality + latency']],
  prompts: ['Prompt iteration', ['Task','Instructions','Evaluation'], ['Define success','Version the prompt','Check held-out cases']],
  skydive: ['Live interaction design', ['Observe','Decide','Act + verify'], ['Fresh evidence','Bounded prediction','Check and correct']],
  'training': ['Local adapter training', ['Base','Adapter','Evaluate'], ['Frozen weights','Train small weights','Compare held-out tasks']]
};
const esc = s => String(s).replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;');
const text = (x,y,s,size=18,fill='#dce9fc',weight=500) =>
  `<text x="${x}" y="${y}" font-size="${size}" fill="${fill}" font-weight="${weight}">${esc(s)}</text>`;
const frame = body => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 960 390" role="img"><defs>
<linearGradient id="bg" x2="1" y2="1"><stop stop-color="#10192f"/><stop offset="1" stop-color="#142b42"/></linearGradient>
<marker id="arrow" markerWidth="8" markerHeight="8" refX="7" refY="4" orient="auto"><path d="M0 0L8 4L0 8Z" fill="#55d9ef"/></marker></defs>
<rect width="960" height="390" rx="24" fill="url(#bg)"/><g font-family="Segoe UI,Arial,sans-serif">${body}</g></svg>\n`;
const shapes = {
  screen:'<rect x="5" y="9" width="62" height="41" rx="5"/><path d="M23 59h26M36 50v9"/>',
  document:'<path d="M12 8h43l9 10v40H12zM20 25h34M20 35h28M20 45h18"/>',
  target:'<circle cx="36" cy="32" r="23"/><circle cx="36" cy="32" r="9"/><path d="M36 3v9M36 52v9M7 32h9M56 32h9"/>',
  audio:'<path d="M3 32h8l5-13 7 27 8-40 8 52 8-37 6 18 5-7h11"/>',
  chip:'<rect x="16" y="12" width="40" height="40" rx="5"/><rect x="25" y="21" width="22" height="22" rx="3"/><path d="M24 4v8M36 4v8M48 4v8M24 52v8M36 52v8M48 52v8M8 22h8M8 42h8M56 22h8M56 42h8"/>',
  clock:'<circle cx="36" cy="32" r="24"/><path d="M36 15v18l13 8"/>',
  layers:'<path d="M6 22l30-15 30 15-30 15zM6 33l30 15 30-15M6 44l30 15 30-15"/>',
  eye:'<path d="M4 32q32-36 64 0-32 36-64 0z"/><circle cx="36" cy="32" r="10"/>',
  hand:'<path d="M18 35V20q0-6 6-6t6 6v9-17q0-6 6-6t6 6v17-13q0-6 6-6t6 6v19-7q0-5 5-5t5 5v14q0 18-23 20H29L11 43q-5-7 1-11 3-2 6 3z"/>',
  check:'<circle cx="36" cy="32" r="24"/><path d="M21 32l11 11 20-23"/>',
  branch:'<path d="M15 12v35q0 9 10 9h31M15 33h27q12 0 12-13V8"/><circle cx="15" cy="9" r="5"/><circle cx="57" cy="56" r="5"/><circle cx="54" cy="6" r="5"/>',
  database:'<ellipse cx="36" cy="14" rx="25" ry="9"/><path d="M11 14v35q25 18 50 0V14M11 31q25 18 50 0"/>'
};
const icons = {
  capture:['screen','layers','target'], tracking:['target','eye','target'],
  speech:['audio','document','check'], voice:['audio','audio','branch'],
  hands:['eye','hand','target'], interaction:['eye','target','check'],
  ui:['branch','screen','target'], models:['layers','chip','document'],
  gpu:['layers','chip','clock'], providers:['document','branch','chip'],
  planning:['document','branch','check'], memory:['database','target','document'],
  languages:['screen','document','chip'], windows:['screen','layers','target'],
  performance:['eye','clock','check'], evaluation:['layers','chip','check'],
  prompts:['document','layers','check'], skydive:['eye','branch','check'],
  training:['layers','chip','check']
};
function icon(name, x, y) {
  const shape=shapes[name];
  return `<g transform="translate(${x} ${y})" stroke="#55d9ef" stroke-width="3" fill="none" stroke-linecap="round" stroke-linejoin="round">${shape}</g>`;
}
for (const [id,[title,labels,notes]] of Object.entries(topics)) {
  let body = text(34,43,'GODVIEW  /  ENGINEERING VISUAL',13,'#83d9ed',700) + text(34,83,title,30,'#ffffff',700);
  for(let i=0;i<3;i++){
    const x=34+i*310;
    body += `<rect x="${x}" y="112" width="272" height="211" rx="15" fill="#1c3550" stroke="#36526d"/>`;
    body += icon(icons[id][i],x+20,129) + text(x+20,230,labels[i],23,'#ffffff',700) + text(x+20,269,notes[i],16);
    if(i<2)body += `<path d="M${x+275} 215h29" stroke="#55d9ef" stroke-width="3" marker-end="url(#arrow)"/>`;
  }
  body += text(34,360,'Conceptual flow  •  Verify behavior on the current application and hardware.',14,'#9cb7d2');
  fs.writeFileSync(path.join(out,id+'.svg'),frame(body));
}
let coordinates = text(34,43,'GODVIEW  /  ENGINEERING VISUAL',13,'#83d9ed',700) +
  text(34,83,'Map a captured point to the desktop',30,'#fff',700);
coordinates += '<rect x="34" y="109" width="420" height="220" rx="12" fill="#1c3550" stroke="#36526d"/><rect x="52" y="150" width="282" height="152" rx="5" fill="#244b68" stroke="#55d9ef" stroke-width="2"/><rect x="347" y="150" width="89" height="65" rx="5" fill="#273c55" stroke="#7994ad"/><circle cx="193" cy="226" r="7" fill="#ffba67"/><path d="M193 226h-141M193 226v-76" stroke="#ffba67" stroke-dasharray="5 4" fill="none"/>';
coordinates += text(52,137,'Captured image',17,'#fff',700) + text(65,294,'Active rectangle',14) + text(353,237,'Thumbnail',12);
coordinates += '<path d="M465 218h34" stroke="#55d9ef" stroke-width="3" marker-end="url(#arrow)"/><rect x="512" y="109" width="414" height="220" rx="12" fill="#1c3550" stroke="#36526d"/>';
coordinates += text(532,140,'Example · left display',20,'#fff',700) + text(532,177,'Image 960 × 540 → display 1920 × 1080',16) +
  text(532,211,'Display origin (−1920, 0)',16) + text(532,245,'Image point (480, 270)',16) +
  text(532,283,'Desktop point (−960, 540)',19,'#ffba67',700);
coordinates += text(34,360,'Illustrative aligned axes. Check bounds, scale, rotation and display changes before mapping.',14,'#9cb7d2');
fs.writeFileSync(path.join(out,'coordinates.svg'),frame(coordinates));
let index='# Visual topic index\n\nOriginal conceptual diagrams connect research to GODVIEW implementation guides. Select a topic for the diagram, source links and acceptance checks.\n\n';
index+='[Coordinate spaces worked example](../../engineering/tutorials/capture/COORDINATES.md) · [System architecture](../../engineering/SYSTEM-ARCHITECTURE.md)\n\n';
index+='| Topic | Guide | Visual |\n|---|---|---|\n';
for(const [id,[title]] of Object.entries(topics)){
  const guide=id==='training'?'../../machine-learning/README.md':'../../engineering/tutorials/'+id+'/README.md';
  index+='| '+title+' | [Open guide]('+guide+') | [View diagram]('+id+'.svg) |\n';
}
index+='| Coordinate spaces | [Worked example](../../engineering/tutorials/capture/COORDINATES.md) | [View diagram](coordinates.svg) |\n';
index+='\nThe [Inside Skydive example](https://github.com/ClementineY/inside-skydive/blob/main/research/02-capture-and-inference/01-screen-capture-and-webrtc.md) inspired this topic-linked presentation. The diagrams here are original GODVIEW illustrations.\n';
fs.writeFileSync(path.join(out,'README.md'),index);

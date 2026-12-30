// Regenerate the two SVG diagrams with Node.js. No external packages required.
const fs = require('fs');
const path = require('path');
const out = path.join(__dirname, '..', 'visuals', 'architecture');
fs.mkdirSync(out, { recursive: true });
const esc = s => String(s).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/"/g, '&quot;');
const text = (x,y,s,size=16,color='#c4d3ec',weight=400) =>
  `<text x="${x}" y="${y}" fill="${color}" font-size="${size}" font-weight="${weight}">${esc(s)}</text>`;
const rect = (x,y,w,h,fill,stroke,r=16) =>
  `<rect x="${x}" y="${y}" width="${w}" height="${h}" rx="${r}" fill="${fill}" stroke="${stroke}"/>`;
const line = (d, color='#7395bd', arrow=true) =>
  `<path d="${d}" fill="none" stroke="${color}" stroke-width="2" stroke-linejoin="round"${arrow ? ' marker-end="url(#arrow)"' : ''}/>`;
const palette = {
  sense:['#102d40','#40bcd2','#76e5ef'],
  think:['#25233f','#927bea','#c5b4ff'],
  act:['#182e35','#50bfa9','#86ebcf'],
  base:['#18243a','#50688b','#a9c5eb']
};
const icons = {
  'Screen & windows':'<rect x="2" y="3" width="22" height="15" rx="3"/><path d="M13 18v5m-6 0h12"/>',
  'Speech input':'<rect x="9" y="2" width="8" height="14" rx="4"/><path d="M5 11v2a8 8 0 0 0 16 0v-2m-8 10v3m-5 0h10"/>',
  'Camera gestures':'<path d="M8 14V6c0-3 4-3 4 0v5-8c0-3 4-3 4 0v8-5c0-3 4-3 4 0v7-3c0-3 4-3 4 0v7c0 5-4 8-9 8-4 0-6-2-9-7l-2-4c-1-3 2-4 4-1z"/>',
  'Typed requests':'<rect x="1" y="5" width="24" height="16" rx="3"/><path d="M5 10h2m3 0h2m3 0h2m3 0h2M5 14h2m3 0h2m3 0h2m3 0h2M8 18h10"/>',
  'Reason & retrieve':'<path d="M13 5c-3-5-9-2-8 3-5 1-5 8-1 10-1 5 5 8 9 4 4 4 10 1 9-4 4-2 4-9-1-10 1-5-5-8-8-3zm0 0v17M7 10l3 2m-4 5 4-1m9-6-3 2m4 5-4-1"/>',
  'Choose next step':'<path d="M4 5h18M4 13h13M4 21h18"/><circle cx="19" cy="13" r="3"/>',
  'Select a capability':'<path d="M3 13h9m0 0 8-8m-8 8 8 8m-4-16h4v4m-4 12h4v-4"/>',
  'Desktop actions':'<path d="M5 2v21l6-6 4 8 4-2-4-8 8-1z"/>',
  'Speak & listen':'<path d="M2 13h3l3-8 4 16 4-18 4 15 3-5h3"/>',
  'Show progress':'<rect x="2" y="3" width="22" height="19" rx="3"/><path d="M6 8h14m-14 5h9m-9 5h12"/>'
};
function card(x,y,w,h,kind,id,title,rows) {
  const [fill,stroke,accent] = palette[kind];
  const icon = icons[title] ? `<g transform="translate(${x+w-42} ${y+12})" fill="none" stroke="${accent}" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round">${icons[title]}</g>` : '';
  return rect(x,y,w,h,fill,stroke) + text(x+16,y+24,id,12,accent,700) +
    icon +
    text(x+16,y+51,title,21,'#f4f7ff',700) +
    rows.map((r,i)=>text(x+16,y+79+i*21,r,15)).join('');
}
function svg(w,h,title,desc,body) {
  return `<svg xmlns="http://www.w3.org/2000/svg" width="${w}" height="${h}" viewBox="0 0 ${w} ${h}" role="img">
<title>${esc(title)}</title><desc>${esc(desc)}</desc>
<defs>
  <linearGradient id="bg" x2="1" y2="1"><stop stop-color="#0b172a"/><stop offset="1" stop-color="#16152d"/></linearGradient>
  <marker id="arrow" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse"><path d="M0 0L10 5L0 10Z" fill="#7395bd"/></marker>
</defs>
<rect width="${w}" height="${h}" rx="22" fill="url(#bg)"/>
<g font-family="Segoe UI,Arial,sans-serif">${body}</g></svg>\n`;
}
let s = text(24,42,'GODVIEW · System architecture',30,'#f4f7ff',700) +
  text(24,70,'Proposed target design  /  Follow the arrows from observation to verified response',16);
s += text(24,105,'01  OBSERVE',13,'#76e5ef',700);
const inputs = [
  ['01 · EYES','Screen & windows',['Frames, text, controls','Coordinates and age']],
  ['02 · EARS','Speech input',['Audio, partials, final text','Turn boundaries']],
  ['03 · OPTIONAL','Camera gestures',['Landmarks and confidence','Loss and reacquisition']],
  ['04 · INPUT','Typed requests',['Text and corrections','Current task context']]
];
inputs.forEach((v,i)=>{const x=24+i*294;s+=card(x,120,270,120,'sense',...v);s+=line(`M${x+135} 240 V270`,'#7395bd',false);});
s += line('M159 270 H1041', '#7395bd', false) + line('M600 270 V299');
s += rect(24,300,1152,100,'#142a3b','#40bcd2') +
  text(42,326,'05 · PERCEPTION & CONTEXT',13,'#76e5ef',700) +
  text(42,355,'Align fresh observations with the active task',22,'#f4f7ff',700) +
  text(42,381,'Timestamp · source · target identity · confidence · uncertainty · short-lived context',16);
s += line('M600 400 V444');
s += text(24,439,'02  UNDERSTAND & PLAN',13,'#c5b4ff',700);
s += card(24,458,366,120,'think','06 · BRAIN','Reason & retrieve',['Models, search and memory','Interpret intent and evidence']);
s += card(417,458,366,120,'think','07 · PLANNER','Choose next step',['Bound the plan and compare options','Replan on new observations']);
s += card(810,458,366,120,'think','08 · ROUTER','Select a capability',['Match target and available tools','Pause on ambiguity']);
s += line('M390 518 H417') + line('M783 518 H810');
s += line('M600 444 H207 V458', '#7395bd') + line('M600 444 V458');
s += line('M993 578 V617 H207 V647', '#7395bd', false) + line('M600 617 V647') + line('M993 617 V647');
s += text(24,610,'03  ACT & COMMUNICATE',13,'#86ebcf',700);
s += card(24,650,366,120,'act','09 · VIRTUAL HANDS','Desktop actions',['Interact with intended controls','Read back visible results']);
s += card(417,650,366,120,'act','10 · VOICE','Speak & listen',['Play responses with interruption','Track playback and turn state']);
s += card(810,650,366,120,'act','11 · DISPLAY','Show progress',['Highlight targets and task state','Offer stop and correction']);
s += line('M207 770 V796 H993 V770', '#7395bd', false) + line('M600 770 V818');
s += rect(24,820,1152,82,'#142a3b','#40bcd2') +
  text(42,847,'12 · FEEDBACK LOOP',13,'#76e5ef',700) +
  text(42,877,'Observe the result → update task state → continue, stop or ask for clarification',19,'#f4f7ff',600);
s += line('M24 860 H8 V350 H24','#7395bd');
s += rect(24,926,1152,94,'#18243a','#50688b') +
  text(42,952,'FOUNDATION · SHARED ACROSS ALL STAGES',13,'#a9c5eb',700) +
  text(42,981,'Memory & preferences     ·     Model and device adapters     ·     Scheduling & cancellation     ·     Measurements',17,'#f4f7ff',600) +
  text(42,1004,'See the architecture guide for source links, alternatives, acceptance checks and rollout order.',14);
fs.writeFileSync(path.join(out,'system-map.svg'),svg(1200,1044,'GODVIEW system architecture',
  'Proposed data flow from screen, speech, gestures and text through context, reasoning and planning to desktop actions, voice and display. Results feed back into perception.',s));
let e = text(24,42,'GODVIEW · Live interaction loop',30,'#f4f7ff',700) +
  text(24,70,'Example: “Find the settings and show me the display option.”',16);
const steps = [
 ['sense','01 · LISTEN','Recognize',['Stream speech','Keep partials tentative']],
 ['sense','02 · LOOK','Observe',['Read fresh screen','Locate current window']],
 ['think','03 · REASON','Decide',['Interpret request','Choose next step']],
 ['act','04 · GUIDE','Point or act',['Highlight the option','Wait for visible result']],
 ['sense','05 · VERIFY','Observe again',['Check the new state','Retry or clarify']]
];
steps.forEach((v,i)=>{const x=24+i*236;e+=card(x,118,216,128,...v);if(i<4)e+=line(`M${x+216} 182 H${x+236}`);});
e+=rect(24,278,1152,76,'#25233f','#927bea')+
  text(42,307,'At any point',17,'#c5b4ff',700)+
  text(42,333,'A correction replaces the active intent. Stop cancels pending work and updates the visible state.',17);
e+=line('M1080 246 V262 H364 V246','#7395bd');
fs.writeFileSync(path.join(out,'interaction-loop.svg'),svg(1200,378,'GODVIEW live interaction loop',
  'Example from listening and observation through reasoning, guidance and verification, with a correction and stop path.',e));

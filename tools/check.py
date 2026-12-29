"""Run locally on the current engineering layer. Add --archive for full expanded link checks."""
import sys
sys.dont_write_bytecode=True
from lookup import ROOT,lookup,read
from datetime import date
from pathlib import Path
import re,json,hashlib,statistics
def require(ok,what):
    if not ok:raise ValueError(what)
def unique(pairs):
    obj={}
    for k,v in pairs:
        require(k not in obj,'duplicate key '+k)
        obj[k]=v
    return obj
def load(path):
    return json.loads(path.read_text(encoding='utf8'),object_pairs_hook=unique)
def doc(f):return (ROOT/f).read_text(encoding='utf8')
arch=ROOT/'archive/expanded-2026-12-29'
files=[p for folder in ('knowledge','routing','tools','engineering','evidence') for p in (ROOT/folder).glob('*') if p.is_file()]
files+=list(ROOT.glob('*.md'))+list(ROOT.glob('*.json'))
if '--archive' in sys.argv:files+=list(arch.rglob('*.md'))
count=0
for f in files:
    if f.suffix=='.json':load(f)
    if f.suffix!='.md':continue
    for path in re.findall(r'\]\((?!<)([^)\n]+)\)',doc(f)):
        if path.startswith(('https://','http://','#')):continue
        dest=(f.parent/path.split('#')[0]).resolve()
        require(ROOT in dest.parents and dest.is_file(),f'{f} missing {path}')
        count+=1
topics=read('topics')
require(set(topics)=={p.stem for p in (ROOT/'knowledge').glob('*.md')},'unindexed topic')
dec=read('decision-map')
require(set(topics)==set(dec),'decision coverage')
for key in ['source-map','error-signatures']:
    routes=read(key)
    require({t for ids in routes.values() for t in ids}==set(topics),key)
for code,t in topics.items():
    page=doc(t['path'])
    require(t['path'] in doc('INDEX.md') and t['path'] in doc('engineering/'+t['owner'].upper()+'.md'),code+' index')
    require(code in page.splitlines()[0] and t['title'] in page and len(page.split())<=800,code+' title/size')
    date.fromisoformat(t['checked'])
    require(t['status'] in ['VERIFIED IN GODVIEW','VERIFIED EXTERNALLY','EXPERIMENTALLY TESTED','PROPOSED','UNVERIFIED'] and t['checked'] in page and t['revision'] in page and t['status'] in page,code+' metadata')
    require(dec[code]['status']==t['status'] and dec[code]['decision'] in page and set(dec[code]['related'])<=set(topics),code+' decision conflict')
    require(re.search(r'Godview/blob/[0-9a-f]{40}/src/[^)]+#L[0-9]+',page),code+' pinned source')
    require(all(x in page for x in ('## Diagnosis','## Implementation','## Acceptance','## Evidence')),code+' missing section')
    for symbol in t['symbols']:require(code in read('source-map')[symbol],code+' missing route '+symbol)
cases=load(ROOT/'tools/cases.json')
sizes=[]
for query,expected in cases.items():
    rows=lookup(query)
    require(rows and rows[0][1]==expected,query+' expected '+expected)
    sizes.append(len(' | '.join(rows[0][1:])))
require(not lookup('zzunknown987654'),'unrelated query')
print(f'{len(cases)}/{len(cases)} top-1, {len(topics)} entries, {count} internal references, median {statistics.median(sizes)} output characters')
if '--archive' in sys.argv:
    from collections import Counter
    recs=[json.loads(l) for l in doc(arch/'annotations.jsonl').splitlines()]
    target=Counter((r['page'],r['url']) for r in recs if r['label'])
    pages=list((arch/'pages').glob('*.md'))
    actual=Counter((int(p.stem),u) for p in pages for u in re.findall(r'\]\(<(https://.*?)>\)',doc(p)))
    require(len(pages)==285 and target==actual and {r['url'] for r in recs}=={u for n,u in actual},'inline URLs')
    assets=arch.parent/'visuals-2026-12-29'
    for x in load(assets/'assets.json'):
        file=assets/x['file']
        require(hashlib.sha256(file.read_bytes()).hexdigest()==x['sha256'],str(file))
        require(x['file'] in doc(arch/'figures'/('01-'+file.stem+'.md')),str(file))
    print(f'{len(pages)} pages, {sum(target.values())} inline labels, {len(set(u for n,u in target))} URLs, all original image hashes and figure paths matched')

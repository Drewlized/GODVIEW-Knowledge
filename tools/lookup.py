"""Read one engineering route without indexing or transmitting the archive."""
import json, re, argparse
from pathlib import Path
ROOT=Path(__file__).resolve().parents[1]
def read(name):
    return json.loads((ROOT/'routing'/(name+'.json')).read_text(encoding='utf8'))
def normalize(value):
    return ' '.join(re.findall(r'#\d+|[a-z0-9]+',value.lower()))
def lookup(query,limit=1):
    q=normalize(query)
    if not q:return []
    keys=set(q.split())-set('a an the in and why is does how what which when for do failed to on i we'.split())
    if not keys:return []
    errors=read('error-signatures')
    result=[]
    for code,item in read('topics').items():
        if item['status'] in {'SUPERSEDED','REJECTED'}:continue
        names=[code,item['title'],item['subsystem'],*item['symbols'],*item['keywords'],*item['tasks']]
        names.extend(s.split('/')[-1] for s in item['symbols'] if '/' in s)
        names.extend(s.split('.')[-1] for s in item['symbols'] if not s.endswith('.cs'))
        exact=[normalize(s) for s,ids in errors.items() if code in ids]
        names=[normalize(s) for s in names]+exact
        words=set(' '.join(names).split())
        overlap=keys&words
        if not overlap:continue
        score=10*len(overlap)+sum(3 for t in overlap if t in normalize(item['title']).split())
        if q==normalize(code):score+=500
        if q in names:score+=100
        if q in exact:score+=200
        if any(' '+x+' ' in ' '+q+' ' for x in names if len(x)>4):score+=20
        result.append((score,code,item['path'],item['title'],item['status']))
    return sorted(result,key=lambda x:(-x[0],x[1]))[:limit]
if __name__=='__main__':
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('query',nargs='+')
    ap.add_argument('--limit',type=int,choices=range(1,6),default=1)
    args=ap.parse_args()
    rows=lookup(' '.join(args.query),args.limit)
    for _,code,path,title,status in rows:print(f'{code} | {path} | {title} | {status}')
    if not rows:print('No engineering match. Try archive/expanded-2026-12-29/find.py with a specific term.')

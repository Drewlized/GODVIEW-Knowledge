"""Offline search. Reads only page and figure text. Never follows links."""
import argparse, re, math, json
from pathlib import Path
from collections import Counter
root=Path(__file__).resolve().parent
def terms(t): return re.findall(r'[\w]+(?:\+\+|#)?',t.casefold().replace('_',' '))
def find(q,limit=3):
    keys=set(terms(q))
    if not keys: return []
    docs=[]
    for folder in ('figures','pages'):
        for p in sorted((root/folder).glob('*.md')):
            parts=p.read_text(encoding='utf8').split('\n\n')
            body=' '.join([parts[0] if folder=='figures' else '',*parts[2:]]).split('## Figure text')[0]
            body=body.replace('\\_','_')
            blocks=[s.strip() for s in body.splitlines() if s.strip()]
            counts=Counter(terms(body))
            if keys.intersection(counts): docs.append((p,blocks,counts))
    idf={k:1+math.log((1+len(docs))/(1+sum(k in c for _,_,c in docs))) for k in keys}
    results=[]
    for p,blocks,c in docs:
        def score(s):
            present=set(terms(s))&keys
            return sum(idf[t] for t in present)+2*(q.casefold() in s.casefold())
        best=max(range(len(blocks)),key=lambda i:score(blocks[i]))
        rank=score(blocks[best])+sum(idf[t]*min(c[t],3)/4 for t in keys)+4*len(keys.intersection(c))
        line=blocks[best]
        if len(line)>300:
            at=min((line.lower().find(k) for k in keys if k in line.lower()),default=0)
            start=max(0,at-60)
            line=('…' if start else '')+line[start:start+295]+'…'
        results.append((rank,str(p.relative_to(root).as_posix()),line))
    return [{'path':p,'snippet':s} for _,p,s in sorted(results,key=lambda x:(-x[0],x[1]))[:limit]]
if __name__=='__main__':
    ap=argparse.ArgumentParser(description=__doc__)
    ap.add_argument('query',nargs='+')
    ap.add_argument('--limit',type=int,choices=range(1,11),default=3)
    args=ap.parse_args()
    print(json.dumps(find(' '.join(args.query),args.limit),ensure_ascii=True))

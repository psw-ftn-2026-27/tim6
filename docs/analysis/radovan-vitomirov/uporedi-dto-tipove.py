"""Poredi tipove klijenta (frontend/src/app/modules/<modul>/api) sa DTO klasama servera.

Pokretanje iz korena repozitorijuma:
    python docs/analysis/radovan-vitomirov/uporedi-dto-tipove.py .

Prijavljuje polja koja postoje samo na jednoj strani, razlike u null vrednostima i razlike u
vrednostima enuma. Ne poredi osnovne tipove polja (na primer string i number).
"""
import re,sys,glob,os
root=sys.argv[1]
def strip(s):
    s=re.sub(r'/\*.*?\*/','',s,flags=re.S); return re.sub(r'//[^\n]*','',s)
def split_args(s):
    out=[];d=0;c=''
    for ch in s:
        if ch in '<([{':d+=1
        if ch in '>)]}':d-=1
        if ch==',' and d==0: out.append(c);c=''
        else:c+=ch
    if c.strip():out.append(c)
    return out
camel=lambda n:n[0].lower()+n[1:]
def load_cs(dirs):
    types={};enums={}
    for d in dirs:
        for f in glob.glob(root+'/backend/'+d+'/**/*.cs',recursive=True):
            f=f.replace('\\','/')
            if '/obj/' in f or '/bin/' in f or '.Tests/' in f: continue
            s=strip(open(f,encoding='utf-8-sig').read())
            for m in re.finditer(r'\benum\s+(\w+)\s*(?::\s*\w+\s*)?\{(.*?)\}',s,re.S):
                enums.setdefault(m[1],[x.split('=')[0].strip() for x in m[2].split(',') if x.strip()])
            for m in re.finditer(r'\brecord\s+(?:class\s+|struct\s+)?(\w+)\s*\(',s):
                i=m.end();d2=1;j=i
                while d2 and j<len(s):
                    d2+= (s[j]=='(')-(s[j]==')'); j+=1
                props={}
                for a in split_args(s[i:j-1]):
                    a=re.sub(r'\[[^\]]*\]\s*(?=\w)','',a.strip()).split('=')[0].strip()
                    p=a.rsplit(None,1)
                    if len(p)==2: props[camel(p[1])]=p[0]
                types.setdefault(m[1],(props,f))
            for m in re.finditer(r'\b(?:class|record)\s+(\w+)[^({;]*\{',s):
                i=m.end();d2=1;j=i
                while d2 and j<len(s):
                    d2+=(s[j]=='{')-(s[j]=='}'); j+=1
                props={camel(p[2]):p[1] for p in re.finditer(r'public\s+(?:required\s+|virtual\s+)?([\w<>\[\]?,. ]+?)\s+(\w+)\s*\{\s*get',s[i:j])}
                if props: types.setdefault(m[1],(props,f))
    return types,enums
def load_ts(f):
    s=strip(open(f,encoding='utf-8-sig').read());types={};un={}
    for m in re.finditer(r'export interface (\w+)(?:<\w+>)?(?:\s+extends\s+([\w, ]+))?\s*\{(.*?)\n\}',s,re.S):
        types[m[1]]=({p[1]:(p[3].strip(),p[2]) for p in re.finditer(r'(\w+)(\??):\s*([^;]+);',m[3])},m[2])
    for m in re.finditer(r'export type (\w+)\s*=\s*([^;]+);',s): un[m[1]]=re.findall(r"'([^']+)'",m[2])
    return types,un
tot=0
for mod in ['Exploration','Games','Social','Payment']:
    ct,ce=load_cs([f'Modules/{mod}/{mod}.Application',f'Modules/{mod}/{mod}.Api'])
    _,de=load_cs([f'Modules/{mod}/{mod}.Domain','Modules/'+mod+'/'+mod+'.Contracts','Shared/Shared.Domain'])
    en={**de,**ce}
    tt,tu=load_ts(f'{root}/frontend/src/app/modules/{mod.lower()}/api/{mod.lower()}-api-types.ts')
    print('=====',mod,'ts',len(tt),'unions',len(tu))
    for n,(p,ext) in tt.items():
        if n not in ct: print('  NO SERVER TYPE',n);continue
        tot+=1
        cp,f=ct[n]
        if ext: print('  extends',n,ext)
        a=set(cp)-set(p);b=set(p)-set(cp)
        if a: print(f'  {n}: only on server',sorted(a))
        if b: print(f'  {n}: only on client',sorted(b))
        for k in set(cp)&set(p):
            sn=cp[k].strip().endswith('?');cn='null' in p[k][0] or p[k][1]=='?'
            if sn!=cn: print(f'  {n}.{k}: server {cp[k]!r} client {p[k][0]!r}')
    for n,v in tu.items():
        if not v: print('  alias',n);continue
        if n not in en: print('  NO SERVER ENUM',n,v);continue
        if set(v)!=set(en[n]): print('  ENUM DIFF',n,'server',en[n],'client',v)
print('compared',tot)

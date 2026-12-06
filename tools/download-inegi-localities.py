import json,glob,urllib.request,time,os,sys
part,parts=int(sys.argv[1]),int(sys.argv[2])
muns=[m for f in sorted(glob.glob('mun-*.json')) for m in json.load(open(f,encoding='utf-8-sig'))['datos']][::-1]
muns=[m for i,m in enumerate(muns) if i%parts==part]
fail=[]
for m in muns:
    out=f"loc/{m['cvegeo']}.json"
    if os.path.exists(out) and os.path.getsize(out)>20: continue
    for a in range(3):
        try:
            req=urllib.request.Request(f"https://gaia.inegi.org.mx/wscatgeo/v2/localidades/{m['cve_ent']}/{m['cve_mun']}",headers={'User-Agent':'Mozilla/5.0'})
            data=urllib.request.urlopen(req,timeout=60).read(); json.loads(data.decode('utf-8-sig'))
            tmp=out+f'.{part}.tmp'; open(tmp,'wb').write(data); os.replace(tmp,out); break
        except Exception: time.sleep(3)
    else: fail.append(m['cvegeo'])
print('parte',part,'fallidos',fail)

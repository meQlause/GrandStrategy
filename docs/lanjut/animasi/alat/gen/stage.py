import json
D=dict(layout='',tone='',side='',site='',across=0,models=[],choices=[],least=0,most=0,inner=0,radius=0,angle=0,arc=0,offset=0,size=1,points=0,pad=0,padModel='',speed=0,rate=0,lift=0,until=1,isFacing=False,isLandmark=False)
D['from']=0
def part(kind,**k):
    d={'kind':kind}
    for a,b in k.items():
        a={'frm':'from'}.get(a,a)
        assert a in D,a
        if b!=D[a]: d[a]=b
    d.setdefault('size',1); d.setdefault('until',1)
    return d
P=[f'person_{i}' for i in range(6)]
def flat(v):
    o=[]
    for x in v: o+= x if isinstance(x,list) else [x]
    return o
def street(least,most,models=P,rate=1.1,**k): return part('stand',layout='street',models=models,least=least,most=most,rate=rate,isFacing=True,**k)
def cordon(least,most,models,radius,across=1,size=1,**k): return part('stand',layout='cordon',models=models,least=least,most=most,radius=radius,across=across,size=size,**k)
def houses(least,most,radius,models,inner=0,size=1.05,**k): return part('stand',layout='houses',models=models,least=least,most=most,inner=inner,radius=radius,size=size,pad=1,isLandmark=True,**k)
def walk(least,most,speed=.9,lanes=2,models=P,**k): return part('move',layout='walk',models=models,least=least,most=most,speed=speed,arc=lanes,**k)
def drive(least,most,models,speed=2.4,size=1.1,**k): return part('move',layout='drive',models=models,least=least,most=most,speed=speed,size=size,**k)
def zone(tone,radius,size=1,layout='',**k): return part('zone',tone=tone,radius=radius,size=size,layout=layout,**k)
def fume(tone,least,most,rate,points,layout='houses',radius=8,**k): return part('fume',tone=tone,least=least,most=most,rate=rate,points=points,layout=layout,radius=radius,**k)
def flags(n,side='',points=9,size=2.0,radius=3,**k): return part('stand',layout='cordon',models=['flag'],least=max(1,n//2),most=n,radius=radius,size=size,points=points,side=side,isLandmark=True,**k)
def camp(least,most,tents,radius,size=1.35,clear=0,**k):
    clear=clear or radius*1.25
    return [part('stand',layout='center',site='camp',least=1,most=1,pad=clear,isLandmark=True,**k), zone('bare',clear*1.05,.28,'city',site='camp',**k),
     part('stand',layout='rows',site='camp',models=tents,least=least,most=most,radius=radius,size=size,isLandmark=True,**k)]
def folk(least,most,inner,radius,models=P,rate=.15,**k): return part('stand',layout='disc',site='camp',models=models,least=least,most=most,inner=inner,radius=radius,rate=rate,isFacing=True,**k)
sign=P+P+['person_sign','person_flag','person_sign','person_sign']
scene=lambda id,parts,**k:dict(dict(id=id),**dict(dict(traffic=1),**k),parts=flat(parts))
S=[]
S.append(scene('gelombang_protes',[
 street(90,250,sign), walk(24,80,models=sign), flags(5,radius=3.2),
 cordon(8,24,['officer'],6.4,4), cordon(2,6,['police_car'],6.4,1,1.15,offset=1.4),
 cordon(1,2,['water_cannon'],6.4,1,1.35,offset=.75,choices=['tindak_tegas']),
 fume('tear',2,4,3.2,7,layout='cordon',radius=5.4,choices=['tindak_tegas']),
],pull='People',color='#F2B632',square=5,traffic=.45))
S.append(scene('pemogokan_buruh',[
 street(50,150,['person_1','person_2','person_sign','person_4','person_flag'],.7), walk(10,36,speed=.6), flags(3,radius=2.4),
 cordon(4,7,['chain_gate'],4.6,1,.8), cordon(4,8,['barricade'],6,1,.95), cordon(2,5,['aid_truck'],6,1,1.25,offset=1.1),
 fume('soot',2,3,1.2,7,layout='cordon',radius=6),
],pull='Industry',color='#E08A2E',square=5,traffic=.35))
S.append(dict(S[-1],id='disrupsi_otomasi',color='#C77BE0'))
S.append(scene('wabah_penyakit',[
 camp(6,16,['tent_white','tent_white','tent_blue'],3.4), folk(8,30,3.6,4.4,P+['medic']), part('stand',layout='arc',site='camp',models=['ambulance'],least=2,most=4,angle=-90,arc=90,radius=4.9,size=1.1),
 drive(2,5,['ambulance']), zone('pale',.85,.6), walk(4,14,speed=.5,lanes=1,models=['medic']+P,frm=.35), part('stand',layout='queue',models=P,least=6,most=26,rate=.12,isFacing=True),
 cordon(3,6,['chain_gate'],7,1,1,choices=['karantina']),
],pull='People',color='#6FC2C9',square=3,camp=4.6,traffic=.12))
S.append(scene('gagal_panen',[
 zone('dry',1.0,1.0), camp(3,8,['tent_blue','tent_grey'],2.6), folk(8,30,2.9,3.6,P+['person_bag'],.1),
 part('stand',layout='arc',site='camp',models=['aid_truck'],least=1,most=3,angle=-90,arc=80,radius=4.1,size=1.25), drive(1,4,['aid_truck']),
 fume('dust',3,8,1.0,12,layout='scatter',radius=.8),
],pull='Farms',color='#D9A441',square=3,camp=3.6,traffic=.8))
S.append(scene('gelombang_panas',[
 zone('dry',1.0,.85), zone('scorch',.34,.75), fume('fire',6,16,2.8,12,layout='scatter',radius=.42), fume('soot',2,5,1.6,26,layout='scatter',radius=.34),
],pull='Farms',place='field',color='#FF7A2A',traffic=.8))
S.append(scene('banjir_pesisir',[
 zone('tide',1.15,1), part('stand',layout='shore',models=['boat'],least=10,most=26,inner=2,radius=30,size=1.6,rate=.18),
 part('storm',points=95,rate=20,until=.35), houses(5,14,40,['ruin','ruin','frame'],inner=4),
],pull='Coast',place='coast',color='#4C9AD6',square=3,traffic=.3))
quake=[houses(24,60,34,['ruin'],until=.72), houses(24,60,34,['frame','frame','crane'],frm=.3), camp(5,12,['tent_white','tent_blue'],3), folk(6,20,3.3,4,P+['medic']), drive(2,5,['ambulance','aid_truck']),
 fume('dust',4,12,1.8,10,radius=34,until=.45), fume('fire',2,5,2.2,6,radius=34,until=.25)]
S.append(scene('bencana_alam',quake,pull='People',color='#C96B4A',square=3,camp=4,traffic=.4))
S.append(scene('bencana_alam/banjir bandang',[
 zone('flood',.62,1,until=.6), part('stand',layout='scatter',models=['boat'],least=4,most=9,inner=4,radius=22,size=1.6,rate=.18,until=.6),
 part('storm',points=85,rate=18,until=.3), houses(12,34,26,['ruin'],until=.75), houses(12,34,26,['frame','crane'],frm=.45)
],pull='People',color='#4C9AD6',square=3,traffic=.3))
S.append(scene('bencana_alam/letusan gunung',[
 part('peak',radius=.3,lift=.115,least=1,most=1), fume('fire',1,1,7,9,layout='center',lift=4.4,radius=0,until=.5), fume('soot',1,2,7,34,layout='center',radius=0,lift=4.8,until=.8),
 zone('ash',.36,1,'world'), zone('scorch',.7,.9,'world'), zone('pale',.9,.7), fume('dust',2,5,1,16,layout='scatter',radius=.4,until=.6),
],pull='People',place='slope',color='#FF5A2A',traffic=.5))
S.append(scene('bencana_alam/tanah longsor',[
 zone('mud',7,1,'city'), zone('mud',5.5,1,'city',offset=6,angle=-80), zone('mud',4,1,'city',offset=11,angle=-60), part('stand',layout='scatter',models=['rock'],least=8,most=20,inner=.5,radius=9,size=1.1,isLandmark=True), fume('dust',2,5,1.8,12,layout='scatter',inner=2,radius=12,until=.4),
 houses(9,24,24,['ruin'],until=.75), houses(9,24,24,['frame','crane'],frm=.45), camp(3,7,['tent_white','tent_blue'],2.4), folk(4,12,2.7,3.4,P+['medic']), drive(1,4,['ambulance','aid_truck']),
],pull='People',place='slope',color='#A8784A',square=5,camp=3.4,traffic=.5))
S.append(scene('krisis_energi',[ zone('night',.9,1.0) ],pull='People',color='#5B6BD6',traffic=.4))
slump=[ houses(16,44,24,['frame','crane','frame']), houses(20,60,9,['shut'],size=1.0,inner=.6), zone('pale',.6,.5), part('stand',layout='queue',models=P,least=14,most=46,rate=.08,isFacing=True), street(6,24,P,.06), ]
S.append(scene('resesi',slump,pull='Industry',color='#8D97A8',square=3,traffic=.35))
S.append(dict(S[-1],id='gelembung_utang')); S.append(dict(S[-1],id='krisis_utang',traffic=.25))
S.append(scene('insiden_perbatasan',[
 part('fight',angle=90,least=14,most=34,inner=1.6,radius=5,rate=0,speed=0), flags(2,'own',radius=4), cordon(6,8,['sandbag'],1.8,1,.8), zone('bare',6,.35,'city'),
],place='border',color='#E0533D',square=5))
S.append(scene('konvoi_diblokade',[ part('fleet',least=3,most=5,points=24) ],place='coast',pull='Coast',color='#E0533D'))
S.append(scene('pengungsi',[ part('trek',models=P+['person_bag','person_child','person_bag'],least=6,most=22,speed=.75) ],color='#C9B78E'))
S.append(scene('UnpaidArmy',[
 walk(24,80,speed=-.8,lanes=2,models=['soldier','person_bag','soldier']), camp(6,16,['tent_grey'],3.2), folk(8,26,3.4,4.3,['soldier']),
 part('stand',layout='center',site='camp',models=['flag'],least=1,most=1,offset=4.2,angle=90,size=2,points=9,side='own',isLandmark=True), street(6,30,['soldier'],.12),
],color='#9A9A55',square=3,camp=4.4,traffic=.8))
rebel=['rebel','person_flag','person_0','person_2','person_sign','person_3','rebel','person_5','person_1','rebel']
S.append(scene('RestlessRegions',[
 street(80,220,rebel), walk(24,70,models=rebel), flags(6,radius=3,points=10), cordon(6,18,['officer'],6.4,3), cordon(2,5,['police_car'],6.4,1,1.15,offset=1.3),
 fume('soot',1,3,1.2,8,radius=7),
],pull='Separatism',color='#E0533D',square=5,traffic=.45))
S.append(scene('Breaking',[
 street(80,210,rebel,1.4), walk(20,60,models=rebel), flags(7,radius=3,points=10), cordon(6,8,['barricade'],5.2,1,.95), cordon(4,8,['barricade'],8.5,1,.95),
 fume('fire',3,8,2.2,5,layout='cordon',radius=5.2), houses(12,34,16,['ruin'],inner=1.5), fume('fire',3,7,2,7,radius=16,inner=1.5), fume('soot',2,4,1.6,15,radius=16,inner=1.5), zone('scorch',9.0,.45,'city'),
],pull='Separatism',color='#FF4A2A',square=5,traffic=.15))
S.append(scene('wilayah_pemberontak',[
 street(40,110,['rebel','rebel','person_flag','person_0'],.5), flags(8,'foe',radius=3.4,points=14,size=2.4), cordon(5,8,['sandbag','barricade'],6,1,.95), cordon(5,14,['rebel'],6,2,offset=-.8),
 houses(5,14,18,['ruin'],inner=2), fume('soot',2,3,1.2,16,radius=18,inner=2), drive(1,3,['aid_truck']),
],pull='Separatism',color='#FF4A2A',square=5,traffic=.3))
S.append(scene('perang_ibu_kota',[
 part('fight',angle=65,least=40,most=95,inner=.9,radius=9,rate=11,speed=.6),
 cordon(5,8,['barricade','sandbag'],2.2,1,.95), cordon(5,8,['sandbag','barricade'],5,1,.95),
 part('stand',layout='arc',models=['flag'],side='own',least=2,most=3,angle=-115,arc=80,radius=7,points=14,size=2.4,isLandmark=True), part('stand',layout='arc',models=['flag'],side='foe',least=2,most=3,angle=65,arc=80,radius=7,points=14,size=2.4,isLandmark=True),
 houses(30,80,15,['ruin']), fume('fire',5,12,2.4,7,radius=15), fume('soot',3,6,1.8,20,radius=15), zone('scorch',11.0,.7,'city'),
],color='#FF3A24',square=5,traffic=.05))
C=dict(
 scale=dict(headPoints=3.9,headMin=.014,headMax=.024,squareStep=1.35,peopleFadeFrom=5.5,peopleFadeTo=8.0,landmarkFadeFrom=12,landmarkFadeTo=17,pulseFrom=11,pulsePoints=26,refugeeCrowd=30),
 budget=dict(scenesMobile=3,scenesDesktop=5,peopleMobile=420,peopleDesktop=640,particlesMobile=420,particlesDesktop=900,pulses=10,zones=8,reach=1.15,ownBonus=.5),
 pace=dict(idle=.45,restSeconds=1.2,growSeconds=5,fadeSeconds=4,pulseSeconds=2.4,particleDensity=1),
 ground=dict(night=.82,blockUnits=.16,blockSeconds=9,crackPoints=9,edge=.3),
 scenes=S)
open('/home/user/grandstrategy/unity/Assets/Resources/Map/crisis_stage.json','w').write(json.dumps(C,indent=2,ensure_ascii=False)+'\n')

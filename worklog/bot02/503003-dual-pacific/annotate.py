#!/usr/bin/env python3
"""Bot02 A 503003：讀原操作帶，只改 3 個字卡欄；輸出同目錄兩附件。"""
import sys,json,csv,re,collections,itertools
from pathlib import Path
src,dst=map(Path,sys.argv[1:3])
assert src.resolve()!=dst.resolve()
lines=src.read_text(encoding='utf8').splitlines(keepends=True)
o=list(map(json.loads,lines))
h,e=o[0],o[-1]; N=len(o)-2
assert h['hero']==3 and h['seed']==503003 and h['data']=='8f495a4803c97ec0fa1136b9' and h['commit']=='e63c7e7437531c3182a439eb2e4a905b3454ca9c'
assert e['t']=='end' and e['ops']==N and N>=82933 and o[82933]['rs']=='d7b328656ea209e6'
assert o[N]['rs']==e['rs'] and o[N]['fs']==e['fs']
# 海搜發起步 → 同帶首次持有旗變化 (第三步後)。若延長路線，額外結果須核實。
items=dict(zip([12175,12397,17224,19503,22206,24306,28641,29612,31932,33314,33526,44036,46968,47470,51611,51839,60185,61637,62525,65565,66867,67890,72089,72578,78716,79451],
 [106,102,149,95,21,54,62,43,86,201,84,154,69,74,148,32,50,150,71,126,151,80,30,76,152,63]))
for i in range(82934,N+1):
 if o[i].get('act')=='OpenExplore':
  assert 153 not in items.values(), '請重新核對終段海搜'
  items[i]=153
segments="""3 標題開局 選李華梅，確認初始資金四萬
916 杭州至京城 先買#142，留作印度酒館贈禮
2867 東亞往南洋 轉運貨品，赴麻六甲
3887 印度初訪 贈出#142，先辦後半程的酒館條件
5509 巴斯拉折返 取#167並裝妥#114，準備遠航
8606 非洲繞角 沿岸補給到聖喬治，收人並買#165
10070 馬德拉至里斯本 先投資再趕入港，收#83和#125
10380 塞維亞至休達 招查理、取#124，先占休達份額
11150 熱那亞 補齊#136，準備遺跡線
11849 地中海東航 開兩件海上寶物的線索
12528 地中海尋寶 依次搜#106、#102換取周轉空間
14692 埃及與亞得里亞海 走訪沿岸，推進至#175
16799 伊斯坦堡與休達 取#182，合成地中海地圖
17228 地中海第一證 手航到圖示附近，搜#149
20722 大西洋北上 整備北海線索和遠行資金
23154 西非折返 搜#21，準備遠洋補給
25542 北海整備 搜#54，帶#172向西出發
29362 橫越大西洋 先取#62並逐港壓低對方份額
30528 新大陸清港 集中處理埃斯康特最後據點
34680 韋拉克路斯 取得西岸線索，整備下一段
34963 哈瓦那公會 交涉取得遺跡入口
35872 幽靈船 出海接戰，沿目標轉舵至勝負確定
36010 哈瓦那遺跡 回港推進公會及遺跡，取得#180
39232 南美西岸 安排地方艦隊，繞行喀勞拿#187
42407 返回東岸 把刀鞘和小刀合成#161地圖
44040 新大陸第二證 循圖尋找#154
47474 重返北海 蒐集#69與#74，準備公會任務
50338 北海收尾 解決勢力門檻，取得#181並合圖
51615 北海第三證 沿北岸出海搜#148
54516 北歐往西非 裝齊三項委託貨，南下建立份額
55276 聖喬治 交貨開遺跡，取得上半石板#176
60189 南部非洲 壓低敵方份額，途中取#50
61312 非洲合圖 收下#183並合成#157地圖
61641 非洲第四證 航至搜索區取#150
62529 紅海轉運 取#71，準備印度洋資金
65569 印度洋爭首 以投資壓低差距，取得#126
65679 巴斯拉 取得#184，準備返回印度
66399 卡利亥特 用早期贈禮前置取得#177，合圖
66871 印度洋第五證 搜得#151再向東
69564 南洋尋鯊 開啟魚翅線，整備出海
71020 鯊魚遭遇 轉舵保持距離，勝後選飼養
73467 泗水 送交幼鯊，買一箱魚翅
73783 麻六甲 交魚翅，進城門拿#178
76459 香料群島 壓低庫恩份額，確認解散後收線索
76798 麻六甲接引 進港取得關島方向
77635 關島 村內對話取得#185
78216 南洋合圖 返港取得#159
78720 東南亞第六證 依圖搜#152
79645 日本近海 搜#63，到大阪變現
80008 泉州 補足本港份額，推進東亞排名
80324 澳門 依序走訪酒館、碼頭、總督府，投資滿額
81154 大阪回訪 推進大阪線索和遺跡
82333 科爾夫 進村取得#179
82933 返杭州 由北邊水路返航，準備東亞合圖"""
seg=[(int(n),phase,goal) for n,phase,goal in (z.split(' ',2) for z in segments.splitlines())]
if N>82933:
 if 153 in items.values():
  last=next(i for i,v in items.items() if v==153)
  seg.append((min(last+4,N),'東亞第七證','杭州合圖，按圖搜索#153'))
 if seg[-1][0]<N:seg.append((N,'杭州終段','返杭州推進結局，直到標題畫面'))
menus={'SelectTavernMenu':'喝一杯 請喝酒 招募水手 確定計劃 離開酒館','SelectInnMenu':'住一晚 - 離開旅館','SelectGuildMenu':'購買寶物 出售寶物 交涉文書 接委託 - 離開公會','SelectTradeMenu':'交易 商業投資 - 離開交易所','SelectPierMenu':'出港 船塢 - 離開碼頭','SelectDepartMenu':'手動出海','SelectDockMenu':'交換船舶 任命艦長 變更隊列 組成地方艦隊 - - 取消','SelectShipyardMenu':'購買船舶 賣出船舶 修理 改造 船塢 離開造船廠','SelectShipyardBuyMenu':'標準船體 - 取消'}
choice={'TitleView':{1:'新遊戲'},'ScenarioSelectView':{3:'李華梅'},'PlayerStatusView':{0:'確認開局'},'PalaceMenu':{0:'簽合約',1:'軍事投資',7:'離開官署'},'PlanMenu':{8:'散播壞話'},'LetterMenu':{3:'停戰',4:'宣戰',6:'取消文書'},'VillageMenu':{0:'村落補給',1:'村落住宿',4:'村落出港'},'InfoMenu':{0:'海員',5:'持有品',7:'退出資訊'},'PlazaMenu':{7:'離開廣場'},'SeaChoiceMenu':{0:'飼養幼鯊'}}
name=dict(zip('SelectForceView SelectTownView EventChoiceMenu GuildRequestMenu RequestInfoView ProxyOrderMenu'.split(),'勢力 港口 劇情 公會委託 委託詳情 地方艦隊指令'.split()))
simple=dict(zip('AdvanceDialog OpenRouteMap CloseRouteMapTownInfo CloseRouteMapForceInfo CloseRouteMap OpenDeck ConfirmItemInfo CancelItemSelect ConfirmTrade CancelTextPad ConfirmRemodel ConfirmDockReorder OpenDockCrewAlloc ConfirmCrewAlloc ConfirmDockShipSwap OpenFigureheadSelect OpenInfo ConfirmShipName LeaveFacility'.split(),'推進對話 開航線圖 關港口資訊 關勢力資訊 關航線圖 開甲板 確認寶物資料 退出寶物清單 確認交易 取消輸入 確定改造 確定隊列 分配水手 確定水手分配 確定換船 選雕像 開資訊 確認船名 離開設施'.split()))
fac='廣場 交易所 造船廠 碼頭 酒館 同業公會 王宮 總督府 旅館 遺跡 教堂 城門'.split()
def caption(x,sc,t):
 a=x.get('act');b=x.get('args',{});j=b.get('Index');i=x['n']
 if x['k']=='d':return '關閉訊息'
 if x['k']=='y':return '答是' if x['yes'] else '答否'
 if x['k']=='c':return '推進鏡頭'
 if a in simple:return simple[a]
 if a=='ChooseMenuItem':
  if sc in choice and j in choice[sc]:return choice[sc][j]
  return name.get(sc,sc)+'選第'+str(j+1)+'項'
 if a in menus:
  label=menus[a].split()[j]; assert label!='-',x;return label
 if a=='EnterFacility':return '進'+fac[b['FacilityId']]
 if a=='SailStep':
  assert set(b)=={'Ticks'} and b['Ticks']==1
  return ('海戰' if 'Battle' in sc else '海上')+('續行1刻' if x['tick']>t else '推進畫面')
 if a=='HoldControls':return {-4:'按住左轉帆',4:'按住右轉帆',0:'鬆開轉帆鍵'}[b['SailDelta']]
 if a=='AdjustSailAngle':return ('左' if b['Delta']<0 else '右')+'轉帆'+str(b['Ticks'])+'刻'
 if a=='SteerWheel':return '點舵輪({Dx:+},{Dy:+})'.format(**b)
 if a=='ToggleHalfSail':return '半帆' if b['Enabled'] else '全帆'
 if a=='ToggleAnchor':return '下錨' if b['Anchored'] else '起錨'
 if a=='OpenExplore':return '開探索，找#'+str(items[i])
 if a=='DeckOp':return {0:'點甲板格'+str(b.get('Arg')),1:'切換配置',2:'選未配置',6:'確定配置'}[b['Kind']]
 if a=='PanelOp':return {0:'點選編號',2:'關閉面板',3:'切換分頁',10:'開裝備欄',11:'卸下',13:'使用'}[b['Kind']]+(str(b['Arg']) if b['Kind'] in (0,3,10) else '')
 if a=='RemodelAction':
  v=b['ControlId'];return '改造：'+('帆型' if 60<=v<=62 else '頂帆' if 63<=v<=65 else '斜帆' if 66<=v<=68 else '艙位')+str(v)
 if a in ('DockReorderOp','DockShipSwapOp'):return {'fleet_to_reserve':'移出隊列','reserve_to_fleet':'編入隊列','fleet_to_dock':'寄放船塢','dock_to_fleet':'領回入隊'}[b['Op']]+str(b['Slot']+1)+'號位'
 if a=='MoveCargoToSell':return '賣第%d船第%d格'%(b['ShipSlot']+1,b['CargoSlot']+1)
 if a=='AdjustCrewAlloc':return '第%d船配%d人'%(b['ShipSlot']+1,b['Count'])
 for act,key,label in (('PickRouteMapOverlap','Index','重疊選項'),('SelectShipSlot','SelectedIndex','船舶清單'),('BuySpecialty','OfferRow','買商品'),('SelectShip','ShipSlot','切到船位')):
  if a==act:return label+'第%d項'%(b[key]+1)
 return {'OpenRouteMapTownInfo':'看港口T{TownId}','SelectRouteMapForce':'看勢力F{ForceId}','SwitchRouteMapArea':'切換海域{AreaId}','SelectItemSlot':'選寶物#{ItemId}','SelectPerson':'選海員P{PersonId}','SelectProxyTown':'指定地方艦隊港口T{TownId}','CommercialInvest':'填入{Amount}金' }[a].format(**b)

pat=re.compile(r'("(phase|goal|doing)":)("(?:[^"\\]|\\.)*")')
screens=['']
j=0
for i in range(1,N+1):
 x=o[i];prev=o[i-1]
 assert x['n']==i and x['ok'] and x.get('phase')!='推骰' and x.get('act')!='SelectAutoSailTarget'
 sc=re.search(r'\|p[^/]+/([^|]+)',prev.get('fs',h['fs0']))[1];screens.append(sc)
 if i>seg[j][0]:j+=1
 _,phase,goal=seg[j]
 doing=caption(x,sc,prev.get('tick',0))
 vals={'phase':phase,'goal':'目標：'+goal,'doing':doing}
 lines[i],count=pat.subn(lambda m:m[1]+json.dumps(vals[m[2]],ensure_ascii=False),lines[i]);assert count==3
 x.update(vals);assert json.loads(lines[i])==x
dst.write_text(''.join(lines),encoding='utf8')
print('字卡 OK',N,e['rs'],dst)

# Only the audited 84159-op finish. Exclude fresh inputs from this ledger.
assert N==84159 and e['rs']=='6d8f28fcd84d38bd' and o[N]['tick']==93015
groups=collections.defaultdict(list);plaza=[];letters=plans=0
for i,x in enumerate(o[1:-1],1):
 a=x.get('act');b=x.get('args',{});j=b.get('Index');sc=screens[i];t=o[i-1].get('tick',0)
 if a=='SelectTavernMenu' and j in (0,1):
  r=i+1
  while o[r]['k'] in ('d','y','c') or o[r].get('act')=='AdvanceDialog':r+=1
  assert all(z['tick']==t for z in o[i:r])
  groups[('SelectTavernMenu(0)','tavern_info','喝一杯打聽消息（跨港合併，無論是否問到）') if j==0 else ('SelectTavernMenu(1)','tavern_treat','請酒爭取勢力（保守合併所有海域）')].append(i)
 if a=='OpenExplore':
  assert o[i+1]['yes'] and all(z['tick']==t for z in o[i:i+5]) and o[i+3]['rs']!=o[i+2]['rs']
  groups[('OpenExplore','proofs','循圖取得七海域霸者之證') if 148<=items[i]<=154 else ('OpenExplore','treasures','搜索不重複的寶物（非證物；整局合併備查）')].append(i)
 if a=='EnterFacility' and b['FacilityId']==0:plaza.append(i)
 if sc=='PlazaMenu':assert x['k']=='d' or a=='LeaveFacility' or (a=='ChooseMenuItem' and j==7)
 if a=='ChooseMenuItem' and sc=='PlanMenu' and j==8:
  assert o[i+6]['tick']>t
  plans+=1
 if a=='ChooseMenuItem' and sc=='LetterMenu' and j in (3,4):
  assert o[i+4]['tick']>t
  letters+=1
assert len(items)==len(set(items.values()))==27
with dst.with_name('a_compliance.csv').open('w',encoding='utf8',newline='') as f:
 w=csv.writer(f,lineterminator='\n')
 w.writerow('action purpose_id purpose first_op last_op count op_ids'.split())
 for key,ids in groups.items():
  assert len(ids)<=20
  w.writerow([*key,ids[0],ids[-1],len(ids),' '.join(map(str,ids))])
print('計次',[(k[1],len(v)) for k,v in groups.items()],'廣場',plaza,plans,letters)
names={'P1': '赫德拉姆·約阿其姆·柏格斯統', 'P7': '傑拿斯·帕沙', 'P13': '希恩·楊', 'P14': '詹姆·傑克·魯德韋', 'P15': '行久·玄丞·白木', 'P16': '鐵禮列·滕尼', 'P18': '安傑洛·普契尼', 'P19': '格爾哈特·阿迪肯', 'P20': '阿爾·菲利德·西恩', 'P22': '科魯羅·西奈特', 'P23': '費南德·迪阿斯', 'P24': '易安·杜可夫', 'P25': '塞維·達·漢', 'P26': '曼努埃爾·阿爾米達', 'T54': '杭州', 'T55': '泉州', 'T57': '京城', 'T65': '委拉克路斯', 'T66': '美利達', 'F3': '李家', 'F12': '埃斯皮諾沙商會', 'F13': '伍丁商會', 'F17': '來島家', '#21': '萊姆的滴汁', '#27': '殘月彎刀', '#30': '勇氣寶劍', '#32': '蕩寇雙刃劍', '#43': '托拉洛克的小刀', '#50': '犰狳的鐵皮', '#54': '精靈服裝', '#62': '圖拉戰士的頭盔', '#63': '忍者的黑裝束', '#69': '艾提拉套裝', '#71': '撒拉丁的銀鎧', '#74': '魔法的皮手套', '#76': '天河星圖', '#80': '世界奇聞集', '#83': '洛克的駕船指南書', '#84': '天佑的手鐲', '#86': '戰士們的小鵝笛', '#95': '射穿魔鬼的箭', '#101': '醫學典範', '#102': '赫斯提亞的鍋', '#105': '講究的長統鞋', '#106': '格列高利斯的皇冠', '#111': '漢尼拔戰記', '#113': '維薩斯的天秤', '#114': '大鷲像', '#124': '羅盤', '#125': '六分儀', '#126': '阿里斯塔克斯望遠鏡', '#128': '彩虹色的玻璃珠', '#136': '彩色玻璃小花', '#142': '黑琉璃碗', '#148': '狩獵神烏爾的弓箭', '#149': '肯畢西斯的王冠', '#150': '阿克斯姆王的金印', '#151': '吠陀本集', '#152': '庫德里的永久護符', '#153': '秦始皇的長信宮燈', '#154': '水晶頭蓋骨', '#156': '庫雷歐布羅的布地圖', '#162': '去環狀石柱遺跡的地圖', '#164': '去岩窟村莊的地圖', '#165': '撒哈拉大沙漠地圖', '#167': '穆嘎兒帝國地圖', '#168': '去古代寺院的地圖', '#171': '去金閣寺的地圖', '#172': '去古代城市遺跡的地圖', '#201': '紅鶴羽毛鞋'}
views=dict(zip('TitleView EventBackView ItemSelectView PierMenu TownSceneView OceanSceneView EquipItemListView NavalBattleView VillageMenu DepartMenu DeckPersonnelView TradingView'.split(),'標題 劇情對話 寶物清單 碼頭 城鎮 海上 持有品 海戰 村落 出港選單 甲板人員 交易畫面'.split()))
def time(n):
 t=o[n].get('tick',0)
 return 'D%d+%02d'%divmod(t,48)
def view(n):
 fs=o[n].get('fs',h['fs0']);sc=re.search(r'\|p[^/]+/([^|]+)',fs)[1]
 ans=views.get(sc,sc)
 if sc in ['OceanSceneView','NavalBattleView'] and '|h' in fs: ans+='（對照船向'+fs.split('|h')[1].split('|')[0]+'、帆角'+fs.split('|sa')[1].split('|')[0]+'）'
 return ans
def label(i):
 x=o[i];a=x.get('act');b=x.get('args',{});sc=screens[i];s=x['doing']
 if a=='PanelOp' and b['Kind']==0 and sc!='CabinRecommendView':
  key=('#' if sc=='EquipItemListView' else 'P')+str(b['Arg'])
  return '選'+names[key]+'('+key+')'
 if a=='PanelOp' and b['Kind']==0:return '推薦人選第%d項'%(b['Arg']+1)
 if a=='SailStep' and s.endswith('續行1刻'):return '航' if sc=='OceanSceneView' else '戰'
 if a=='AdvanceDialog':return '續'
 if x['k']=='d':return '關'
 if a=='SteerWheel':return s[1:2]+s[3:]
 if a=='HoldControls':return {4:'按住帆右',-4:'按住帆左',0:'鬆帆鍵'}[b['SailDelta']]
 if a=='AdjustSailAngle':return '帆左一刻' if b['Delta']<0 else '帆右一刻'
 if a in ('OpenExplore','SelectPerson','OpenRouteMapTownInfo','SelectProxyTown','SelectRouteMapForce','SelectItemSlot'):
  k=re.search(r'([PTF#]\d+)$',s)
  if k and k[1] in names:s+='（'+names[k[1]]+'）'
 return s
md=['# 李華梅 A｜人手操作表','',
'**指定種子、AI 預先規劃**。原版開局設定，種子 503003，遊戲版 e63c7e7，從標題選新遊戲。只適用於此組設定。全程手航，不要求查看記憶體或亂數。','',
'## 操作讀法','',
'- 前綴數字為操作帶起始步號；×k 連續做 k 次。每段展開「逐步按法」照順序操作；里程的 D日+刻由開局算起，一日 48 刻。只用按鍵次數、海上時間與畫面核對，數字角度是額外的重播對照，不是要等隱藏條件。','- **航／戰**：海上／海戰維持現有操作一刻；寫「航×12」就是維持 12 刻。**舵(x,y)**：相對舵輪中心點一下，右、下為正。**按住帆左／右**直到鬆鍵或改向，中間繼續照表推進。單寫「帆左一刻」則只按一刻。','- **續**按下一句，**關**關訊息。遇問答按表答是或否，選第 k 項從第一列數起。選船、選貨均從第一項起算。甲板格和改造位後的數字保留帶內實際控制編號，不要把編號當點擊次數。# 是寶物，P 是海員，T 是港口，F 是勢力。','- 每段停在指定畫面核對時間和現金，再接下一段；這不是讀檔點。最後按完片尾回到標題就停。','','## 同帶零刻檢核','',
'喝一杯及請酒各看發起選項，從點選至問答／關訊息結束檢查沒有推刻。各自合計全程，不因換港重算。海搜 27 次全部不同物件：按探索、答是、推進對話，到發起後第 3 步取得物品。七證與 20 件非證物分列備查，不是空搜刷人。無專門推骰段。','',
'廣場進入步號：'+ '、'.join(map(str,plaza))+'。廣場選單僅離開，沒有領獎。散播壞話 %d 次、停戰／宣戰文書 %d 次全都有推刻，不算零刻。必要對話、正常單次購售及船塢調整不重複計入。'%(plans,letters),'',
'## 七證索引','','| 海域 | 物品 | 點探索 | 首次持有 | 時間 |','|---|---|---:|---:|---|']
for i,v in items.items():
 if 148<=v<=154:md.append('| %s | #%d %s | %d | %d | %s |'%('北海 地中海 非洲 印度洋 東南亞 東亞 新大陸'.split()[v-148],v,names['#'+str(v)],i,i+3,time(i+3)))
md+=['','## 實際按法','']
start=1
for k,(end,phase,goal) in enumerate(seg,1):
 md+=['### %02d %s｜%d–%d'%(k,phase,start,end),'',time(start-1)+' 看到'+view(start-1)+' → '+goal+' → '+time(end)+' 見'+view(end)+'時停。此步後 '+format(o[end]['gold'],',')+' 金。','','<details><summary>逐步按法（連續相同操作已合併）</summary>','']
 line=[]
 for action,g in itertools.groupby(range(start,end+1),key=label):
  ns=list(g)
  z=str(ns[0])+' '+action+('×'+str(len(ns)) if len(ns)>1 else '')
  line.append(z)
  if len(line)==6:md.append('- '+' → '.join(line));line=[]
 if line:md.append('- '+' → '.join(line))
 md+=['','</details>','']
 start=end+1
assert start==N+1
dst.with_name('a_steps.md').write_text('\n'.join(md),encoding='utf8')
print('步表',len(md))


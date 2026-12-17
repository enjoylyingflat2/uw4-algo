# R71 未來正式帶：一個最小前綴驗證，先測格式／載入／逐步簽章
 
**決策 B。只交可執行的設計；本輪沒有開遊戲、重播、產帶、改 Core 或動 canonical。** R71/R72 研究已重現 t52852、n14164033、末規則簽059b3fe65db87269、七證/E54/E56/首Title，但本來就是 --notape。未達千日（差4853刻），亦無新制正式帶。依 [現行 main README](https://github.com/enjoylyingflat2/uw4-algo/blob/main/README.md) 的 12/16 pin，新的 sample、之後正式交件都只能用 **乾淨 f65a9713691fa784f2ab7332ec59044dd190a08a**、資料8f495a4803c97ec0fa1136b9；[SUBMISSION](https://github.com/enjoylyingflat2/uw4-algo/blob/main/docs/SUBMISSION.md) 裡示意 e63 不覆蓋新版 pin。某舊 e63 本地工作樹是21個 tracked 變更的 f65 overlay，雖資料指紋同，不能拿它驗任何版本的帶；有 clean e63 也只作舊樣本背景。不要改帶頭換版。
 
## 已有實證，哪些不算 R71 正式驗收
 
| 材料 | 真資料 | 能證／不能證 |
|---|---|---|
| e63 6,651 CLI 既存試帶 | 6,653實體行（頭/尾＋6651 op）、1,731,566 B；原報 matched=6651、end_ok=True、first_diff=none、rs=3e0a7437d3d61698；本地歷史 CLI 19.3s，另一席同樣本46.6s；未量峰值 | 頭/操作/末雙簽鏈可被工具接受。實末停海面 t434/D9，**不是七證**。舊報告與現工作樹是不同證物。 |
| [BOT02 e63 340,734 前綴](https://github.com/enjoylyingflat2/uw4-algo/blob/5cad1bec/worklog/bot02/503003-b-opening/headless_replay.txt) | 340,734/340,734、end_ok=True、first_diff=none、rs=b05eef641f0dd9c1、CLI自報4331.6秒；正帶340,736行、111,998,402 B，兩個原網分段 gzip 合2,432,549 B、無RSS | 真正中量成功重播，但僅 t446／0證／街道，未量全局、亦非 f65。 |
| [BOT02 319,879／506,546 行的資源量尺](https://github.com/enjoylyingflat2/uw4-algo/blob/5cad1bec/worklog/bot02/reset/r3/replay-budget.md) | 原文約115.35/186.05 MB、gzip約5.40/8.59 MB；只量檔，不是340k之驗收 | 線性估 R71 原文約5.11–5.20 GB、gzip約239–240 MB，非真量。用6651量尺會約3.69 GB，足見簽章/敘述/動作類型會改每筆量。 |
 
真正的兩個技術關：`TapeFile.Load` 以 `File.ReadLines` 讀但**把反序列化每筆留在 List**，不是有界記憶體重播；`HeadlessVideo.Replay` 的 `TrialDriver` 預設每步重新算 RuleSig（全世界JSON＋事件）及 FlowSig，連合法推骰段帶內簽章略去中間，CLI 仍逐步計算。舊19.3秒樣本線性外推約11.4h、340k按原僅總時間約50h；不同版、硬體、內容差，皆非預測亦非資源承諾。CLI 秒數從資料載入後、Load已解壓文字檔前開始，包含讀入/反序列化＋逐步重播，不含 gzip解壓、程序啟動或編譯；本樣本外部 wall 另量。現存本輪 f65 CLI 源是驗收準則；對照 [f65 Program](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Program.cs)、[TapeFile](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/VideoTape.cs) 和 [TrialDriver](https://github.com/enjoylyingflat2/uw4-game/blob/f65a9713691fa784f2ab7332ec59044dd190a08a/src/Uw4.Bot/Video/TrialDriver.cs)。
 
## 授權後的唯一測試：正常 f65 503003 開局到一個已安定的推骰邊界
 
1. **新建隔離 ALGO sample adapter（不改 Game/Core、R71 canonical 與 launch）**。現 `Program.cs` 明確只准 `r2 --notape`、`R2Options.Research` sign=false；不能刪旗直接跑，用普通 `video-tape --hero` 又會啟內建策略，皆非 R71。取已固定的 R71 複本，十旗同值。加入明確 `sample-r71-prefix` 入口：`new TapeSession(data,503003,output,sourceLabel,fullF65Commit,signEveryStep:true)`，用 `MainCampaign.ExecuteSeg1A` 前段原 `Phase/Goal`、`StartHuameiFromTitle`、`R6Open.Cash(ts,94,160000)`。原例程**只新增可空的成功停止 hook**，位於普通廣場店主對話全部取消/讀完後、尚未開始下一個真玩家輸入之前；canonical 不接 hook。目標首個 n≥32768 且仍在杭州 T54、t0、原生 PlazaMenu、沒有待答／待續事件。核這個 hook 沒改任何正常輸入或倍率、沒動種子、沒有 `ReplayPrefix`／直接寫狀態／載舊檔。這段包含標題、事件與高密度合法普通店主輸入，是14M帶的主要資源型態，不聲稱覆蓋中後場海戰/結局。如果 n33024 前沒有穩定邊界，整個 sample 判未完成，不補動作。成功需顯式 `Finish("PREFIX_NOT_FINISH")`＋close 真自產 (end.rs/fs, ops, days)；現 `R54Stop` 或 Dispose 不會替你補尾。全簽避免先把稀疏規則混進驗收。樣本 cap 33024 op／16MiB 原文／試錄5分鐘／重播15分鐘；超就停與保留下次核查所需的度量，不能跑14M。
2. **靜態驗收後只重播此小檔**。若已用同版乾淨 source 預編，直接以同 DLL 測量不把 build 誤算成重播；正式送件還需照 SUBMISSION gzip 解回到新可寫區再驗。下列是已知入口的最小量測命令；不要在本輪執行：
 
```bash
set -eu
test "$(git -C "$game" rev-parse HEAD)" = f65a9713691fa784f2ab7332ec59044dd190a08a
test -z "$(git -C "$game" status --porcelain --untracked-files=no)"
test -x "$dotnet"
test -f "$game/src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll"
python3 - "$dotnet" "$game" "$prefix" <<'PY'
import json, os, pathlib, resource, subprocess, sys, time
dotnet, game, tape = sys.argv[1:]
g, t = pathlib.Path(game).resolve(), pathlib.Path(tape).resolve()
assert 0 < t.stat().st_size <= 16*1024*1024
out = t.with_suffix(".selfreplay.txt")
stdout = t.with_suffix(".cli.txt")
assert not out.exists() and not stdout.exists()
with t.open(encoding="utf-8") as f:
    h = json.loads(next(f)); n=0; last=None; end=None
    assert h["t"]=="head" and h["format"]=="uw4-video-tape/1"
    assert h["hero"]==3 and h["seed"]==h["botSeed"]==503003
    assert h["commit"]=="f65a9713691fa784f2ab7332ec59044dd190a08a"
    assert h["data"]=="8f495a4803c97ec0fa1136b9" and h["rs0"] and h["fs0"]
    for line in f:
        x=json.loads(line)
        if x["t"]=="end":
            assert x["stop"]=="PREFIX_NOT_FINISH" and x["ops"]==n and x["days"]==0
            assert 32768<=n<=33024 and last is not None
            assert x["rs"]==last["rs"] and x["fs"]==last["fs"]
            assert next(f,None) is None
            end=x
            break
        n+=1
        assert x["t"]=="op" and x["n"]==n and x["k"] in ("a","y","d","c")
        assert all(isinstance(x.get(k),str) and x[k] for k in ("rs","fs","phase","goal","doing"))
        last=x
    assert end is not None
cmd=[str(pathlib.Path(dotnet).resolve()),str(g/"src/Uw4.Bot/bin/Release/net10.0/Uw4.Bot.dll"),"video-tape","--replay",str(t)]
env=dict(os.environ, DOTNET_ROOT=str(pathlib.Path(dotnet).resolve().parent))
start=time.monotonic()
with stdout.open("xb") as w:
    try:
        r=subprocess.run(cmd,cwd=g,env=env,stdout=w,stderr=subprocess.STDOUT,timeout=900)
        rc=r.returncode
    except subprocess.TimeoutExpired:
        rc=124
print({"ops":n,"bytes":t.stat().st_size,"wall_s":round(time.monotonic()-start,2),
       "peak_child_rss_kib":resource.getrusage(resource.RUSAGE_CHILDREN).ru_maxrss,"rc":rc})
assert rc==0 and out.is_file()
ss=dict(line.rstrip("\n").split("=",1) for line in out.read_text().splitlines() if "=" in line)
assert ss["total"]==ss["matched"]==str(n) and ss["first_diff"].strip()=="none"
assert ss["end_ok"]=="True" and ss["end_rule"]==end["rs"] and ss["end_flow"]==end["fs"]
PY
```
 
此命令之前另由原 runbook 逐旗與重算 hero3 DataFingerprint 核本地被讀的資料（只校 tape header 字串不足）及驗源 diff/動作組成；確認實際 seed、真第一次到街道、終止時無待續畫面。之後保留源commit／樣本SHA／當次CPU及磁碟餘量／費時與峰RSS／CLI原報。若沒有 GNU time，用上面 Linux Python 子進程RSS，不需要裝新套件。**首差0** 是初始 rs0/fs0 不同；後首差是第一筆 K/接受或已記簽章有差；即使首差後 CLI 仍處理全卷，matched 不是連續相符前綴。CLI不單獨保證頭/尾完整、每個 n、證件和版本，故本段明確驗獨立欄。樣本通過只能說這個 f65 正常前綴能產能重播，非完賽。
 
## 如何分出瓶頸，何時拒絕大帶
 
- **格式/合法輸入**：帽內樣本先過上述結構和 pin 的獨立檢查；CLI in-process metadata 或 acceptance 出現偏差，止在首差點，不能用縮寫/抹簽修。105循環、後半航／案件仍未由此一短樣本覆蓋。
- **檔量**：以實際 UTF-8 bytes／op（另可 gzip 同一小檔量樣本率）外推，算全帶原文持久盤、gzip、正式解回第二份及安全餘裕；不能用 gzip 大小代替解壓，也不拿臨時盤當持久。未知不核准。
- **載入 vs 簽章**：僅在上述成功且需要定位時，以同一小檔的一個獨立 load-only console（參考現成同版 `Uw4.Bot`，僅調 `TapeFile.Load(path)`＋`GC.GetTotalMemory(true)`、用 `GC.KeepAlive(tape)` 保留；不建 `GameSession`）量同樣 wall/RSS，報清宣告是診斷非正式驗收。與官方 replay 的時間/RSS 作方向性比較：parse 峰大是常駐List/JSON，兩者 Parse相若但 replay時間大是逐筆執行+簽；差額不是純簽章基準。單一小樣本不能驗線性；不為擬合臨時產中型或14M卷。若硬性峰值／時計超標，交原錯誤請主維護方明定合法串流／分段驗收能力，不能自製工具替代正式 CLI。
- 一切短樣本終點都不是七證。未來全帶必真首Title：證#148–154首次真持位、E56與路線驗還的E54、首個終點等待點、連號、簽、最終提交檔解壓同一 pin 重播。非推骰逐步簽；真的連續推骰可僅段尾規則允許，但保持每筆正常接受／結果與時間金錢；今天沒有首跑或全帶新授權。

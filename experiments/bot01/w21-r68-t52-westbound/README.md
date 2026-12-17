# R68：T52 三夜照住，剩餘壞話在正常西航中結算

固定 f65a9713691fa784f2ab7332ec59044dd190a08a／503003／資料 8f495a4803c97ec0fa1136b9。
基線：[R66 d2e86f6](https://github.com/enjoylyingflat2/uw4-algo/tree/d2e86f6e2e607f590006a0e10e25a54299915b5c/experiments/bot01/w21-r66-london-native-hire)，53296/n14165225/ddfbfcb979f3deec。比對唯讀：[R67 2760cb4](https://github.com/enjoylyingflat2/uw4-algo/tree/2760cb4645ac391ec25366f1d368c7d39f89fb65/experiments/bot01/w21-r67-t52-readonly-observer)。[事先批准的準入與停止條件](https://github.com/enjoylyingflat2/uw4-algo/blob/72d0ce05d5456e4aa55a275c4dbb18b9a771bed6/experiments/bot01/w21-r67-t52-readonly-observer/r68-westbound-preflight.md)。

**單次正常比較完整首返 Title：D1105+22／53062t／n14165054／fbaaca2f3dd802e5／8,648,533金。**
實持 #148–154 均真，E54、E56 真，首個收尾 TitleView。較 R66 淨省 **234t（4天42刻）**，距嚴格千日 t47999 尚差5063t。不含官方 replay；`--notape` 的 RESULT_JSON.rs 空，正確末簽在 FINISH 和 R54 最終拆帳。

## 真正只改了什麼
1. 仍由原 R66 同一路線抵 T52，原 P3 留參謀槽12／房型19（健康 HP400），原 #9/#8、#114 船、船員84/10。原四次普通酒館 q1124→1132：slots 4/5/6/7、真到期 44603/44699/44651/44843；不另加信。原三晚不省，第三晚後真街道鎖住 **44507/n13972443**，SEA1980 第一，T51/T52我100%，F16僅 T53 11%，#35原位置(34156,10374)向T53。
2. 原生碼頭補給一次 q54（76金、0t、27→31航日），真「出港」「出海」，使用同一正常手航，只有 T51 這個目的地。沒有等待、僱員、改艙；bound (≤480t)，第一撤退完成後必停止，本次**無戰無撤**。真靠 T51 t44886/n13973269，航行379t，24航日、船體80/30、原員額不變。
3. 同樣四封在途，但在海上骰序不是舊旅館骰序。每筆皆是真1-tick普通航海：t44640（slot4）T53 11→5，t44688（slot6）5→1，t44736（slot5）1→0，**同刻 cap98／永久解散狀態／無其他持股**。第4封 slot7 尚未到期，消滅時原生清除，不說它另有戰果。原父段才復位P3至旗艦槽14（P24接參謀），T51原碼頭真E112 同刻 n13973290。
4. 沿原後段政策 T51→T47，實抵並完成 E263 t44946（60t）；未改補給／改造／獵鯊／其他戰役輸入政策。差帳不把後段 RNG 效果誤算為固定船速或永久收益。

| 里程碑 | R66 | R68 | R68−R66 |
|---|---:|---:|---:|
| T52 三晚後 | 44507 | 44507 | 0 |
| F16真解散 | 44891 首次可讀（一次住宿跨實際午夜） | **44736 精確1t** | −155 可讀點；舊跨日結不宣稱精確 |
| E112 | 44891 T52 | 44886 T51 | −5 |
| E263/T47 | 45253 | 44946 | −307 |
| E113 | 47693 | 47132 | −561 |
| #152 | 49152 | 48566 | −586 |
| #153 | 52936 | 52710 | −226 |
| First Title | 53296 | **53062** | **−234** |

## 重建和證據
將 `r68-canonical.patch` 套在獨立、乾淨 R66 replay adapter 源碼，勿疊 R67。釘版 GameRoot 使用與 R66 同一離線 build 命令；`r68-preflight.sh` 是本次隔離目錄的唯讀十旗、patch、二進位及獨佔核查，無啟動功能。`canonical-env.txt` 是實際啟動環境，按原方式用 `dotnet bin/Release/net10.0/Sprint.dll r2 "$game" "$PWD" --notape`。不動 game Core/main/Windows。

一次執行：build 6.452 秒 / 0錯 / 3已知警告；run 120.959秒 / exit0。原始輸出全部保留原執行端：455778 bytes/898 lines、SHA256 `3fbeef3f1a3ff4481726d22106ee12c6c4e89bd6852b6c1b3b6d5cb334d49c60`，plain Git blob `f01c354c33b2ab8efe23f8452e5e61d12402a8a1`。本次提交先上傳可直接檢視且保留原行號的真原始證據、補丁、建置及執行時誌。非另一個遊戲或第二次嘗試。

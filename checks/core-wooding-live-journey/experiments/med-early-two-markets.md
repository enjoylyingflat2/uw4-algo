# 伍丁早期兩港敵股歸零（已重播）

Core：B367 `a2668fef`，復原並核對 444 個執行輸入。這是富錢實驗組，不是完整通關；#18 仍存在，#19 仍中立。

先套已提交的 adaptive Cayenne 補丁，再套同行的 `med-early-two-markets-assertion.patch`。沿用 adaptive Cayenne E121 replay flags，移除 `--med-65-stop-at-e121`，加上：

```text
--med-stop-at-early-two-markets --cayenne-early-sj-stage --e88-early-peace-market
--e88-early-declare-18 --e88-early-santo --e88-early-santo-port --e88-early-santo-retreat
```

- t114745：同局真取 #187、E121、保有五證。
- t115753→115801：哈瓦那只遞交對 #18 的宣戰文書；期限 t116185。
- t116479：聖約翰 #63 正常商投，把 #18 持股從 84 降至 0。
- t116586→117107：聖多明尼加 #62 純城防，沒有載入敵艦；取得 10% 落腳股。
- t117417：真靠港後商投從 88 降至 0，同時 #63 仍為 0。五證/E121 留在同一真局；不代表持股不會被搶回。

重播日誌 SHA-256：`ec6b0ecbb8c904f9358e236b21d47fc6b0dee1fceb4b243bb34fadf4a49975e3`。
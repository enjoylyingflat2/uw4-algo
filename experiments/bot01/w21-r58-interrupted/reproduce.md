# BOT01 R58 初次啟動：已中斷，未實測

從 Title 503003 正常開始（Core f65a9713691fa784f2ab7332ec59044dd190a08a／data fp 8f495a4803c97ec0fa1136b9／`--notape`），台灣 2026-12-17 21:54:34.321 開始。啟動後手核發現 C# 匿名類別使用 `pre==post`，在兩次 `new` 比物件參考而不是欄值，因而必將只讀純潔性閘誤判。按授權在 21:55:17 之前只對該執行進程送 Ctrl-C，executor 已核 exit130；stdout 停 t1456 原本馬六甲資金流程，沒有到 t17887 的T65實驗分岔，無候選付款、改裝、F19重疊或正式完賽。建置成功 wall5.974s，0 errors、2既有警告；未重用此部分執行的世界。**未啟用／未測，沒有測試結果，不列成績。**

`r58-broken.patch` 是相對 R57 `c91fcee4ba79319dfacb4e646dcefb4cbcfeabf5` 的當時實際 patch，完整（中斷）stdout 在 `interrupted.log.gz`。解壓的本來檔名及 SHA256：

```
b0a7c132cab7f5d55a655885bf9c49fcc09794edd5238414611a912d267249aa  full.log
d0abd24e30f485e8e249234a899438e60278f126800b1fcb60e191c667657d2a  r58.patch
```

修正要求：相同獨立物件以三欄值 `pre.Equals(post)` 比對，三個各自不等的反例都必拒；只可在明確批准後，以另一個乾淨副本完整重送。
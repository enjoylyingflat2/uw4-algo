<!-- gemini web /u/2 躺平2 2026/12/15 15:46:54 https://gemini.google.com/u/2/app/d3366fb98b42cb77 -->

### 一、帶前置順序與跨點移動的遊戲路線規劃方法

1. **序列排序問題建模與樹搜尋（SOP / 束搜尋與分支定界）**
將事件與地點建模為帶前置依賴的有向加權圖，即「序列排序問題（Sequential Ordering Problem, SOP）」或帶前置約束的旅行推銷員問題（TSPPC），搭配下界估計、動態規劃狀態剪枝或迭代束搜尋（Iterative Beam Search）找出最短合法順序。
* 參考網址：
* [https://arxiv.org/html/2106.01182v3](https://arxiv.org/html/2106.01182v3)
* [https://arxiv.org/pdf/1911.12427](https://arxiv.org/pdf/1911.12427)




2. **約束規劃與排程求解器（Constraint Programming / OR-Tools CP-SAT）**
將航行耗時、事件先後條件、時間窗與資源／狀態累積寫成約束模型，交由現成組合最佳化求解器（如 Google OR-Tools 的 CP-SAT、Routing Solver 或 Timefold）進行排程與路線求解。
* 參考網址：
* [https://or.stackexchange.com/questions/11698/solver-for-travelling-salesman-problem-tsp-with-precedence-constraints](https://or.stackexchange.com/questions/11698/solver-for-travelling-salesman-problem-tsp-with-precedence-constraints)




3. **元啟發式演算法與深度強化學習（Metaheuristics / DRL）**
當事件與地點規模過大、難以精確求解時，改用維持合法偏序的遺傳演算法、蟻群最佳化（ACO）搭配局部搜尋，或以深度強化學習（DRL）快速搜尋近似最佳的合法路線。
* 參考網址：
* [https://www.idsia.ch/~roberto/SOP.pdf](https://www.idsia.ch/~roberto/SOP.pdf)
* [https://arxiv.org/html/2207.01443v2](https://arxiv.org/html/2207.01443v2)





---

### 二、`UW4_ALGO/kb` 檔案一句話摘要

* **`kb/01_方向與預算.md`**：定義 A／B 版速通規則與目標天數，並整理種子 503003 的單雙地方艦隊實跑進度、時間與現金預算基線及各階段路線驗收點。
* **`kb/03_劇情條件.md`**：列出華梅線取得七海域霸者之證與觸發杭州結局的完整事件依賴與勢力門檻，並補充關鍵關卡規則（如休達限時、萊姆捷徑、鯊魚、幽靈船、來島）及速通相關的夥伴與寶物事件。

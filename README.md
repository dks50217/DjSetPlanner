# DJ Set 編排器

線上版：<https://dks50217.com/DjSetPlanner/>

從一個曲庫裡，挑出一段有序、不重複的歌單，同時顧三件會互相打架的事：

- **嗨度 (hype)** — 能量往上堆疊有 momentum 加成，大掉能量會冷場
- **流暢度 (smoothness)** — 相鄰兩首的調性（Camelot 輪盤）與 BPM 接得順不順
- **高峰 (peak)** — 整段摸到的最高能量

因為這三者會打架（狂飆能量最嗨，但常常撞調），程式不把它們湊成一個總分，而是給你一整排「各有所長、誰也贏不了誰」的候選歌單，偏哪邊你自己決定。

> ⚠️ **定位**：這是一支**教學範例**（多目標最佳化 + DP + Pareto 前緣），不是能帶上台的工具。內建曲庫的 key/BPM/energy 是估計值；要認真用請餵真實資料的 CSV。

## 執行

命令列版：

```bash
dotnet run --project src/DjSetPlanner                    # 內建曲庫 demo，編 6 首
dotnet run --project src/DjSetPlanner -- pool.csv        # 讀 CSV，編 6 首
dotnet run --project src/DjSetPlanner -- pool.csv 4      # 讀 CSV，編 4 首
```

網頁版（Blazor WebAssembly，整包跑在瀏覽器裡、沒有後端）：

```bash
dotnet run --project src/DjSetPlanner.Web    # 開終端機印出的網址（通常 http://localhost:5000）
```

都需要 .NET 8 SDK。

## 網頁版能做什麼

`src/DjSetPlanner.Web` 是 Blazor WebAssembly 前端，演算法原封搬進瀏覽器跑（直接開 <https://dks50217.com/DjSetPlanner/> 就能玩，不用裝東西）：

- 三種方式建曲庫：載入內建範例、匯入 CSV、或直接在表格裡填（曲風和 Key 是下拉選單，Key 就是 Camelot 1A–12B，不用手打），也能下載範例 CSV 改了再匯回。
- 按下編排會即時看它一層一層排：每條「部分歌單」是一個點（位置＝嗨度／流暢度、顏色＝高峰），一步接一首、點雲往右上長，被比下去的點當場剪掉，最後 Pareto 前緣亮白圈。
- 結果區給你嗨度最高的那套、它的能量走勢動畫，還有整排非支配歌單的表格。

### CSV 格式

`Name,Genre,Key,Bpm,Energy`（有無標題列都吃；`#` 開頭是註解；Energy 留空當 5）

```csv
# Name,Genre,Key,Bpm,Energy
Armin van Buuren - In and Out of Love,Trance,8A,132,5
Paul van Dyk - For an Angel,Trance,8B,134,6
Ferry Corsten - Punk,Trance,1A,140,9
```

- `Key` 是 [Camelot](https://mixedinkey.com/harmonic-mixing-guide/) 記法：`1A`~`12B`
- `Bpm` / `Energy` 是整數，`Energy` 建議 1–10

## 演算法怎麼排的

一句話：把所有可能的歌單**長成一棵樹**，一邊長一邊**砍掉爛分支**，最後留下一組各有所長的歌單。

三個動作：

1. **一首一首接（分層 DP）** — 從空歌單開始，每步挑一首沒放過的接在後面。狀態記 `(已放哪些歌, 上一首是誰)`，因為轉場分數取決於上一首。
2. **砍爛枝（Pareto 支配）** — 走到同一狀態的多條路徑裡，若某條路徑三項分數**全部 ≥** 另一條，就丟掉較差那條。這讓樹不會爆炸。
3. **留下各有所長的（Pareto 前緣）** — 若一條嗨度高、另一條流暢度高，**誰也沒全面贏** → 兩條都留。最後放滿的所有歌單再過濾一次，剩下的就是輸出的那幾套。

`Planner.Verify()` 會拿小曲庫，比對「DP 剪枝的結果」是否等於「暴力枚舉所有排列後過濾出的前緣」，證明剪枝沒剪錯。

## 專案結構

```
DjSetPlanner.sln
src/DjSetPlanner/       命令列版與核心演算法
  Program.cs    入口：解析 CLI、載曲庫、印歌單與 Pareto 前緣
  Library.cs    曲庫來源：內建 demo 資料 / CSV 載入
  Scoring.cs    轉場評分規則（Camelot 調性 / BPM / 能量 momentum）
  Planner.cs    核心演算法：DP + Pareto 標籤集 + 正確性驗證
  Models.cs     型別：Track / Sol / Label / StepSnap
src/DjSetPlanner.Web/   Blazor WASM 前端（直接連結上面五個核心檔）
  Pages/Home.razor  整個 UI：建曲庫、跑編排、搜尋過程與結果動畫
```

## 已知限制

- **組合爆炸** — 只適合「從幾十首排幾首」的備歌/規劃，不適合上千首曲庫或即時混音。放大需要 ε-支配之類的近似剪枝。
- **內建資料是估計值** — 認真跑請接真實資料（Spotify Audio Features / Mixed In Key 匯出 / 手填 CSV）。

# DJ Set 編排器

從一個曲庫裡，挑出一段有序、不重複的歌單，同時最佳化三個互相衝突的目標：

- **嗨度 (hype)** — 能量往上堆疊有 momentum 加成，大掉能量會冷場
- **流暢度 (smoothness)** — 相鄰兩首的調性（Camelot 輪盤）與 BPM 接得順不順
- **高峰 (peak)** — 整段摸到的最高能量

因為這三者會打架（狂飆能量最嗨，但常常撞調），程式不把它們湊成一個總分，而是給你一整排「各有所長、誰也贏不了誰」的候選歌單，讓你自己拿捏取捨。

> ⚠️ **定位**：這是一支**演算法作品／教學範例**（多目標最佳化 + DP + Pareto 前緣），不是能帶上台的工具。內建曲庫的 key/BPM/energy 是估計值；要認真用請餵真實資料的 CSV。

## 執行

```bash
dotnet run --project src/DjSetPlanner                    # 內建曲庫 demo，編 6 首
dotnet run --project src/DjSetPlanner -- pool.csv        # 讀 CSV，編 6 首
dotnet run --project src/DjSetPlanner -- pool.csv 4      # 讀 CSV，編 4 首
```

需要 .NET 8 SDK。

### CSV 格式

`Name,Genre,Key,Bpm,Energy`（有無標題列都吃；`#` 開頭是註解）

```csv
# Name,Genre,Key,Bpm,Energy
Around the World,House,8A,121,4
One More Time,House,8B,123,6
Strobe,Prog House,6A,128,10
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
src/DjSetPlanner/
  Program.cs    入口：解析 CLI、載曲庫、印歌單與 Pareto 前緣
  Library.cs    曲庫來源：內建 demo 資料 / CSV 載入
  Scoring.cs    轉場評分規則（Camelot 調性 / BPM / 能量 momentum）
  Planner.cs    核心演算法：DP + Pareto 標籤集 + 正確性驗證
  Models.cs     型別：Track / Sol / Label
```

## 已知限制

- **組合爆炸** — 只適合「從幾十首排幾首」的備歌/規劃，不適合上千首曲庫或即時混音。放大需要 ε-支配之類的近似剪枝。
- **內建資料是估計值** — 認真跑請接真實資料（Spotify Audio Features / Mixed In Key 匯出 / 手填 CSV）。

// DJ Set 編排器 — 入口：解析 CLI、載曲庫、跑 Planner、印結果
//
// 從曲庫選一段「有序、不重複」的歌單，同時最佳化三個互相衝突的目標：
//   全場嗨度 (crowd hype) / 混音流暢度 (smoothness) / 能量高峰 (peak)
// 演算法在 Planner.cs（分層 DP + 每狀態 Pareto 標籤集），評分規則在 Scoring.cs。
//
// 用法: dotnet run [pool.csv] [setLen]
//   dotnet run                  內建合成曲庫 demo，編 6 首
//   dotnet run -- pool.csv 4    讀 CSV，編 4 首

using System.Globalization;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

string? csvPath = args.Length > 0 ? args[0] : null;
int setLen = args.Length > 1 && int.TryParse(args[1], out var sl) ? sl : 6; // 這段要放幾首

List<Track> pool;
try { pool = csvPath != null ? Library.LoadCsv(csvPath) : Library.Synthetic(); }
catch (Exception e) when (e is FormatException or IOException)
{
    Console.Error.WriteLine($"讀曲庫失敗: {e.Message}");
    return 1;
}

if (pool.Count < setLen)
{
    Console.Error.WriteLine($"曲庫只有 {pool.Count} 首，放不滿 {setLen} 首的歌單。");
    return 1;
}

Console.WriteLine("=== DJ Set 編排器 (DP + 每狀態 Pareto 標籤集) ===");
Console.WriteLine($"曲庫 {pool.Count} 首，要編 {setLen} 首的歌單\n");

var (front, maxLabelSet) = Planner.Solve(pool, setLen);

// 頭條：嗨度最高
var headline = front.OrderByDescending(f => f.Hype).ThenByDescending(f => f.Smooth).First();
Console.WriteLine("嗨度最高歌單:");
PrintTimeline(pool, headline.Path);
Console.WriteLine($"  → 嗨度 {headline.Hype:F1} | 流暢度 {headline.Smooth:F1} | 高峰 {headline.Peak}\n");

Console.WriteLine($"真 Pareto 前緣（共 {front.Count} 個非支配歌單，沒有一個三項全面勝過另一個）:");
foreach (var f in front.OrderByDescending(f => f.Hype))
    Console.WriteLine($"  嗨度 {f.Hype,5:F1} | 流暢度 {f.Smooth,5:F1} | 高峰 {f.Peak,2}   {string.Join(" → ", f.Path.Select(i => pool[i].Name))}");

Console.WriteLine($"\n每狀態最大 Pareto 標籤集大小 = {maxLabelSet}（>1 代表真的在每個狀態保留多個非支配向量）");

Planner.Verify();
return 0;


void PrintTimeline(List<Track> pool, List<int> path)
{
    for (int s = 0; s < path.Count; s++)
    {
        int i = path[s];
        var t = pool[i];
        string note = "";
        if (s > 0)
        {
            var prev = pool[path[s - 1]];
            double h = Scoring.Harmonic(prev.Key, t.Key);
            note = h >= 0.8 ? "  ♪順接" : h < 0 ? "  ✗撞調" : "  ·尚可";
            if (t.Energy > prev.Energy) note += " ▲加能量";
            else if (prev.Energy - t.Energy >= 2) note += " ▼降溫";
        }
        Console.WriteLine($"  {s + 1}. {t.Name,-14} {t.Key,-3} {t.Bpm}bpm E{t.Energy} [{t.Genre}]{note}");
    }
}

// 分層 DP + 每狀態 Pareto 標籤集（label-setting）——專案核心演算法
static class Planner
{
    public static (List<Sol> front, int maxLabelSet) Solve(List<Track> pool, int setLen)
    {
        int n = pool.Count;
        // 狀態 = (已用曲 bitmask, 上一首)；每個狀態存一組互不支配的標籤
        var states = new Dictionary<(int mask, int last), List<Label>>();
        var startKey = (0, -1);
        states[startKey] = new() { new Label { Hype = 0, Smooth = 0, Peak = 0, Parent = null, Track = -1 } };

        int maxLabelSet = 1;
        for (int step = 0; step < setLen; step++)
        {
            foreach (var (key, labels) in states.Where(kv => BitCount(kv.Key.mask) == step).ToList())
                foreach (var lab in labels)
                    for (int j = 0; j < n; j++)
                    {
                        if ((key.mask & (1 << j)) != 0) continue; // 已放過
                        double dHype, dSmooth;
                        if (key.last < 0) { dHype = Scoring.HypeStep(pool[j].Energy, pool[j].Energy); dSmooth = 0; }
                        else
                        {
                            dHype = Scoring.HypeStep(pool[key.last].Energy, pool[j].Energy);
                            dSmooth = Scoring.Harmonic(pool[key.last].Key, pool[j].Key)
                                    + Scoring.BpmScore(pool[key.last].Bpm, pool[j].Bpm);
                        }
                        var child = new Label {
                            Hype = lab.Hype + dHype,
                            Smooth = lab.Smooth + dSmooth,
                            Peak = Math.Max(lab.Peak, pool[j].Energy),
                            Parent = lab, Track = j };
                        var ck = (key.mask | (1 << j), j);
                        if (!states.TryGetValue(ck, out var set)) states[ck] = set = new();
                        if (InsertNonDominated(set, child)) maxLabelSet = Math.Max(maxLabelSet, set.Count);
                    }
        }

        // 收集所有「已放滿 setLen 首」狀態的標籤 → 全域 Pareto 過濾
        var terminal = new List<Label>();
        foreach (var (key, labels) in states)
            if (BitCount(key.mask) == setLen) terminal.AddRange(labels);

        var front = new List<Sol>();
        foreach (var a in terminal)
        {
            if (terminal.Any(b => Dominates(b, a))) continue;
            var sol = new Sol(a.Hype, a.Smooth, a.Peak, Reconstruct(a));
            if (!front.Any(f => Same(f, a))) front.Add(sol);
        }
        return (front, maxLabelSet);

        static List<int> Reconstruct(Label l)
        {
            var acts = new List<int>();
            for (var p = l; p != null && p.Track >= 0; p = p.Parent) acts.Add(p.Track);
            acts.Reverse();
            return acts;
        }
    }

    // 把新標籤插進非支配集：被支配就丟掉；支配到別人就把別人移除
    static bool InsertNonDominated(List<Label> set, Label cand)
    {
        foreach (var e in set) if (Dominates(e, cand)) return false;
        set.RemoveAll(e => Dominates(cand, e));
        set.Add(cand);
        return true;
    }

    static bool Dominates(Label a, Label b) =>
        a.Hype >= b.Hype && a.Smooth >= b.Smooth && a.Peak >= b.Peak &&
        (a.Hype > b.Hype || a.Smooth > b.Smooth || a.Peak > b.Peak);

    static bool Same(Sol f, Label a) =>
        R(f.Hype) == R(a.Hype) && R(f.Smooth) == R(a.Smooth) && f.Peak == a.Peak;

    public static int R(double x) => (int)Math.Round(x * 100);
    static int BitCount(int m) => System.Numerics.BitOperations.PopCount((uint)m);

    // ---- 驗證：小曲庫的 DP 前緣 == 暴力枚舉所有歌單後過濾出的前緣 ----
    public static void Verify()
    {
        var tiny = new List<Track>
        {
            new("t0", "House",  "5A", 122, 4),
            new("t1", "House",  "6A", 124, 7),
            new("t2", "Techno", "8A", 128, 9),
            new("t3", "House",  "5A", 120, 3),
            new("t4", "EDM",    "9A", 128, 10),
        };
        const int L = 3;
        var dp = Solve(tiny, L).front.Select(f => (R(f.Hype), R(f.Smooth), f.Peak)).OrderBy(x => x).ToList();

        // 暴力：枚舉所有長度 L 的有序不重複歌單
        var all = new List<(double h, double s, int p)>();
        void Rec(List<int> path, int mask)
        {
            if (path.Count == L)
            {
                double h = 0, sm = 0; int pk = 0;
                for (int k = 0; k < L; k++)
                {
                    var t = tiny[path[k]];
                    h += Scoring.HypeStep(k == 0 ? t.Energy : tiny[path[k - 1]].Energy, t.Energy);
                    if (k > 0) sm += Scoring.Harmonic(tiny[path[k - 1]].Key, t.Key) + Scoring.BpmScore(tiny[path[k - 1]].Bpm, t.Bpm);
                    pk = Math.Max(pk, t.Energy);
                }
                all.Add((h, sm, pk));
                return;
            }
            for (int j = 0; j < tiny.Count; j++)
                if ((mask & (1 << j)) == 0) { path.Add(j); Rec(path, mask | (1 << j)); path.RemoveAt(path.Count - 1); }
        }
        Rec(new List<int>(), 0);
        var brute = all
            .Where(a => !all.Any(b => b.h >= a.h && b.s >= a.s && b.p >= a.p && (b.h > a.h || b.s > a.s || b.p > a.p)))
            .Select(a => (R(a.h), R(a.s), a.p)).Distinct().OrderBy(x => x).ToList();

        bool ok = dp.SequenceEqual(brute);
        Console.WriteLine($"\n[verify] DP 前緣 {dp.Count} 點 vs 暴力前緣 {brute.Count} 點  ->  " +
                          (ok ? "一致 OK 前緣正確且完整" : "不一致 FAIL"));
        if (!ok) Environment.Exit(1);
    }
}

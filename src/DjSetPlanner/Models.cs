// 資料型別
record Track(string Name, string Genre, string Key, int Bpm, int Energy);
record Sol(double Hype, double Smooth, int Peak, List<int> Path);

// 動畫用：分層 DP 每長一層的快照。Generated=展開幾條、Kept=剪枝後留幾條、
// Points=(嗨度,流暢度,高峰)；最後一層才帶 Front（Pareto 前緣）與 MaxLabelSet。
record StepSnap(int Step, int Generated, int Kept, List<(double H, double S, int P)> Points,
                List<Sol>? Front = null, int MaxLabelSet = 0);

// DP 每狀態標籤：一個累積向量 + 回溯指標
sealed class Label
{
    public double Hype;
    public double Smooth;
    public int Peak;
    public Label? Parent;
    public int Track;
}

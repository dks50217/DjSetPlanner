// 資料型別
record Track(string Name, string Genre, string Key, int Bpm, int Energy);
record Sol(double Hype, double Smooth, int Peak, List<int> Path);

// DP 每狀態標籤：一個累積向量 + 回溯指標
sealed class Label
{
    public double Hype;
    public double Smooth;
    public int Peak;
    public Label? Parent;
    public int Track;
}

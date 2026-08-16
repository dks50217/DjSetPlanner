// 轉場評分規則：都是「這一首接得好不好，取決於上一首」
static class Scoring
{
    public static (int num, char letter) Camelot(string k) => (int.Parse(k[..^1]), k[^1]);

    // 和聲相容度：Camelot 輪盤。相鄰/關係大小調→順；亂跳→刺耳
    public static double Harmonic(string a, string b)
    {
        var (na, la) = Camelot(a);
        var (nb, lb) = Camelot(b);
        int ring = Math.Min(Math.Abs(na - nb), 12 - Math.Abs(na - nb)); // 輪盤上的距離
        if (a == b) return 1.0;
        if (la == lb && ring == 1) return 0.9;   // 同字母相鄰
        if (na == nb && la != lb) return 0.8;    // 關係大小調
        if (la == lb && ring == 2) return 0.4;   // 隔一格，尚可
        return -0.6;                              // 撞調
    }

    public static double BpmScore(int a, int b)
    {
        int d = Math.Abs(a - b);
        if (d <= 3) return 0.5;
        if (d <= 6) return 0.2;
        if (d <= 12) return 0.0;
        return -0.5; // 大跳斷拍
    }

    // 一首歌帶來的嗨度：能量往上堆疊有 momentum 加成，大掉能量冷場
    public static double HypeStep(int prevEnergy, int energy)
    {
        double factor = energy >= prevEnergy ? 1.2 : Math.Max(0.5, 1.0 - 0.15 * (prevEnergy - energy));
        return energy * factor;
    }
}

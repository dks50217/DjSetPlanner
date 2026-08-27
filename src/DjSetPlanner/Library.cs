// 曲庫來源：合成 demo 資料 / CSV 檔
static class Library
{
    // ponytail: 真實歌名，key/BPM 部分照線上資料庫盡力訂正，仍是估計級（版本一多值就會變）；
    //           energy 純主觀。要精確的請用 Mixed In Key／Spotify Audio Features，或餵自己的 CSV。
    public static List<Track> Synthetic() => new()
    {
        new("Armin van Buuren - In and Out of Love", "Trance", "8A",  132, 5),
        new("Paul van Dyk - For an Angel",           "Trance", "9B",  138, 6),
        new("Giuseppe Ottaviani - Linking People",   "Trance", "9A",  138, 7),
        new("Ferry Corsten - Beautiful",             "Trance", "9B",  136, 6),
        new("Tiësto - Traffic",                      "Trance", "10A", 138, 7),
        new("Aly & Fila - Eye of Horus",             "Trance", "11A", 138, 8),
        new("Armin van Buuren - Communication",      "Trance", "11B", 137, 8),
        new("Giuseppe Ottaviani - Angel",            "Trance", "12A", 138, 7),
        new("Aly & Fila - Rosaires",                 "Trance", "6A",  140, 8),
        new("Tiësto - Adagio for Strings",           "Trance", "3A",  140, 9),
        new("Ferry Corsten - Punk",                  "Trance", "8A",  135, 9),
        new("Paul van Dyk - Nothing But You",        "Trance", "4B",  139, 6),
    };

    // CSV 欄位: Name,Genre,Key,Bpm,Energy （有無標題列都吃；# 開頭當註解）
    // ponytail: 手寫 split，欄位不含逗號/引號就夠了。曲名真的有逗號再換 CsvHelper。
    public static List<Track> LoadCsv(string path) => LoadCsvLines(File.ReadLines(path), path);

    // 吃已切好的行（給瀏覽器：沒有檔案系統，直接餵上傳內容）
    public static List<Track> LoadCsvLines(IEnumerable<string> lines, string src = "csv")
    {
        var pool = new List<Track>();
        int lineNo = 0;
        foreach (var raw in lines)
        {
            lineNo++;
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var c = line.Split(',');
            if (c.Length < 5)
                throw new FormatException($"{src}:{lineNo} 欄位不足（要 Name,Genre,Key,Bpm,Energy）: {raw}");
            // 標題列：Bpm 欄不是數字就跳過
            if (!int.TryParse(c[3].Trim(), out var bpm)) { if (lineNo == 1) continue; throw new FormatException($"{src}:{lineNo} Bpm 不是整數: {c[3]}"); }
            // Energy 可留空（rekordbox/Serato 匯出沒有能量欄）→ 預設 5，之後在表格自己調
            var eRaw = c[4].Trim();
            int energy = 5;
            if (eRaw.Length > 0 && !int.TryParse(eRaw, out energy))
                throw new FormatException($"{src}:{lineNo} Energy 不是整數: {c[4]}");
            var key = c[2].Trim();
            if (!TryCamelot(key))
                throw new FormatException($"{src}:{lineNo} Key 不是 Camelot 格式（如 8A/12B）: {key}");
            pool.Add(new(c[0].Trim(), c[1].Trim(), key, bpm, energy));
        }
        return pool;
    }

    // Camelot 驗證：1-12 + A/B
    public static bool TryCamelot(string k)
    {
        if (k.Length < 2) return false;
        char letter = char.ToUpperInvariant(k[^1]);
        if (letter != 'A' && letter != 'B') return false;
        return int.TryParse(k[..^1], out int num) && num >= 1 && num <= 12;
    }
}

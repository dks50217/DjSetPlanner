// 曲庫來源：合成 demo 資料 / CSV 檔
static class Library
{
    // ponytail: 真實歌名，但 Camelot key / BPM / energy 是「大概值」，不是實測。
    //           要精確的請用 Mixed In Key／Spotify Audio Features，或餵自己的 CSV。
    public static List<Track> Synthetic() => new()
    {
        new("Around the World",            "House",       "8A",  121, 4),
        new("One More Time",               "House",       "8B",  123, 6),
        new("Music Sounds Better with You","House",       "9A",  124, 5),
        new("Opus",                        "Prog House",  "9A",  126, 8),
        new("Levels",                      "EDM",         "10A", 126, 9),
        new("Titanium",                    "EDM",         "8B",  126, 7),
        new("One",                         "EDM",         "5A",  126, 9),
        new("Insomnia",                    "House",       "11A", 128, 8),
        new("Strobe",                      "Prog House",  "6A",  128, 10),
        new("Satisfaction",                "Electro",     "7A",  130, 7),
    };

    // CSV 欄位: Name,Genre,Key,Bpm,Energy （有無標題列都吃；# 開頭當註解）
    // ponytail: 手寫 split，欄位不含逗號/引號就夠了。曲名真的有逗號再換 CsvHelper。
    public static List<Track> LoadCsv(string path)
    {
        var pool = new List<Track>();
        int lineNo = 0;
        foreach (var raw in File.ReadLines(path))
        {
            lineNo++;
            var line = raw.Trim();
            if (line.Length == 0 || line[0] == '#') continue;
            var c = line.Split(',');
            if (c.Length < 5)
                throw new FormatException($"{path}:{lineNo} 欄位不足（要 Name,Genre,Key,Bpm,Energy）: {raw}");
            // 標題列：Bpm 欄不是數字就跳過
            if (!int.TryParse(c[3].Trim(), out var bpm)) { if (lineNo == 1) continue; throw new FormatException($"{path}:{lineNo} Bpm 不是整數: {c[3]}"); }
            if (!int.TryParse(c[4].Trim(), out var energy))
                throw new FormatException($"{path}:{lineNo} Energy 不是整數: {c[4]}");
            var key = c[2].Trim();
            if (!TryCamelot(key))
                throw new FormatException($"{path}:{lineNo} Key 不是 Camelot 格式（如 8A/12B）: {key}");
            pool.Add(new(c[0].Trim(), c[1].Trim(), key, bpm, energy));
        }
        return pool;
    }

    // Camelot 驗證：1-12 + A/B
    static bool TryCamelot(string k)
    {
        if (k.Length < 2) return false;
        char letter = char.ToUpperInvariant(k[^1]);
        if (letter != 'A' && letter != 'B') return false;
        return int.TryParse(k[..^1], out int num) && num >= 1 && num <= 12;
    }
}

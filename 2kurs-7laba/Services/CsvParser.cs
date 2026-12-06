using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using _2kurs_7laba.Models;

namespace _2kurs_7laba.Services {
  public static class CsvParser {
    public static List<PointData> Parse(string content)
    {
      if (string.IsNullOrWhiteSpace(content))
        throw new InvalidOperationException("Пустой файл.");

      var points = new List<PointData>();
      var lines = content.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

      foreach (var line in lines)
      {
        if (string.IsNullOrWhiteSpace(line)) continue;
        var parts = SplitLine(line);
        if (parts.Count < 2) continue;

        double x, y;
        if (TryNum(parts[0], out x) && TryNum(parts[1], out y))
          points.Add(new PointData(x, y));
      }

      if (points.Count == 0)
        throw new InvalidOperationException("Не найдены числовые пары X;Y.");

      return points;
    }

    private static bool TryNum(string s, out double v)
    {
      v = 0;
      if (string.IsNullOrWhiteSpace(s)) return false;
      return double.TryParse(s.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out v);
    }

    private static List<string> SplitLine(string line)
    {
      var result = new List<string>();
      var sb = new StringBuilder();
      bool inQuotes = false;
      foreach (var c in line)
      {
        if (c == '"') inQuotes = !inQuotes;
        else if ((c == ',' || c == ';' || c == '\t') && !inQuotes) { result.Add(sb.ToString()); sb.Clear(); }
        else sb.Append(c);
      }
      result.Add(sb.ToString());
      return result;
    }
  }
}
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ExcelDataReader;
using _2kurs_7laba.Models;

namespace _2kurs_7laba.Services {
  public static class ExcelImporter {
    public static List<PointData> Import(string filePath)
    {
      if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
        throw new InvalidOperationException("Файл не найден.");

      using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
      using (var reader = ExcelReaderFactory.CreateReader(stream))
      {
        var points = new List<PointData>();
        while (reader.Read())
        {
          if (reader.FieldCount < 2) continue;
          var xObj = reader.GetValue(0);
          var yObj = reader.GetValue(1);
          if (xObj == null || yObj == null) continue;

          double x, y;
          if (TryConvert(xObj, out x) && TryConvert(yObj, out y))
            points.Add(new PointData(x, y));
        }

        if (points.Count == 0)
          throw new InvalidOperationException("В файле Excel не найдены пары X;Y.");

        return points;
      }
    }

    private static bool TryConvert(object obj, out double value)
    {
      value = 0;
      if (obj == null) return false;
      if (obj is double d) { value = d; return true; }
      if (obj is int i) { value = i; return true; }
      if (obj is long l) { value = l; return true; }
      if (obj is decimal m) { value = (double)m; return true; }

      string s = obj.ToString().Trim().Replace(',', '.');
      return double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out value);
    }
  }
}
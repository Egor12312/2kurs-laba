using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using _2kurs_7laba.Models;

namespace _2kurs_7laba.Services {
  public static class GoogleSheetsImporter {
    private static readonly HttpClient _http = new HttpClient();

    public static List<PointData> Import(string url)
    {
      if (string.IsNullOrWhiteSpace(url))
        throw new InvalidOperationException("Ссылка пустая.");

      string csvUrl = ToCsvUrl(url.Trim());
      string content;

      try
      {
        content = Task.Run(() => _http.GetStringAsync(csvUrl)).GetAwaiter().GetResult();
      }
      catch (Exception ex)
      {
        throw new InvalidOperationException("Не удалось загрузить таблицу: " + ex.Message);
      }

      if (content.TrimStart().StartsWith("<"))
        throw new InvalidOperationException("Google Sheets вернул HTML. Убедитесь, что доступ открыт: «Все, у кого есть ссылка».");

      return CsvParser.Parse(content);
    }

    private static string ToCsvUrl(string url)
    {
      if (url.Contains("/export?format=csv"))
        return url;

      var idMatch = Regex.Match(url, @"/spreadsheets/d/([a-zA-Z0-9-_]+)");
      if (!idMatch.Success)
        throw new InvalidOperationException("Некорректная ссылка на Google Sheets.");

      string sheetId = idMatch.Groups[1].Value;
      string gid = "0";
      var gidMatch = Regex.Match(url, @"gid=(\d+)");
      if (gidMatch.Success) gid = gidMatch.Groups[1].Value;

      return "https://docs.google.com/spreadsheets/d/" + sheetId + "/export?format=csv&gid=" + gid;
    }
  }
}
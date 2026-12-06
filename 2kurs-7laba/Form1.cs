using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using _2kurs_7laba.Models;
using _2kurs_7laba.Services;

namespace _2kurs_7laba {
  public partial class Form1 : Form {
    private readonly LeastSquaresSolver _solver = new LeastSquaresSolver();
    private readonly RandomPointGenerator _generator = new RandomPointGenerator();

    private static readonly string[] Names = { "", "Линейная (n=1)", "Квадратическая (n=2)", "Кубическая (n=3)" };
    private static readonly Color[] Colors = { Color.Gray, Color.Red, Color.Blue, Color.Green };

    public Form1()
    {
      InitializeComponent();
    }

    private void Form1_Load(object sender, EventArgs e)
    {
      dgvPoints.Columns.Clear();
      dgvPoints.Columns.Add("colX", "X");
      dgvPoints.Columns.Add("colY", "Y");

      try { splitMain.SplitterDistance = 550; } catch { }
      try { splitLeft.SplitterDistance = 380; } catch { }

      rtbResults.Text = "Введите точки вручную, либо воспользуйтесь меню «Данные -> Сгенерировать точки...». Затем нажмите «Рассчитать».";
    }

    private List<PointData> ReadPoints()
    {
      var list = new List<PointData>();
      for (int i = 0; i < dgvPoints.Rows.Count; i++)
      {
        var row = dgvPoints.Rows[i];
        if (row.IsNewRow) continue;
        string xs = row.Cells[0].Value?.ToString()?.Trim();
        string ys = row.Cells[1].Value?.ToString()?.Trim();
        if (string.IsNullOrEmpty(xs) && string.IsNullOrEmpty(ys)) continue;

        double x, y;
        if (!TryNum(xs, out x))
          throw new FormatException("Строка " + (i + 1) + ": значение X не является числом.");
        if (!TryNum(ys, out y))
          throw new FormatException("Строка " + (i + 1) + ": значение Y не является числом.");
        list.Add(new PointData(x, y));
      }
      return list;
    }

    private static bool TryNum(string s, out double v)
    {
      v = 0;
      if (string.IsNullOrWhiteSpace(s)) return false;
      return double.TryParse(s.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out v);
    }

    private void FillGrid(List<PointData> points)
    {
      dgvPoints.Rows.Clear();
      foreach (var p in points)
        dgvPoints.Rows.Add(p.X, p.Y);
    }

    private void miCalculate_Click(object sender, EventArgs e)
    {
      try
      {
        var points = ReadPoints();
        if (points.Count < 2)
          throw new InvalidOperationException("Введите хотя бы 2 корректные точки.");

        var results = new List<ApproximationResult>();
        var errors = new StringBuilder();
        for (int deg = 1; deg <= 3; deg++)
        {
          try { results.Add(_solver.Solve(points, deg)); }
          catch (Exception ex) { errors.AppendLine("n=" + deg + ": " + ex.Message); }
        }

        if (results.Count == 0)
          throw new InvalidOperationException("Не удалось вычислить ни одну аппроксимацию.\n" + errors);

        DrawChart(points, results);
        ShowResults(results);
      }
      catch (Exception ex)
      {
        MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
    }

    private void DrawChart(List<PointData> points, List<ApproximationResult> results)
    {
      chart1.Series.Clear();

      var area = chart1.ChartAreas[0];
      area.AxisX.Title = "X";
      area.AxisY.Title = "Y";
      area.AxisX.MajorGrid.LineColor = Color.LightGray;
      area.AxisY.MajorGrid.LineColor = Color.LightGray;
      area.AxisX.LabelStyle.Format = "0.##";
      area.AxisY.LabelStyle.Format = "0.##";

      var pointsSeries = new Series("Исходные точки");
      pointsSeries.ChartType = SeriesChartType.Point;
      pointsSeries.MarkerStyle = MarkerStyle.Circle;
      pointsSeries.MarkerSize = 9;
      pointsSeries.Color = Color.Black;
      foreach (var p in points) pointsSeries.Points.AddXY(p.X, p.Y);
      chart1.Series.Add(pointsSeries);

      double xMin = double.MaxValue, xMax = double.MinValue;
      foreach (var p in points)
      {
        if (p.X < xMin) xMin = p.X;
        if (p.X > xMax) xMax = p.X;
      }
      if (xMax - xMin < 1e-9) { xMin -= 1; xMax += 1; }

      const int samples = 200;

      foreach (var res in results)
      {
        var series = new Series(Names[res.Degree]);
        series.ChartType = SeriesChartType.Line;
        series.BorderWidth = 2;
        series.Color = Colors[res.Degree];

        for (int i = 0; i <= samples; i++)
        {
          double x = xMin + (xMax - xMin) * i / samples;
          double y = 0;
          for (int k = 0; k < res.Coefficients.Length; k++)
            y += res.Coefficients[k] * Math.Pow(x, k);
          series.Points.AddXY(x, y);
        }
        chart1.Series.Add(series);
      }
    }

    private void ShowResults(List<ApproximationResult> results)
    {
      var sb = new StringBuilder();
      foreach (var r in results)
      {
        sb.AppendLine(Names[r.Degree]);
        sb.AppendLine("Формула: " + r.GetFormula());
        sb.AppendLine("Сумма квадратов ошибок (SSE): " + r.SumSquaredErrors.ToString("F6"));
        sb.AppendLine();
      }
      rtbResults.Text = sb.ToString();
    }

    private void miAddPoint_Click(object sender, EventArgs e)
    {
      dgvPoints.Rows.Add();
      if (dgvPoints.Rows.Count > 0)
      {
        dgvPoints.CurrentCell = dgvPoints.Rows[dgvPoints.Rows.Count - 1].Cells[0];
        dgvPoints.BeginEdit(true);
      }
    }

    private void miDeletePoint_Click(object sender, EventArgs e)
    {
      if (dgvPoints.SelectedRows.Count == 0)
      {
        MessageBox.Show("Сначала выделите строку в таблице.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return;
      }
      foreach (DataGridViewRow row in dgvPoints.SelectedRows)
        if (!row.IsNewRow) dgvPoints.Rows.Remove(row);
    }

    private void miClear_Click(object sender, EventArgs e)
    {
      dgvPoints.Rows.Clear();
      chart1.Series.Clear();
      rtbResults.Clear();
    }

    private void miGenerate_Click(object sender, EventArgs e)
    {
      using (var form = new GenerateDataForm())
      {
        if (form.ShowDialog() != DialogResult.OK) return;
        try
        {
          var points = _generator.Generate(form.PointCount, form.XMin, form.XMax, form.YMin, form.YMax);
          FillGrid(points);
        }
        catch (Exception ex)
        {
          MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }

    private void miImportExcel_Click(object sender, EventArgs e)
    {
      using (var ofd = new OpenFileDialog())
      {
        ofd.Filter = "Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Все файлы (*.*)|*.*";
        if (ofd.ShowDialog() != DialogResult.OK) return;
        try
        {
          var points = ExcelImporter.Import(ofd.FileName);
          FillGrid(points);
        }
        catch (Exception ex)
        {
          MessageBox.Show(ex.Message, "Ошибка импорта Excel", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }

    private void miImportGoogle_Click(object sender, EventArgs e)
    {
      using (var dlg = new InputDialog(
          "Вставьте публичную ссылку на Google Sheets (доступ «Все, у кого есть ссылка»):",
          "Импорт из Google Sheets"))
      {
        if (dlg.ShowDialog() != DialogResult.OK) return;
        try
        {
          var points = GoogleSheetsImporter.Import(dlg.InputText);
          FillGrid(points);
        }
        catch (Exception ex)
        {
          MessageBox.Show(ex.Message, "Ошибка импорта Google Sheets", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }

    private void miExit_Click(object sender, EventArgs e)
    {
      Close();
    }
  }
}
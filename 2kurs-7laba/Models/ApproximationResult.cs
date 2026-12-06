using System.Text;

namespace _2kurs_7laba.Models {
  public class ApproximationResult {
    public int Degree { get; set; }
    public double[] Coefficients { get; set; }
    public double SumSquaredErrors { get; set; }

    public string GetFormula()
    {
      var sb = new StringBuilder();
      sb.Append("y = ");
      sb.Append(Coefficients[0].ToString("F4"));
      for (int i = 1; i < Coefficients.Length; i++)
      {
        string sign = Coefficients[i] >= 0 ? " + " : " - ";
        sb.Append(sign);
        sb.Append(System.Math.Abs(Coefficients[i]).ToString("F4"));
        sb.Append("*x");
        if (i > 1) sb.Append("^").Append(i);
      }
      return sb.ToString();
    }
  }
}
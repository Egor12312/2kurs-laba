using System;
using System.Collections.Generic;
using _2kurs_7laba.Models;

namespace _2kurs_7laba.Services {
  public class LeastSquaresSolver {
    public ApproximationResult Solve(List<PointData> points, int degree)
    {
      if (points == null || points.Count < degree + 1)
        throw new InvalidOperationException("Для степени n=" + degree + " нужно не меньше " + (degree + 1) + " точек.");

      int n = degree + 1;
      double[,] matrix = new double[n, n + 1];

      for (int i = 0; i < n; i++)
      {
        for (int j = 0; j < n; j++)
        {
          double sum = 0;
          foreach (var p in points) sum += Math.Pow(p.X, i + j);
          matrix[i, j] = sum;
        }

        double bSum = 0;
        foreach (var p in points) bSum += p.Y * Math.Pow(p.X, i);
        matrix[i, n] = bSum;
      }

      double[] coef = SolveLinearSystem(matrix, n);

      double sse = 0;
      foreach (var p in points)
      {
        double yPred = 0;
        for (int k = 0; k < n; k++) yPred += coef[k] * Math.Pow(p.X, k);
        sse += Math.Pow(p.Y - yPred, 2);
      }

      return new ApproximationResult
      {
        Degree = degree,
        Coefficients = coef,
        SumSquaredErrors = sse
      };
    }

    private double[] SolveLinearSystem(double[,] matrix, int n)
    {
      for (int i = 0; i < n; i++)
      {
        int maxRow = i;
        for (int k = i + 1; k < n; k++)
          if (Math.Abs(matrix[k, i]) > Math.Abs(matrix[maxRow, i])) maxRow = k;

        if (Math.Abs(matrix[maxRow, i]) < 1e-12)
          throw new InvalidOperationException("Система вырождена (возможно, все X одинаковые).");

        for (int j = 0; j <= n; j++)
        {
          double tmp = matrix[i, j];
          matrix[i, j] = matrix[maxRow, j];
          matrix[maxRow, j] = tmp;
        }

        for (int k = i + 1; k < n; k++)
        {
          double factor = matrix[k, i] / matrix[i, i];
          for (int j = i; j <= n; j++) matrix[k, j] -= factor * matrix[i, j];
        }
      }

      double[] result = new double[n];
      for (int i = n - 1; i >= 0; i--)
      {
        double sum = matrix[i, n];
        for (int j = i + 1; j < n; j++) sum -= matrix[i, j] * result[j];
        result[i] = sum / matrix[i, i];
      }
      return result;
    }
  }
}
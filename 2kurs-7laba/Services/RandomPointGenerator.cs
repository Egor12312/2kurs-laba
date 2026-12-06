using System;
using System.Collections.Generic;
using _2kurs_7laba.Models;

namespace _2kurs_7laba.Services {
  public class RandomPointGenerator {
    private readonly Random _random = new Random();

    public List<PointData> Generate(int count, double xMin, double xMax, double yMin, double yMax)
    {
      if (count < 2) throw new ArgumentException("Количество точек должно быть не меньше 2.");
      if (xMin >= xMax) throw new ArgumentException("XMin должен быть меньше XMax.");
      if (yMin >= yMax) throw new ArgumentException("YMin должен быть меньше YMax.");

      var points = new List<PointData>();
      for (int i = 0; i < count; i++)
      {
        double x = xMin + _random.NextDouble() * (xMax - xMin);
        double y = yMin + _random.NextDouble() * (yMax - yMin);
        points.Add(new PointData(x, y));
      }
      return points;
    }
  }
}
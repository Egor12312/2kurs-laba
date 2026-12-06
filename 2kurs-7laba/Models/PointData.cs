namespace _2kurs_7laba.Models {
  public class PointData {
    public double X { get; set; }
    public double Y { get; set; }

    public PointData() { }

    public PointData(double x, double y)
    {
      X = x;
      Y = y;
    }
  }
}
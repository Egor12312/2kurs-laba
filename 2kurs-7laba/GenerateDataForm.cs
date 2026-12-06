using System;
using System.Windows.Forms;

namespace _2kurs_7laba {
  public partial class GenerateDataForm : Form {
    public int PointCount { get; private set; }
    public double XMin { get; private set; }
    public double XMax { get; private set; }
    public double YMin { get; private set; }
    public double YMax { get; private set; }

    public GenerateDataForm()
    {
      InitializeComponent();
    }

    private void btnOk_Click(object sender, EventArgs e)
    {
      if (numXMin.Value >= numXMax.Value)
      {
        MessageBox.Show("XMin должен быть меньше XMax.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }
      if (numYMin.Value >= numYMax.Value)
      {
        MessageBox.Show("YMin должен быть меньше YMax.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
      }

      PointCount = (int)numCount.Value;
      XMin = (double)numXMin.Value;
      XMax = (double)numXMax.Value;
      YMin = (double)numYMin.Value;
      YMax = (double)numYMax.Value;
      DialogResult = DialogResult.OK;
      Close();
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
      DialogResult = DialogResult.Cancel;
      Close();
    }
  }
}
namespace _2kurs_7laba {
  partial class GenerateDataForm {
    private System.ComponentModel.IContainer components = null;
    private System.Windows.Forms.Label lblCount;
    private System.Windows.Forms.NumericUpDown numCount;
    private System.Windows.Forms.Label lblX;
    private System.Windows.Forms.NumericUpDown numXMin;
    private System.Windows.Forms.NumericUpDown numXMax;
    private System.Windows.Forms.Label lblY;
    private System.Windows.Forms.NumericUpDown numYMin;
    private System.Windows.Forms.NumericUpDown numYMax;
    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;

    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null)) components.Dispose();
      base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
      this.lblCount = new System.Windows.Forms.Label();
      this.numCount = new System.Windows.Forms.NumericUpDown();
      this.lblX = new System.Windows.Forms.Label();
      this.numXMin = new System.Windows.Forms.NumericUpDown();
      this.numXMax = new System.Windows.Forms.NumericUpDown();
      this.lblY = new System.Windows.Forms.Label();
      this.numYMin = new System.Windows.Forms.NumericUpDown();
      this.numYMax = new System.Windows.Forms.NumericUpDown();
      this.btnOk = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      ((System.ComponentModel.ISupportInitialize)(this.numCount)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numXMin)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numXMax)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numYMin)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numYMax)).BeginInit();
      this.SuspendLayout();

      this.lblCount.Text = "Количество точек:";
      this.lblCount.Location = new System.Drawing.Point(12, 15);
      this.lblCount.Size = new System.Drawing.Size(160, 20);

      this.numCount.Location = new System.Drawing.Point(180, 13);
      this.numCount.Size = new System.Drawing.Size(120, 20);
      this.numCount.Minimum = 2;
      this.numCount.Maximum = 10000;
      this.numCount.Value = 10;

      this.lblX.Text = "Диапазон X:";
      this.lblX.Location = new System.Drawing.Point(12, 47);
      this.lblX.Size = new System.Drawing.Size(160, 20);

      this.numXMin.Location = new System.Drawing.Point(180, 45);
      this.numXMin.Size = new System.Drawing.Size(120, 20);
      this.numXMin.DecimalPlaces = 2;
      this.numXMin.Minimum = -1000000;
      this.numXMin.Maximum = 1000000;
      this.numXMin.Value = -10;

      this.numXMax.Location = new System.Drawing.Point(310, 45);
      this.numXMax.Size = new System.Drawing.Size(120, 20);
      this.numXMax.DecimalPlaces = 2;
      this.numXMax.Minimum = -1000000;
      this.numXMax.Maximum = 1000000;
      this.numXMax.Value = 10;

      this.lblY.Text = "Диапазон Y:";
      this.lblY.Location = new System.Drawing.Point(12, 79);
      this.lblY.Size = new System.Drawing.Size(160, 20);

      this.numYMin.Location = new System.Drawing.Point(180, 77);
      this.numYMin.Size = new System.Drawing.Size(120, 20);
      this.numYMin.DecimalPlaces = 2;
      this.numYMin.Minimum = -1000000;
      this.numYMin.Maximum = 1000000;
      this.numYMin.Value = -10;

      this.numYMax.Location = new System.Drawing.Point(310, 77);
      this.numYMax.Size = new System.Drawing.Size(120, 20);
      this.numYMax.DecimalPlaces = 2;
      this.numYMax.Minimum = -1000000;
      this.numYMax.Maximum = 1000000;
      this.numYMax.Value = 10;

      this.btnOk.Text = "OK";
      this.btnOk.Location = new System.Drawing.Point(260, 115);
      this.btnOk.Size = new System.Drawing.Size(80, 28);
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);

      this.btnCancel.Text = "Отмена";
      this.btnCancel.Location = new System.Drawing.Point(350, 115);
      this.btnCancel.Size = new System.Drawing.Size(80, 28);
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

      this.ClientSize = new System.Drawing.Size(450, 160);
      this.Controls.Add(this.lblCount);
      this.Controls.Add(this.numCount);
      this.Controls.Add(this.lblX);
      this.Controls.Add(this.numXMin);
      this.Controls.Add(this.numXMax);
      this.Controls.Add(this.lblY);
      this.Controls.Add(this.numYMin);
      this.Controls.Add(this.numYMax);
      this.Controls.Add(this.btnOk);
      this.Controls.Add(this.btnCancel);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Генерация случайных точек";
      this.AcceptButton = this.btnOk;
      this.CancelButton = this.btnCancel;

      ((System.ComponentModel.ISupportInitialize)(this.numCount)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numXMin)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numXMax)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numYMin)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numYMax)).EndInit();
      this.ResumeLayout(false);
    }
  }
}